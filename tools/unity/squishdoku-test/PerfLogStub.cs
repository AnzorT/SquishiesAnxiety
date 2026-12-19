// SdScreen times its level's making with App/PerfLog (a MonoBehaviour in Unity): off Unity, its marks are no-ops.
namespace SquishSquad.App
{
    public static class PerfLog
    {
        public static long Mark() => 0;
        public static void Add(string what, long mark) { }
    }
}
