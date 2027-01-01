// Firebase Auth over its REST API (Identity Toolkit v1 + Secure Token).
//
// Nobody registers or logs in (2027-01-01, the user): the game does it by itself (App/AppFlow).
//   SignInWithPlayGames(code)   the phone's Google Play Games account (App/PlayGames gives the code): the same squad on any
//                               phone with that Google account
//   SignInAnonymously()         a guest: an account only this phone knows, made when the player has answered the start's
//                               questions (Screens/Start)
//   LinkPlayGames(code)         a guest's squad saved with their Google Play Games account from then on
//   GetIdToken(force)           for Firestore and the functions: cached, refreshed 5 minutes before expiry
// Email accounts and the older app's custom tokens (SignInWithCustomToken) still work: the test tools use them, and a phone
// signed in from before stays so.
//
// The session (refresh token and the last ID token) is kept through IAuthStore; on Unity that's PlayerPrefs
// (Backend/Unity/PlayerPrefsAuthStore.cs).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SquishSquad.Backend
{
    public sealed class AuthUser
    {
        public string Uid;
        public string Email;
        public string DisplayName;
        public bool EmailVerified;
        public List<string> ProviderIds = new List<string>(); // "password", "google.com"… (providerData[].providerId)
        /// <summary>The ID token's `tester` custom claim (tools/admin/tester.mjs): Settings' Developer mode shows in every
        /// build, and the testWallet function lets this account set its coins, gems and level.</summary>
        public bool Tester;

        /// <summary>The squad is kept with the phone's Google Play Games account: a new phone with it has it too.</summary>
        public bool Saved => ProviderIds.Contains(FirebaseAuth.PlayGamesId);

        internal string IdToken;
        internal string RefreshToken;
        internal DateTime ExpiresAtUtc;

        internal AuthUser Copy() => (AuthUser)MemberwiseClone();
    }

    // Where the session survives app restarts. Unity: PlayerPrefsAuthStore.
    public interface IAuthStore
    {
        string Read(string key); // null when missing
        void Write(string key, string value);
        void Remove(string key);
    }

    public sealed class MemoryAuthStore : IAuthStore
    {
        readonly Dictionary<string, string> d = new Dictionary<string, string>();
        public string Read(string key) => d.TryGetValue(key, out var v) ? v : null;
        public void Write(string key, string value) => d[key] = value;
        public void Remove(string key) => d.Remove(key);
    }

    public sealed class FirebaseAuth
    {
        const string UserKey = "squish.auth.user";
        public const string PlayGamesId = "playgames.google.com";
        static readonly TimeSpan RefreshEarly = TimeSpan.FromMinutes(5);

        readonly FirebaseConfig cfg;
        readonly IHttp http;
        readonly IAuthStore store;
        readonly Dispatcher dispatcher = new Dispatcher();
        readonly SemaphoreSlim refreshLock = new SemaphoreSlim(1, 1);
        AuthUser user;

        // The clock, swappable for tests.
        public Func<DateTime> UtcNow = () => DateTime.UtcNow;

        public FirebaseAuth(FirebaseConfig config, IHttp http, IAuthStore store)
        {
            cfg = config;
            this.http = http;
            this.store = store ?? new MemoryAuthStore();
        }

        public AuthUser CurrentUser => user;

        // onAuthStateChanged: the user on every sign-in / sign-out (null when signed out). Raised on the
        // SynchronizationContext this object was made on (Unity's main thread).
        public event Action<AuthUser> AuthStateChanged;

        // The app's first auth state: the saved session, or null. Raises AuthStateChanged once either way. Works offline: the
        // saved user comes back at once; its token is refreshed when first needed (a refresh the server refuses, say for a
        // deleted account, then signs out).
        public Task<AuthUser> Start()
        {
            user = LoadSaved();
            Raise();
            return Task.FromResult(user);
        }

        // --- sign-in / sign-out ---------------------------------------------------------------------------------

        /// <summary>A new guest: an account only this phone has (Firebase console > Authentication > Anonymous).</summary>
        public async Task<AuthUser> SignInAnonymously()
        {
            var r = await Post("accounts:signUp", new Dictionary<string, object> { { "returnSecureToken", true } }).ConfigureAwait(false);
            return await SignedIn(r).ConfigureAwait(false);
        }

        /// <summary>The squad of the phone's Google Play Games account, or a new one of theirs. `code` from App/PlayGames, good
        /// for one call.</summary>
        public Task<AuthUser> SignInWithPlayGames(string code) => WithPlayGames(code, null);

        /// <summary>The player signed in now is the Play Games account's from now on: the same account, kept with it too. Throws
        /// auth/credential-already-in-use when that Google account already has a squad.</summary>
        public async Task<AuthUser> LinkPlayGames(string code) => await WithPlayGames(code, await GetIdToken().ConfigureAwait(false)).ConfigureAwait(false);

        async Task<AuthUser> WithPlayGames(string code, string idToken)
        {
            var body = new Dictionary<string, object>
            {
                { "postBody", "providerId=" + PlayGamesId + "&code=" + Uri.EscapeDataString(code ?? "") },
                { "requestUri", "http://localhost" }, { "returnSecureToken", true }, { "returnIdpCredential", true },
            };
            if (idToken != null) body["idToken"] = idToken;
            var r = await Post("accounts:signInWithIdp", body).ConfigureAwait(false);
            // (with returnIdpCredential, "another account has it" comes as an answer, with no session in it)
            var why = Json.Str(r, "errorMessage");
            if (why != null) throw new FirebaseAuthException(AuthErrors.CodeForServer(why), why, 200);
            return await SignedIn(r).ConfigureAwait(false);
        }

        public async Task<AuthUser> RegisterWithEmail(string email, string password)
        {
            var r = await Post("accounts:signUp", new Dictionary<string, object>
            {
                { "email", email }, { "password", password }, { "returnSecureToken", true },
            }).ConfigureAwait(false);
            return await SignedIn(r).ConfigureAwait(false);
        }

        public async Task<AuthUser> LoginWithEmail(string email, string password)
        {
            var r = await Post("accounts:signInWithPassword", new Dictionary<string, object>
            {
                { "email", email }, { "password", password }, { "returnSecureToken", true },
            }).ConfigureAwait(false);
            return await SignedIn(r).ConfigureAwait(false);
        }

        // (a test's, or the older app's)
        public async Task<AuthUser> SignInWithCustomToken(string token)
        {
            var r = await Post("accounts:signInWithCustomToken", new Dictionary<string, object>
            {
                { "token", token }, { "returnSecureToken", true },
            }).ConfigureAwait(false);
            return await SignedIn(r).ConfigureAwait(false);
        }

        // Local, like the SDK's: forgets the session (the refresh token isn't revoked server-side).
        public Task SignOut()
        {
            bool was = user != null;
            Clear();
            user = null;
            if (was) Raise();
            return Task.CompletedTask;
        }

        // --- tokens ---------------------------------------------------------------------------------------------

        // The current ID token (for Firestore / Functions requests), refreshed when it's within 5 minutes of expiry
        // or `forceRefresh`. Throws when signed out.
        public async Task<string> GetIdToken(bool forceRefresh = false, CancellationToken cancel = default)
        {
            var u = user;
            if (u == null) throw new FirebaseAuthException("auth/no-current-user", null, 0);
            if (!forceRefresh && u.IdToken != null && UtcNow() < u.ExpiresAtUtc - RefreshEarly) return u.IdToken;
            await refreshLock.WaitAsync(cancel).ConfigureAwait(false);
            try
            {
                u = user; // another caller may have refreshed (or signed out) meanwhile
                if (u == null) throw new FirebaseAuthException("auth/no-current-user", null, 0);
                if (!forceRefresh && u.IdToken != null && UtcNow() < u.ExpiresAtUtc - RefreshEarly) return u.IdToken;
                return await Refresh(u, cancel).ConfigureAwait(false);
            }
            finally
            {
                refreshLock.Release();
            }
        }

        // The ID token's expiry (UTC), for tests and diagnostics.
        public DateTime? TokenExpiresAtUtc => user?.ExpiresAtUtc;

        async Task<string> Refresh(AuthUser u, CancellationToken cancel)
        {
            string body = "grant_type=refresh_token&refresh_token=" + Uri.EscapeDataString(u.RefreshToken ?? "");
            var req = new HttpRequest
            {
                Method = "POST",
                Url = cfg.SecureTokenBase + "/v1/token?key=" + Uri.EscapeDataString(cfg.ApiKey),
                Body = body,
                ContentType = "application/x-www-form-urlencoded",
            };
            foreach (var h in cfg.AuthHeaders) req.Headers[h.Key] = h.Value;
            Dictionary<string, object> r;
            try
            {
                r = await Send(req, cancel).ConfigureAwait(false);
            }
            catch (FirebaseAuthException e) when (AuthErrors.EndsSession(e.Code))
            {
                // the account is gone or disabled, or the session was revoked: signed out, as the SDK does
                if (user == u) await SignOut().ConfigureAwait(false);
                throw;
            }
            if (user != u) throw new FirebaseAuthException("auth/no-current-user", null, 0); // signed out meanwhile
            u.IdToken = Json.Str(r, "id_token");
            u.RefreshToken = Json.Str(r, "refresh_token") ?? u.RefreshToken;
            u.ExpiresAtUtc = UtcNow() + TimeSpan.FromSeconds(Seconds(Json.Str(r, "expires_in")));
            ApplyClaims(u, u.IdToken);
            Save(u);
            return u.IdToken;
        }

        // user.reload(): the account's current details (accounts:lookup).
        public async Task<AuthUser> Reload()
        {
            var u = user;
            if (u == null) return null;
            string token = await GetIdToken().ConfigureAwait(false);
            var r = await Post("accounts:lookup", new Dictionary<string, object> { { "idToken", token } }).ConfigureAwait(false);
            if (user != u) return user;
            ApplyLookup(u, r);
            Save(u);
            return u;
        }

        // --- internals ------------------------------------------------------------------------------------------

        async Task<AuthUser> SignedIn(Dictionary<string, object> r)
        {
            var u = new AuthUser
            {
                Uid = Json.Str(r, "localId"),
                Email = Json.Str(r, "email"),
                DisplayName = Json.Str(r, "displayName"),
                IdToken = Json.Str(r, "idToken"),
                RefreshToken = Json.Str(r, "refreshToken"),
                ExpiresAtUtc = UtcNow() + TimeSpan.FromSeconds(Seconds(Json.Str(r, "expiresIn"))),
            };
            ApplyClaims(u, u.IdToken);
            // emailVerified and the providers come from a lookup (the sign-in replies don't carry them all); the ID
            // token's claims above are the fallback when it fails
            try
            {
                var look = await Post("accounts:lookup", new Dictionary<string, object> { { "idToken", u.IdToken } }).ConfigureAwait(false);
                ApplyLookup(u, look);
            }
            catch (FirebaseAuthException)
            {
                // keep the claims
            }
            user = u;
            Save(u);
            Raise();
            return u;
        }

        static void ApplyLookup(AuthUser u, Dictionary<string, object> r)
        {
            var users = Json.Get(r, "users") as List<object>;
            if (users == null || users.Count == 0) return;
            var info = users[0];
            if (string.IsNullOrEmpty(u.Uid)) u.Uid = Json.Str(info, "localId");
            u.Email = Json.Str(info, "email") ?? u.Email;
            u.DisplayName = Json.Str(info, "displayName") ?? u.DisplayName;
            u.EmailVerified = Json.Get(info, "emailVerified") is bool b && b;
            var providers = new List<string>();
            if (Json.Get(info, "providerUserInfo") is List<object> pl)
                foreach (var p in pl)
                {
                    string id = Json.Str(p, "providerId");
                    if (id != null && !providers.Contains(id)) providers.Add(id);
                }
            u.ProviderIds = providers;
        }

        // The ID token's own claims: email_verified and how it signed in ("password", "custom", "google.com"…).
        static void ApplyClaims(AuthUser u, string idToken)
        {
            var claims = DecodeJwtPayload(idToken);
            if (claims == null) return;
            // signInWithCustomToken's reply has no localId: the token's user_id is the uid
            if (string.IsNullOrEmpty(u.Uid)) u.Uid = Json.Str(claims, "user_id") ?? Json.Str(claims, "sub");
            if (Json.Get(claims, "email_verified") is bool v) u.EmailVerified = v;
            u.Tester = Json.Get(claims, "tester") is bool t && t;
            string email = Json.Str(claims, "email");
            if (email != null) u.Email = email;
            if (u.ProviderIds.Count == 0)
            {
                string how = Json.Str(Json.Get(claims, "firebase"), "sign_in_provider");
                if (how != null && how != "custom" && how != "anonymous") u.ProviderIds.Add(how);
            }
        }

        public static Dictionary<string, object> DecodeJwtPayload(string jwt)
        {
            if (string.IsNullOrEmpty(jwt)) return null;
            var parts = jwt.Split('.');
            if (parts.Length < 2) return null;
            try
            {
                string b = parts[1].Replace('-', '+').Replace('_', '/');
                b += new string('=', (4 - b.Length % 4) % 4);
                return Json.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(b))) as Dictionary<string, object>;
            }
            catch
            {
                return null;
            }
        }

        static double Seconds(string s) =>
            double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : 3600;

        Task<Dictionary<string, object>> Post(string method, Dictionary<string, object> body)
        {
            var req = new HttpRequest
            {
                Method = "POST",
                Url = cfg.AuthBase + "/v1/" + method + "?key=" + Uri.EscapeDataString(cfg.ApiKey),
                Body = Json.Write(body),
            };
            foreach (var h in cfg.AuthHeaders) req.Headers[h.Key] = h.Value;
            return Send(req, default);
        }

        async Task<Dictionary<string, object>> Send(HttpRequest req, CancellationToken cancel)
        {
            HttpResult res;
            try
            {
                res = await http.Send(req, cancel).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancel.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new FirebaseAuthException("auth/network-request-failed", null, 0, e.Message, e);
            }
            var json = Json.TryParse(res.Body) as Dictionary<string, object>;
            if (res.Ok && json != null) return json;
            // { "error": { "code": 400, "message": "WEAK_PASSWORD : Password should be at least 6 characters" } }
            string msg = Json.Str(Json.Get(json, "error"), "message");
            string server = msg;
            if (server != null)
            {
                int cut = server.IndexOf(" : ", StringComparison.Ordinal);
                if (cut >= 0) server = server.Substring(0, cut);
                server = server.Trim();
            }
            string code = res.Status >= 500 && server == null ? "auth/network-request-failed" : AuthErrors.CodeForServer(server);
            throw new FirebaseAuthException(code, server, res.Status, msg ?? res.Body);
        }

        void Raise()
        {
            var u = user;
            var handler = AuthStateChanged;
            if (handler != null) dispatcher.Post(() => handler(u));
        }

        // --- persistence ----------------------------------------------------------------------------------------

        void Save(AuthUser u)
        {
            if (u != user) return;
            try
            {
                store.Write(UserKey, Json.Write(new Dictionary<string, object>
                {
                    { "uid", u.Uid },
                    { "email", u.Email },
                    { "displayName", u.DisplayName },
                    { "emailVerified", u.EmailVerified },
                    { "providers", u.ProviderIds },
                    { "refreshToken", u.RefreshToken },
                    { "idToken", u.IdToken },
                    { "expiresAt", u.ExpiresAtUtc.ToString("o", CultureInfo.InvariantCulture) },
                }));
            }
            catch
            {
                // can't persist: the session lasts until the app quits
            }
        }

        AuthUser LoadSaved()
        {
            try
            {
                var d = Json.TryParse(store.Read(UserKey)) as Dictionary<string, object>;
                if (d == null || Json.Str(d, "uid") == null || Json.Str(d, "refreshToken") == null) return null;
                var u = new AuthUser
                {
                    Uid = Json.Str(d, "uid"),
                    Email = Json.Str(d, "email"),
                    DisplayName = Json.Str(d, "displayName"),
                    EmailVerified = Json.Get(d, "emailVerified") is bool b && b,
                    RefreshToken = Json.Str(d, "refreshToken"),
                    IdToken = Json.Str(d, "idToken"),
                };
                if (Json.Get(d, "providers") is List<object> pl)
                    foreach (var p in pl)
                        if (p is string s) u.ProviderIds.Add(s);
                DateTime exp;
                u.ExpiresAtUtc = DateTime.TryParse(Json.Str(d, "expiresAt"), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out exp)
                    ? exp.ToUniversalTime()
                    : DateTime.MinValue;
                // (2026-12-26) the tester claim is in the saved token: without it Developer mode's switches did nothing after a
                // restart until the token was refreshed and the page opened again
                u.Tester = DecodeJwtPayload(u.IdToken) is Dictionary<string, object> claims && Json.Get(claims, "tester") is bool t && t;
                return u;
            }
            catch
            {
                return null;
            }
        }

        void Clear()
        {
            try
            {
                store.Remove(UserKey);
            }
            catch
            {
                // nothing saved, or can't reach it
            }
        }
    }
}
