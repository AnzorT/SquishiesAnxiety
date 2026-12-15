// What the Unity app saves on users/{uid} for the push reminders (2026-11-29; the server side, its rules and the field
// list: functions/reminders.js). No UnityEngine here: App/Reminders.cs gets the phone's token and writes these.
using System;
using System.Collections.Generic;

namespace SquishSquad.Backend
{
    public static class PushFields
    {
        // 7 pm and noon, the player's time (reminders.js EVENING, NOON)
        public const int Evening = 19 * 60, Noon = 12 * 60;

        /// <summary>The phone's UTC offset in minutes, east positive (as ScreenWrites.TzOffsetMinutes and dayKey).</summary>
        public static double TzOffsetMinutes(DateTime local) => Math.Round((local - local.ToUniversalTime()).TotalMinutes);

        /// <summary>reminders.js slotHour: the UTC hour of `at` (minutes after midnight) at that offset, rounded up.</summary>
        public static int SlotHour(double tzMinutes, int at)
        {
            int utc = (((at - (int)Math.Round(tzMinutes)) % 1440) + 1440) % 1440;
            return (utc + 59) / 60 % 24;
        }

        /// <summary>The fields to write. Dotted, so the server's push.sent (today's reminder went out) stays.</summary>
        public static Dictionary<string, object> For(string token, double tzMinutes, double atMs) => new Dictionary<string, object>
        {
            ["push.token"] = token,
            ["push.tz"] = tzMinutes,
            ["push.hour"] = (double)SlotHour(tzMinutes, Evening),
            ["push.noon"] = (double)SlotHour(tzMinutes, Noon),
            ["push.at"] = atMs,
            ["push.open"] = atMs,
        };

        /// <summary>The app was opened (or came back to the front): the come-back reminder counts from here.</summary>
        public static Dictionary<string, object> Opened(double atMs) => new Dictionary<string, object> { ["push.open"] = atMs };

        public static double NowMs() => Math.Floor((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds);

        /// <summary>What was saved, to write again only when the account, the token or the time zone changes.</summary>
        // ("|2": the fields' version; a change writes them all again)
        public static string Key(string uid, string token, double tzMinutes) => uid + "|" + token + "|" + tzMinutes.ToString("0", System.Globalization.CultureInfo.InvariantCulture) + "|2";

        // ---- the squad's needs (2026-12-01): push.need, the next creature to get hungry, smelly or sleepy ----
        /// <summary>The hours a need's reminder may go out, the player's time (reminders.js NEED_HOURS): 9:00 to 21:59.</summary>
        public const int WakeFrom = 9, WakeTo = 21;
        /// <summary>A need already low when the house is saved: reminded this long after, if the app isn't opened again.</summary>
        public const double NeedLaterMs = 3600e3;
        const double DayMs = 864e5;

        /// <summary>`atMs` moved into the waking hours at that offset: a need that falls low at night is reminded at 9 the
        /// next morning (before 9: at 9 the same morning).</summary>
        public static double WakingAt(double atMs, double tzMinutes)
        {
            double local = atMs + tzMinutes * 60000, day = Math.Floor(local / DayMs) * DayMs, min = (local - day) / 60000;
            if (min < WakeFrom * 60) local = day + WakeFrom * 3600e3;
            else if (min >= (WakeTo + 1) * 60) local = day + DayMs + WakeFrom * 3600e3;
            return local - tzMinutes * 60000;
        }

        /// <summary>push.need's fields: when (ms, in the waking hours), which need ('h' hungry, 'c' smelly, 'e' sleepy),
        /// whose (the creature's key and name). Dotted, so the server's push.needSent stays. `local` (2026-12-08): this
        /// phone reminds of it itself (App/LocalReminders.cs, Android alarms), so the server doesn't send it
        /// (functions/reminders.js plan skips a need marked local: never two of the same).</summary>
        public static Dictionary<string, object> Need(string kind, string key, string name, double atMs, double tzMinutes, bool local = false) => new Dictionary<string, object>
        {
            ["push.need.at"] = Math.Floor(WakingAt(atMs, tzMinutes)),
            ["push.need.kind"] = kind ?? "",
            ["push.need.key"] = key ?? "",
            ["push.need.name"] = string.IsNullOrEmpty(name) ? Cap(key) : name,
            ["push.need.local"] = local,
        };
        static string Cap(string k) => string.IsNullOrEmpty(k) ? "" : char.ToUpperInvariant(k[0]) + k.Substring(1);

        /// <summary>Whether push.need is worth writing again: another creature or need, or its moment moved by more than
        /// `slackMs` (the house saves every 5 s, and its needs drop faster while it's open: the moment creeps).</summary>
        public static bool NeedChanged(string kind, string key, double atMs, string wasKind, string wasKey, double wasAt, double slackMs = 10 * 60000) =>
            kind != wasKind || key != wasKey || Math.Abs(atMs - wasAt) > slackMs;

        /// <summary>The account a Key is for ("" for none).</summary>
        public static string UidOf(string key)
        {
            if (string.IsNullOrEmpty(key)) return "";
            int i = key.IndexOf('|');
            return i < 0 ? key : key.Substring(0, i);
        }
    }
}
