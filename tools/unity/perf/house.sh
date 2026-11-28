#!/bin/bash
# MY HOUSE on a phone (OPTIMIZATION.md): opens it from the menu with PerfLab switches (plus log=1 and vlog=20) and prints
# the slowest vector renders (each timed to the GPU's end, with its shapes, layers and filters), the frame lines and
# memory. The screen is saved as out/house-<name>.png: compare two runs (an A/B of a switch) by eye.
#
#   bash tools/unity/perf/house.sh <name> [key=value ...]          e.g. house.sh old patterns=0
#   env: SERIAL (adb device), WAIT (s in the house before reading, 30)
export MSYS_NO_PATHCONV=1
cd "$(dirname "$0")" || exit 1
mkdir -p out
D="adb ${SERIAL:+-s $SERIAL}"; name=$1; shift
F=/sdcard/Android/data/com.plushcrush.unity/files/perflab.txt
printf '%s\n' "log=1" "vlog=20" "$@" > out/perflab.txt; $D push out/perflab.txt $F >/dev/null 2>&1
$D shell am force-stop com.plushcrush.unity
$D shell input keyevent KEYCODE_WAKEUP
if [ "$($D shell dumpsys window | grep -c 'isKeyguardShowing=true')" != "0" ]; then $D shell wm dismiss-keyguard; sleep 1; fi
$D logcat -c
$D shell monkey -p com.plushcrush.unity -c android.intent.category.LAUNCHER 1 >/dev/null 2>&1
sleep 18; $D shell input tap 2197 82; sleep 6; $D shell input tap 216 82; sleep ${WAIT:-30}
$D exec-out screencap -p > "out/house-$name.png"
P=$($D shell pidof com.plushcrush.unity)
echo "== $name pid ${P:-DEAD} | $($D shell dumpsys meminfo $P 2>/dev/null | grep -E 'TOTAL PSS|GL mtrack' | awk '{print $1" "$2" "$3}' | tr '\n' ' ')"
$D logcat -d -s Unity:* | grep -a "\[vlog\] render" | sed 's/.*\[vlog\] //' | awk -F'filters: ' '{print $2" | "$0}' | sort -rn | head -5 | cut -c1-160
$D logcat -d -s Unity:* | grep -a "\[Perf\]" | sed 's/.*\[Perf\]/  [Perf]/' | cut -c1-140 | tail -6
$D shell rm -f $F
