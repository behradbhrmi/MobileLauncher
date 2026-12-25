#!/usr/bin/env bash
set -euo pipefail

PACKAGE="com.behradbhrmi.mobilelauncher"
DUMP="/sdcard/mobile-launcher-interactions.xml"

dump_ui() {
  adb shell uiautomator dump --compressed "$DUMP" >/dev/null
  adb shell cat "$DUMP" | tr -d '\r' > /tmp/mobile-launcher-ui.xml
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
            matches.append(((x1+x2)//2, (y1+y2)//2))
if not matches:
    raise SystemExit(f'Could not find UI element matching: {sys.argv[1]}')
print(*matches[-1])
PY
}

tap_node() {
  local pattern="$1"
  local description="$2"
  dump_ui
  local point
  point="$(find_point "$pattern")"
  echo "Tapping $description at $point"
  adb shell input tap $point
  sleep 1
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
    adb shell monkey -p "$PACKAGE" 1 >/dev/null 2>&1 || true
    sleep 4
    dump_ui
    if grep -Eiq 'Start\.' /tmp/mobile-launcher-ui.xml; then
      return 0
    fi
    if grep -Eiq "Pixel Launcher isn't responding" /tmp/mobile-launcher-ui.xml; then
      local wait_point
      wait_point="$(find_point 'Wait')"
      adb shell input tap $wait_point
      sleep 3
    fi
  done
  echo "Launcher did not reach its Home screen after retrying startup."
  cat /tmp/mobile-launcher-ui.xml
  return 1
}

echo "Checking Metro Fluent Home canvas"
ensure_launcher_foreground
assert_visible "Start\."
assert_visible "Everything you need, one glance away"
assert_visible "AT A GLANCE"
assert_visible "Current device battery"
assert_visible "[0-9]{1,2}:[0-9]{2}"
assert_visible "Home"
assert_visible "Search"
assert_visible "Apps"
assert_visible "Customize"

echo "Checking dedicated Search destination and keyboard"
tap_node 'Search' 'Search dock destination'
assert_visible "Find anything"
assert_visible "Enable contacts search"
assert_visible "Enable calendar search"
assert_visible "Choose document folder"
adb shell dumpsys input_method | grep -Eiq 'mInputShown=true|mShowRequested=true|isInputViewShown=true' || {
  echo "Search destination did not expose the software keyboard"
  adb shell dumpsys input_method
  exit 1
}
adb shell input keyevent 4
sleep 1

echo "Checking dedicated App Library"
tap_node 'Apps' 'Apps dock destination'
assert_visible "All your apps"
dump_ui
python3 - <<'PY'
import xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
rows=[n for n in root.iter('node') if n.attrib.get('content-desc','').startswith('Launch ')]
print(f'Visible launchable app rows: {len(rows)}')
if len(rows) < 5:
    raise SystemExit('App Library did not expose at least 5 launchable apps')
PY

echo "Checking Customize and persistent appearance preference"
tap_node 'Customize' 'Customize dock destination'
assert_visible 'Appearance'
assert_visible 'Dark'
tap_node '^Theme
assert_visible 'Light'
tap_node '^Theme
assert_visible 'Dark'

echo "Checking named-profile creation, switching and safe deletion"
tap_node 'Profiles' 'Profiles setting'
assert_visible 'Your launcher, your setups'
assert_visible 'Default'
tap_node 'New profile' 'New profile action'
adb shell input text 'Work'
tap_node 'Create' 'Create profile confirmation'
assert_visible 'W.rk'
tap_node 'Switch' 'Switch to Work profile'
assert_visible 'Start[.]'
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1
sleep 3
tap_node 'Customize' 'Customize after profile restart'
tap_node 'Profiles' 'Profiles after profile restart'
assert_visible 'W.rk.*ACTIVE'
tap_node 'Delete' 'Delete active Work profile'
tap_node 'Delete' 'Confirm profile deletion'
assert_visible 'Default.*ACTIVE'
tap_node 'Back' 'Return to Customize after profile deletion'

echo "Pinning an installed app to Home"
tap_node 'Add apps to Home' 'Add apps to Home setting'
assert_visible 'Pin an app'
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
assert_visible 'Start[.]'
assert_visible "$app_label"

echo "Checking tile resize and layout persistence across restart"
long_press_node 'Long press for tile options' "pinned app tile"
tap_node 'Resize' 'Resize tile action'
tap_node 'Large' 'Large tile size'
assert_visible "$app_label"
sleep 2
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1
ensure_launcher_foreground
assert_visible "$app_label"

echo "PASS: Home canvas, Search, App Library, Customize, pinning, resize and persistent layout smoke checks"
 'Theme setting'
assert_visible 'Light'
tap_node 'Appearance' 'Appearance setting (restore dark)'
assert_visible 'Dark'

echo "Checking named-profile creation, switching and safe deletion"
tap_node 'Profiles' 'Profiles setting'
assert_visible 'Your launcher, your setups'
assert_visible 'Default'
tap_node 'New profile' 'New profile action'
adb shell input text 'Work'
tap_node 'Create' 'Create profile confirmation'
assert_visible 'Work'
tap_node 'Switch' 'Switch to Work profile'
assert_visible 'Start[.]'
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1
sleep 3
tap_node 'Customize' 'Customize after profile restart'
tap_node 'Profiles' 'Profiles after profile restart'
assert_visible 'Work.*ACTIVE'
tap_node 'Delete' 'Delete active Work profile'
tap_node 'Delete' 'Confirm profile deletion'
assert_visible 'Default.*ACTIVE'
tap_node 'Back' 'Return to Customize after profile deletion'

echo "Pinning an installed app to Home"
tap_node 'Add apps to Home' 'Add apps to Home setting'
assert_visible 'Pin an app'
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
assert_visible 'Start[.]'
assert_visible "$app_label"

echo "Checking tile resize and layout persistence across restart"
long_press_node 'Long press for tile options' "pinned app tile"
tap_node 'Resize' 'Resize tile action'
tap_node 'Large' 'Large tile size'
assert_visible "$app_label"
sleep 2
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1
ensure_launcher_foreground
assert_visible "$app_label"

echo "PASS: Home canvas, Search, App Library, Customize, pinning, resize and persistent layout smoke checks"
 'Theme setting (restore dark)'
assert_visible 'Dark'

echo "Checking named-profile creation, switching and safe deletion"
tap_node 'Profiles' 'Profiles setting'
assert_visible 'Your launcher, your setups'
assert_visible 'Default'
tap_node 'New profile' 'New profile action'
adb shell input text 'Work'
tap_node 'Create' 'Create profile confirmation'
assert_visible 'Work'
tap_node 'Switch' 'Switch to Work profile'
assert_visible 'Start[.]'
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1
sleep 3
tap_node 'Customize' 'Customize after profile restart'
tap_node 'Profiles' 'Profiles after profile restart'
assert_visible 'Work.*ACTIVE'
tap_node 'Delete' 'Delete active Work profile'
tap_node 'Delete' 'Confirm profile deletion'
assert_visible 'Default.*ACTIVE'
tap_node 'Back' 'Return to Customize after profile deletion'

echo "Pinning an installed app to Home"
tap_node 'Add apps to Home' 'Add apps to Home setting'
assert_visible 'Pin an app'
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
assert_visible 'Start[.]'
assert_visible "$app_label"

echo "Checking tile resize and layout persistence across restart"
long_press_node 'Long press for tile options' "pinned app tile"
tap_node 'Resize' 'Resize tile action'
tap_node 'Large' 'Large tile size'
assert_visible "$app_label"
sleep 2
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1
ensure_launcher_foreground
assert_visible "$app_label"

echo "PASS: Home canvas, Search, App Library, Customize, pinning, resize and persistent layout smoke checks"
 'Theme setting'
assert_visible 'Light'
tap_node 'Appearance' 'Appearance setting (restore dark)'
assert_visible 'Dark'

echo "Checking named-profile creation, switching and safe deletion"
tap_node 'Profiles' 'Profiles setting'
assert_visible 'Your launcher, your setups'
assert_visible 'Default'
tap_node 'New profile' 'New profile action'
adb shell input text 'Work'
tap_node 'Create' 'Create profile confirmation'
assert_visible 'Work'
tap_node 'Switch' 'Switch to Work profile'
assert_visible 'Start[.]'
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1
sleep 3
tap_node 'Customize' 'Customize after profile restart'
tap_node 'Profiles' 'Profiles after profile restart'
assert_visible 'Work.*ACTIVE'
tap_node 'Delete' 'Delete active Work profile'
tap_node 'Delete' 'Confirm profile deletion'
assert_visible 'Default.*ACTIVE'
tap_node 'Back' 'Return to Customize after profile deletion'

echo "Pinning an installed app to Home"
tap_node 'Add apps to Home' 'Add apps to Home setting'
assert_visible 'Pin an app'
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
assert_visible 'Start[.]'
assert_visible "$app_label"

echo "Checking tile resize and layout persistence across restart"
long_press_node 'Long press for tile options' "pinned app tile"
tap_node 'Resize' 'Resize tile action'
tap_node 'Large' 'Large tile size'
assert_visible "$app_label"
sleep 2
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1
ensure_launcher_foreground
assert_visible "$app_label"

echo "PASS: Home canvas, Search, App Library, Customize, pinning, resize and persistent layout smoke checks"
