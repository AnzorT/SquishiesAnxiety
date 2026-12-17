#!/usr/bin/env bash
# The Google Play bundle's download size, part by part, as Play counts it (compressed download, from bundletool):
#   the base module (the code; Play refuses it over 200 MB) and the install-time asset pack(s) (the art; 1.5 GB each).
#
#   unity/ci/bundle-size.sh <SquishSquad.aab> [bundletool.jar]
#
# Prints a table (also to $GITHUB_STEP_SUMMARY in CI) and fails if the base module is over Play's limit.
# bundletool: https://github.com/google/bundletool/releases (the -all jar; needs Java 11+).
set -euo pipefail
AAB="$1"
BT="${2:-bundletool.jar}"
LIMIT_MB=200
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT

bt() { java -jar "$BT" "$@" 2> >(grep -vE "^Picked up|^WARNING: The APKs won't be signed" >&2); }
# the APKs Play makes from the bundle for each device (unsigned: only their sizes are needed)
bt build-apks --bundle="$AAB" --output="$work/app.apks" --overwrite >/dev/null
# a size per device configuration: MAX is the largest download any phone gets (the base is always counted in)
size() { bt get-size total --apks="$work/app.apks" "$@" | tail -1 | cut -d, -f2 | tr -dc 0-9; }
mb() { awk -v b="$1" 'BEGIN { printf "%.1f", b / 1048576 }'; }

total=$(size)
base=$(size --modules=base)
packs=$(unzip -Z1 "$work/app.apks" | sed -n 's|^asset-slices/\([^-]*\)-.*|\1|p' | sort -u)

{
  echo "### Google Play download size ($(basename "$AAB"))"
  echo
  echo "| Part | Download | Play's limit |"
  echo "|---|---|---|"
  echo "| base module (code, plug-ins, first scene) | $(mb "$base") MB | ${LIMIT_MB} MB |"
  for p in $packs; do echo "| asset pack $p (install-time) | $(mb $(( $(size --modules="base,$p") - base ))) MB | 1536 MB |"; done
  echo "| **total, what a player downloads** | **$(mb "$total") MB** | |"
} | tee -a "${GITHUB_STEP_SUMMARY:-/dev/null}"

if [ "$base" -gt $((LIMIT_MB * 1048576)) ]; then
  echo "::error ::The base module is $(mb "$base") MB: Google Play refuses more than ${LIMIT_MB} MB"
  exit 1
fi
