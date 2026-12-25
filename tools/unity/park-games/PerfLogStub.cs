// YardJs times its realm calls with App/PerfLog (a MonoBehaviour in Unity): off Unity, its marks are no-ops.
namespace SquishSquad.App
{
    public static class PerfLog
    {
        public static long Mark() => 0;
        public static void Add(string part, long t0) { }
        public static void AddMs(string part, double ms) { }
    }
}
