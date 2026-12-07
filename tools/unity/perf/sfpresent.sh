#!/system/bin/sh
# (on the phone, tour.sh PRESENT=1 pushes and runs it) every ~1.7 s: the time, then SurfaceFlinger's present times of the
# app's SurfaceView (its last ~127 frames), until /data/local/tmp/sfp.stop exists
rm -f /data/local/tmp/sfp.stop
while [ ! -f /data/local/tmp/sfp.stop ]; do
  L=$(dumpsys SurfaceFlinger --list | grep "SurfaceView\[com.plushcrush.unity" | grep BLAST | head -1 | sed "s/^RequestedLayerState{//; s/ parentId=.*//")
  echo "@ $(date +%s.%N)"
  [ -n "$L" ] && dumpsys SurfaceFlinger --latency "$L"
  sleep 1.5
done
