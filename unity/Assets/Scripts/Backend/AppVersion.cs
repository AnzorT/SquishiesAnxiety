// The tester gate (the user, 2026-12-13): the app's version against the latest one in Firestore, config/version
// { latest: "1.0.0" }, edited by hand in the Firebase console. Debug builds only (the editor, a Development Build:
// CiBuild DEV_BUILD=1; AppFlow.VersionGate): a release build never checks. A debug app older than `latest` stops after the loading screen
// at the "Update needed" pop-up (App/UpdateView.cs), whose buttons close the app. To retire every older build: raise
// Unity's Player Settings > Version (Application.version) for the new build, then set `latest` to it once it's out.
//
// config/version is readable signed out (firestore.rules): the check runs before the log in screen. No document, no
// `latest`, or a version that doesn't parse: nobody is stopped. Plain C#: tools/unity/auth-test checks it.
using System;
using System.Threading.Tasks;

namespace SquishSquad.Backend
{
    public static class AppVersion
    {
        public const string ConfigDoc = "version", LatestField = "latest";

        /// <summary>Compares "1.2.3"-style versions number by number ("1.0" == "1.0.0", "1.10" > "1.9"); a part's
        /// trailing letters are ignored ("2b" is 2). -1, 0, 1. False in `ok` when either has no number at all.</summary>
        public static int Compare(string a, string b, out bool ok)
        {
            var pa = Parts(a); var pb = Parts(b);
            ok = pa != null && pb != null;
            if (!ok) return 0;
            for (int i = 0; i < Math.Max(pa.Length, pb.Length); i++)
            {
                long x = i < pa.Length ? pa[i] : 0, y = i < pb.Length ? pb[i] : 0;
                if (x != y) return x < y ? -1 : 1;
            }
            return 0;
        }

        static long[] Parts(string v)
        {
            v = (v ?? "").Trim();
            if (v.StartsWith("v") || v.StartsWith("V")) v = v.Substring(1);
            if (v.Length == 0) return null;
            var s = v.Split('.');
            var r = new long[s.Length];
            for (int i = 0; i < s.Length; i++)
            {
                int n = 0;
                long x = 0;
                while (n < s[i].Length && s[i][n] >= '0' && s[i][n] <= '9' && x < 1_000_000_000) { x = x * 10 + (s[i][n] - '0'); n++; }
                if (n == 0) return null;
                r[i] = x;
            }
            return r;
        }

        /// <summary>Whether `current` is older than `latest` (an unknown or unreadable `latest` stops nobody).</summary>
        public static bool IsOutdated(string current, string latest)
        {
            if (string.IsNullOrWhiteSpace(latest)) return false;
            int c = Compare(current, latest, out bool ok);
            return ok && c < 0;
        }

        /// <summary>config/version's `latest` (null when the document or the field isn't there). Throws on a network
        /// or server error.</summary>
        public static async Task<string> FetchLatest(FirebaseClient fb)
        {
            var d = await fb.Data.ReadConfig(ConfigDoc).ConfigureAwait(false);
            return d != null && d.TryGetValue(LatestField, out var v) && v is string s && s.Trim().Length > 0 ? s.Trim() : null;
        }
    }
}
