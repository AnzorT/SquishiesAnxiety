// The Game Park's quick games by their park.json id (2026-12-12).
using System;

namespace SquishSquad.Games.Park
{
    public static class ParkGames
    {
        public static readonly string[] Ids = { "hug", "guess", "seesaw", "lift", "squeeze" };
        public static bool Has(string id) => Array.IndexOf(Ids, id) >= 0;
        public static IParkGame Make(string id) => id switch
        {
            "hug" => new HugGame(),
            "guess" => new GuessGame(),
            "seesaw" => new SeesawGame(),
            "lift" => new LiftGame(),
            "squeeze" => new SqueezeGame(),
            _ => null,
        };
    }
}
