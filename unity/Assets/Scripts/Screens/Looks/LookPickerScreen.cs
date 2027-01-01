// HOUSE DESIGN in Unity (LookPickerView on screen), over the menu, which stands still under its dim: a design picked is saved
// (OnPick: MenuScreen) and the menu paints its house (StepLook); the screen goes once Painted says it has.
using System;
using System.Collections.Generic;
using SquishSquad.App;
using SquishSquad.Backend;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class LookPickerScreen : ScreenViewHost
    {
        public Action<string> OnPick, OnTry;
        public Func<bool> Painted;
        IDictionary<string, object> _profile;
        readonly List<string> _pictures = new List<string>();

        public static LookPickerScreen Create(Transform parent, IDictionary<string, object> profile)
        {
            var s = Make<LookPickerScreen>(parent, "House design", 0, 0);
            s._profile = profile;
            s._pictures.Add(IslandLook.Card(null));
            foreach (var id in IslandLook.Ids) s._pictures.Add(IslandLook.Card(id));
            if (Application.isPlaying) ScreenHost.DecodeAhead(s._pictures);   // (off the main thread, as it comes in)
            return s;
        }

        protected override IScreenView Build(float w, float h)
        {
            Host.BaseOrder = 200;   // (over the menu's own pieces, its HUD's 30 .. 60)
            return new LookPickerView(_profile, IslandLook.Current, w, h, Clock)
            {
                OnClose = Exit, OnPick = id => OnPick?.Invoke(id), OnLocked = id => OnTry?.Invoke(id), Painted = () => Painted == null || Painted(),
            };
        }

        protected override void Back() => ((LookPickerView)View).Close();
        protected override void Gone() { foreach (var p in _pictures) ScreenHost.ForgetPictures(p); }
    }
}
