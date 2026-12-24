using System.Collections.Generic;
namespace SquishSquad.Games.Park
{
    // (alloc) a game that does and draws nothing: what the view's own frame costs
    public sealed class NullGame : IParkGame
    {
        public string Id => "null"; public string Title => "Null"; public IList<string> How { get; } = new[] { "x" };
        public int PerLevel => 5; public string Unit => "x"; public IList<ParkTwist> Twists { get; } = new ParkTwist[0];
        public string OverTitle => "x"; public string Inside => "#000"; public IEnumerable<string> Pictures { get { yield break; } }
        public void Demo(ParkRun r) { } public void Begin(ParkRun r) { } public void Step(double dt) { } public void Draw(ParkCanvas c) { }
        public void Down(double x, double y) { } public void Move(double x, double y) { } public void Up(double x, double y) { } public void Key(string k) { }
        public string Hint => null; public string Stats => "";
    }
}
