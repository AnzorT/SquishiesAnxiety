#!/bin/bash
# every screen's tour (round 3's list + the feeding game), named <prefix>-<tour>; the tables into <prefix>-all.txt
# usage: bash tools/unity/perf/alltours.sh <prefix> [tour ...]   (SERIAL: the phone, default the A15)
P=$1; shift
T=${*:-screens house h-kitchen h-movie h-beach h-feed g-squishtime g-doku g-sort g-stack g-hop y-page y-hoop y-soccer y-hopscotch y-tramp y-slide y-corn y-pong}
cd "$(dirname "$0")" || exit 1
export SERIAL=${SERIAL:-RF8Y80NPS1B}
mkdir -p out; : > out/$P-all.txt
for t in $T; do
  echo "--- $t $(date +%T) battery $(adb -s $SERIAL shell dumpsys battery | grep -m1 '  level' | tr -d ' \r') thermal $(adb -s $SERIAL shell dumpsys thermalservice | grep -m1 'Thermal Status' | tr -d '\r')"
  bash tour.sh tours/$t.txt $P-$t > /dev/null 2>&1; rc=$?
  if [ $rc = 3 ] || [ $rc = 4 ]; then cat out/tour-$P-$t.txt; echo "alltours.sh: stopped"; exit $rc; fi
  cat out/tour-$P-$t.txt >> out/$P-all.txt
done
cat out/$P-all.txt
