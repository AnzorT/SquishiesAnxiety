#!/bin/bash
# A game's own video, card press to the end of <seconds>, all steps (each game's Video.cs, the card's press, render.mjs):
#   tools/unity/videos/minutes.sh <game> <seconds> <work dir> [frames|render|all]   -> <work dir>/<game>.mp4
# games: hop sort stack squishdoku squish | hug guess seesaw lift squeeze | beat hockey machine | feed bath sleep |
#        yard-hoop yard-dunk yard-climb yard-soccer yard-hop yard-tramp yard-slide yard-corn yard-pong
# Build the tools first (dotnet build -c Release tools/unity/<each>).
G=$1; T=$2; W=$3; DO=${4:-all}; cd "$(dirname "$0")/../../.."; export NODE_PATH=${NODE_PATH:-$(npm root -g)}
F=$W/$G/f; P=$W/$G/p; mkdir -p $F $P
r() { local p=$1; shift; dotnet run -c Release --no-build --project tools/unity/$p -- "$@"; }
if [ $DO != render ]; then
  case $G in
    hop|sort) r videos $G page $P; r sort-hop-video $G $F $T ${LV:-1};;
    stack) r videos stack page $P; r stack-test video $F $T ${LV:-1};;
    squishdoku) r videos squishdoku wood $P; r squishdoku-test video $F $T ${LV:-1};;
    squish) r videos squish none $P; node tools/unity/videos/render.mjs --game $P --pre $P --out $P/still --still 0; for i in 0 1 2; do r squish-test video $F $T $P/still/s00000.jpg $i 3 & done; wait; rm -rf $P/pre.json;;
    hug|guess|seesaw|lift|squeeze) r videos $G cover $P; r park-games video $F $G $T;;
    beat|machine|hockey) r club-page-test video $G $P; r club-$G-test video $F $T;;
    feed) r feed-test minute $F $T;; bath) r bath-test minute $F $T;; sleep) r bedroom-test minute $F $T;;
    yard-*) r yard-test/video ${G#yard-} $F $T;;
  esac > $W/$G/log 2>&1
fi
if [ $DO != frames ]; then
  PRE=""; [ -f $P/pre.json ] && PRE="--pre $P"
  node tools/unity/videos/render.mjs --game $F $PRE --out $W/$G.mp4 --seconds $T --pages ${PAGES:-2} >> $W/$G/log 2>&1
fi
tail -3 $W/$G/log
