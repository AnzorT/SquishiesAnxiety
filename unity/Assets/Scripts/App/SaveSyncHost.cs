// The device's own saves kept on the account (Backend/SaveSync: the achievements' counters and moments shown, the house's
// and the park's game records), on Unity's side: PlayerPrefs, and when a pass runs.
//   - at sign-in (AppFlow tells it the player): the first pass of the launch, which also takes the account's copy of a
//     record the device didn't change. The "achievement unlocked!" moment waits for it (Waiting: at most FirstWaitS),
//     so one already shown on another phone, or before a reinstall, isn't shown again.
//   - then every five minutes (2027-01-01; a minute before: the device has them, and they go as the app leaves),
//     only if one of the items changed on the device since the last pass (18 PlayerPrefs reads)
//   - as the app goes to the background: the account's half only (read, merge, write, off the main thread; the
//     device's half waits for the next pass).
// A pass is a read of users/{uid}/crib/saves, the merge (on the main thread: PlayerPrefs), and one write of what the
// account lacked. What both sides agree on is kept on the device ("sync.base.<uid>.<name>") once the account has it.
// Made once by Boot; nothing in a frame but a time check (OPTIMIZATION.md: no allocation in Update).
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SquishSquad.Backend;
using SquishSquad.Screens;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class SaveSyncHost : MonoBehaviour
    {
        const float FirstWaitS = 12, EveryS = 300, RetryS = 20;
        const string BaseKey = "sync.base.";

        static SaveSyncHost _it;
        static FirebaseClient _fb;
        static string _uid;
        static bool _firstDone, _took, _started;   // (the moments may go; a launch's first pass got through; begun)
        static float _firstAt;

        Task<IDictionary<string, object>> _read;
        string _readUid;
        bool _readFirst;
        Task _write;
        string _writeUid;
        Dictionary<string, string> _writeBases;
        float _nextLook;

        /// <summary>Makes the host (once; it lives for the app's life).</summary>
        public static void Ensure()
        {
            if (_it != null) return;
            var go = new GameObject("save sync");
            DontDestroyOnLoad(go);
            _it = go.AddComponent<SaveSyncHost>();
        }

        /// <summary>The player (AppFlow, at each stage): signed in, or none (offline, or no account yet).</summary>
        public static void Player(FirebaseClient fb, string uid, bool offline)
        {
            string u = offline || fb == null || string.IsNullOrEmpty(uid) ? null : uid;
            if (u == _uid && fb == _fb) return;
            // (2026-12-19) the player leaving (signed out, another account): what they did since the last pass goes to
            // their account now, before another player's could take its place on the device
            if (_uid != null && _fb != null && _took && u != _uid) Push(_fb, _uid, "as the player left");
            _fb = fb; _uid = u;
            _firstDone = u == null; _took = false; _started = false;
            _firstAt = Time.unscaledTime;
            if (u != null) Own(u);
        }

        // ---- whose saves the device holds (2026-12-19, the user: "make sure that characters, money, achievements, stats,
        // daily challenges, furnitures, renovations and minigames data is saved on database for each player separately").
        // Most of the device's copies of a player's saves are one per device, not per player (SaveSync.Items but the
        // moments shown, and the few below): a second account signing in on the phone took the last one's counters and
        // records, and its first pass sent them to its own account. Now the device knows whose they are: another
        // player's are let go (they're on that player's account: Push, as they left), and the new player's first pass
        // brings theirs from their account. A device from before this (no owner yet) is the first player's.
        const string OwnerKey = "sync.owner";
        /// <summary>A player's own device saves outside SaveSync.Items: let go too when another player signs in.</summary>
        static readonly string[] Theirs =
        {
            "squish.angry.until", "squish.angry.who",                       // (Stress Squish's rest after a kick-out)
            "shop.jarSeen",                                                 // (the gem jar's fill last shown)
            SquishSquad.House.HouseClub.NewKey, SquishSquad.House.HouseBedroom.NewKey, "squishsquad.yard.new.v1",   // (NEW on the house's games)
            SquishSquad.Menu.ParkCarousel.LastGameKey,                      // (the park's last game)
            "stack.level", "sort.level", "hop.level", "sdk.level", "sdk.head", "sdk.plays",   // (the games' device copies)
        };

        static void Own(string uid)
        {
            string owner = PlayerPrefs.GetString(OwnerKey, "");
            if (owner == uid) return;
            if (SaveSync.OthersOnDevice(owner, uid))
            {
                foreach (var k in SaveSync.SharedKeys) PlayerPrefs.DeleteKey(k);
                foreach (var k in Theirs) PlayerPrefs.DeleteKey(k);
                Achieve.Reset();
                AchievementUnlockHost.Reload();
                Debug.Log("[Sync] another player on this device: the last one's device saves let go (they're on their account)");
            }
            PlayerPrefs.SetString(OwnerKey, uid);
            PlayerPrefs.Save();
        }

        /// <summary>The launch's first pass for the signed-in player hasn't come back yet (at most FirstWaitS).</summary>
        public static bool Waiting => _uid != null && !_firstDone && Time.unscaledTime - _firstAt < FirstWaitS;

        void Update()
        {
            if (_read != null && _read.IsCompleted) { var t = _read; _read = null; Merge(t); }
            if (_write != null && _write.IsCompleted) Wrote();
            if (_uid == null || _read != null || _write != null) return;
            float now = Time.unscaledTime;
            if (!_started) { _started = true; Read(); return; }
            if (now < _nextLook) return;
            _nextLook = now + EveryS;
            if (!_took || Changed()) Read();   // (a first pass that failed: again, as the first)
        }

        void OnApplicationPause(bool paused)
        {
            if (!paused || _uid == null || _fb == null || !_took || _read != null) return;
            Achieve.Flush();
            if (!Changed()) return;
            Push(_fb, _uid, "as the app left");
        }

        // the account's half of a pass, off the main thread (the app may not run another frame before it's stopped; the
        // device may be another player's next): the device's copies read now, the merge and the write later
        static void Push(FirebaseClient fb, string uid, string when)
        {
            Achieve.Flush();
            var data = fb.Data;
            var local = Local(uid);
            var bases = Bases(uid);
            _ = Task.Run(async () =>
            {
                try
                {
                    var plan = SaveSync.Make(uid, local, bases, await data.LoadSaves(uid).ConfigureAwait(false), false);
                    if (plan.ToAccount.Count > 0) await data.SaveSaves(uid, plan.ToAccount).ConfigureAwait(false);
                }
                catch (Exception e) { Debug.Log("[Sync] saving " + when + " failed: " + e.Message); }
            });
        }

        void Read()
        {
            if (_fb == null || _uid == null) return;
            Achieve.Flush();
            _readUid = _uid; _readFirst = !_took;
            try { _read = _fb.Data.LoadSaves(_uid); }
            catch (Exception e) { Failed(e); }
        }

        // (the moments don't wait any longer; the pass is tried again a little later)
        void Failed(Exception e)
        {
            Debug.Log("[Sync] reading the account's saves failed: " + (e?.GetBaseException().Message ?? "?"));
            _nextLook = Time.unscaledTime + RetryS;
            _firstDone = true;
        }

        // the read is back: merged on the main thread (PlayerPrefs), the device written, the account's write started
        void Merge(Task<IDictionary<string, object>> read)
        {
            if (_readUid != _uid) return;   // (another player since)
            if (read.IsFaulted || read.IsCanceled) { Failed(read.Exception); return; }
            Achieve.Flush();
            string uid = _uid;
            var plan = SaveSync.Make(uid, Local(uid), Bases(uid), read.Result, _readFirst);
            foreach (var kv in plan.ToDevice) PlayerPrefs.SetString(kv.Key, kv.Value);
            // agreed: kept now when the account already has it, else once its write is through
            var later = new Dictionary<string, string>();
            foreach (var kv in plan.Agreed)
                if (plan.ToAccount.ContainsKey(kv.Key)) later[kv.Key] = kv.Value;
                else PlayerPrefs.SetString(BaseKey + uid + "." + kv.Key, kv.Value);
            PlayerPrefs.Save();
            if (plan.ToDevice.Count > 0)
            {
                // the achievements read their counters and the moments shown again, and look for what's newly done
                Achieve.Reset();
                AchievementUnlockHost.Reload();
                Debug.Log("[Sync] from the account: " + string.Join(", ", plan.ToDevice.Keys));
            }
            if (plan.ToAccount.Count > 0)
            {
                Debug.Log("[Sync] to the account: " + string.Join(", ", plan.ToAccount.Keys));
                _writeUid = uid; _writeBases = later;
                try { _write = _fb.Data.SaveSaves(uid, plan.ToAccount); }
                catch (Exception e) { Debug.Log("[Sync] saving failed: " + e.Message); _write = null; }
            }
            if (_readFirst) _took = true;
            _firstDone = true;
            _nextLook = Time.unscaledTime + EveryS;
        }

        void Wrote()
        {
            var w = _write; _write = null;
            if (w.IsFaulted || w.IsCanceled) { Debug.Log("[Sync] saving failed: " + (w.Exception?.GetBaseException().Message ?? "cancelled")); _nextLook = Time.unscaledTime + RetryS; return; }
            if (_writeUid != _uid || _writeBases == null) return;
            foreach (var kv in _writeBases) PlayerPrefs.SetString(BaseKey + _writeUid + "." + kv.Key, kv.Value);
            PlayerPrefs.Save();
            _writeBases = null;
        }

        // whether an item on the device differs from what was agreed last time
        bool Changed()
        {
            foreach (var it in SaveSync.Items)
            {
                string l = PlayerPrefs.GetString(it.KeyFor(_uid), ""), b = PlayerPrefs.GetString(BaseKey + _uid + "." + it.Name, "");
                if (l.Length > 0 && !SaveSync.Same(it.How, l, b)) return true;
            }
            return false;
        }

        static Dictionary<string, string> Local(string uid)
        {
            var d = new Dictionary<string, string>();
            foreach (var it in SaveSync.Items) d[it.Name] = PlayerPrefs.GetString(it.KeyFor(uid), "");
            return d;
        }

        static Dictionary<string, string> Bases(string uid)
        {
            var d = new Dictionary<string, string>();
            foreach (var it in SaveSync.Items) d[it.Name] = PlayerPrefs.GetString(BaseKey + uid + "." + it.Name, "");
            return d;
        }
    }
}
