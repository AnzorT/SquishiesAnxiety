#!/bin/bash
# The Unity app's frame rate on a phone (OPTIMIZATION.md): restarts com.plushcrush.unity with PerfLab switches, goes to a
# screen, and prints what the app measured there (its "[Perf]" lines), the GPU's real work and the app's memory.
#
#   bash tools/unity/perf/lab.sh <name> <where> [key=value ...]
#     where:  box             the intro's "Tap the box!" screen (as the app starts)
#             leap            the intro as the first tap is made (Mittens jumping out of the box, 2026-12-08)
#             intro           the intro after the first tap (Mittens out)
#             menu            the menu (Skip pressed)
#             menu:x,y;x,y    the menu, then these taps (screen px), STEP s apart (default 5): a screen opened from it
#     keys:   App/PerfLog.cs PerfLab (OPTIMIZATION.md lists them); log=1 is always on
#   env:      SERIAL (adb device), TAILN (how many [Perf] lines, 3), CUTN (their width, 330), STEP
#
# Taps are the Galaxy A15's (2340 x 1080, sideways): the intro's box 1170,826 (set back behind Mittens 2026-12-08; it was at 1170,878, still inside it); Skip 2197,82; PLAY 339,942;
# CHARACTERS 591,82; SHOP 924,82; CRIBFLUF (MY HOUSE) 216,82. The screen is saved as out/lab-<name>.png.
# Git Bash: paths go to adb untouched (MSYS_NO_PATHCONV), so files are written next to this script (out/).
export MSYS_NO_PATHCONV=1
cd "$(dirname "$0")" || exit 1
mkdir -p out
D="adb ${SERIAL:+-s $SERIAL}"
name=$1; where=$2; shift 2
F=/sdcard/Android/data/com.plushcrush.unity/files/perflab.txt
$D shell am force-stop com.plushcrush.unity
printf '%s\n' "log=1" "$@" > out/perflab.txt; $D push out/perflab.txt $F >/dev/null 2>&1
$D shell input keyevent KEYCODE_WAKEUP
if [ "$($D shell dumpsys window | grep -c 'isKeyguardShowing=true')" != "0" ]; then $D shell wm dismiss-keyguard; sleep 1; fi
$D logcat -c
$D shell monkey -p com.plushcrush.unity -c android.intent.category.LAUNCHER 1 >/dev/null 2>&1
sleep 18
case $where in
  leap) $D logcat -c; $D shell input tap 1170 826; sleep 3 ;;
  intro) $D shell input tap 1170 826; sleep 2; $D logcat -c; sleep 9 ;;
  box) $D logcat -c; sleep 9 ;;
  menu) $D shell input tap 2197 82; sleep 6; $D logcat -c; sleep 9 ;;
  menu:*) xy=${where#menu:}; $D shell input tap 2197 82; sleep 6; for p in ${xy//;/ }; do $D shell input tap ${p/,/ }; sleep ${STEP:-5}; done; $D logcat -c; sleep 9 ;;
esac
# the GPU's work per frame at its top clock: busy share x clock / top clock x a 60 Hz frame (Unity's "gpu ms" isn't the
# work: the A15's GPU clock goes down until it's ~90 % busy)
top=$($D shell cat /sys/kernel/gpu/gpu_max_clock 2>/dev/null); top=${top:-1003000}
work=$(for i in $(seq 16); do echo "$($D shell cat /sys/kernel/gpu/gpu_busy 2>/dev/null) $($D shell cat /sys/kernel/gpu/gpu_clock 2>/dev/null)"; sleep 0.5; done | awk -v top="$top" '$3 > 0 {s+=$1/100*$3/top*16.67; n++} END {if (n) printf "%.1f", s/n; else printf "?"}')
$D exec-out screencap -p > "out/lab-$name.png"
P=$($D shell pidof com.plushcrush.unity)
mem=$($D shell dumpsys meminfo $P 2>/dev/null | grep -E 'TOTAL PSS|GL mtrack' | awk '{print $1" "$2" "$3}' | tr '\n' ' ')
echo "== $name ($where) pid ${P:-DEAD} | gpu work $work ms/frame at top clock | $mem"
$D logcat -d -s Unity:* | grep -a "\[Perf\]" | tail -${TAILN:-3} | sed 's/.*\[Perf\]/  [Perf]/' | cut -c1-${CUTN:-330}
# errors the app keeps writing (each one costs: Android logs its stack trace)
errs=$($D logcat -d -s Unity:* | grep -acE " E Unity|Exception|ID 115|DoSetSkin")
[ "$errs" != "0" ] && echo "  !! $errs error lines in the log while measuring: adb logcat -s Unity:*"
# (the switches stay on the phone until the next run: delete them to run as shipped)
$D shell rm -f $F
