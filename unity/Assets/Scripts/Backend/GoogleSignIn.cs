// "Google" on the sign-in screen, as src/firebase/social.js does it: Google's own page in the browser, run by the `oauth`
// Cloud Function (functions/oauth.js), so an account made in the older app is the same account here (google:<id>).
//
//   verifier = GoogleSignIn.NewVerifier()                 a random key, kept on this phone only
//   the browser: StartUrl(cfg, verifier)                  carries the key's SHA-256
//   back: com.plushcrush.unity://auth?code=… (or error=…) Read(url)
//   token = await Exchange(cfg, http, code, verifier)     the code and the key → what FirebaseAuth signs in with
//
// The address the browser comes back to could be claimed by another app too, or a link to it sent by anyone: the code in
// it is worth nothing without the key, and is good for 5 minutes.
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SquishSquad.Backend
{
    public static class GoogleSignIn
    {
        public const string Return = "com.plushcrush.unity://auth";

        static string B64u(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        public static string NewVerifier()
        {
            var b = new byte[32];
            using (var r = RandomNumberGenerator.Create()) r.GetBytes(b);
            return B64u(b);
        }

        public static string Challenge(string verifier)
        {
            using (var sha = SHA256.Create()) return B64u(sha.ComputeHash(Encoding.UTF8.GetBytes(verifier)));
        }

        public static string StartUrl(FirebaseConfig cfg, string verifier) =>
            cfg.FunctionUrl("oauth") + "/start?provider=google&to=unity&c=" + Challenge(verifier);

        /// <summary>What the browser came back with: a code, or an error ("off": not set up on the server yet, "cancelled",
        /// "1"). Both null: not our address.</summary>
        public static (string code, string error) Read(string url)
        {
            if (url == null || !url.StartsWith(Return, StringComparison.Ordinal)) return (null, null);
            int q = url.IndexOf('?');
            string code = null, error = null;
            foreach (var part in (q < 0 ? "" : url.Substring(q + 1)).Split('#')[0].Split('&'))
            {
                int e = part.IndexOf('=');
                if (e <= 0) continue;
                string v = Uri.UnescapeDataString(part.Substring(e + 1));
                if (part.Substring(0, e) == "code") code = v; else if (part.Substring(0, e) == "error") error = v;
            }
            return string.IsNullOrEmpty(code) ? (null, string.IsNullOrEmpty(error) ? "1" : error) : (code, null);
        }

        /// <summary>The code for the token that signs the player in. Throws FirebaseAuthException (no connection, or a code
        /// that's too old or not ours).</summary>
        public static async Task<string> Exchange(FirebaseConfig cfg, IHttp http, string code, string verifier, CancellationToken cancel = default)
        {
            HttpResult r;
            try
            {
                r = await http.Send(new HttpRequest
                {
                    Method = "POST", Url = cfg.FunctionUrl("oauth") + "/exchange",
                    Body = Json.Write(new Dictionary<string, object> { ["code"] = code, ["verifier"] = verifier }),
                }, cancel).ConfigureAwait(false);
            }
            catch (Exception e) { throw new FirebaseAuthException("auth/network-request-failed", null, 0, null, e); }
            if (r.Ok)
                try { if (Json.Parse(r.Body) is IDictionary<string, object> d && d.TryGetValue("token", out var t) && t is string s && s.Length > 0) return s; }
                catch (Exception) { }
            throw new FirebaseAuthException("auth/google-failed", null, r.Status);
        }
    }
}
