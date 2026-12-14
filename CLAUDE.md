# PlushCrush / Squish Squad

- **Every new feature, screen or effect in the Unity app (`unity/`): follow `OPTIMIZATION.md`.** Read its rules before
  writing the code, measure the release APK on the Galaxy A15 with `tools/unity/perf/lab.sh` after it builds, and give
  the user the before / after numbers (the user's request, 2026-11-27: new features must not bring back the old speed
  problems).
- The Unity port's state and what's left: `UNITY_LEFT.md` (longer-term notes: `UNITY_TODO.md`).
- **Outdoor scenery** (yard and park games, a new outdoor scene): Squish Stack's look, recorded in `YARD_SCENERY.md`
  (the user, 2026-12-14). Use its pieces (`YG.ST`), don't draw a new style.
