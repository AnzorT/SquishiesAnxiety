// What a nickname may be: functions/names.js in C# (the server checks it again; the lists are compared by
// functions/start.test.js). 2 to 10 letters, digits and a few signs, no rude words. And the start's dice: made-up names.
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace SquishSquad.Backend
{
    public static class Names
    {
        public const int Min = 2, Max = 10;
        static readonly string[] Anywhere =
        {
            "fuck", "fuk", "fck", "shit", "bitch", "biatch", "cunt", "nigg", "nigar", "faggot", "whore", "slut", "penis", "vagina", "dildo", "porn", "pussy", "nazi",
            "hitler", "bastard", "wank", "jizz", "boob", "bollock", "twat", "retard", "pedo", "hentai", "asshole", "arsehole", "dickhead", "motherf", "blowjob", "orgasm",
            "masturb", "rapist", "sexy", "kkk", "suicid", "cocain",
        };
        static readonly string[] Words = { "ass", "arse", "sex", "cum", "tit", "tits", "dick", "cock", "anal", "anus", "rape", "fag", "hoe", "stfu", "wtf", "xxx", "heroin", "milf", "thot", "nude", "nudes", "kys" };

        static char Plain(char c) => c switch { '0' => 'o', '1' => 'i', '3' => 'e', '4' => 'a', '5' => 's', '7' => 't', '8' => 'b', '@' => 'a', '$' => 's', '!' => 'i', _ => char.ToLowerInvariant(c) };
        static bool Twice(string w) { for (int i = 1; i < w.Length; i++) if (w[i] == w[i - 1]) return true; return false; }

        public static bool Rude(string name)
        {
            var s = new string((name ?? "").Select(Plain).ToArray());
            var letters = new string(s.Where(c => c >= 'a' && c <= 'z').ToArray());
            var once = new StringBuilder();
            foreach (var c in letters) if (once.Length == 0 || once[once.Length - 1] != c) once.Append(c);
            var one = once.ToString();
            if (Anywhere.Any(w => letters.Contains(w) || (!Twice(w) && one.Contains(w)))) return true;
            return Words.Contains(letters) || Regex.Split(s, "[^a-z]+").Any(w => Words.Contains(w));
        }

        /// <summary>The nickname as it's kept, or null if it can't be one: `why` for the player.</summary>
        public static string Clean(string name, out string why)
        {
            var s = Regex.Replace((name ?? "").Trim(), @"\s+", " ");
            int n = new StringInfo(s).LengthInTextElements;
            why = n < Min ? "At least 2 letters, please." : s.Length > Max ? "10 letters at most, please."
                : !Regex.IsMatch(s, @"^[\p{L}\p{M}\p{N} ._'!-]+$") || !Regex.IsMatch(s, @"[\p{L}\p{N}]") ? "Letters and numbers only, please."
                : Rude(s) ? "Let's pick a kinder name!" : null;
            return why == null ? s : null;
        }

        // the dice: 10 letters at most, together
        static readonly string[] First = { "Fluffy", "Squishy", "Happy", "Sunny", "Bouncy", "Cozy", "Lucky", "Jolly", "Wiggly", "Puffy", "Comfy", "Giggly", "Snuggly", "Peppy", "Bubbly", "Sparkly" };
        static readonly string[] Last = { "Pop", "Bun", "Star", "Paw", "Bean", "Moon", "Cake", "Fox", "Bee", "Boo", "Pie", "Cub", "Jam", "Dot" };
        public static string Roll(Random r, string not = null)
        {
            for (; ; )
            {
                var s = First[r.Next(First.Length)] + Last[r.Next(Last.Length)];
                if (s.Length <= Max && s != not) return s;
            }
        }
    }
}
