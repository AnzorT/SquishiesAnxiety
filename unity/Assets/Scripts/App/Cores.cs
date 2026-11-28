// Which CPU core a thread runs on, and keeping the rig's thread on the phone's big cores (2026-11-27: Squish Hop's rig
// step took ~7 ms a character on the Galaxy A15, ~7x the PC; its CPU has 2 big Cortex-A76 cores and 6 little A55s, and
// a thread the scheduler leaves on a little core runs at about half the speed). Android only; elsewhere nothing.
// PerfLab bigcore=1 pins the rig's thread (NativeRig.Boot), log=1 says where the threads ran ("[Perf] cores").
using System;
using System.IO;
using System.Runtime.InteropServices;

namespace SquishSquad.App
{
    public static class Cores
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        [DllImport("libc", SetLastError = true)] static extern int sched_setaffinity(int pid, IntPtr size, ref ulong mask);
        [DllImport("libc")] static extern int gettid();
        static bool Android => true;
#else
        static int sched_setaffinity(int pid, IntPtr size, ref ulong mask) => -1;
        static int gettid() => 0;
        static bool Android => false;
#endif
        static ulong _big;

        /// <summary>The cores with the highest top clock (the big ones), as a mask; 0 when it can't tell.</summary>
        public static ulong BigMask()
        {
            if (_big != 0 || !Android) return _big;
            long top = 0; var f = new long[16];
            for (int c = 0; c < 16; c++)
            {
                try { f[c] = long.Parse(File.ReadAllText($"/sys/devices/system/cpu/cpu{c}/cpufreq/cpuinfo_max_freq").Trim()); }
                catch (Exception) { f[c] = 0; }
                if (f[c] > top) top = f[c];
            }
            ulong m = 0;
            for (int c = 0; c < 16; c++) if (top > 0 && f[c] == top) m |= 1UL << c;
            return _big = m;
        }

        /// <summary>Keeps the calling thread on the big cores. A line for the log.</summary>
        public static string PinToBig()
        {
            ulong m = BigMask();
            if (m == 0) return "no big cores found";
            int r = sched_setaffinity(0, (IntPtr)8, ref m);
            return r == 0 ? $"pinned to cores 0x{m:x}" : $"sched_setaffinity failed ({Marshal.GetLastWin32Error()})";
        }

        /// <summary>The core the calling thread is on now (/proc/thread-self/stat's 39th field), -1 when unknown.</summary>
        public static int Now()
        {
            if (!Android) return -1;
            try
            {
                var s = File.ReadAllText("/proc/thread-self/stat");
                int close = s.LastIndexOf(')');   // (the name, in brackets, may hold spaces)
                var parts = s.Substring(close + 2).Split(' ');
                return int.Parse(parts[36]);       // field 39: after pid and (comm), the 37th
            }
            catch (Exception) { return -1; }
        }

        /// <summary>The calling thread's id (for the log).</summary>
        public static int Tid() => gettid();
    }
}
