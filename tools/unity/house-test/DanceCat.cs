// `dancecat` (2026-12-11): the Dance Club catalog's Games section off Unity (House/HouseShop.cs, House/HouseGames.cs):
// the club's tabs (Games after Electronics), its three machines (Pinball, Dance Arcade, Hockey Table) there and not in
// Electronics, the hockey table's new name and texts, and config/hiddenGames dance (a hidden game's machine is off the
// catalog; the three machines hidden: no Games tab). Other rooms' tabs unchanged. And the club's games (House/HouseClub,
// 2026-12-11): nothing open in a new club; the first DJ decks bought open Drop the Beat, the arcade Dance Machine, the
// table Air Hockey, each with "NEW GAME UNLOCKED!" (GameUnlocked, CLUB GAMES, NEW) once; the detail's line; a hidden
// game opens silently; the locked cards' words.
//   dotnet run -c Release --project tools/unity/house-test -- dancecat
using System;
using System.Collections.Generic;
using System.IO;
using SquishSquad.House;

static class DanceCat
{
    static int _bad;
    static void Check(bool ok, string what) { if (!ok) _bad++; Console.WriteLine((ok ? "  ok  " : "  BAD ") + what); }
    static IDictionary<string, object> M(params (string k, object v)[] kv) { var d = new Dictionary<string, object>(); foreach (var (k, v) in kv) d[k] = v; return d; }

    public static int Run()
    {
        _bad = 0;
        try
        {
            HouseGames.Reset();
            var d = Program.Data();
            var hs = new HouseSave(d);
            hs.Load(null, 30, new List<int> { 1 }, "dance");
            if (hs.Cur != "dance") hs.EnterRoom("dance");
            var sim = new HouseCreatures(hs, new HouseWalk(File.ReadAllText(Path.Combine(Program.Res, "walk.json"))));
            string Ids(List<ShopCard> l) => string.Join(",", l.ConvertAll(c => c.Id));
            string Names(List<ShopCard> l) => string.Join(",", l.ConvertAll(c => c.Name));

            sim.OpenCat();
            var v = sim.Rc();
            var tabs = string.Join(",", v.cats.ConvertAll(c => c.id));
            Check(sim.CRm == "CLB", "the catalog opens on the Dance Club (" + sim.CRm + ")");
            Check(tabs == "Walls,Floor,Ceiling,Furniture,Electronics,Games,All", "the club's tabs: " + tabs);
            Check(v.cats.Find(c => c.id == "Games").label == "Games", "the tab reads Games");

            sim.SetCat("Games"); v = sim.Rc();
            Check(sim.CurCat() == "Games" && Ids(v.cards) == "CLB-031,CLB-051,CLB-071", "Games: the pinball, the dance arcade, the hockey table (" + Ids(v.cards) + ")");
            Check(Names(v.cards) == "Pinball,Dance Arcade,Hockey Table", "their names: " + Names(v.cards));
            Check(v.tierTxt == "Levels 9–21", "the tier line: " + v.tierTxt);

            sim.SetCat("Electronics"); v = sim.Rc();
            var elec = new List<string>(); for (int p = 0; p < v.np; p++) { sim.CPg = p; elec.AddRange(sim.Rc().cards.ConvertAll(c => c.Id)); }
            Check(!elec.Contains("CLB-031") && !elec.Contains("CLB-051") && !elec.Contains("CLB-071"), "none of them in Electronics (" + elec.Count + " cards there)");
            Check(elec.Contains("CLB-091"), "the hologram stage (no game) stays in Electronics");
            Check(sim.RcList("CLB", "All").Exists(r => r.Str("id") == "CLB-071"), "the hockey table is in All");

            // the hockey table: the name, the texts, one mode (the drawing's Air Hockey), the creatures' hockey move
            var row = d.Row("CLB-071");
            Check(row.Str("name") == "LED Glow Air Hockey Table" && d.ShortName(row) == "Hockey Table", "renamed: " + row.Str("name") + " / " + d.ShortName(row));
            var all = File.ReadAllText(Path.Combine(Program.Res, "catalog.json")) + File.ReadAllText(Path.Combine(Program.Res, "shop.json")) + File.ReadAllText(Path.Combine(Program.Res, "edit.json")) + File.ReadAllText(Path.Combine(Program.Res, "house-cat.json"));
            Check(all.IndexOf("Glow Pool", StringComparison.OrdinalIgnoreCase) < 0 && all.IndexOf("billiards felt", StringComparison.OrdinalIgnoreCase) < 0 && all.IndexOf("Billiards & Air", StringComparison.Ordinal) < 0, "no pool / billiards text left for it");
            var modes = row.Arr("modes");
            Check(modes != null && modes.Count == 1 && (string)modes[0] == "Air Hockey", "one mode: Air Hockey");
            var pc = d.Pieces.Obj("R:CLB-071");
            Check(pc != null && pc.Str("n") == "LED Glow Air Hockey Table", "the room's piece has the new name (the creatures' move: hockey, not billiards)");

            // config/hiddenGames dance
            HouseGames.Set(M(("dance", M(("Pinball", false), ("Dance Machine", false), ("Air Hockey", true)))));
            Check(HouseGames.Describe() == "dance:hockey", "switches by full name: " + HouseGames.Describe());
            sim.SetCat("Games"); v = sim.Rc();
            Check(Ids(v.cards) == "CLB-031,CLB-051", "the hockey table hidden: off Games (" + Ids(v.cards) + ")");
            Check(!sim.RcList("CLB", "All").Exists(r => r.Str("id") == "CLB-071"), "and off All");
            HouseGames.Set(M(("club", new List<object> { "pinball", "Dance Machine", "hockey" })));
            Check(HouseGames.ClubMachinesHidden() && !HouseGames.AllHidden("dance"), "\"club\" and a list: the three machines hidden (Drop the Beat not)");
            v = sim.Rc(); tabs = string.Join(",", v.cats.ConvertAll(c => c.id));
            Check(tabs == "Walls,Floor,Ceiling,Furniture,Electronics,All", "all hidden: no Games tab (" + tabs + ")");
            Check(sim.CurCat() != "Games", "the catalog left Games (" + sim.CurCat() + ")");
            HouseGames.Set(M(("dance", M(("Pinball", false), ("Dance Machine", false), ("Air Hockey", false), ("Drop the Beat", false)))));
            v = sim.Rc(); tabs = string.Join(",", v.cats.ConvertAll(c => c.id));
            Check(tabs.Contains("Games") && HouseGames.Describe() == "none", "every switch false: Games is back");

            // the club's games (HouseClub): none open in a new club, each opened by its piece, once, with the reveal
            HouseGames.Reset();
            double coins = 100000; sim.Coins = () => coins; sim.Spend = n => { if (coins < n) return false; coins -= n; return true; };
            var got = new List<GameUnlock>(); var news = new List<string>();
            sim.GameUnlocked = u => got.Add(u); sim.ClubNew = g => news.Add(g);
            Check(!HouseClub.Open(hs, "beat") && !HouseClub.Open(hs, "machine") && !HouseClub.Open(hs, "hockey"), "a new club: no game open");
            Check(HouseClub.NeedText(hs, "beat", 30) == "Buy DJ decks (160 coins)", "the locked card: " + HouseClub.NeedText(hs, "beat", 30));
            Check(HouseClub.NeedText(hs, "hockey", 10) == "Buy the Air Hockey Table at level 21", "too low a level: " + HouseClub.NeedText(hs, "hockey", 10));
            sim.OpenDet("CLB-058"); Check(sim.Rd().Own == "Buy it to unlock Drop the Beat!", "the decks' detail: " + sim.Rd().Own);
            sim.OpenDet("CLB-003"); Check(sim.Rd().Own == "" || !sim.Rd().Own.Contains("unlock"), "another piece's detail says nothing of games");
            Check(sim.BuyR("CLB-018") && got.Count == 1 && got[0].Room == "dance" && string.Join(",", got[0].Games) == "beat" && got[0].Button == "CLUB GAMES", "the first decks: Drop the Beat unlocked in CLUB GAMES");
            Check(got.Count == 1 && got[0].Item == hs.D.ShortName(hs.D.Row("CLB-018")) && news.Count == 1 && news[0] == "beat", "named for the decks bought (" + (got.Count > 0 ? got[0].Item : "") + "), NEW on it");
            sim.OpenDet("CLB-018"); Check(sim.Rd().Own == "Yours! Play Drop the Beat in CLUB GAMES", "owned: " + sim.Rd().Own);
            Check(sim.BuyR("CLB-038") && got.Count == 1, "more decks: no second reveal");
            Check(sim.BuyR("CLB-051") && got.Count == 2 && string.Join(",", got[1].Games) == "machine" && HouseClub.Open(hs, "machine"), "the arcade: Dance Machine");
            var info = HouseUnlocks.Info(got[1], g => new SquishSquad.Screens.UnlockPoster());
            Check(info != null && info.Cards[0].Name == "Dance Machine" && info.Where == "Play it in CLUB GAMES", "the reveal's words: " + info?.Cards[0].Name + " / " + info?.Where);
            HouseGames.Set(M(("dance", M(("Air Hockey", true)))));
            Check(!sim.RcList("CLB", "All").Exists(r => r.Str("id") == "CLB-071"), "Air Hockey hidden: its table isn't in the catalog");
            sim.OpenDet("CLB-071"); Check(sim.Rd().Own == "", "nor does its detail speak of it (" + sim.Rd().Own + ")");
            HouseGames.Set(M(("dance", M(("Drop the Beat", true)))));
            Check(sim.BuyR("CLB-071") && got.Count == 3 && string.Join(",", got[2].Games) == "hockey", "the table: Air Hockey");
            Check(HouseUnlocks.RoomOf("hockey") == "dance" && HouseUnlocks.NameOf("beat") == "Drop the Beat", "rooms and names");
            Check(string.Join(",", HouseClub.NewList("hockey,x,beat,hockey")) == "hockey,beat", "the NEW marks kept: known games once each");
            HouseGames.Reset();

            // other rooms unchanged
            hs.EnterRoom("living"); sim.OpenCat(); v = sim.Rc(); tabs = string.Join(",", v.cats.ConvertAll(c => c.id));
            Check(tabs == "Walls,Floor,Ceiling,Furniture,Electronics,All", "the living room: no Games tab (" + tabs + ")");
        }
        finally { HouseGames.Reset(); }
        Console.WriteLine(_bad == 0 ? "dancecat: all ok" : $"dancecat: {_bad} failed");
        return _bad;
    }
}
