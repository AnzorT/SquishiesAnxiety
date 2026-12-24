#!/bin/bash
# A walk through the Unity app on the phone with the frame log on (OPTIMIZATION.md): runs a tour file's steps (taps,
# drags, holds, waits), marks each step in the log, then prints every step's frame numbers with tour.mjs:
# while being used (each 2 s window's fps, p95, worst frame) and on opening (the worst frame right after the step's
# first action).
#
#   bash tools/unity/perf/tour.sh <tour file> [name] [key=value ...]     e.g. tour.sh tours/app.txt base
#     the tour file's lines (# starts a comment):
#       start [key=value ...]      restart the app with log=1, these PerfLab switches and the command line's
#       step <name> [open=S]       a new step; its first S s (default 2) after its first action count as opening
#       tap X Y | swipe X1 Y1 X2 Y2 [MS] | hold X Y MS | drag X1 Y1 X2 Y2 (held still before letting go: no fling) |
#       back | wait S | shot <name>
#       taps S X,Y X,Y ...         taps S s apart
#       expect <text>              the app's log has this text since the last step began (a timing only that screen has), or
#                                  the run stops with no table (2026-12-20: two runs measured the Daily Spin, all 60 fps)
#     taps are the phone's screen px (the A15: 2340 x 1080 sideways)
#   env: SERIAL (adb device), PRESENT (1: also SurfaceFlinger's present times, out/tour-<name>.present; 0: not)
#   out: out/tour-<name>.log (the app's log), out/tour-<name>.txt (the table), out/tour-<name>-<shot>.png
export MSYS_NO_PATHCONV=1
cd "$(dirname "$0")" || exit 1
mkdir -p out
D="adb ${SERIAL:+-s $SERIAL}"
tour=$1; name=${2:-$(basename "$tour" .txt)}; shift; [ $# -gt 0 ] && shift
extra=("$@")
F=/sdcard/Android/data/com.plushcrush.unity/files/perflab.txt
LOG=out/tour-$name.log
$D shell input keyevent KEYCODE_WAKEUP </dev/null
if [ "$($D shell dumpsys window </dev/null | grep -c 'isKeyguardShowing=true')" != "0" ]; then $D shell wm dismiss-keyguard </dev/null; sleep 1; fi
$D logcat -c </dev/null
$D logcat -v epoch -s Unity:V TOUR:V > "$LOG" </dev/null &
LP=$!
# (PRESENT=1, the default) when the frames were really shown: SurfaceFlinger's present times sampled on the phone
# (sfpresent.sh) into out/tour-<name>.present; tour.mjs judges each step by them too (PRESENT=0: not sampled)
SP=""
if [ "${PRESENT:-1}" = 1 ]; then
  $D push sfpresent.sh /data/local/tmp/sfpresent.sh >/dev/null 2>&1 </dev/null
  $D shell sh /data/local/tmp/sfpresent.sh > "out/tour-$name.present" </dev/null &
  SP=$!
fi
trap 'kill $LP 2>/dev/null; $D shell "touch /data/local/tmp/sfp.stop; rm -f $F" </dev/null; [ -n "$SP" ] && { sleep 2; kill $SP 2>/dev/null; }' EXIT
# (2026-12-19: a tour tapped an ad. The app shows none while log=1 and says so in its log as it starts: no tap before that,
# and none once another app is in front)
safe=0
front() {
  if $D shell "dumpsys activity activities" </dev/null | grep -m1 topResumedActivity | grep -q com.plushcrush.unity; then return 0; fi
  echo "tour.sh: the app isn't in front any more: stopped (look at the phone)" | tee "out/tour-$name.txt"; exit 3
}
hold_ads() {
  [ $safe = 1 ] && return
  for i in $(seq 1 30); do grep -q "\[Ads\] held back" "$LOG" && { safe=1; return; }; sleep 1; done
  echo "tour.sh: this build doesn't hold its ads back (App/Ads.cs, 2026-12-19): nothing tapped" | tee "out/tour-$name.txt"; exit 4
}
mark=""
act() { # the step's marker goes into the log with its first action (one adb call: the time between them is small)
  if [ -n "$mark" ]; then $D shell "log -t TOUR '$mark'; $1" </dev/null; mark=""; else $D shell "$1" </dev/null; fi
}
while IFS= read -r line || [ -n "$line" ]; do
  line=${line%$'\r'}; line=${line%%#*}; set -- $line; [ $# -eq 0 ] && continue
  cmd=$1; shift
  case $cmd in tap|taps|hold|swipe|drag|back) hold_ads ;; esac
  case $cmd in step|tap|shot) [ $safe = 1 ] && front ;; esac
  case $cmd in
    start)
      safe=0
      $D shell am force-stop com.plushcrush.unity </dev/null
      printf '%s\n' "log=1" "daily=0" "$@" "${extra[@]}" > out/perflab.txt; $D push out/perflab.txt $F >/dev/null 2>&1 </dev/null
      $D shell log -t TOUR "start" </dev/null
      $D shell monkey -p com.plushcrush.unity -c android.intent.category.LAUNCHER 1 >/dev/null 2>&1 </dev/null ;;
    step) mark="step $*"; echo "  $(date +%T) $*" ;;
    tap) act "input tap $1 $2" ;;
    swipe) act "input swipe $1 $2 $3 $4 ${5:-300}" ;;
    hold) act "input swipe $1 $2 $1 $2 $3" ;;
    drag) # finger down, moved in steps, held still, up: no fling
      cmds="input motionevent DOWN $1 $2"; for f in 1 2 3 4 5 6 7 8; do cmds="$cmds; input motionevent MOVE $(( $1 + ($3 - $1) * f / 8 )) $(( $2 + ($4 - $2) * f / 8 ))"; done
      act "$cmds; sleep 0.4; input motionevent UP $3 $4" ;;
    back) act "input keyevent 4" ;;
    taps) every=$1; shift; for p in "$@"; do front; act "input tap ${p/,/ }"; sleep "$every"; done ;;
    wait) if [ -n "$mark" ]; then act "true"; fi; sleep "$1" ;;
    expect)
      ok=0; for i in 1 2 3 4 5 6; do tac "$LOG" | sed '/TOUR *: step/q' | grep -qF -- "$*" && { ok=1; break; }; sleep 1; done
      if [ $ok = 0 ]; then
        $D exec-out screencap -p > "out/tour-$name-wrong.png" </dev/null
        echo "tour.sh: not the screen this step measures (no \"$*\" in the log): stopped, no numbers; out/tour-$name-wrong.png" | tee "out/tour-$name.txt"; exit 5
      fi ;;
    shot) $D exec-out screencap -p > "out/tour-$name-$1.png" </dev/null ;;
    *) echo "tour.sh: unknown line: $cmd $*" ;;
  esac
done < "$tour"
sleep 2.5
# (the stream ends when adb's server restarts, e.g. another tool's kill-server: then the phone's own buffer instead)
if ! kill -0 $LP 2>/dev/null; then echo "  (the log stream stopped early: the phone's log buffer instead)"; $D logcat -d -v epoch -s Unity:V TOUR:V > "$LOG" </dev/null; fi
kill $LP 2>/dev/null
P=$($D shell pidof com.plushcrush.unity </dev/null)
echo "== $name: pid ${P:-DEAD} | $($D shell dumpsys meminfo $P </dev/null 2>/dev/null | grep -E 'TOTAL PSS|GL mtrack' | awk '{print $1" "$2" "$3}' | tr '\n' ' ')" | tee "out/tour-$name.txt"
$D shell touch /data/local/tmp/sfp.stop </dev/null; [ -n "$SP" ] && { sleep 2; kill $SP 2>/dev/null; SP=""; }
node tour.mjs "$LOG" | tee -a "out/tour-$name.txt"
