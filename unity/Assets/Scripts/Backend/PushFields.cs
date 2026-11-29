// What the Unity app saves on users/{uid} for the evening streak reminder (2026-11-29; the server side, its rules and
// the field list: functions/reminders.js). No UnityEngine here: App/Reminders.cs gets the phone's token and writes these.
using System;
using System.Collections.Generic;

namespace SquishSquad.Backend
{
    public static class PushFields
    {
        // 7 pm, the player's time (reminders.js REMIND_AT)
        public const int RemindAt = 19 * 60;

        /// <summary>The phone's UTC offset in minutes, east positive (as ScreenWrites.TzOffsetMinutes and dayKey).</summary>
        public static double TzOffsetMinutes(DateTime local) => Math.Round((local - local.ToUniversalTime()).TotalMinutes);

        /// <summary>reminders.js reminderHour: the UTC hour of RemindAt at that offset, rounded up.</summary>
        public static int ReminderHour(double tzMinutes)
        {
            int utc = (((RemindAt - (int)Math.Round(tzMinutes)) % 1440) + 1440) % 1440;
            return (utc + 59) / 60 % 24;
        }

        /// <summary>The fields to write. Dotted, so the server's push.sent (today's reminder went out) stays.</summary>
        public static Dictionary<string, object> For(string token, double tzMinutes, double atMs) => new Dictionary<string, object>
        {
            ["push.token"] = token,
            ["push.tz"] = tzMinutes,
            ["push.hour"] = (double)ReminderHour(tzMinutes),
            ["push.at"] = atMs,
        };

        /// <summary>What was saved, to write again only when the account, the token or the time zone changes.</summary>
        public static string Key(string uid, string token, double tzMinutes) => uid + "|" + token + "|" + tzMinutes.ToString("0", System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>The account a Key is for ("" for none).</summary>
        public static string UidOf(string key)
        {
            if (string.IsNullOrEmpty(key)) return "";
            int i = key.IndexOf('|');
            return i < 0 ? key : key.Substring(0, i);
        }
    }
}
