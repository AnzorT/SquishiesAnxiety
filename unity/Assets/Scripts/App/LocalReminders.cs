// The squad's needs as the phone's own notifications (2026-12-08, the user: "implement the notifications thing regarding
// characters that need to eat, sleep or have a bath"): "Mittens is hungry! 🍎", "Mittens needs a bath 🛁", "Mittens is so
// sleepy 😴", with no internet and with the app closed. The server's push.need reminder (App/Reminders.cs,
// functions/reminders.js) needed both, and a deployed function; this phone now marks its push.need `local` and the
// server leaves those to it (no reminder twice).
//
//   Paused()     AppFlow, the app to the background (and its quit): the plan (House/NeedsPlan.cs: each need's first
//                squishy, 2 h apart, 9:00-21:59, two a day) from the squad as MY HOUSE last saved it, handed to
//                Push.androidlib's Needs.java, which arms an Android alarm for each (inexact: no exact-alarm permission;
//                Android 12+ may hold one up to an hour, NeedAlarm keeps them out of the night) and keeps them, so a
//                restart of the phone arms them again (NeedBoot).
//   Resumed()    AppFlow, back in front, and at start: all of them taken back, the ones on show cleared.
//   Follow(uid)  AppFlow, every sign-in / sign-out: whose squad this is (another account's is never reminded of; signed
//                out, none is).
//
// The squad: HouseCreatures.SquadSaved (each house save, every ~5 s while it's open) -> NeedsPlan.Capture into a copy
// kept here; the next pause hands it to the phone too (Needs.java's preferences), so a later run that never opens MY
// HOUSE still has it (read back at its first pause). A squad never seen (MY HOUSE never opened) has no reminders.
// PerfLab needsoon=N (measuring): one more, N s after the app is left, whatever the needs, to see one on the phone.
// Nothing per frame: two calls into Java at a pause and one at a resume; the alarms are set on Java's own thread
// (OPTIMIZATION.md: the pause must be quick). Off Android (the Editor, the PC build) all of it does nothing.
using System;
using System.Collections.Generic;
using SquishSquad.Backend;
using SquishSquad.House;
using UnityEngine;

namespace SquishSquad.App
{
    public static class LocalReminders
    {
        static NeedsPlan.Squad _squad;   // (null: not seen this run; the phone's kept copy is read at the first pause)
        static bool _squadNew, _keptRead;
        static string _uid;   // (null until AppFlow knows who's signed in: the kept squad is trusted until then; "" signed out)
        static readonly List<NeedsPlan.Alarm> _plan = new List<NeedsPlan.Alarm>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Wire() => HouseCreatures.SquadSaved = Saved;

        static void Saved(List<HouseCreature> cs)
        {
            if (_squad == null) _squad = new NeedsPlan.Squad();
            NeedsPlan.Capture(_squad, cs, HouseNeeds.NowMs());
            _squad.Uid = _uid ?? "";
            _squadNew = true;
        }

        public static void Follow(string uid) => _uid = uid ?? "";

        /// <summary>The account is deleted (DevReset.AccountDeleted): the squad kept here and on the phone let go.</summary>
        public static void Forget()
        {
            _squad = null;
            _squadNew = false;
#if UNITY_ANDROID && !UNITY_EDITOR
            var needs = Needs();
            if (needs == null) return;
            try { needs.CallStatic("forget", Activity()); }
            catch (Exception e) { Debug.LogWarning("[Needs] " + e.Message); }
#endif
        }

        /// <summary>Whether this phone reminds of the squad's needs itself (Android with Push.androidlib's Needs): then
        /// push.need goes up marked `local`, and the server doesn't send it (functions/reminders.js plan).</summary>
        public static bool Available
        {
            get
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                return Needs() != null;
#else
                return false;
#endif
            }
        }

        static bool Log => PerfLog.Wanted || PerfLab.NeedSoon > 0;

        public static void Paused()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            var needs = Needs();
            if (needs == null) return;
            try
            {
                var act = Activity();
                bool askKept = _squad == null && !_keptRead;
                NeedsPlan.ReadState(needs.CallStatic<string>("state", act, askKept), out long day, out int shown, out string kept);
                if (askKept) { _keptRead = true; _squad = NeedsPlan.Read(kept); }
                double now = HouseNeeds.NowMs(), tz = PushFields.TzOffsetMinutes(DateTime.Now);
                var squad = _squad != null && (_uid == null || _squad.Uid == _uid) ? _squad : null;
                NeedsPlan.Plan(squad, now, tz, day, shown, _plan);
                if (PerfLab.NeedSoon > 0) _plan.Add(NeedsPlan.Soon(squad, _plan, now, PerfLab.NeedSoon));
                // ("" when it hasn't changed: a null argument would make Unity look for a method taking an Object)
                string keep = _squadNew && _squad != null ? NeedsPlan.Write(_squad) : "";
                needs.CallStatic("schedule", act, NeedsPlan.Encode(_plan), keep, NeedsPlan.MaxADay, PushFields.WakeFrom, PushFields.WakeTo);
                _squadNew = false;
                if (Log) Debug.Log("[Needs] armed: " + NeedsPlan.Describe(_plan, tz) + (squad == null ? (_squad == null ? " (no squad seen yet)" : " (the squad is another account's)") : ""));
            }
            catch (Exception e) { Debug.LogWarning("[Needs] " + e.Message); }
#endif
        }

        public static void Resumed()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            var needs = Needs();
            if (needs == null) return;
            try { needs.CallStatic("cancel", Activity()); }
            catch (Exception e) { Debug.LogWarning("[Needs] " + e.Message); }
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaClass _needs;
        static AndroidJavaObject _activity;
        static bool _tried;

        static AndroidJavaClass Needs()
        {
            if (_tried) return _needs;
            _tried = true;
            try { _needs = new AndroidJavaClass("com.plushcrush.unity.push.Needs"); }
            catch (Exception e) { _needs = null; Debug.LogWarning("[Needs] no plugin: " + e.Message); }
            return _needs;
        }

        static AndroidJavaObject Activity()
        {
            if (_activity != null) return _activity;
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            return _activity = player.GetStatic<AndroidJavaObject>("currentActivity");
        }
#endif
    }
}
