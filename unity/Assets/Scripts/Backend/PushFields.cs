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

        /// <summary>The account a Key is for ("" for none).</summary>
        public static string UidOf(string key)
        {
            if (string.IsNullOrEmpty(key)) return "";
            int i = key.IndexOf('|');
            return i < 0 ? key : key.Substring(0, i);
        }
    }
}
