// Squish Hop's cards over the game (src/hop/Cards.js), built from the shared card pieces (SquishSquad.Ui.Cards):
//   Result  the win: the title pops, the stars pop in one by one (STEP 480 ms apart), the coins count up, the XP bar
//           fills, LEVEL n!, "LEVEL n+1 UNLOCKED · ROOM" (or NEXT: ...) pops, the buttons slide in
//   Rescue  stuck, before STUCK! (the user, 2026-12-12: a rescue offer before the fail card): Blitz's save card
//           (Squishdoku's SdBlitzCards): SAVE IT once with an ad, SAVE FOR gems (each save twice the last), NO THANKS
//   Stuck   nowhere left to hop: the title and the hopper's sad body pop, it rocks; RETRY
//   Gate    NEXT held at a room's star gate (Games/Shared/StarGate): the stars still wanted; LEVELS / OK
//   Pause   RESUME / QUIT
//   Hint    the hint costs an ad (free with Remove Ads) and one star
// Every delay is the app's. (How to play, a twist's intro and Blitz's instructions: HopHowTo.)
using System;
using System.Collections.Generic;
using SquishSquad.Games.Shared;
using SquishSquad.Games.Squishdoku;
using SquishSquad.Ui;
using SquishSquad.Ui.Blitz;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

namespace SquishSquad.Games.Hop
{
    public static class HopCards
    {
        public static readonly string[] RESULT_TITLES = { "CLEARED!", "NICE HOPPING!", "PERFECT HOPS!" };

        static readonly TextStyle Body = CardArt.Style(CardArt.Heavy, 14, CardArt.INK);
        static readonly TextStyle Cost = CardArt.Style(CardArt.Display, 13, "#e01e4a");

        static CardButton Wide(string kind, string label, float size, Action a, bool disabled = false) =>
            new CardButton(new CardArt.ButtonLook(kind, label, size, 18, 12) { Disabled = disabled }, a);

        /// <summary>What the result shows (Game.js win()).</summary>
        public sealed class Result
        {
            public int Stars, Hops, Left;
            public double Coins, Xp;
            public XpLevel? Before;
            public XpLevel After;
            public int LevelUps;
            public bool Hinted, Unlocked;
        }

        /// <summary>The win (the shared card, src/hop/Cards.js RESULT_TITLES). `last`: level 100, no NEXT; `keys`:
        /// its three characters (Trio.js trioOf).</summary>
        public static Card ResultCard(float screenW, float screenH, Result res, bool last, Action onNext, Action onReplay, Action onHub, string[] keys = null) =>
            GameCards.ResultCard(screenW, screenH, new GameCards.Result { Stars = res.Stars, Coins = res.Coins, Xp = res.Xp, Before = res.Before, After = res.After, LevelUps = res.LevelUps },
                RESULT_TITLES, last, onHub, onReplay, onNext, keys: keys);

        /// <summary>Nowhere left to hop: the shared fail card (GameCards.FailCard: `who`, the hopper, whole and sad, its live
        /// rig over the cut-out once drawn; or null). `shut`: the ★ is next to it but still shut. RETRY only (no UNDO since
        /// 2026-11-17, the user).</summary>
        public static Card StuckCard(float screenW, float screenH, HopSquishy who, bool shut, Action onRetry) =>
            GameCards.FailCard(screenW, screenH, "STUCK!", 32, "gold", who?.Picture,
                shut ? "The ★ stays shut until every other cushion is cleared, and there is nowhere else to hop." : "There is nowhere left to hop.", null, null, onRetry);

        /// <summary>The shared pause card: RESUME / QUIT.</summary>
        public static Card PauseCard(float screenW, float screenH, Action onResume, Action onQuit) => GameCards.PauseCard(screenW, screenH, onResume, onQuit);

        /// <summary>A hint costs an ad (free with Remove Ads) and one star off this level; asked the first time in a level.</summary>
        public static Card HintCard(float screenW, float screenH, bool adReady, bool adsFree, Action onWatch, Action onClose)
        {
            var c = new Card(screenW, screenH);
            c.Left.Add(new TitleItem(new CardArt.Title("NEED A HINT?", 28, "gold")));
            c.Left.Add(new TextItem(adsFree ? "We'll show you the next hop." : "Watch a short ad and we'll show you the next hop.", Body, 6));
            c.Left.Add(new TextItem("This level gives one star less", Cost));
            var watch = new CardButton(new CardArt.ButtonLook("gold", adsFree ? "SHOW ME" : adReady ? "▶ WATCH AD" : "LOADING AD…", 17, 18, 12) { Disabled = !adsFree && !adReady }, onWatch);
            c.Right.Add(new ButtonsItem(true, watch, Wide("white", "NO THANKS", 15, onClose)));
            return c;
        }

        /// <summary>The rescue offer before STUCK! (the user, 2026-12-12; GAMES.md: "the same as Blitz's save"): Blitz's
        /// save card with NO THANKS for END RUN. `s.Why`: why it's stuck.</summary>
        public static BroadCard RescueCard(float screenW, float screenH, SdBlitzCards.SaveState s, Action onAd, Action onGems, Action onNo)
        {
            var c = new BroadCard(screenW, screenH) { Tint = BlitzCards.Tint, RetriggerOnHide = true };
            c.Add(new TitleItem(new CardArt.Title("OOPS!", 34, "pink")) { Pop = new PopIn(40) });
            if (s.Why != null) c.Add(new TextItem(s.Why, BlitzCards.SmallText));
            c.Add(new TextItem($"Save level {s.Board} and keep hopping?", BlitzCards.Body, 6));
            c.Add(new TextItem("The hops that left cushions you can't clear are taken back.", BlitzCards.SmallText));
            c.Add(new ButtonRowItem(10, 10, true, RescueRow(s, onAd, onGems, onNo)));
            return c;
        }

        /// <summary>The rescue card's row for `s`: Blitz's (SAVE IT / SAVE FOR gems) with NO THANKS last.</summary>
        public static RowButton[] RescueRow(SdBlitzCards.SaveState s, Action onAd, Action onGems, Action onNo)
        {
            var row = SdBlitzCards.SaveRow(s, onAd, onGems, onNo);
            row[row.Length - 1] = new RowButton { Flex = true, MaxW = 220, Button = new CardButton(new CardArt.ButtonLook("white", "NO THANKS", 15, 8, 11) { Disabled = s.Saving }, onNo) };
            return row;
        }

        /// <summary>The next room waits for stars (Games/Shared/StarGate, the user, 2026-12-12: the stars "a required field
        /// in order to progress to the next room"): how many more, LEVELS (to the map, to win more) and OK.
        /// `onLevels` null: OK only (on the map).</summary>
        public static Card GateCard(float screenW, float screenH, int need, int have, Action onLevels, Action onOk)
        {
            var c = new Card(screenW, screenH) { RetriggerOnHide = true };
            c.Left.Add(new TitleItem(new CardArt.Title("NEXT ROOM", 28, "gold")) { Pop = new PopIn(40) });
            c.Left.Add(new TextItem(StarGate.Message(need, have), Body, 6));
            c.Left.Add(new TextItem("Win levels again with fewer RETRYs for more ★", Cost));
            var buttons = new List<CardButton>();
            if (onLevels != null) buttons.Add(Wide("gold", "LEVELS", 17, onLevels));
            buttons.Add(Wide(onLevels != null ? "white" : "gold", "OK", 17, onOk));
            c.Right.Add(new ButtonsItem(true, buttons.ToArray()));
            return c;
        }
    }
}
