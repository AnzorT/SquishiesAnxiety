// Squish Hop's whole screen in Unity (src/screens/HopScreen.js): the level map (the shared LevelMap, a band per Crib
// room) and a level (HopGame) sliding in over it; the "?" orb and the first visit open HOW TO PLAY. See
// Games/Shared/GameScreenHost.cs. The record is HopGame.Profile (in memory until Firebase).
//   var s = HopScreen.Create(parent); s.OnExit = ...;
using System;
using System.Collections.Generic;
using SquishSquad.Games.Shared;
using UnityEngine;

namespace SquishSquad.Games.Hop
{
    public sealed class HopScreen : GameScreenHost
    {
        public static HopScreen Create(Transform parent, float screenW = 0, float screenH = 0) => Make<HopScreen>(parent, "Squish Hop", screenW, screenH);

        /// <summary>The level last played (for the menu to remember).</summary>
        public Action<int> OnLevel;

        protected override IDictionary<string, object> Profile => HopGame.Profile;
        protected override GameDef MakeDef(IDictionary<string, object> profile)
        {
            HopGame.Hooks();
            var def = new HopDef(profile);
            // a tap on a level held at a star gate (2026-12-12): the gate card over the map
            def.Gated = (need, have) =>
            {
                SquishSquad.Ui.Cards.Card c = null;
                c = HopCards.GateCard(Screen.W, Screen.H, need, have, null, () => c.Hide());
                Screen.Cards.Add(c);
                c.Show();
            };
            return def;
        }

        protected override MonoBehaviour MakeLevel(Transform parent, int lv, string theme, Action onExit)
        {
            var g = HopGame.Create(parent, lv, ScreenW, ScreenH);
            g.OnExit = () => { if (g.Level != null) OnLevel?.Invoke(g.Level.Lv); onExit(); };
            if (Application.isPlaying && SquishSquad.App.PerfLab.StagedOpen) g.InitStaged(); else g.Init(Time.unscaledTimeAsDouble * 1000);
            return g;
        }
    }
}
