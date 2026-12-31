// Invite friends' calls: the `invite` Cloud Function (functions/index.js, its rules in functions/invites.js), through the
// Backend client. A move answers { status, prize, error }: `status` is what the screen shows (InviteView.SetStatus),
// `prize` what was given ({ kind: 'coins' | 'gems', n } or { kind: 'chest', chest }), `error` a rule's code
// ('invite_bad_code', 'need_friends' ...: InviteView.Words). No answer at all throws (no connection, the function not
// deployed yet).
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SquishSquad.Backend;

namespace SquishSquad.Screens
{
    public static class InviteWrites
    {
        public static Task<IDictionary<string, object>> Status(FirebaseFunctions f, DateTime now) => Call(f, "status", null, null, now);
        /// <summary>A new player's: the code a friend gave them.</summary>
        public static Task<IDictionary<string, object>> Use(FirebaseFunctions f, string code, DateTime now) => Call(f, "use", "code", code, now);
        /// <summary>The prize for `n` friends.</summary>
        public static Task<IDictionary<string, object>> Claim(FirebaseFunctions f, int n, DateTime now) => Call(f, "claim", "n", (double)n, now);

        static async Task<IDictionary<string, object>> Call(FirebaseFunctions f, string move, string key, object value, DateTime now)
        {
            var data = new Dictionary<string, object> { ["move"] = move, ["tzOffsetMinutes"] = ScreenWrites.TzOffsetMinutes(now) };
            if (key != null) data[key] = value;
            return Prof.Map(await f.Call("invite", data)) ?? throw new SquadError("error");
        }
    }
}
