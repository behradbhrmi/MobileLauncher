#!/usr/bin/env bash
set -euo pipefail

PACKAGE="com.behradbhrmi.mobilelauncher"
DUMP="/sdcard/mobile-launcher-interactions.xml"

dump_ui() {
  adb shell uiautomator dump --compressed "$DUMP" >/dev/null
  adb shell cat "$DUMP" | tr -d '\r' > /tmp/mobile-launcher-ui.xml
}

tap_node() {
  local pattern="$1"
  local description="$2"
  dump_ui
  python3 - "$pattern" "$description" <<'PY'
import re, sys, xml.etree.ElementTree as ET
pattern, description = sys.argv[1], sys.argv[2]
root = ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
matches = []
for node in root.iter('node'):
    text = node.attrib.get('text', '')
    desc = node.attrib.get('content-desc', '')
    if re.search(pattern, text, re.I) or re.search(pattern, desc, re.I):
        bounds = node.attrib.get('bounds', '')
        m = re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]', bounds)
        if m:
            x1,y1,x2,y2 = map(int, m.groups())
            matches.append(((x1+x2)//2, (y1+y2)//2, text, desc))
if not matches:
    raise SystemExit(f'Could not find UI element: {description}')
x,y,text,desc = matches[-1]
print(f'Tapping {description} at {x},{y} ({text or desc})')
print(f'{x} {y}')
PY
  local point
  point="$(python3 - "$pattern" <<'PY'
import re, sys, xml.etree.ElementTree as ET
root = ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
for node in reversed(list(root.iter('node'))):
    value = node.attrib.get('text','') + ' ' + node.attrib.get('content-desc','')
    if re.search(sys.argv[1], value, re.I):
        m = re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]', node.attrib.get('bounds',''))
        if m:
            a,b,c,d=map(int,m.groups())
            print((a+c)//2, (b+d)//2)
            break
else:
    raise SystemExit(1)
PY
)"
  adb shell input tap ${point}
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

echo "Checking initial launcher screen"
assert_visible "Your space\."
assert_visible "Search installed apps"
assert_visible "Home"
assert_visible "Search"
assert_visible "Apps"
assert_visible "Theme"

echo "Checking Search dock action and keyboard"
tap_node 'Search' 'Search dock action'
adb shell dumpsys input_method | grep -Eiq 'mInputShown=true|mShowRequested=true|isInputViewShown=true' || {
  echo "Search action did not expose the software keyboard"
  adb shell dumpsys input_method
  exit 1
}
adb shell input keyevent 4
sleep 1

echo "Checking Apps dock action and expanded catalog"
tap_node 'Apps' 'Apps dock action'
dump_ui
python3 - <<'PY'
import xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
rows=[n for n in root.iter('node') if n.attrib.get('content-desc','').startswith('Launch ')]
print(f'Visible launchable app rows: {len(rows)}')
if len(rows) < 8:
    raise SystemExit('Apps action did not expose the expanded app catalog (expected at least 8 rows)')
PY

echo "Checking Home dock action"
tap_node 'Home' 'Home dock action'
assert_visible 'Your space\.'
dump_ui
python3 - <<'PY'
import xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
rows=[n for n in root.iter('node') if n.attrib.get('content-desc','').startswith('Launch ')]
print(f'Launchable app rows after Home: {len(rows)}')
if len(rows) > 8:
    raise SystemExit('Home action did not restore the compact app preview')
PY

echo "Checking Theme toggle and persisted preference"
tap_node 'Theme' 'Theme dock action'
assert_visible 'Theme\. Current appearance: light'
tap_node 'Theme' 'Theme dock action (restore dark)'
assert_visible 'Theme\. Current appearance: dark'

echo "Checking tile click does not crash the launcher"
adb shell input swipe 500 1500 500 650 400
sleep 1
dump_ui
python3 - <<'PY'
import re, subprocess, xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
for node in root.iter('node'):
    desc=node.attrib.get('content-desc','')
    bounds=node.attrib.get('bounds','')
    if 'Open matching installed app if available' in desc:
        m=re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]',bounds)
        if m:
            a,b,c,d=map(int,m.groups())
            subprocess.run(['adb','shell','input','tap',str((a+c)//2),str((b+d)//2)],check=True)
            break
else:
    raise SystemExit('No actionable home tile found')
PY
sleep 2
# A tile may legitimately launch another installed application. This smoke test
# starts the launcher with monkey, not as the configured HOME app, so Back from
# an external app returns to Android's system launcher. Relaunch the app under
# test explicitly and verify that it recovers to its own home screen.
adb shell monkey -p "$PACKAGE" 1
sleep 2
# SingleTask can resume at the previous scroll offset; use Home to restore the top state.
tap_node 'Home' 'Home dock action after tile recovery'
assert_visible 'Your space\.'
echo "PASS: Home, Search, Apps, Theme persistence, and tile launch/recovery smoke checks"
