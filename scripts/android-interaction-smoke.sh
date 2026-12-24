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

echo "Checking Metro Fluent Home canvas"
assert_visible "Good day\\."
assert_visible "Your world, at a glance"
assert_visible "Pin your first app"
assert_visible "Home"
assert_visible "Search"
assert_visible "Apps"
assert_visible "Customize"

echo "Checking dedicated Search destination and keyboard"
tap_node 'Search' 'Search dock destination'
assert_visible "Find anything"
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
if len(rows) < 8:
    raise SystemExit('App Library did not expose at least 8 launchable apps')
PY

echo "Checking Customize and persistent appearance preference"
tap_node 'Customize' 'Customize dock destination'
assert_visible 'Appearance'
assert_visible 'Dark'
tap_node 'Appearance' 'Appearance setting'
assert_visible 'Light'
tap_node 'Appearance' 'Appearance setting (restore dark)'
assert_visible 'Dark'

echo "Pinning an installed app to Home"
tap_node 'Add apps to Home' 'Add apps to Home setting'
assert_visible 'Pin an app'
dump_ui
app_label="$(python3 - <<'PY'
import re, xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
for node in root.iter('node'):
    text=node.attrib.get('text','').strip()
    bounds=node.attrib.get('bounds','')
    if text and text.lower() not in {'pin an app','cancel'} and re.fullmatch(r'\[\d+,\d+\]\[\d+,\d+\]',bounds):
        print(text)
        break
else:
    raise SystemExit('No app choice appeared in the pin dialog')
PY
)"
point="$(python3 - <<'PY'
import re, xml.etree.ElementTree as ET
root=ET.parse('/tmp/mobile-launcher-ui.xml').getroot()
for node in root.iter('node'):
    text=node.attrib.get('text','').strip()
    bounds=node.attrib.get('bounds','')
    if text and text.lower() not in {'pin an app','cancel'}:
        m=re.fullmatch(r'\[(\d+),(\d+)\]\[(\d+),(\d+)\]',bounds)
        if m:
            a,b,c,d=map(int,m.groups())
            print((a+c)//2,(b+d)//2)
            break
else:
    raise SystemExit('No app choice appeared in the pin dialog')
PY
)"
adb shell input tap $point
sleep 2
assert_visible 'Good day\\.'
assert_visible "$app_label"

echo "Checking tile resize and layout persistence across restart"
long_press_node 'Long press for tile options' "pinned app tile"
tap_node 'Resize' 'Resize tile action'
tap_node 'Large' 'Large tile size'
assert_visible "$app_label"
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" 1
sleep 3
assert_visible "$app_label"

echo "PASS: Home canvas, Search, App Library, Customize, pinning, resize and persistent layout smoke checks"
