// A chest opening on its own (the treasure vault, then the smash): for a chest another screen got from the server (the
// Level Pass's chest prize, a bundle, the daily gift's chest):
//   var c = ChestScreen.Create(parent, new List<IDictionary<string, object>> { result.chest }, profile);
//   c.OnCollected = r => ...toast...; c.OnExit = () => Destroy(c.gameObject);
// or for a move still on its way: ChestScreen.Create(parent, group, size, task, profile).
// The gem jar broken (its gems granted already): ChestScreen.CreateJar(parent, gems, grant, profile): the crystal cave, the
// glass jar smashed, +N gems. GemJarLab opens one over the menu at start for measuring (PerfLab gemjar=N).
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class ChestScreen : ScreenViewHost
    {
        ChestRequest _req;
        IDictionary<string, object> _profile;
        public Action<IDictionary<string, object>> OnCollected;

        /// <summary>Chests the server has rolled (squad results: { group, size, final, id, … }), opened one after the other.</summary>
        public static ChestScreen Create(Transform parent, List<IDictionary<string, object>> rolled, IDictionary<string, object> profile, float screenW = 0, float screenH = 0)
        {
            var s = Make<ChestScreen>(parent, "Chest", screenW, screenH);
            s._req = new ChestRequest { Group = Prof.Str(rolled[0]["group"]), Size = Prof.Str(rolled[0]["size"]), Rolled = rolled };
            s._profile = profile;
            return s;
        }

        /// <summary>A chest whose move is on its way: the smash comes up on `group` / `size` at once.</summary>
        public static ChestScreen Create(Transform parent, string group, string size, Task<IDictionary<string, object>> result, IDictionary<string, object> profile, float screenW = 0, float screenH = 0)
        {
            var s = Make<ChestScreen>(parent, "Chest", screenW, screenH);
            s._req = new ChestRequest { Group = group, Size = size, Result = result };
            s._profile = profile;
            return s;
        }

        /// <summary>The gem jar broken: `gems` the server granted, `grant` its answer (OnCollected gets it; null: one made up).</summary>
        public static ChestScreen CreateJar(Transform parent, double gems, IDictionary<string, object> grant, IDictionary<string, object> profile, float screenW = 0, float screenH = 0)
        {
            var s = Make<ChestScreen>(parent, "GemJar", screenW, screenH);
            s._req = new ChestRequest { Group = "jar", Size = "common", JarGems = gems, Grant = grant };
            s._profile = profile;
            return s;
        }

        /// <summary>A gem pack broken open (`group` "gemhandful" ... "gemmountain"): as CreateJar.</summary>
        public static ChestScreen CreatePack(Transform parent, string group, string name, double gems, IDictionary<string, object> grant, IDictionary<string, object> profile, float screenW = 0, float screenH = 0)
        {
            var s = Make<ChestScreen>(parent, "GemPack", screenW, screenH);
            s._req = new ChestRequest { Group = group, Size = "common", PackName = name, JarGems = gems, Grant = grant };
            s._profile = profile;
            return s;
        }

        protected override IScreenView Build(float w, float h)
        {
            var o = new ChestOpening(_req, w, h, Clock, ShopScreen.BuddyKey(_profile))
            {
                OnCollected = r => OnCollected?.Invoke(r),
                OnDone = Exit,
            };
            return o;
        }

        // (Android's back doesn't leave a chest half open, as the app's smash)
        protected override void Back() { }
    }

    /// <summary>PerfLab gempack=1..6: a gem pack's opening the same way (2026-12-26), coinpack=1..3 a coin pack's (2026-12-27). PerfLab gemjar=N (App/PerfLog.cs): the gem jar's opening over the menu at start, N gems, nothing sent to
    /// the server: the crystal cave, the jar to smash, the reveal, COLLECT back to the menu. For measuring it on the phone
    /// without buying a jar (tools/unity/perf/lab.sh). It waits for the menu to be up with nothing over it (the intro, the
    /// daily spin and streak are done), then opens it as the menu opens its screens (MenuScreen's BeforeGame / _game /
    /// CloseScreen, reached by name: this lab hook stays out of the menu's code).</summary>
    public sealed class GemJarLab : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (App.PerfLab.GemJar <= 0 && App.PerfLab.GemPack <= 0 && App.PerfLab.CoinPack <= 0) return;
            var go = new GameObject("GemJarLab");
            DontDestroyOnLoad(go);
            go.AddComponent<GemJarLab>();
        }

        float _quietSince = -1;
        bool _opened;

        void Update()
        {
            if (_opened) return;
            var menu = Menu.MenuScreen.Instance;
            // (the menu idle, its daily screens done, for a second)
            if (menu == null || !menu.LabIdle) { _quietSince = -1; return; }
            if (_quietSince < 0) { _quietSince = Time.unscaledTime; return; }
            if (Time.unscaledTime - _quietSince < 1f) return;
            _opened = true;
            Open(menu);
            enabled = false;
        }

        static void Open(Menu.MenuScreen menu)
        {
            var p = Menu.CharactersPageLink.Get();
            double n = App.PerfLab.GemJar;
            // (gempack=1..6: that pack, cheapest first)
            var packs = new[] { ("gemhandful", "Handful", 80.0), ("gempouch", "Pouch", 500), ("gembag", "Bag", 1300), ("gemtreasure", "Treasure", 3000), ("gemvault", "Vault", 8000), ("gemmountain", "Mountain", 18000), ("coinpot", "Pot of Gold", 500), ("coinbarrel", "Pirate Barrel", 2250), ("coinvault", "Gold Vault", 6250) };
            int k = App.PerfLab.CoinPack > 0 ? 6 + App.PerfLab.CoinPack : App.PerfLab.GemPack;
            string what = k > 6 ? "coins" : "gems";
            if (k > 0) n = packs[k - 1].Item3;
            var grant = new Dictionary<string, object> { ["granted"] = what, [what] = n, ["offer"] = "lab" };
            // (MenuScreen.OpenLab: opened and closed as the menu's other screens; no reflection, IL2CPP-safe)
            menu.OpenLab(parent =>
            {
                var s = k > 0 ? ChestScreen.CreatePack(parent, packs[k - 1].Item1, packs[k - 1].Item2, n, grant, p?.Profile ?? new Dictionary<string, object>()) : ChestScreen.CreateJar(parent, n, grant, p?.Profile ?? new Dictionary<string, object>());
                s.OnCollected = r => Debug.Log($"[GemJarLab] collected +{n} {what} (nothing sent)");
                return s;
            });
            Debug.Log($"[GemJarLab] {(k > 0 ? packs[k - 1].Item2 : "gem jar")} opened: {n} {what}");
        }
    }
}
