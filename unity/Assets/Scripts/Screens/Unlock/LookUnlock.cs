// "NEW DESIGN UNLOCKED!": the reveal every unlock plays (UnlockView) for a group's HOUSE DESIGN (Common/IslandLook), shown by
// the menu once the player has every character of the group (MenuScreen.CheckLook). USE IT puts it on; LATER sends the card
// into the menu's design button.
namespace SquishSquad.Screens
{
    public static class LookUnlock
    {
        /// <summary>x, y: the design button's middle, screen dp.</summary>
        public static UnlockInfo Info(string id, float x = float.NaN, float y = float.NaN) => new UnlockInfo
        {
            Cards = { new UnlockCard { Name = IslandLook.Name(id) + " House", Poster = UnlockPoster.Whole(IslandLook.Card(id), null, 900, 508) } },
            Title = "NEW DESIGN UNLOCKED!", Because = "You got every " + IslandLook.Name(id) + " character!", Where = "For your house, Game Park and island map",
            Play = "USE IT", TargetX = x, TargetY = y,
        };
    }
}
