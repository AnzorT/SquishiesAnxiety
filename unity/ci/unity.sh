#!/usr/bin/env bash
# Runs the Unity editor headless inside a unityci/editor container (CI): activates the license, then runs one
# -executeMethod with a virtual screen (the screenshots need a real graphics device, so no -nographics).
#
#   unity/ci/unity.sh <ExecuteMethod>        e.g. SquishSquad.EditorTools.CiBuild.CaptureMenu
#
# License, from the environment (GitHub secrets), activated the way game-ci/unity-builder@v4 does it:
#   UNITY_SERIAL + UNITY_EMAIL + UNITY_PASSWORD   a Plus/Pro seat
#   UNITY_LICENSE + UNITY_EMAIL + UNITY_PASSWORD  a Personal license: the contents of Unity_lic.ulf. Its serial is taken
#                                                 out (<DeveloperData Value="...">, base64, first 4 bytes dropped) and
#                                                 activated with the account. The .ulf alone doesn't work here: it's
#                                                 bound to the PC that made it.
# Either way the seat is returned when the script ends.
set -euo pipefail
METHOD="$1"
PROJECT="${PROJECT_PATH:-unity}"

if [ -z "${UNITY_SERIAL:-}" ] && [ -n "${UNITY_LICENSE:-}" ]; then
  UNITY_SERIAL=$(printf '%s' "$UNITY_LICENSE" | tr -d '\r\n' | grep -o '<DeveloperData Value="[^"]*"' | head -1 \
    | sed 's/.*Value="//; s/"$//' | base64 -d | tail -c +5)
  [ -n "$UNITY_SERIAL" ] || { echo "UNITY_LICENSE has no serial in it (is it the whole Unity_lic.ulf?)" >&2; exit 1; }
  echo "::add-mask::$UNITY_SERIAL"
fi
if [ -z "${UNITY_SERIAL:-}" ] || [ -z "${UNITY_EMAIL:-}" ] || [ -z "${UNITY_PASSWORD:-}" ]; then
  echo "No Unity license: add UNITY_LICENSE (Personal) or UNITY_SERIAL, plus UNITY_EMAIL and UNITY_PASSWORD, as repository secrets (see unity/README.md)" >&2
  exit 1
fi

if ! command -v xvfb-run >/dev/null; then
  apt-get update -qq && DEBIAN_FRONTEND=noninteractive apt-get install -y -qq xvfb libgl1-mesa-dri libglu1-mesa >/dev/null
fi

mkdir -p /tmp/BlankProject/Assets
activated=0
return_license() { if [ "$activated" = 1 ]; then activated=0; unity-editor -batchmode -nographics -quit -logFile - -returnlicense -username "$UNITY_EMAIL" -password "$UNITY_PASSWORD" -projectPath /tmp/BlankProject || true; fi; }
trap return_license EXIT

delay=15
for try in 1 2 3 4 5; do
  if unity-editor -batchmode -nographics -quit -logFile - -serial "$UNITY_SERIAL" -username "$UNITY_EMAIL" -password "$UNITY_PASSWORD" -projectPath /tmp/BlankProject; then
    activated=1; break
  fi
  [ "$try" = 5 ] && { echo "::error ::Unity license activation failed 5 times"; exit 1; }
  echo "::warning ::Unity license activation failed, retry $try in ${delay}s"
  sleep "$delay"; delay=$((delay * 2))
done

xvfb-run -a -s "-screen 0 1280x1024x24" \
  unity-editor -batchmode -logFile - -projectPath "$PROJECT" -executeMethod "$METHOD" -quit
