using UnityEngine;

namespace SquishSquad.Games.Yard.View
{
    /// <summary>A yard game's pictures drawn (YardScreen.DrawLater): after the rig's next step is posted (RigFrameBegin, -30000)
    /// and the creatures are drawn, their shapes made meanwhile on the shape threads.</summary>
    [DefaultExecutionOrder(20000)]
    sealed class YardLate : MonoBehaviour
    {
        YardScreen _screen;
        void LateUpdate() { if (_screen == null) _screen = GetComponent<YardScreen>(); _screen?.DrawLater(); }
    }
}
