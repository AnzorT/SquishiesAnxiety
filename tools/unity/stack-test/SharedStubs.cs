// Stand-ins for what StackGame now reads from Games/Shared and the app (not compiled into this tool): the host's decoded
// pictures (none: the level decodes its own forest, or falls back to the page) and the screen check.
namespace SquishSquad.Games.Shared
{
    public interface ICoversScreen { bool CoversScreen { get; } }
    public static class GameScreenHost
    {
        public static bool WholePx(float dp) { float px = dp * SquishSquad.Ui.UiPiece.PxPerDp; return UnityEngine.Mathf.CeilToInt(px) - px < 0.01f; }
        public static UnityEngine.Texture2D Decoded(string path) => null;
    }
}
// (Games/Shared/ScreenLayer.cs names Squish Sort's doors: none here)
namespace SquishSquad.Games.Sort { public sealed class DoorView { } }
