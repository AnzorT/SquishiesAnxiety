// One of the Game Park's quick games (ParkGameView runs it): its rules and its drawing, in world units (ParkCanvas).
using System.Collections.Generic;
using SquishSquad.Vector;

namespace SquishSquad.Games.Park
{
    public interface IParkGame
    {
        /// <summary>park.json's id: hug, guess, seesaw, lift, squeeze.</summary>
        string Id { get; }
        string Title { get; }
        /// <summary>The how-to sheet's lines (the level line is added by the view).</summary>
        IList<string> How { get; }
        /// <summary>Successes a level, and what one is called ("hugs").</summary>
        int PerLevel { get; }
        string Unit { get; }
        /// <summary>The twists, by the level they come in at.</summary>
        IList<ParkTwist> Twists { get; }
        /// <summary>The results card's title.</summary>
        string OverTitle { get; }
        /// <summary>The frame's own colour behind the game (seen at its edges while pictures come in).</summary>
        string Inside { get; }
        /// <summary>The pictures it shows (loaded ahead).</summary>
        IEnumerable<string> Pictures { get; }

        /// <summary>The scene behind the how-to sheet (nothing moves on its own).</summary>
        void Demo(ParkRun run);
        /// <summary>A new run (hearts, score and level are the run's).</summary>
        void Begin(ParkRun run);
        /// <summary>The rules, `dt` seconds on (not called while a card is up).</summary>
        void Step(double dt);
        /// <summary>The world this frame (run.Clock moves in every phase: bobbing, blinking).</summary>
        void Draw(ParkCanvas c);
        void Down(double x, double y);
        void Move(double x, double y);
        void Up(double x, double y);
        /// <summary>A key on a computer: "1".."5", "up", "down", "left", "right", "space".</summary>
        void Key(string k);
        /// <summary>The hint along the bottom (null: none).</summary>
        string Hint { get; }
        /// <summary>The results card's line under the score (the run's numbers).</summary>
        string Stats { get; }
    }

    /// <summary>A game whose score is a count of its successes (Hug It Out's hugs, 2026-12-13): the top counter and the
    /// results show "N unit", its coins are its own (CoinsFor), and its levels stop at MaxLevel (the run goes on there).</summary>
    /// <summary>A game whose world is drawn closer in (2026-12-13, Squish Elevator: 10% bigger, the user): View maps its
    /// world units to the yard's; touches go back through it too.</summary>
    /// <summary>A game that says what a level up changes (the LEVEL n card's lines, 2026-12-20, the user: "in each level that we
    /// level up we need to have a text that says what changed"). Without it the card says the game gets faster.</summary>
    public interface IParkLevelNews
    {
        /// <summary>What reaching `level` changes, short lines a child reads (not the twist: its own card says it).</summary>
        IList<string> LevelNews(int level);
    }

    /// <summary>A game whose level bar's size changes with the level (Hug It Out, 2026-12-20, the user: 5 hugs a level,
    /// 7 from level 10, 9 from level 20). Without it, every level is PerLevel.</summary>
    public interface IParkLevelSize
    {
        /// <summary>The successes `level`'s bar needs to reach the next level.</summary>
        int PerLevelAt(int level);
    }

    public interface IParkZoomed
    {
        Affine View { get; }
    }

    /// <summary>A game with its own ending before the results card (Squeeze Through's last bonk, 2026-12-14): how long
    /// it plays once the run's over (ms; the others: 1100).</summary>
    public interface IParkEnding
    {
        double EndMs { get; }
    }

    /// <summary>A game whose top-right pill counts something other than coins, with its icon (2026-12-15, the user: Who's
    /// Squished counts the squishes guessed right, Squish Elevator the friends helped, Seesaw Snooze the friends put to sleep).</summary>
    public interface IParkCounter
    {
        long Counter { get; }
        /// <summary>The icon's name in YardGameArt's counter icons.</summary>
        string CounterIcon { get; }
    }

    public interface IParkCounted
    {
        /// <summary>What the counter counts ("hugs").</summary>
        string CountUnit { get; }
        /// <summary>The coins a run pays for `count`.</summary>
        int CoinsFor(long count);
        /// <summary>The end card (2026-12-23, the user: "very simple to understand"): its big number ("11 hugs"), and what each thing
        /// paid, a line each ("11 hugs × 2", 22), adding up to CoinsFor.</summary>
        string CardCount { get; }
        System.Collections.Generic.List<(string, int)> CardLines();
        /// <summary>The last level (0: no end).</summary>
        int MaxLevel { get; }
    }
}
