// Achievements in Unity (AchievementsView on screen): the menu's trophy opens it, its back orb (or Android's back)
// calls OnExit. It follows the profile while open (a badge done meanwhile turns gold), and the device's own counters
// (Achieve: the house, the feeding, the sleepover, the yard games).
//   var s = AchievementsScreen.Create(parent, profile, fb?.Data.Feed); s.OnExit = () => Destroy(s.gameObject);
using System.Collections.Generic;
using SquishSquad.Backend;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class AchievementsScreen : ScreenViewHost
    {
        IDictionary<string, object> _profile;
        IList<Creature> _creatures;

        /// <summary>`creatures`: the catalog the app counts (null: the roster without what isn't out yet); `feed`: the
        /// profile to follow, if any.</summary>
        public static AchievementsScreen Create(Transform parent, IDictionary<string, object> profile, IProfileFeed feed = null, IList<Creature> creatures = null, float screenW = 0, float screenH = 0)
        {
            var s = Make<AchievementsScreen>(parent, "Achievements", screenW, screenH);
            s._profile = profile; s._creatures = creatures;
            s.Follow(feed);
            return s;
        }

        protected override IScreenView Build(float w, float h) => new AchievementsView(_creatures, _profile, w, h, Clock, Achieve.Local()) { OnBack = Exit };

        protected override void ProfileChanged(IDictionary<string, object> profile)
        {
            _profile = profile;
            Rebuild();
        }

        // the app recomputes the list (the carousel keeps its place)
        void Rebuild()
        {
            if (!(View is AchievementsView v)) return;
            int index = v.Index;
            // (the old view's loops stopped: they ran on, unseen, for as long as the screen was up; 2026-11-29)
            v.Stop();
            View = new AchievementsView(_creatures, _profile, Wdp, Hdp, Clock, Achieve.Local(), index) { OnBack = Exit };
        }

        bool _dirty;
        void OnEnable() => Achieve.Changed += Mark;
        void OnDisable() => Achieve.Changed -= Mark;
        void Mark() => _dirty = true;
        void LateUpdate()
        {
            if (!_dirty) return;
            _dirty = false;
            Rebuild();
        }
    }
}
