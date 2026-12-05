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
        [DllImport("libc")] static extern int clock_gettime(int clock, out Timespec ts);
        [DllImport("libc", SetLastError = true)] static extern int setpriority(int which, int who, int prio);
        [DllImport("libc", SetLastError = true)] static extern int getpriority(int which, int who);
        static bool Android => true;
#else
        static int sched_setaffinity(int pid, IntPtr size, ref ulong mask) => -1;
        static int gettid() => 0;
        static int clock_gettime(int clock, out Timespec ts) { ts = default; return -1; }
        static int setpriority(int which, int who, int prio) => -1;
        static int getpriority(int which, int who) => 0;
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

        // (bionic, 64-bit: time_t and long are 8 bytes)
        struct Timespec { public long Sec, Nsec; }
        /// <summary>The CPU time the calling thread has run (ms; CLOCK_THREAD_CPUTIME_ID), 0 where unknown: a job's own
        /// work, without the time it waited for a core (its wall time less this).</summary>
        public static double ThreadCpuMs() => Android && clock_gettime(3, out var t) == 0 ? t.Sec * 1000.0 + t.Nsec / 1e6 : 0;

        /// <summary>The cores that aren't the big ones (BigMask), as a mask; 0 when it can't tell.</summary>
        public static ulong LittleMask()
        {
            ulong big = BigMask(); if (big == 0) return 0;
            int n = Math.Min(16, Environment.ProcessorCount);
            ulong all = n >= 64 ? ulong.MaxValue : (1UL << n) - 1;
            return all & ~big;
        }

        /// <summary>The calling thread's nice value set to `nice` (Linux: -20 first .. 19 last; a busy thread at +10 gets
        /// about a tenth of a core another at 0 also wants, and all of one nobody else wants). A line for the log.</summary>
        public static string Nice(int nice)
        {
            if (!Android) return "no nice here";
            int tid = gettid();
            int r = setpriority(0 /* PRIO_PROCESS: a thread's own id */, tid, nice);
            return r == 0 ? $"nice {getpriority(0, tid)}" : $"setpriority({nice}) failed ({Marshal.GetLastWin32Error()})";
        }

        /// <summary>The calling thread's nice value now (int.MinValue: not known here).</summary>
        public static int NiceNow() => Android ? getpriority(0, gettid()) : int.MinValue;

        /// <summary>Keeps the calling thread on the cores in `mask`. A line for the log.</summary>
        public static string PinTo(ulong mask)
        {
            if (mask == 0 || !Android) return "no cores to pin to";
            int r = sched_setaffinity(0, (IntPtr)8, ref mask);
            return r == 0 ? $"pinned to cores 0x{mask:x}" : $"sched_setaffinity failed ({Marshal.GetLastWin32Error()})";
        }
    }
}
