#!/bin/bash
# When the frames on screen were really shown (SurfaceFlinger's present times of the app's layer, its last ~127 frames):
# the [Perf] line's frame times are Unity's own clock at a frame's start, which wobbles a tenth of a ms about the vsync
# (a screen that never misses one reads p95 16.7 or 16.8). Run it while a screen is up and moving.
#   bash tools/unity/perf/present.sh [label]
export MSYS_NO_PATHCONV=1
D="adb ${SERIAL:+-s $SERIAL}"
L=$($D shell "dumpsys SurfaceFlinger --list" </dev/null | tr -d '\r' | grep "com.plushcrush.unity" | grep -E "SurfaceView.*BLAST|SurfaceView" | grep -v "Background\|Bounds" | sed 's/^RequestedLayerState{//; s/ parentId=.*//; s/ z=.*//; s/}$//')
while IFS= read -r l; do
  [ -z "$l" ] && continue
  $D shell "dumpsys SurfaceFlinger --latency '$l'" </dev/null | tr -d '\r' | awk -v label="$1" -v l="$l" '
    NR==1 { period=$1/1e6; next }
    $2>0 && $2<9e18 { t[n++]=$2 }
    END { if (n<20) exit; m=0; for(i=1;i<n;i++) d[m++]=(t[i]-t[i-1])/1e6;
      for(i=0;i<m;i++) for(j=i+1;j<m;j++) if(d[j]<d[i]){x=d[i];d[i]=d[j];d[j]=x}
      late=0; for(i=0;i<m;i++) if(d[i]>period*1.5) late++;
      printf "%s: %d frames shown, vsync %.2f ms: p50 %.2f, p95 %.2f, worst %.2f ms, %d missed a vsync\n", label, n, period, d[int(m*0.5)], d[int(m*0.95)], d[m-1], late }'
done <<< "$L"
