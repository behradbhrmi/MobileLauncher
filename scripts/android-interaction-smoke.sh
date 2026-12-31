#!/usr/bin/env bash
set -euo pipefail

PACKAGE="com.behradbhrmi.mobilelauncher"
DUMP="/sdcard/mobile-launcher-interactions.xml"
DIAG_DIR="artifacts/android-smoke-diagnostics"
mkdir -p "$DIAG_DIR"
adb logcat -c || true

capture_checkpoint() {
  local name="$1"
  local safe_name
  safe_name="$(printf '%s' "$name" | tr -cs 'A-Za-z0-9._-' '_')"
  dump_ui
  cp /tmp/mobile-launcher-ui.xml "$DIAG_DIR/${safe_name}.xml"
  adb exec-out screencap -p > "$DIAG_DIR/${safe_name}.png" || true
  echo "Captured emulator checkpoint: $safe_name"
}

capture_diagnostics_on_exit() {
  local status="$?"
  mkdir -p "$DIAG_DIR"
  dump_ui >/dev/null 2>&1 || true
  cp /tmp/mobile-launcher-ui.xml "$DIAG_DIR/final-ui.xml" 2>/dev/null || true
  adb exec-out screencap -p > "$DIAG_DIR/final-screen.png" 2>/dev/null || true
  adb logcat -d -v threadtime > "$DIAG_DIR/logcat.txt" 2>&1 || true
  adb shell dumpsys input_method > "$DIAG_DIR/input-method.txt" 2>&1 || true
  adb shell dumpsys activity activities > "$DIAG_DIR/activities.txt" 2>&1 || true
  adb shell dumpsys window windows > "$DIAG_DIR/windows.txt" 2>&1 || true
  printf 'exit_status=%s\n' "$status" > "$DIAG_DIR/result.txt"
  echo "Emulator diagnostics saved to $DIAG_DIR (exit=$status)"
  return "$status"
}
trap capture_diagnostics_on_exit EXIT

dump_ui() {
  local attempt
  for attempt in 1 2 3 4; do
    if adb shell uiautomator dump --compressed "$DUMP" >/dev/null 2>&1 &&
       adb shell cat "$DUMP" 2>/dev/null | tr -d '\r' > /tmp/mobile-launcher-ui.xml &&
       grep -q '<hierarchy' /tmp/mobile-launcher-ui.xml; then
      return 0
    fi
    sleep 0.5
  done
  echo "Android accessibility hierarchy unavailable after four attempts" >&2
  return 1
}

find_point() {
  local pattern="$1"
  python3 - "$pattern" <<'PY'
import re, sys, xml.etree.ElementTree as ET
pattern = re.compile(sys.argv[1], re.I)
root = ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
matches = []
for node in root.iter('node'):
    value = node.attrib.get('text', '') + ' ' + node.attrib.get('content-desc', '')
    bounds = node.attrib.get('bounds', '')
    if pattern.search(value):
        m = re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]', bounds)
        if m:
            x1,y1,x2,y2 = map(int, m.groups())
            clickable = node.attrib.get('clickable') == 'true'
            matches.append((clickable, (x1+x2)//2, (y1+y2)//2))
if not matches:
    raise SystemExit(f'Could not find UI element matching: {sys.argv[1]}')
clickable = [item for item in matches if item[0]]
selected = clickable[-1] if clickable else matches[-1]
print(selected[1], selected[2])
PY
}

assert_min_touch_target() {
  local pattern="$1"
  dump_ui
  local density
  density="$(adb shell wm density | sed -n 's/.*density: \([0-9][0-9]*\).*/\1/p' | tail -1)"
  python3 - "$pattern" "$density" <<'PY'
import re, sys, xml.etree.ElementTree as ET
pattern = re.compile(sys.argv[1], re.I)
density = int(sys.argv[2] or 160)
minimum = 48 * density / 160
root = ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
matches = []
for node in root.iter('node'):
    value = node.attrib.get('text', '') + ' ' + node.attrib.get('content-desc', '')
    if not pattern.search(value) or node.attrib.get('clickable') != 'true':
        continue
    match = re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]', node.attrib.get('bounds', ''))
    if match:
        x1,y1,x2,y2 = map(int, match.groups())
        matches.append((x2-x1, y2-y1))
if not matches:
    raise SystemExit(f'No clickable node found for touch target: {sys.argv[1]}')
if not any(width >= minimum and height >= minimum for width,height in matches):
    raise SystemExit(f'Touch target {sys.argv[1]} is smaller than 48dp: {matches}; required {minimum:.1f}px')
print(f'Touch target {sys.argv[1]} meets 48dp minimum: {matches}')
PY
}

collapse_taskbar_if_expanded() {
  local description="$1"
  dump_ui
  if grep -Eq 'Workspace, (expanded|peek)' /tmp/mobile-launcher-ui.xml; then
    tap_node 'Workspace' "$description"
  elif grep -Fq 'Workspace, collapsed' /tmp/mobile-launcher-ui.xml; then
    echo "Taskbar is already collapsed; skipping collapse action."
  else
    echo "Taskbar expansion control is not visible while attempting: $description"
    cat /tmp/mobile-launcher-ui.xml
    return 1
  fi
}

tap_node() {
  local pattern="$1"
  local description="${2:-$pattern}"
  dump_ui
  local point
  point="$(find_point "$pattern")"
  echo "Tapping $description at $point"
  adb shell input tap $point
  sleep 1
}

tap_first_node() {
  local pattern="$1"
  local description="${2:-$pattern}"
  dump_ui
  local point
  point="$(python3 - "$pattern" <<'PY'
import re, sys, xml.etree.ElementTree as ET
pattern = re.compile(sys.argv[1], re.I)
root = ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
for node in root.iter('node'):
    value = node.attrib.get('text', '') + ' ' + node.attrib.get('content-desc', '')
    match = re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]', node.attrib.get('bounds', ''))
    if pattern.search(value) and match:
        x1,y1,x2,y2 = map(int, match.groups())
        print((x1+x2)//2, (y1+y2)//2)
        break
else:
    raise SystemExit(f'Could not find first UI element matching: {sys.argv[1]}')
PY
)"
  echo "Tapping first $description at $point"
  adb shell input tap $point
  sleep 1
}

scroll_to_node() {
  local pattern="$1"
  local description="${2:-$pattern}"
  local direction
  local attempt
  for direction in down up; do
    for attempt in 1 2 3 4 5 6; do
      dump_ui
      if python3 - "$pattern" <<'PY'
import re, sys, xml.etree.ElementTree as ET
pattern=re.compile(sys.argv[1], re.I)
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
for node in root.iter('node'):
    value=node.attrib.get('text','')+' '+node.attrib.get('content-desc','')
    if not pattern.search(value):
        continue
    match=re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]', node.attrib.get('bounds',''))
    if not match:
        continue
    x1,y1,x2,y2=map(int,match.groups())
    if x2>x1 and y2>y1 and y1>=100 and y2<=1700 and y2-y1>=30:
        raise SystemExit(0)
raise SystemExit(1)
PY
      then
        tap_node "$pattern" "$description"
        return 0
      fi
      if [[ "$direction" == "down" ]]; then
        adb shell input swipe 540 1500 540 600 450
      else
        adb shell input swipe 540 600 540 1500 450
      fi
      sleep 1
    done
  done
  echo "Could not scroll to UI element: $pattern"
  cat /tmp/mobile-launcher-ui.xml
  return 1
}

scroll_until_visible() {
  local pattern="$1"
  local direction
  local attempt
  for direction in down up; do
    for attempt in 1 2 3 4 5 6; do
      dump_ui
      if grep -Eiq "$pattern" /tmp/mobile-launcher-ui.xml; then
        echo "Found visible UI element: $pattern"
        return 0
      fi
      if [[ "$direction" == "down" ]]; then
        adb shell input swipe 540 1500 540 600 450
      else
        adb shell input swipe 540 600 540 1500 450
      fi
      sleep 1
    done
  done
  echo "Could not scroll to visible UI element: $pattern"
  cat /tmp/mobile-launcher-ui.xml
  return 1
}

long_press_node() {
  local pattern="$1"
  local description="$2"
  dump_ui
  local point
  point="$(find_point "$pattern")"
  echo "Long-pressing $description at $point"
  adb shell input swipe $point $point 900
  sleep 1
}

wait_for_visible() {
  local pattern="$1"
  local attempts="${2:-8}"
  local attempt
  for ((attempt=1; attempt<=attempts; attempt++)); do
    dump_ui
    if grep -Eiq "$pattern" /tmp/mobile-launcher-ui.xml; then
      echo "UI became visible: $pattern (attempt $attempt)"
      return 0
    fi
    sleep 0.5
  done
  echo "Timed out waiting for UI: $pattern"
  cat /tmp/mobile-launcher-ui.xml
  return 1
}

assert_visible() {
  local pattern="$1"
  dump_ui
  grep -Eiq "$pattern" /tmp/mobile-launcher-ui.xml || {
    echo "Expected UI text/description not found: $pattern"
    cat /tmp/mobile-launcher-ui.xml
    exit 1
  }
}

ensure_launcher_foreground() {
  for attempt in 1 2 3 4; do
    echo "Starting MobileLauncher (attempt $attempt)"
    adb shell monkey -p "$PACKAGE" 1 >/dev/null 2>&1 || true
    sleep 4
    dump_ui
    if grep -Eiq 'AT A GLANCE' /tmp/mobile-launcher-ui.xml; then
      echo "MobileLauncher Home is visible."
      return 0
    fi

    # The Android emulator can surface an ANR dialog for its background HOME
    # app (Pixel/Nexus Launcher) while MobileLauncher is already resumed. That
    # dialog steals accessibility focus and used to make the smoke test retry
    # forever by selecting Wait. Confirm the foreground activity before acting:
    # close only the unrelated system HOME process when our app owns the task.
    if grep -Eiq "Launcher isn't responding" /tmp/mobile-launcher-ui.xml; then
      local activity_state
      activity_state="$(adb shell dumpsys activity activities 2>/dev/null || true)"
      if grep -Eq 'topResumedActivity=.*com\.behradbhrmi\.mobilelauncher' <<< "$activity_state"; then
        echo "System HOME launcher is unresponsive in the background; MobileLauncher is resumed. Dismissing only the system HOME ANR."
        local close_point
        close_point="$(find_point 'Close app')"
        adb shell input tap $close_point
        sleep 2
        dump_ui
        if grep -Eiq 'AT A GLANCE' /tmp/mobile-launcher-ui.xml; then
          echo "MobileLauncher remained foreground after dismissing the background system HOME ANR."
          return 0
        fi
      else
        echo "System HOME ANR is visible but MobileLauncher is not confirmed as resumed; waiting before retry."
        local wait_point
        wait_point="$(find_point 'Wait')"
        adb shell input tap $wait_point
        sleep 3
      fi
    fi
  done
  echo "MobileLauncher did not reach its Home screen after retrying startup."
  adb shell dumpsys activity activities || true
  cat /tmp/mobile-launcher-ui.xml
  return 1
}

echo "Checking Metro Fluent Home canvas"
ensure_launcher_foreground
assert_visible "AT A GLANCE"
assert_visible "Current device battery"
assert_visible "[0-9]{1,2}:[0-9]{2}"
assert_visible "Home"
assert_visible "Add app to"
assert_min_touch_target "Add app to"
assert_min_touch_target "Home"
assert_min_touch_target "Search"
assert_min_touch_target "Apps"
assert_min_touch_target "Workspace"
assert_visible "Search"
assert_visible "Apps"
assert_visible "Workspace"
assert_visible "Workspace, collapsed"
capture_checkpoint "home-start-canvas"
echo "Checking adaptive taskbar and Command Center Workspace"
tap_node 'Workspace' 'taskbar expansion handle'
wait_for_visible 'Workspace, expanded|PINNED APPS'
assert_visible 'PINNED APPS'
assert_visible 'No pinned apps yet'
assert_visible 'Workspace, expanded'
assert_min_touch_target "Workspace"
assert_visible 'Workspace, expanded'
grip_point="$(find_point 'Swipe up to expand Workspace')"
read -r grip_x grip_y <<< "$grip_point"
echo "Swiping Workspace grip down to peek at $grip_x,$grip_y"
adb shell input swipe "$grip_x" "$grip_y" "$grip_x" "$((grip_y+80))" 350
sleep 1
assert_visible 'Workspace, peek'
capture_checkpoint "taskbar-workspace-peek"
grip_point="$(find_point 'Swipe up to expand Workspace')"
read -r grip_x grip_y <<< "$grip_point"
echo "Swiping Workspace grip up to expand at $grip_x,$grip_y"
adb shell input swipe "$grip_x" "$grip_y" "$grip_x" "$((grip_y-80))" 350
sleep 1
assert_visible 'Workspace, expanded'
capture_checkpoint "taskbar-expanded-workspace"
adb shell input keyevent 4
sleep 1
assert_visible 'Workspace, collapsed'

echo "Checking dedicated Search destination and keyboard"
tap_node 'Search' 'Search dock destination'
assert_visible "Find anything"
assert_visible "Search sources"
tap_node 'Search sources' 'Open optional Search source picker'
assert_visible 'Search sources'
assert_visible 'Choose optional sources to add'
assert_visible 'Photos, videos and audio'
assert_visible 'Choose a documents folder'
assert_visible 'Enable contacts search'
assert_visible 'Enable calendar search'
tap_node 'Close' 'Close optional Search source picker'
adb shell dumpsys input_method | grep -Eiq 'mInputShown=true|mShowRequested=true|isInputViewShown=true' || {
  echo "Search destination did not expose the software keyboard"
  adb shell dumpsys input_method
  exit 1
}
echo "Checking Search app identity and inline actions"
# The Search EditText can retain text/cursor state across navigation or emulator IME
# interactions. Move to the end and clear it before typing so this test always
# exercises the exact query rather than appending to a stale suffix.
tap_node 'Search apps, media' 'Search query field before deterministic input'
delete_keys="$(printf '67 %.0s' {1..64})"
adb shell input keyevent 123 $delete_keys
adb shell input text 'settings'
sleep 3
dump_ui
python3 - <<'PY'
import xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
fields=[n for n in root.iter('node')
        if n.attrib.get('class','').endswith('EditText')]
values=[n.attrib.get('text','') for n in fields]
if values != ['settings']:
    raise SystemExit(f"Search input must equal exactly ['settings']; EditText values: {values!r}")
print("Search input contains exact query: settings")
PY
capture_checkpoint "search-query-settings"
# The IME overlays the lower Search results. A coordinate selected from the
# accessibility tree can otherwise land on a keyboard key (for example "m")
# instead of the Taskbar action. Hide it before locating or tapping result actions.
adb shell input keyevent 4
sleep 1
adb shell dumpsys input_method | grep -Eiq 'mInputShown=true|mShowInputRequested=true' && {
  echo "Search keyboard remained visible; refusing to tap result controls under the IME"
  exit 1
}
dump_ui
python3 - <<'PY'
import xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
values=[n.attrib.get('text','') for n in root.iter('node')
        if n.attrib.get('class','').endswith('EditText')]
if values != ['settings']:
    raise SystemExit(f"Search query changed while dismissing the keyboard: {values!r}")
print("Search keyboard hidden; exact query remains settings")
PY
capture_checkpoint "search-results-ime-hidden"
assert_visible 'Settings app icon'
assert_visible 'More actions for Settings'
capture_checkpoint "search-result-and-context-menu"
tap_node 'More actions for Settings' 'Open contextual actions for Settings search result'
assert_visible 'Pin to Home'
assert_visible 'Pin to Taskbar'
capture_checkpoint "search-context-actions"
tap_node 'Pin to Taskbar' 'Pin Settings to the taskbar from Search'
sleep 2
capture_checkpoint "after-taskbar-action"
assert_visible 'PINNED APPS'
assert_visible 'Settings'
assert_visible 'QUICK ACTIONS'
assert_visible 'Internet'
assert_visible 'Bluetooth'
capture_checkpoint "taskbar-expanded-pinned-apps"
# The expanded taskbar workspace is intentionally scrollable. Verify every
# quick action by scrolling within that panel rather than assuming all rows
# fit in the initial viewport on every emulator density/screen size.
open_customize() {
  tap_node 'Workspace' 'Open Command Center Workspace'
  scroll_taskbar_until_visible 'Workspace settings'
  tap_node 'Workspace settings' 'Open Workspace settings'
}

scroll_taskbar_until_visible() {
  local pattern="$1"
  local attempt
  for attempt in 1 2 3 4 5; do
    dump_ui
    if grep -Eiq "$pattern" /tmp/mobile-launcher-ui.xml; then
      echo "Found taskbar content: $pattern"
      return 0
    fi
    adb shell input swipe 540 1690 540 1370 400
    sleep 1
  done
  echo "Could not find taskbar content after scrolling: $pattern"
  cat /tmp/mobile-launcher-ui.xml
  return 1
}
scroll_taskbar_until_visible 'Display settings'
scroll_taskbar_until_visible 'Sound settings'
assert_visible 'Workspace, expanded'
# Refreshing Search after the pin action can restore the IME because its EditText
# retains focus. Hide it again, navigate away to clear Search focus, and only
# then tap the bottom-right taskbar handle (which otherwise overlaps the IME
# switcher affordance in the emulator navigation area).
adb shell input keyevent 4
sleep 1
adb shell dumpsys input_method | grep -Eiq 'mInputShown=true|mShowInputRequested=true' && {
  echo "Search keyboard did not hide after taskbar pinning"
  exit 1
}
tap_node 'Home' 'Navigate Home to clear Search field focus'
adb shell dumpsys input_method | grep -Eiq 'mInputShown=true|mShowInputRequested=true' && {
  echo "Search keyboard reappeared after navigating Home"
  exit 1
}
collapse_taskbar_if_expanded 'Collapse taskbar after pinning from Search'
assert_visible 'Workspace, collapsed'
tap_node 'Search' 'Return to Search after taskbar pinning'
assert_visible 'Settings app icon'
assert_visible 'More actions for Settings'
# The first Search result action already verifies taskbar pinning. Avoid
# assuming that a duplicate provider result remains an Apps-category result
# after the pin operation; verify Pin to Home deterministically in App Library.
adb shell input keyevent 4
sleep 1
echo "Checking taskbar pin persistence after process restart"
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1 >/dev/null
sleep 3
tap_node 'Workspace' 'Taskbar after launcher restart'
assert_visible 'PINNED APPS'
assert_visible 'Settings'
adb shell input keyevent 4
sleep 1
tap_node 'Workspace' 'Reopen taskbar before unpin test'
long_press_node 'Launch Settings from taskbar' 'pinned Settings shortcut'
assert_visible 'Launch'
assert_visible 'Unpin from Taskbar'
assert_visible 'App info'
tap_node 'Unpin from Taskbar' 'Remove Settings pin from taskbar'
assert_visible 'No pinned apps yet'
adb shell input keyevent 4
sleep 1

echo "Checking dedicated App Library"
tap_node 'Apps' 'Apps dock destination'
assert_visible "All your apps"
capture_checkpoint "apps-library"
dump_ui
python3 - <<'PY'
import xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
rows=[n for n in root.iter('node') if n.attrib.get('content-desc','').startswith('Launch ')]
print(f'Visible launchable app rows: {len(rows)}')
if len(rows) < 5:
    raise SystemExit('App Library did not expose at least 5 launchable apps')
PY
dump_ui
app_choice="$(python3 - <<'PY'
import re, xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
for node in root.iter('node'):
    match=re.fullmatch(r'Launch (.+)\. Long press for app actions\.', node.attrib.get('content-desc',''))
    if not match:
        continue
    bounds=re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]', node.attrib.get('bounds',''))
    if not bounds:
        continue
    x1,y1,x2,y2=map(int,bounds.groups())
    if x2 <= x1 or y2 <= y1 or y2 > 1720:
        continue
    print(match.group(1) + '|' + str((x1+x2)//2) + ' ' + str((y1+y2)//2))
    break
else:
    raise SystemExit('Could not identify a fully visible App Library cell for long-press coverage')
PY
)"
IFS='|' read -r app_label app_point <<< "$app_choice"
export TASKBAR_SMOKE_APP_LABEL="$app_label"
echo "Long-pressing App Library app '$app_label' at $app_point"
adb shell input swipe $app_point $app_point 900
sleep 1
assert_visible 'Launch'
assert_visible 'Pin to Home'
assert_visible 'Pin to Taskbar'
assert_visible 'App info'
tap_node 'Pin to Home' 'Pin app from Apps to Home'
assert_visible "$app_label"
tap_first_node 'Add app to' 'Open the add-app picker for the first (non-empty) Home group'
assert_visible 'Add app to'
dump_ui
group_app_choice="$(python3 - <<'PY'
import re, xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
for node in root.iter('node'):
    label=node.attrib.get('text','').strip()
    resource_id=node.attrib.get('resource-id','')
    bounds=re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]',node.attrib.get('bounds',''))
    # The AlertDialog title also has valid bounds. Only android:id/text1
    # entries are actual selectable app rows in this picker.
    if not label or resource_id != 'android:id/text1' or not bounds:
        continue
    x1,y1,x2,y2=map(int,bounds.groups())
    if x2>x1 and y2>y1 and y2-y1>=40:
        print(label + '|' + str((x1+x2)//2) + ' ' + str((y1+y2)//2))
        break
else:
    raise SystemExit('No selectable app-list row was exposed by the populated-group picker')
PY
)"
IFS='|' read -r second_app_label second_app_point <<< "$group_app_choice"
echo "Adding second app '$second_app_label' to the existing Home group at $second_app_point"
adb shell input tap $second_app_point
sleep 2
assert_visible "$app_label"
assert_visible "$second_app_label"
capture_checkpoint "home-group-with-multiple-apps"

# Reopen the same populated group and verify the picker excludes every app
# already present in Home, while still allowing another app to be added.
export TASKBAR_SMOKE_SECOND_APP_LABEL="$second_app_label"
tap_first_node 'Add app to' 'Reopen the populated Home group app picker'
dump_ui
third_app_choice="$(python3 - <<'PY'
import re, xml.etree.ElementTree as ET
import os
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
already_pinned={os.environ['TASKBAR_SMOKE_APP_LABEL']}
# The second app label is passed explicitly so this check remains independent
# of shell quoting and app-name punctuation.
already_pinned.add(os.environ['TASKBAR_SMOKE_SECOND_APP_LABEL'])
rows=[]
for node in root.iter('node'):
    label=node.attrib.get('text','').strip()
    if not label or node.attrib.get('resource-id') != 'android:id/text1':
        continue
    bounds=re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]',node.attrib.get('bounds',''))
    if not bounds:
        continue
    x1,y1,x2,y2=map(int,bounds.groups())
    if x2<=x1 or y2<=y1 or y2-y1<40:
        continue
    rows.append((label,(x1+x2)//2,(y1+y2)//2))
visible_labels={label for label,_,_ in rows}
excluded=already_pinned & visible_labels
if excluded:
    raise SystemExit(f'Already-pinned Home apps were still offered by the group picker: {sorted(excluded)}')
for label,x,y in rows:
    print(label + '|' + str(x) + ' ' + str(y))
    break
else:
    raise SystemExit('No third selectable app was available for repeated-add coverage')
PY
)"
IFS='|' read -r third_app_label third_app_point <<< "$third_app_choice"
export TASKBAR_SMOKE_SECOND_APP_LABEL="$second_app_label"
echo "Adding third app '$third_app_label' to the same Home group at $third_app_point"
adb shell input tap $third_app_point
sleep 2
assert_visible "$app_label"
assert_visible "$second_app_label"
# The Home group can extend below the current viewport after the third app is
# added. Scroll the Home canvas before asserting the new tile is accessibility-
# visible, matching the earlier pin-to-Home check.
scroll_until_visible "$third_app_label"
assert_visible "$third_app_label"
capture_checkpoint "home-group-with-three-apps"
tap_node 'Apps' 'Return to App Library after Home pinning'
long_press_node "Launch $app_label" "reopen actions for $app_label"
assert_visible 'Pin to Taskbar'
tap_node 'Pin to Taskbar' 'Pin app from Apps to taskbar'
assert_visible 'PINNED APPS'
assert_visible 'QUICK ACTIONS'
assert_visible 'Internet'
collapse_taskbar_if_expanded 'Collapse after pinning from Apps'
open_customize 'Customize before icon-only verification'
scroll_to_node 'App labels' 'Hide taskbar app labels'
scroll_until_visible 'Icons only'
tap_node 'Home' 'Home before icon-only verification'
tap_node 'Workspace' 'Expand taskbar to verify icon-only mode'
dump_ui
python3 - <<'PY'
import os, xml.etree.ElementTree as ET
label=os.environ.get('TASKBAR_SMOKE_APP_LABEL')
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
cells=[n for n in root.iter('node')
       if n.attrib.get('content-desc') == f'Launch {label} from taskbar']
if len(cells) != 1:
    raise SystemExit(f'Expected exactly one pinned taskbar cell for icon-only verification, found {len(cells)}')
cell=cells[0]
if any(n.attrib.get('text','').strip() == label for n in cell.iter()):
    raise SystemExit('Taskbar app label remained visible inside its pinned cell while icon-only mode was enabled')
print('Taskbar icon-only mode hides the label inside the pinned taskbar cell')
PY
collapse_taskbar_if_expanded 'Collapse after icon-only verification'
open_customize 'Customize after taskbar icon-only verification'
scroll_to_node 'App labels' 'Restore taskbar app labels'
scroll_until_visible 'Shown'
tap_node 'Home' 'Return Home after restoring taskbar labels'
tap_node 'Workspace' 'Expand taskbar after restoring labels'
dump_ui
python3 - <<'PY'
import os, xml.etree.ElementTree as ET
label=os.environ['TASKBAR_SMOKE_APP_LABEL']
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
cells=[n for n in root.iter('node')
       if n.attrib.get('content-desc') == f'Launch {label} from taskbar']
if len(cells) != 1:
    raise SystemExit(f'Expected exactly one pinned taskbar cell after restoring labels, found {len(cells)}')
if not any(n.attrib.get('text','').strip() == label for n in cells[0].iter()):
    raise SystemExit('Taskbar app label was not restored inside its pinned cell')
print('Taskbar app label restored successfully inside its pinned cell')
PY
collapse_taskbar_if_expanded 'Collapse after restoring taskbar labels'

echo "Checking Customize and persistent appearance preference"
open_customize 'Customize dock destination'
capture_checkpoint "customize-settings"
assert_visible 'Appearance'
assert_visible 'Dark'
tap_node 'Theme' 'Theme setting'
assert_visible 'Light'
tap_node 'Theme' 'Theme setting (restore dark)'
assert_visible 'Dark'
echo "Checking taskbar capacity, density and label preferences"
assert_visible 'Pinned app capacity'
scroll_to_node 'Pinned app capacity' 'Taskbar capacity preference'
assert_visible 'Minimal'
assert_visible 'Compact'
assert_visible 'Balanced'
assert_visible 'Expanded'
tap_node 'Expanded' 'Set expanded taskbar capacity'
scroll_until_visible 'Expanded.*12 apps'
scroll_to_node 'Taskbar density' 'Taskbar density preference'
assert_visible 'Compact'
tap_node 'Compact' 'Set compact taskbar density'
assert_visible 'Compact'
# Re-enter Customize after the density picker. Rebuilding the screen can reset
# the scroll container position; explicitly returning through the dock makes
# the next preference lookup deterministic across emulator API/image versions.
tap_node 'Home' 'Home after changing taskbar density'
open_customize 'Reopen Customize for app-label preference'
scroll_to_node 'App labels' 'Taskbar app label preference'
scroll_until_visible 'Icons only'
scroll_to_node 'App labels' 'Restore taskbar app labels'
scroll_until_visible 'Shown'
tap_node 'Taskbar density' 'Restore comfortable taskbar density'
tap_node 'Comfortable' 'Set comfortable taskbar density'
assert_visible 'Comfortable'
echo "Checking taskbar quick-action visibility and ordering"
scroll_until_visible 'Quick actions'
scroll_to_node 'Quick actions' 'Open quick-action customization'
assert_visible 'Show Internet in the taskbar'
assert_visible 'Move Bluetooth earlier'
tap_node 'Move Bluetooth earlier' 'Move Bluetooth before Internet'
tap_node 'Show Do Not Disturb in the taskbar' 'Enable Do Not Disturb quick action'
tap_node 'Save' 'Save quick-action selection and order'
scroll_until_visible '5 enabled'
scroll_to_node 'Quick actions' 'Reopen quick-action customization'
dump_ui
python3 - <<'PY'
import xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
node=next((n for n in root.iter('node')
           if n.attrib.get('content-desc') == 'Move Internet earlier'), None)
if node is None or node.attrib.get('enabled') != 'true':
    raise SystemExit('Saved quick-action order was not restored in the picker')
PY
tap_node 'Show Do Not Disturb in the taskbar' 'Disable Do Not Disturb quick action'
tap_node 'Save' 'Save quick-action visibility'
scroll_until_visible '4 enabled'
echo "Checking persistent Home tile density choices"
scroll_to_node 'Tile density' 'Home tile density setting'
assert_visible 'Compact'
tap_node 'Compact' 'Compact tile density'
assert_visible 'compact'
tap_node 'Tile density' 'Home tile density setting'
tap_node 'Balanced' 'Balanced tile density'
assert_visible 'balanced'

echo "Checking App Library under larger font scale and forced RTL"
adb shell settings put system font_scale 1.3
adb shell settings put global debug.force_rtl 1
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1 >/dev/null
sleep 3
tap_node 'Apps' 'Apps dock destination under RTL and larger text'
assert_visible 'All your apps'
dump_ui
python3 - <<'PY'
import re, xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
cells=[]
for node in root.iter('node'):
    if node.attrib.get('content-desc','').startswith('Launch '):
        bounds=node.attrib.get('bounds','')
        match=re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]',bounds)
        if match:
            x1,y1,x2,y2=map(int,match.groups())
            if x2>x1 and y2>y1:
                cells.append((node.attrib.get('content-desc',''),(x1,y1,x2,y2)))
if len(cells)<5:
    raise SystemExit(f'Expected at least 5 visible app cells under RTL/font scaling, found {len(cells)}')
print(f'Visible app cells under RTL/font scaling: {len(cells)}')
PY
adb shell settings put global debug.force_rtl 0
adb shell settings put system font_scale 1.0
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1 >/dev/null
sleep 3
open_customize 'Customize after RTL/font-scale test'

echo "Checking named-profile creation, switching and safe deletion"
scroll_to_node 'Profiles' 'Profiles setting'
assert_visible 'Your launcher, your setups'
assert_visible 'Default'
tap_node 'New profile' 'New profile action'
adb shell input text 'Work'
tap_node 'Create' 'Create profile confirmation'
assert_visible 'W.rk'
tap_node 'Switch' 'Switch to Work profile'
assert_visible 'AT A GLANCE'
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1
sleep 3
open_customize 'Customize after profile restart'
scroll_to_node 'Profiles' 'Profiles after profile restart'
scroll_until_visible 'W.rk.*ACTIVE'
tap_node 'Delete' 'Delete active Work profile'
tap_node 'Delete' 'Confirm profile deletion'
scroll_until_visible 'Default.*ACTIVE'
tap_node 'Back' 'Return to Customize after profile deletion'

echo "Checking Customize final setting remains reachable above the dock"
for attempt in 1 2 3; do
  size="$(adb shell wm size | tail -1 | awk -F: '{print $2}' | tr -d ' ')"
  width="${size%x*}"
  height="${size#*x}"
  adb shell input swipe "$((width/2))" "$((height*4/5))" "$((width/2))" "$((height/4))" 500
  sleep 1
done
scroll_until_visible 'Restore profile'
dump_ui
python3 - <<'PY'
import re, xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
def bounds_for(predicate):
    for node in root.iter('node'):
        value=node.attrib.get('text','')+' '+node.attrib.get('content-desc','')
        if predicate(value):
            m=re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]',node.attrib.get('bounds',''))
            if m:
                a,b,c,d=map(int,m.groups())
                return (a,b,c,d)
    return None
restore=bounds_for(lambda value: 'Restore profile' in value)
dock=bounds_for(lambda value: 'Workspace, collapsed' in value)
if restore is None or dock is None:
    raise SystemExit('Could not locate Restore profile and Customize dock bounds')
if restore[3] > dock[1]:
    raise SystemExit(f'Final setting overlaps dock: restore bottom={restore[3]}, dock top={dock[1]}')
print(f'Customize final setting clears dock: {restore[3]} <= {dock[1]}')
PY

echo "Pinning an installed app to Home"
scroll_to_node 'Add apps to Home' 'Add apps to Home setting'
assert_visible 'Add app to'
dump_ui
choice="$(python3 - <<'PY'
import re, xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
nodes=list(root.iter('node'))
choices=[n for n in nodes if n.attrib.get('resource-id','').endswith('/text1') and n.attrib.get('text','').strip()]
if not choices:
    choices=[n for n in nodes if n.attrib.get('text','').strip() and n.attrib.get('text','').strip().lower() not in {'pin an app','cancel'}]
for node in choices:
    text=node.attrib.get('text','').strip()
    bounds=node.attrib.get('bounds','')
    m=re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]',bounds)
    if m:
        a,b,c,d=map(int,m.groups())
        print(text + '|' + str((a+c)//2) + ' ' + str((b+d)//2))
        break
else:
    raise SystemExit('No app choice appeared in the pin dialog')
PY
)"
IFS='|' read -r app_label point <<< "$choice"
adb shell input tap $point
sleep 2
tap_node 'Home' 'Confirm Home destination after pinning'
assert_visible 'AT A GLANCE'
scroll_until_visible "$app_label"
assert_visible "$app_label"

echo "Checking tile resize and layout persistence across restart"
long_press_node 'Long press for tile options' "pinned app tile"
tap_node 'Resize' 'Resize tile action'
tap_node '4×4' 'Four-by-four tile geometry'
assert_visible "$app_label"
sleep 2
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1
ensure_launcher_foreground
# A 4×4 tile can extend below the initial Home viewport. Verify persistence
# by scrolling the canvas after process restart instead of requiring the tile
# to be visible in the first accessibility dump.
scroll_until_visible "$app_label"
assert_visible "$app_label"

echo "PASS: Home canvas, Search, App Library, Customize, pinning, resize and persistent layout smoke checks"
