using System;
using System.Collections.Generic;
namespace SquishSquad.Games.Park
{
    // (alloc) a game wrapped: the bytes its Step and its Draw allocate
    public sealed class Measured : IParkGame
    {
        public readonly IParkGame G; public long StepBytes, DrawBytes; public Measured(IParkGame g) { G = g; }
        public string Id => G.Id; public string Title => G.Title; public IList<string> How => G.How; public int PerLevel => G.PerLevel; public string Unit => G.Unit;
        public IList<ParkTwist> Twists => G.Twists; public string OverTitle => G.OverTitle; public string Inside => G.Inside; public IEnumerable<string> Pictures => G.Pictures;
        public void Demo(ParkRun r) => G.Demo(r); public void Begin(ParkRun r) => G.Begin(r);
        public void Step(double dt) { long a = GC.GetAllocatedBytesForCurrentThread(); G.Step(dt); StepBytes += GC.GetAllocatedBytesForCurrentThread() - a; }
        public static System.Action<bool> Sample; public void Draw(ParkCanvas c) { Sample?.Invoke(true); long a = GC.GetAllocatedBytesForCurrentThread(); G.Draw(c); DrawBytes += GC.GetAllocatedBytesForCurrentThread() - a; Sample?.Invoke(false); }
        public void Down(double x, double y) => G.Down(x, y); public void Move(double x, double y) => G.Move(x, y); public void Up(double x, double y) => G.Up(x, y); public void Key(string k) => G.Key(k);
        public string Hint => G.Hint; public string Stats => G.Stats;
    }
}
