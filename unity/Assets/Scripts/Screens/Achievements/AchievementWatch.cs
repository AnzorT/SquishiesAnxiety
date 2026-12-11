// Which achievements have just turned done (2026-12-11), for the "achievement unlocked!" moment: the ones done that
// this player hasn't been shown yet. What's been shown is kept per account (the host: PlayerPrefs "ach.seen.v2.<uid>");
// the first time an account is looked at on this device, everything already done counts as shown, silently (an
// update with new achievements doesn't greet a long-time player with dozens of them).
using System;
using System.Collections.Generic;

namespace SquishSquad.Screens
{
    public sealed class AchievementWatch
    {
        /// <summary>The keys shown to `account` ("a,b,c"; null: never looked at here), and where they're kept.</summary>
        public Func<string, string> LoadSeen;
        public Action<string, string> SaveSeen;

        string _account;
        HashSet<string> _seen;
        bool _based;

        /// <summary>The achievements done now that `account` hasn't been shown (in the list's order), now counted as
        /// shown. None the first time an account is looked at: that's its starting point.</summary>
        public List<Achievement> Check(string account, IList<Creature> creatures, IDictionary<string, object> profile, AchLocal local)
        {
            account ??= "offline";
            if (account != _account)
            {
                _account = account;
                var s = LoadSeen?.Invoke(account);
                _based = s != null;
                _seen = new HashSet<string>(s == null ? new string[0] : s.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
            }
            var fresh = new List<Achievement>();
            foreach (var e in AchievementList.Compute(creatures, profile, local))
                if (e.Done && _seen.Add(e.Key) && _based) fresh.Add(e);
            if (fresh.Count > 0 || !_based)
            {
                _based = true;
                SaveSeen?.Invoke(account, string.Join(",", _seen));
            }
            return fresh;
        }

        /// <summary>Forgets the account looked at (it's read again from its store next time).</summary>
        public void Forget() { _account = null; _seen = null; _based = false; }
    }
}
