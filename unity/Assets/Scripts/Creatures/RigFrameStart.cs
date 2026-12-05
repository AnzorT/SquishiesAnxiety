// The frame's start for the rig (Creatures/NativeRig.FrameStart): before every other Update, the step posted at the
// start of the last frame's LateUpdate (PerfLab overlap: with the next frame's tree reads) is waited for, so the frame's
// calls into the realm and its views find it done. PerfLab latewait (the default): not here, at the frame's LateUpdate
// (NativeRig.FrameBegin), or the frame's first call into the realm waits for it (RigThread).
using UnityEngine;

namespace SquishSquad.Creatures
{
    [DefaultExecutionOrder(-30000)]
    public sealed class RigFrameStart : MonoBehaviour
    {
        void Update() { NativeRig.FrameMark(); if (SquishSquad.App.PerfLab.Overlap && !SquishSquad.App.PerfLab.LateWait) NativeRig.FrameStart(); }
    }
}
