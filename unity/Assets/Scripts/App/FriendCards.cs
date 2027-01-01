// The cards a friend brings on the menu (Screens/Start/FriendCardView), and keeping the squad safe (2027-01-01: nobody registers):
//   Due()            the card that waits for this player now: the birthday present first, then, for a guest, the reminder to
//                    save (from level 3, every 3 days, three times at most; only where Google Play Games is there)
//   QuietSave()      a guest whose phone is signed in to Google Play Games: their squad is kept with it, nobody asked
//   SavePage(...)    Settings' "Save my squad": Google's own window, then saved; or that account has a squad already: which one?
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SquishSquad.Backend;
using SquishSquad.Screens;
using UnityEngine;
using Page = SquishSquad.Screens.FriendCardView.Page;

namespace SquishSquad.App
{
    public static class FriendCards
    {
        const string AskedAtKey = "save.askedAt", AskedKey = "save.asked", TakenKey = "save.taken";
        const int RemindLevel = 3, RemindTimes = 3, RemindDays = 3;

        /// <summary>Whether the squad can still be saved: a guest, where there's Google Play Games.</summary>
        public static bool CanSave(FirebaseClient fb) => PlayGames.Available && fb?.Auth.CurrentUser != null && !fb.Auth.CurrentUser.Saved;

        public static Page Due(IDictionary<string, object> profile, FirebaseClient fb)
        {
            if (profile == null || fb == null) return null;
            if (!_noPresent && Birthday.Due(profile)) return BirthdayPage(profile, fb);
            if (!CanSave(fb) || Progression.Level(profile) < RemindLevel || PlayerPrefs.GetInt(AskedKey, 0) >= RemindTimes) return null;
            if (DateTime.TryParse(PlayerPrefs.GetString(AskedAtKey, ""), out var at) && (DateTime.Now - at).TotalDays < RemindDays) return null;
            PlayerPrefs.SetInt(AskedKey, PlayerPrefs.GetInt(AskedKey, 0) + 1);
            PlayerPrefs.SetString(AskedAtKey, DateTime.Now.ToString("s"));
            PlayerPrefs.Save();
            return SavePage(fb);
        }

        static bool _noPresent;
        // ---- the birthday present -------------------------------------------------------------------------------------
        static Page BirthdayPage(IDictionary<string, object> profile, FirebaseClient fb) => new Page
        {
            Say = "We have a present for you!", Title = "Happy birthday, " + (Prof.Str(Prof.Get(profile, "nickname")) ?? "Squisher") + "!", Gold = "OPEN IT!",
            Prizes = new[] { ("gem", "500 gems"), ("coin", "1,000 coins"), ("sale", "off the Shop") }, Lines = new[] { "From your whole squad!" },
            Yes = async () =>
            {
                var r = await fb.Data.CallAndRefresh("squad", new Dictionary<string, object> { ["move"] = "birthday", ["tzOffsetMinutes"] = TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalMinutes });
                if (Json.Str(r, "error") != null) { _noPresent = true; return null; }   // (opened on another phone, or this one's clock is off: not offered again till the next start)
                await Billing.LoadProducts();                     // (the half-price ones, where the store has them)
                return new Page
                {
                    Party = true, Say = "Hooray for you!", Title = "It's all yours!", Gold = "THANK YOU!",
                    Prizes = new[] { ("gem", "+500"), ("coin", "+1,000"), ("sale", "off") },
                    Lines = new[] { (Billing.HalfSold ? "Everything in the Shop" : "Chests and coins in the Shop") + " is half price for 7 days!" },
                };
            },
        };

        // ---- saving ---------------------------------------------------------------------------------------------------
        public static Page SavePage(FirebaseClient fb) => new Page
        {
            Say = "Keep us safe!", Title = "Save your squad", Gold = "SAVE IT!", Pearl = "LATER",
            Lines = new[] { "Your squad lives only on this phone.", "Save it with Google Play, and we'll", "be there on your next phone too!" },
            Yes = async () =>
            {
                var code = await PlayGames.Code(true);
                if (code == null) throw new FriendCardView.CardError("Google Play didn't answer.\nTry again a bit later!");
                try { await fb.Auth.LinkPlayGames(code); }
                catch (FirebaseAuthException e) when (e.Code == "auth/credential-already-in-use") { return TakenPage(fb); }
                return new Page { Party = true, Say = "We're safe now!", Title = "Your squad is saved!", Gold = "YAY!", Lines = new[] { "On a new phone, just open the game", "with the same Google account." } };
            },
        };

        static void Keep() { PlayerPrefs.SetInt(TakenKey, 1); PlayerPrefs.Save(); }   // (never offered by itself again; Settings has it)

        static Page TakenPage(FirebaseClient fb) => new Page
        {
            Say = "Two squads? Wow!", Title = "You have another squad", Gold = "KEEP THIS ONE", Pearl = "PLAY THAT ONE",
            Lines = new[] { "This Google account already has a squad.", "If you play that one, this one is gone for good." },
            Yes = () => { Keep(); return Task.FromResult<Page>(null); },
            No = Keep,
            Other = async () => { await TakeOther(fb); return null; },
        };

        // the Google account's own squad from now on: this phone's saves were the other one's, so they go, and the app starts again
        static async Task TakeOther(FirebaseClient fb)
        {
            var code = await PlayGames.Code(true);
            if (code == null) throw new FriendCardView.CardError("Google Play didn't answer.\nTry again a bit later!");
            await fb.Auth.SignInWithPlayGames(code);
            LocalReminders.Forget();
            DevReset.WipeDevice();
            DevReset.Restart();
        }

        static bool _quiet;
        /// <summary>Once a launch, on the menu. (That account has another squad: left for Settings, where the player chooses.)</summary>
        public static async void QuietSave(FirebaseClient fb)
        {
            if (_quiet || !CanSave(fb) || PlayerPrefs.GetInt(TakenKey, 0) == 1) return;
            _quiet = true;
            try
            {
                var code = await PlayGames.Code(false);
                if (code == null || !CanSave(fb)) return;
                await fb.Auth.LinkPlayGames(code);
                Debug.Log("[Saving] kept with Google Play Games");
            }
            catch (FirebaseAuthException e) when (e.Code == "auth/credential-already-in-use") { PlayerPrefs.SetInt(TakenKey, 1); PlayerPrefs.Save(); }
            catch (Exception e) { Debug.LogWarning("[Saving] " + e.Message); }
        }
    }
}
