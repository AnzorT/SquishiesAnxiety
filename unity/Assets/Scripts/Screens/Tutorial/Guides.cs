// The little guides (2027-01-02, the user: "each time a new feature opens we need our character to tell us and guide us
// there ... not a 1-hour tutorial, one after another ... you have the option to play"): what the player's squishy says when
// something new opens, and the way there. After the first-run tutorial's start (steps 0 to 2) the profile's `tut` is "3":
// the player plays freely and one guide comes up a visit to the menu, SHOW ME / LATER, each once (`guides.<id>` on the
// profile: true, or "later", offered once more the next time the app opens). Pure C#: App/Tutorial runs them,
// tools/unity/screens-test `guides` holds their levels to Unlocks and lays out every line.
using System.Collections.Generic;

namespace SquishSquad.Screens
{
    /// <summary>One thing a guide does.</summary>
    public sealed class GuideStep
    {
        /// <summary>tell: a line, a tap goes on. tap: only what's lit, till `Done`. wait: nothing shown till `Done`.
        /// do: `At` done at once (App/Tutorial.Do).</summary>
        public string Kind, Say, At, Done, Pic;
        public static GuideStep Tell(string say, string at = null, string pic = null) => new GuideStep { Kind = "tell", Say = say, At = at, Pic = pic };
        public static GuideStep Tap(string at, string say, string done) => new GuideStep { Kind = "tap", At = at, Say = say, Done = done };
        public static GuideStep Wait(string done) => new GuideStep { Kind = "wait", Done = done };
        public static GuideStep Do(string what) => new GuideStep { Kind = "do", At = what };
    }

    public sealed class Guide
    {
        public string Id;
        public int Level = 1;
        /// <summary>What opens it besides the level (App/Tutorial.Event), or null.</summary>
        public string When;
        /// <summary>What the squishy says on the menu, with SHOW ME / LATER (null: it starts at once).</summary>
        public string Ask;
        /// <summary>A guide with its own phases in App/Tutorial ("house", "kitchen", "bathroom", "bedroom"), or null: Steps.</summary>
        public string Own;
        /// <summary>Where it starts: the menu at home ("home"), a screen over it ("design", "invite"), or the living room ("living").</summary>
        public string Place = "home";
        /// <summary>What counts as having found it alone (App/Tutorial.Opened): no guide then.</summary>
        public string[] Found = new string[0];
        public GuideStep[] Steps = new GuideStep[0];
    }

    public static class Guides
    {
        static GuideStep Tell(string say, string at = null, string pic = null) => GuideStep.Tell(say, at, pic);
        static GuideStep Tap(string at, string say, string done) => GuideStep.Tap(at, say, done);

        // into the Game Park, the game's card in the middle, its tap opens it (then its own HOW TO PLAY)
        static Guide Game(string id, string ask, string say) => new Guide
        {
            Id = id, Level = Unlocks.ParkLevel(id), Ask = ask, Found = new[] { id },
            Steps = new[] { Tap("menu:play", "Tap *PLAY*!", "park"), GuideStep.Do("card:" + id), GuideStep.Wait("card:" + id), Tap("park:card", say, "game") },
        };

        // into the house and by its map to a room
        static GuideStep[] Trip(string room, string name, params GuideStep[] then)
        {
            var l = new List<GuideStep>
            {
                Tap("menu:home", "Tap *CRIBFLUF* to go in!", "house"), Tap("mapbtn", "Tap the *map*.", "map"), Tap("map:" + room, "Tap the *" + name + "*!", "room:" + room),
            };
            l.AddRange(then);
            return l.ToArray();
        }

        static Guide Toys(int level) => new Guide
        {
            Id = "yard" + level, Level = level, Ask = "New *toys* for the yard! Let's go look.",
            Steps = Trip("backyard", "backyard", Tap("tab", "Tap the *arrow*.", "drawer"), Tap("catalog", "Open the *Catalog*.", "catalog"), Tell("Pick a toy! Each one opens its own *game*.")),
        };

        public static readonly IReadOnlyList<Guide> All = new[]
        {
            // the end of the start: Characters by its pictures, then the first task (the user: "we will simply show them images")
            new Guide { Id = "squad", Steps = new[]
            {
                Tell("The squishies you unlock live in *Characters*.", "menu:characters"),
                Tell("Look, there are *30*! Collect their *cards* from chests to unlock them.", null, TutorialView.CharactersPic),
                Tell("This is *Cribfluf*, your squad's house. It opens at *level 2*!", "menu:home"),
                Tell("Your task: *reach level 2*! Every squish in *Squish Time* gives you *XP*.", "menu:level"),
                Tap("menu:play", "Tap *PLAY* and go squish!", "left"),
            } },
            new Guide { Id = "house", Level = Unlocks.House, Own = "house" },
            new Guide { Id = "deco", Level = Unlocks.House, Own = "house", Place = "living" },   // (its task done: three things in the living room)

            // things that happen, the first time each does
            new Guide { Id = "friend", When = "friend", Ask = "Woohoo, a *new friend* is unlocked! Want to meet them?", Steps = new[]
            {
                Tap("menu:characters", "Tap *CHARACTERS*!", "page"), Tell("Find your new friend in the row and tap *CHOOSE* to play together!"),
            } },
            new Guide { Id = "achievement", When = "achievement", Steps = new[] { Tell("You got an *achievement*! They all live here.", "menu:trophies") } },
            new Guide { Id = "coins", When = "coins", Steps = new[] { Tell("Need more *coins*? Let's *play a game* and earn some!", "menu:play") } },
            new Guide { Id = "road", When = "road", Steps = new[] { Tap("menu:level", "A *prize* is waiting on your *Level Road*! Tap here.", "page") } },
            new Guide { Id = "design", When = "design", Place = "design", Steps = new[] { Tell("Pick a new *look* for your house!") } },
            new Guide { Id = "invite", When = "invite", Place = "invite", Steps = new[] { Tell("Share your *code* with friends. More friends, more *prizes*!") } },

            // what each level opens
            new Guide { Id = "games2", Level = 2, Ask = "Hooray, *3 new games* in the Game Park! Come see!", Found = new[] { "sort", "stack", "hug" }, Steps = new[]
            {
                Tap("menu:play", "Tap *PLAY*!", "park"), GuideStep.Do("card:sort"), GuideStep.Wait("card:sort"),
                Tell("*Squish Sort*, *Squish Stack* and *Hug It Out*! Swipe to find them. Games give lots of *XP*!", "park:card"),
            } },
            new Guide { Id = "spin", Level = Unlocks.Spin, When = "spin", Ask = "Psst! You get a free *Daily Spin* every day. Want to try it?", Found = new[] { "spin" }, Steps = new[] { GuideStep.Do("spin") } },
            new Guide { Id = "kitchen", Level = Unlocks.RoomLevel("kitchen"), Own = "kitchen", Ask = "Mmm, I smell a *kitchen*! Come see!" },
            Game("squishdoku", "A new *puzzle*! Give every squishy its own spot.", "This is *Squishdoku*! Tap its card."),
            new Guide { Id = "gems", Level = Unlocks.Jar, Ask = "Ooh, shiny *gems*! Want to know what they do?", Steps = new[]
            {
                Tell("*Gems* open *Epic* and *Legendary* chests, or you can swap them for *coins*.", "piece:pill-gems"),
                Tap("menu:shop", "Let's see where they come from! Tap *SHOP*.", "shop"), GuideStep.Do("deals:jar"), GuideStep.Wait("find"),
                Tell("This is the *Gem Jar*. Fill it up and all the gems are *yours*!", "shop:find"),
            } },
            new Guide { Id = "streak", Level = Unlocks.Streak, Ask = "Psst! Visit the *Shop* every day for a *gift*.", Steps = new[]
            {
                Tap("menu:shop", "Tap *SHOP*!", "shop"), GuideStep.Do("deals:streak"), GuideStep.Wait("find"),
                Tell("One gift a day! Come *7 days* in a row for an *Epic chest*.", "shop:find"),
            } },
            new Guide { Id = "bathroom", Level = Unlocks.RoomLevel("bathroom"), Own = "bathroom", Ask = "Uh oh, I'm all *muddy*! Is there a bath?" },
            new Guide { Id = "daily", Level = Unlocks.Daily, Ask = "New *challenges* every day! Want to see?", Found = new[] { "daily" }, Steps = new[]
            {
                Tap("menu:daily", "Tap the *Daily Challenges* button.", "daily"),
                Tell("Finish one, then tap *CLAIM* for *100 coins*!", "daily:row"), Tell("Claim all *6* to open the *daily chest*!", "daily:chest"),
            } },
            new Guide { Id = "gather", Level = Unlocks.Gather, Ask = "Want your friends in one *room*? You can call them!", Steps = new[]
            {
                Tap("menu:home", "Tap *CRIBFLUF* to go in!", "house"), Tap("mapbtn", "Tap the *map*.", "map"), Tell("Tap *GATHER* and pick who comes!", "gather"),
            } },
            Game("hop", "Ready to *hop*? Follow me!", "This is *Squish Hop*! Tap its card."),
            new Guide { Id = "bedroom", Level = Unlocks.RoomLevel("bedroom"), Own = "bedroom", Ask = "*Yaaawn*... I'm sleepy. Is there a bed?" },
            Game("guess", "Someone's stuck under the glass! Can you *guess who*?", "This is *Who's Squished?* Tap its card."),
            new Guide { Id = "blitz", Level = Unlocks.Blitz, Ask = "Think you're fast? Try *Blitz* and beat the clock!", Steps = new[]
            {
                Tap("menu:play", "Tap *PLAY*!", "park"), GuideStep.Do("card:sort"), GuideStep.Wait("card:sort"), Tell("Open a game like this one and pick *BLITZ*!", "park:card"),
            } },
            Game("seesaw", "Shh, sleepy squishies! Keep the seesaw *balanced*.", "This is *Seesaw Snooze*! Tap its card."),
            new Guide { Id = "yard", Level = Unlocks.RoomLevel("backyard"), Ask = "Fresh air! Our own *backyard*! Come see!",
                Steps = Trip("backyard", "backyard", Tell("Your *yard games* are here. Buy a toy in the *Catalog* and its game opens!", "yardbtn")) },
            Game("lift", "Going up! Take everyone to their *floor*.", "This is *Squish Elevator*! Tap its card."),
            Toys(13),
            Game("squeeze", "A wall is coming! Quick, *change shape*!", "This is *Squeeze Through*! Tap its card."),
            Toys(16), Toys(17),
            new Guide { Id = "movie", Level = Unlocks.RoomLevel("movie"), Ask = "Got popcorn? It's *movie night*!",
                Steps = Trip("movie", "Movie Room", Tell("Pick a *movie* and watch it with your squad!")) },
            Toys(23),
            new Guide { Id = "dance", Level = Unlocks.RoomLevel("dance"), Ask = "Hear that music? To the *dance floor*!",
                Steps = Trip("dance", "Dance Club", Tell("Your *club games* are here. Buy one in the *Catalog* to play it!", "clubbtn")) },
            new Guide { Id = "club31", Level = Unlocks.ClubLevel("beat"), Ask = "One more *club game*! Show me your moves.",
                Steps = Trip("dance", "Dance Club", Tap("tab", "Tap the *arrow*.", "drawer"), Tap("catalog", "Open the *Catalog*.", "catalog"), Tell("Find the new *game* and bring it home!")) },
        };

        public static Guide Of(string id) { foreach (var g in All) if (g.Id == id) return g; return null; }
    }
}
