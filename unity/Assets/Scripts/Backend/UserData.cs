// src/firebase/firestore.js's profile functions, on the REST client: the same documents, the same fields, the same
// increments / arrayUnions / dotted paths, so the server (firestore.rules, the Cloud Functions) sees exactly what the
// RN app sends. Profiles are maps as the game ports read them (Games/*/Levels.cs): IDictionary<string, object>,
// numbers as double.
//
// The JS functions that end in `.catch(logFail(...))` (fire and forget) return a Task here that never faults (the
// failure goes to Log); the ones the JS awaits (createUserProfile, addCoins, updateNickname…) throw.
//
// Writes to users/{uid} go through the profile feed (Track) when one is open for that uid, so the app sees them at
// once and the server's copy right after.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SquishSquad.Backend
{
    public sealed partial class UserData
    {
        readonly Firestore fs;
        readonly FirebaseFunctions functions;
        IProfileFeed feed;

        // src/data/creatures.js NEW_PLAYER_CREATURE_IDS (develop, 2026-11-21: new players own Nimbo and Mittens)
        public static readonly string[] StarterCreatureIds = { "0", "1" };

        public Action<string> Log = s => Console.WriteLine(s);

        // What a profile without `pxp` (one from before player XP) counts as: src/playerXp.js pxpOf. The default is
        // its formula at the default xpPerLevel (100); point it at the shared player-XP port once there is one.
        public Func<IDictionary<string, object>, double> PxpOf = DefaultPxpOf;

        public UserData(Firestore firestore, FirebaseFunctions functions)
        {
            fs = firestore;
            this.functions = functions;
        }

        static string UserPath(string uid) => "users/" + uid;
        static FieldValue Inc(double n) => FieldValue.Increment(n);

        // --- the profile ----------------------------------------------------------------------------------------

        /// <summary>A new player's answers (Screens/Start): the server makes their profile (functions/start.js). `nickname` and
        /// `friend` null: one from before, whose birthday alone is asked. Null when done, else what was wrong: "birthday",
        /// "nickname", "friend".</summary>
        public async Task<string> StartGame(string birthday, string nickname, string friend)
        {
            var r = await CallAndRefresh("startGame", new Dictionary<string, object>
            {
                { "birthday", birthday }, { "nickname", nickname }, { "friend", friend },
                { "tzOffsetMinutes", TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalMinutes },
            }).ConfigureAwait(false);
            return Json.Str(r, "error");
        }

        // (the older app's way, still the test tools')
        public async Task CreateUserProfile(string uid, string email, double age, string nickname)
        {
            string nick = string.IsNullOrWhiteSpace(nickname) ? "Squisher" : nickname.Trim();
            await fs.Set(UserPath(uid), new Dictionary<string, object>
            {
                { "email", email },
                { "age", age },
                { "nickname", nick },
                // (no coins at sign-up: the first-run tutorial's welcome gift gives the first 200; the user, 2026-12-15)
                { "coins", 0.0 },
                { "totalEarned", 0.0 },
                { "adsFree", false },
                { "generationCredits", 1.0 },
                { "ownedIds", StarterCreatureIds.Cast<object>().ToList() },
                { "stats", new Dictionary<string, object> { { "presses", 0.0 }, { "longestHoldMs", 0.0 }, { "playTime", new Dictionary<string, object>() } } },
                { "achievements", new Dictionary<string, object> { { "speedTap", false }, { "watchAd", false } } },
                { "level", 1.0 },
                { "pxp", 0.0 },
                { "tut", "0" },   // (the first-run tutorial from its first step: App/Tutorial.cs, TUTORIAL_PLAN.md)
                { "createdAt", FieldValue.ServerTimestamp },
            }).ConfigureAwait(false);
            if (feed != null && feed.Uid == uid) await feed.Refresh().ConfigureAwait(false);
        }

        // subscribeToUserProfile: the live profile (a polling feed for now, see ProfileFeed.cs). One at a time: a new
        // one replaces (and disposes) the last. Dispose it on sign-out.
        public IProfileFeed SubscribeToUserProfile(string uid, TimeSpan? pollInterval = null)
        {
            feed?.Dispose();
            LetGo();
            feed = new PollingProfileFeed(fs, uid, pollInterval);
            return feed;
        }

        public IProfileFeed Feed => feed;

        public async Task<IDictionary<string, object>> GetProfile(string uid) => (await fs.Get(UserPath(uid)).ConfigureAwait(false))?.Data;

        // users/{uid}.update(fields): the one door every profile write goes through.
        public Task UpdateProfile(string uid, IDictionary<string, object> fields)
        {
            var write = Write(uid, fields);
            return feed != null && feed.Uid == uid ? feed.Track(fields, write) : write;
        }

        Task Quiet(string what, Task t) => t.ContinueWith(x =>
        {
            if (x.IsFaulted) Log?.Invoke(what + " failed: " + x.Exception?.GetBaseException().Message);
        }, TaskScheduler.Default);

        // a small one that can wait for the others (Later)
        Task Waits(string uid, IDictionary<string, object> fields) { Later(uid, fields); return Task.CompletedTask; }

        Task QuietUpdate(string what, string uid, IDictionary<string, object> fields) => Quiet(what, UpdateProfile(uid, fields));

        // --- progression -----------------------------------------------------------------------------------------

        public Task SetTutorialStep(string uid, string step) => QuietUpdate("setTutorialStep", uid, new Dictionary<string, object> { { "tut", step } });

        public Task MarkLevelSeen(string uid, double level) => Waits(uid, new Dictionary<string, object> { { "lvSeen", level } });

        public Task MarkStreakSeen(string uid, string date) => Waits(uid, new Dictionary<string, object> { { "streakSeen", date } });

        // xpFields: the fields that add `xp` (already rounded: the game's AddXp result) — an increment, or the whole
        // total for a profile not moved over yet — and the new level when it rose (levelAfter: outcome.After.Level
        // when outcome.LevelUps isn't empty, else null).
        public Dictionary<string, object> XpFields(IDictionary<string, object> profile, double xp, double? levelAfter)
        {
            var f = new Dictionary<string, object>();
            if (xp != 0)
            {
                object p = null;
                profile?.TryGetValue("pxp", out p);
                f["pxp"] = p is double ? (object)Inc(xp) : PxpOf(profile) + xp;
            }
            if (levelAfter.HasValue) f["level"] = levelAfter.Value;
            return f;
        }

        static double DefaultPxpOf(IDictionary<string, object> profile)
        {
            object p = null, level = null, sdk = null;
            profile?.TryGetValue("pxp", out p);
            if (p is double d) return Math.Max(0, d);
            profile?.TryGetValue("level", out level);
            profile?.TryGetValue("sdk", out sdk);
            object sdkXp = null;
            (sdk as IDictionary<string, object>)?.TryGetValue("xp", out sdkXp);
            double L = Math.Max(1, Math.Floor(level is double ld ? ld : 1));
            double toReach = L <= 1 ? 0 : 100 * (L * (L + 1) - 2) / 2;
            return toReach + Math.Max(0, Math.Floor(sdkXp is double sx ? sx : 0));
        }

        // --- the mini-games (saveGame) ---------------------------------------------------------------------------

        // A mini-game's record and what a level or run paid: `update` is the game's Levels.AfterLevel / AfterBlitz
        // Update ("stack.lv", "stack.best.3"…), `coins` and `xp` its Coins and Xp, `levelAfter` as in XpFields.
        public Task SaveGame(string what, string uid, IDictionary<string, object> update, double coins = 0, double xp = 0,
            IDictionary<string, object> profile = null, double? levelAfter = null)
        {
            var all = new Dictionary<string, object>(update);
            if (xp > 0)
                foreach (var kv in XpFields(profile, xp, levelAfter))
                    all[kv.Key] = kv.Value;
            if (coins > 0)
            {
                all["coins"] = Inc(coins);
                all["totalEarned"] = Inc(coins);
            }
            return QuietUpdate(what, uid, all);
        }

        public Task SaveStack(string uid, IDictionary<string, object> update, double coins = 0, double xp = 0, IDictionary<string, object> profile = null, double? levelAfter = null) =>
            SaveGame("saveStack", uid, update, coins, xp, profile, levelAfter);

        public Task SaveSort(string uid, IDictionary<string, object> update, double coins = 0, double xp = 0, IDictionary<string, object> profile = null, double? levelAfter = null) =>
            SaveGame("saveSort", uid, update, coins, xp, profile, levelAfter);

        public Task SaveHop(string uid, IDictionary<string, object> update, double coins = 0, double xp = 0, IDictionary<string, object> profile = null, double? levelAfter = null) =>
            SaveGame("saveHop", uid, update, coins, xp, profile, levelAfter);

        public Task SaveSquishdoku(string uid, IDictionary<string, object> update, double coins = 0, double xp = 0, IDictionary<string, object> profile = null, double? levelAfter = null) =>
            SaveGame("saveSquishdoku", uid, update, coins, xp, profile, levelAfter);

        // --- the lobby, offers ------------------------------------------------------------------------------------

        public Task SetLobbySelected(string uid, string id) => Waits(uid, new Dictionary<string, object>
        {
            { "lobby.sel", id }, { "lobby.seen", FieldValue.ArrayUnion(id) },
        });

        /// <summary>HOUSE DESIGN (Screens/Common/IslandLook): the look chosen for the house, the park and the map ("": the
        /// classic one), and one shown as unlocked.</summary>
        public Task SetIslandLook(string uid, string look) => QuietUpdate("setIslandLook", uid, new Dictionary<string, object> { { "lobby.look", look ?? "" } });
        public Task MarkIslandLook(string uid, string look) => QuietUpdate("markIslandLook", uid, new Dictionary<string, object> { { "lobby.looks", FieldValue.ArrayUnion(look) } });

        public Task SetOfferSeen(string uid, string id, double atMs) =>
            Waits(uid, new Dictionary<string, object> { { "offerSeen." + id, atMs } });

        public Task MarkSquadSeen(string uid, IEnumerable<string> ids)
        {
            var list = ids.Cast<object>().ToArray();
            if (list.Length == 0) return Task.CompletedTask;
            return Waits(uid, new Dictionary<string, object> { { "lobby.seen", FieldValue.ArrayUnion(list) } });
        }

        // --- coins and the rest --------------------------------------------------------------------------------------

        public Task AddCoins(string uid, double amount)
        {
            if (amount == 0) return Task.CompletedTask;
            return UpdateProfile(uid, new Dictionary<string, object> { { "coins", Inc(amount) }, { "totalEarned", Inc(amount) } });
        }

        public Task CribCoins(string uid, double n)
        {
            if (n == 0) return Task.CompletedTask;
            var u = new Dictionary<string, object> { { "coins", Inc(n) } };
            if (n > 0) u["totalEarned"] = Inc(n);
            // (won: saved with the next ones. Spent: now, with the house that has what it bought)
            return n > 0 ? Waits(uid, u) : QuietUpdate("cribCoins", uid, u);
        }

        public Task NoteCribBuy(string uid) => Waits(uid, new Dictionary<string, object> { { "cribBuys", Inc(1) } });

        public Task SetCribSize(string uid, double n) => Waits(uid, new Dictionary<string, object> { { "cribSize", n } });

        public Task UpdateNickname(string uid, string nickname)
        {
            string t = nickname?.Trim();
            if (string.IsNullOrEmpty(t)) return Task.CompletedTask;
            return UpdateProfile(uid, new Dictionary<string, object> { { "nickname", t } });
        }

        public Task MarkAchievement(string uid, string key) =>
            Waits(uid, new Dictionary<string, object> { { "achievements." + key, true } });

        public Task RecordAdWatched(string uid, double multiplier, double currentMaxMult = 0, bool watched = true)
        {
            var u = new Dictionary<string, object>();
            if (watched) u["adsWatched"] = Inc(1);
            if (multiplier > currentMaxMult) u["maxMult"] = multiplier;
            return u.Count > 0 ? Waits(uid, u) : Task.CompletedTask;
        }

        public Task EnsureStarterCreaturesOwned(string uid, IList<object> ownedIds)
        {
            var missing = StarterCreatureIds.Where(id => ownedIds == null || !ownedIds.Contains(id)).Cast<object>().ToArray();
            if (missing.Length == 0) return Task.CompletedTask;
            return UpdateProfile(uid, new Dictionary<string, object> { { "ownedIds", FieldValue.ArrayUnion(missing) } });
        }

        // recordPress: one squish-and-release. (2027-01-01: saved with the others, Later; the longest hold is Firestore's
        // own `maximum`, where the app's recordPress reads the profile in a transaction for every squish.)
        public void RecordPress(string uid, string creatureId, double holdMs)
        {
            var update = new Dictionary<string, object>
            {
                { "stats.presses", Inc(1) },
                { "stats.longestHoldMs", FieldValue.Maximum(holdMs) },
                { "stats.playTime." + creatureId, Inc(holdMs) },
            };
            if (Regex.IsMatch(creatureId, "^[0-9]+$")) update["xp." + creatureId] = Inc(1);
            Later(uid, update);
        }

        /// <summary>Coins a few at a time: saved with the others, Later.</summary>
        public void AddCoinsLater(string uid, double amount)
        {
            if (amount != 0) Later(uid, new Dictionary<string, object> { { "coins", Inc(amount) }, { "totalEarned", Inc(amount) } });
        }

        public Task SubmitFeedback(string uid, string text)
        {
            string t = text?.Trim();
            if (string.IsNullOrEmpty(t)) return Task.CompletedTask;
            return fs.Add("feedback", new Dictionary<string, object> { { "uid", uid }, { "text", t }, { "createdAt", FieldValue.ServerTimestamp } });
        }

        /// <summary>The signed-in player's account and everything about them deleted (functions/deleteAccount.js); throws if
        /// it wasn't. `reason`: why (LeaveView.Reasons; null: not said), counted without the player. Safe to call again. The sign-in on this device is still there after it: the caller signs out.</summary>
        public Task DeleteAccount(string reason = null) => functions.Call("deleteAccount", new Dictionary<string, object> { { "confirm", "DELETE" }, { "reason", reason } });

        // --- the Crib (users/{uid}/crib/state) -------------------------------------------------------------------

        public async Task<IDictionary<string, object>> LoadCrib(string uid) =>
            (await fs.Get(UserPath(uid) + "/crib/state").ConfigureAwait(false))?.Data;

        public Task SaveCrib(string uid, IDictionary<string, object> state) => Quiet("saveCrib", fs.Set(UserPath(uid) + "/crib/state", state));

        // --- the Squad House (users/{uid}/crib/house6 = { data: '<the house's save, JSON>', t }) -------------------
        // src/game/gameData.js loadHouse / saveHouse: the same document the app's WebView house reads and writes, so a
        // player's house is the same in both apps (House/HouseSave.cs reads and writes `data`).

        // loadHouse: the save's JSON, or null (no house yet, or the read failed: the house starts a new one)
        public async Task<string> LoadHouse(string uid) => (await ReadHouse(uid).ConfigureAwait(false)).json;

        /// <summary>The save's JSON (null: no house yet), and whether the read got through. (2026-12-19) A failed read
        /// isn't "no house": the menu then doesn't save the new house it opens over the player's real one.</summary>
        public async Task<(string json, bool ok)> ReadHouse(string uid)
        {
            try
            {
                var d = (await fs.Get(UserPath(uid) + "/crib/house6").ConfigureAwait(false))?.Data;
                return (d != null && d.TryGetValue("data", out var v) && v is string s && s.Length > 0 ? s : null, true);
            }
            catch (Exception e)
            {
                Log("loadHouse failed: " + e.Message);
                return (null, false);
            }
        }

        // saveHouse: { data, t: serverTimestamp() } (fire and forget, like the app's); nothing for an empty save
        public Task SaveHouse(string uid, string data)
        {
            if (string.IsNullOrEmpty(data)) return Task.CompletedTask;
            return Quiet("saveHouse", fs.Set(UserPath(uid) + "/crib/house6", new Dictionary<string, object> { { "data", data }, { "t", FieldValue.ServerTimestamp } }));
        }

        // --- the device's own saves, kept on the account (users/{uid}/crib/saves = { data: { name: text }, t }) ------
        // Backend/SaveSync: the achievements' counters and moments shown, the house's and the park's game records.

        /// <summary>The document's `data` (an empty map when there's none yet). Throws when the read fails (a pass
        /// then writes nothing: it would send the device's copy over what it couldn't read).</summary>
        public async Task<IDictionary<string, object>> LoadSaves(string uid)
        {
            var d = (await fs.Get(UserPath(uid) + "/crib/saves").ConfigureAwait(false))?.Data;
            return d != null && d.TryGetValue("data", out var v) && v is IDictionary<string, object> m ? m : new Dictionary<string, object>();
        }

        /// <summary>The items named, written over the account's (the others left as they are).</summary>
        public Task SaveSaves(string uid, IDictionary<string, string> items)
        {
            if (items == null || items.Count == 0) return Task.CompletedTask;
            var data = new Dictionary<string, object>();
            foreach (var kv in items) data[kv.Key] = kv.Value;
            return fs.Set(UserPath(uid) + "/crib/saves", new Dictionary<string, object> { { "data", data }, { "t", FieldValue.ServerTimestamp } }, merge: true);
        }

        // --- player-made creatures (users/{uid}/customCreatures) ------------------------------------------------

        // subscribeToCustomCreatures' list, read once (ordered by createdAt): each with its `id`.
        public async Task<List<IDictionary<string, object>>> ListCustomCreatures(string uid)
        {
            var docs = await fs.List(UserPath(uid) + "/customCreatures", "createdAt").ConfigureAwait(false);
            return docs.Select(d =>
            {
                var m = new Dictionary<string, object>(d.Data) { ["id"] = d.Id };
                return (IDictionary<string, object>)m;
            }).ToList();
        }

        public Task DeleteCustomCreature(string uid, string creatureId) => fs.Delete(UserPath(uid) + "/customCreatures/" + creatureId);

        // --- shared, read-only data -----------------------------------------------------------------------------

        // config/offers, config/levels, config/roster, config/pricing… (null until it exists).
        // (2027-01-01) Kept on the phone (Kept), so a start reads one small document, config/rev { n }, not seven: `n`
        // moves whenever one of them changes (functions/index.js configWritten), and then each is read again. No
        // config/rev, or nowhere to keep them: read every time, as before. Call it on the main thread (PlayerPrefs).
        public async Task<IDictionary<string, object>> ReadConfig(string name)
        {
            async Task<IDictionary<string, object>> Read() => (await fs.Get("config/" + name).ConfigureAwait(false))?.Data;
            if (Kept == null || KeptName == null || name == AppVersion.ConfigDoc) return await Read();
            double rev;
            try { rev = await (configRev ??= ReadRev()); }
            catch (Exception) { configRev = null; return await Read(); }
            if (rev <= 0) return await Read();
            string key = "config." + KeptName + "." + name, head = rev.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + "\n";
            var old = Kept.Read(key);
            if (old != null && old.StartsWith(head, StringComparison.Ordinal))
            {
                var body = old.Substring(head.Length);
                if (body.Length == 0) return null;
                if (Json.TryParse(body) is Dictionary<string, object> m) return FirestoreValues.DecodeFields(m);
            }
            var d = await Read();
            Kept.Write(key, head + (d == null ? "" : Json.Write(FirestoreValues.EncodeFields(d, ""))));
            return d;
        }

        /// <summary>Where the config is kept between starts (the sign-in's store), and whose it is (the project).</summary>
        public IAuthStore Kept;
        public string KeptName;
        Task<double> configRev;
        async Task<double> ReadRev()
        {
            var d = (await fs.Get("config/rev").ConfigureAwait(false))?.Data;
            return d != null && d.TryGetValue("n", out var n) && n is double x ? x : 0;
        }

        // one creature of the catalog (null: none such), for a screen that needs only that one: a read, not the ~120 of
        // the whole catalog
        public async Task<IDictionary<string, object>> GetCreature(string id) =>
            (await fs.Get("creatures/" + id).ConfigureAwait(false))?.Data;

        // the creature catalog, ordered (subscribeToCreatures, read once)
        public async Task<List<IDictionary<string, object>>> ListCreatures()
        {
            var docs = await fs.List("creatures", "order").ConfigureAwait(false);
            return docs.Select(d => (IDictionary<string, object>)new Dictionary<string, object>(d.Data) { ["id"] = d.Id }).ToList();
        }

        // --- Cloud Functions that write the profile ----------------------------------------------------------------

        // callFunction(name, data), then a profile re-read: the function's transaction changed it server-side, and a
        // polling feed wouldn't see that until its next poll (onSnapshot would have).
        public async Task<object> CallAndRefresh(string name, IDictionary<string, object> data)
        {
            try
            {
                return await functions.Call(name, data).ConfigureAwait(false);
            }
            finally
            {
                if (feed != null) await feed.Refresh().ConfigureAwait(false);
            }
        }
    }
}
