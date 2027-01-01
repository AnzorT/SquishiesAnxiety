// The player's birthday, as functions/birthday.js has it (the server writes it, once: functions/start.js). From it here:
//   Age        which ads they get (Ui/AdHook.AudienceOf) under 16 a parent asked before real money; under 13 no notes to us
//   OnSale     the birthday present's half price (functions/birthday.js salePrice: change them together)
//   Due        whether the present waits (App/FriendCards); the server decides when it's opened
// No Unity in it: the harnesses use it too.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace SquishSquad.Backend
{
    public static class Birthday
    {
        public const int ChildTo = 13, BuysFrom = 16, WindowDays = 7, MinSquadDays = 7, Oldest = 120;
        public const int Gems = 500, Coins = 1000, SaleDays = 7;

        /// <summary>The day it is for the player, the clock; swappable for tests.</summary>
        public static Func<DateTime> Now = () => DateTime.Now;
        static DateTime Today => Now().Date;

        static object Get(IDictionary<string, object> m, string k) => m != null && m.TryGetValue(k, out var v) ? v : null;
        static double Num(object v) => v is double d ? d : v is long l ? l : v is int i ? i : 0;

        public static string Text(int y, int m, int d) => string.Format(CultureInfo.InvariantCulture, "{0:0000}-{1:00}-{2:00}", y, m, d);

        public static DateTime? Of(IDictionary<string, object> profile) =>
            Get(profile, "birthday") is string s && DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : (DateTime?)null;

        /// <summary>Whether someone can have been born then (a day there was, not to come).</summary>
        public static bool Real(int y, int m, int d) =>
            y >= Today.Year - Oldest && y <= Today.Year && m >= 1 && m <= 12 && d >= 1 && d <= DateTime.DaysInMonth(y, m) && new DateTime(y, m, d) <= Today;

        public static int AgeOn(DateTime born, DateTime day)
        {
            int years = day.Year - born.Year;
            return day.Month < born.Month || day.Month == born.Month && day.Day < born.Day ? years - 1 : years;
        }

        /// <summary>Their age today; -1 if it isn't known. (An account from before the birthday was asked: the age typed then.)</summary>
        public static int Age(IDictionary<string, object> profile)
        {
            if (Of(profile) is DateTime b) return AgeOn(b, Today);
            return Get(profile, "age") is object a && Num(a) > 0 ? (int)Num(a) : -1;
        }

        /// <summary>Under 13: a child, by the rules of Google Play and of most countries.</summary>
        public static bool Child(IDictionary<string, object> profile) { int a = Age(profile); return a >= 0 && a < ChildTo; }
        /// <summary>Under 16: real money only with a parent (2027-01-01, was 13: paid chests are random, and the US regulator wants a parent's
        /// yes to those under 16).</summary>
        public static bool WithParent(IDictionary<string, object> profile) { int a = Age(profile); return a >= 0 && a < BuysFrom; }

        // ---- the present ----------------------------------------------------------------------------------------------
        static double NowMs => (Now().ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;

        /// <summary>When its half price ends, in ms (0: there's none).</summary>
        public static double SaleUntil(IDictionary<string, object> profile) => Num(Get(Get(profile, "bday") as IDictionary<string, object>, "until"));
        public static bool OnSale(IDictionary<string, object> profile) => SaleUntil(profile) > NowMs;
        /// <summary>What costs `n` gems or coins in the Shop costs this player now.</summary>
        public static int Price(int n, IDictionary<string, object> profile) => OnSale(profile) ? (n + 1) / 2 : n;

        static DateTime In(DateTime born, int y) => new DateTime(y, born.Month, Math.Min(born.Day, DateTime.DaysInMonth(y, born.Month)));

        public static bool Due(IDictionary<string, object> profile)
        {
            if (!(Of(profile) is DateTime b) || !(Get(profile, "createdAt") is DateTime made) || (Now().ToUniversalTime() - made).TotalDays < MinSquadDays) return false;
            for (int y = Today.Year; y >= Today.Year - 1; y--)
            {
                double since = y > b.Year ? (Today - In(b, y)).TotalDays : -1;
                if (since >= 0 && since < WindowDays) return Num(Get(Get(profile, "bday") as IDictionary<string, object>, "y")) < y;
            }
            return false;
        }
    }
}
