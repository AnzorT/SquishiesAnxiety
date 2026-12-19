#!/bin/bash
# Slide & Splash's whole ride filmed on the phone (2026-12-19, the user: "items disappear or vanish"): the tour slide-ride with
# gapsay=1 (each element that went from the screen, by name: "[yardgone]" in the log), its video in out/<name>.mp4.
# usage: SERIAL=... bash tools/unity/perf/ride.sh <name> [key=value ...]
export MSYS_NO_PATHCONV=1
cd "$(dirname "$0")" || exit 1
n=$1; shift; mkdir -p out
D="adb ${SERIAL:+-s $SERIAL}"
bash tour.sh tours/slide-ride.txt "$n" gapsay=1 "$@" > "out/$n.out" 2>&1 & T=$!
# (the film starts with the ride)
until grep -q " ride " "out/$n.out" 2>/dev/null || ! kill -0 $T 2>/dev/null; do sleep 0.3; done
kill -0 $T 2>/dev/null && $D shell screenrecord --bit-rate 16000000 --time-limit 60 /sdcard/ride.mp4 </dev/null
$D pull /sdcard/ride.mp4 "out/$n.mp4" </dev/null >/dev/null 2>&1; $D shell rm -f /sdcard/ride.mp4 </dev/null
wait $T
tail -8 "out/$n.out"; grep yardgap "out/tour-$n.log" | sed -E 's/.*\[yardgap\]/[yardgap]/'
echo "elements gone, by what they waited for:"; grep -oE "\[yardgone\].*" "out/tour-$n.log" | cut -c1-260 | head -60
