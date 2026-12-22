// GATHER THE SQUAD in Unity (HouseGatherView.cs: the page, pure C#): opened from the house map's GATHER button
// (HouseScreen.OpenGather), a screen of its own over MY HOUSE with its own camera, the house's off and its squad held
// still under it, as Shh! Sleepover's (Games/Sleep/SleepScreen).
using System;
using System.Collections.Generic;
using SquishSquad.App;
using SquishSquad.Screens;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.House.View
{
    public sealed class HouseGatherScreen : ScreenViewHost
    {
        const float Off = 36000;   // (its world, apart from the house's, the feeding game's and the sleepover's)
        IList<string> _keys; IList<HouseGatherView.Place> _places; string _to;
        GameObject _holder;
        HouseGatherView _view;

        public Func<string, string> NameOf, RoomOf;
        public Func<IList<string>, string, string> Send, MoveOut;

        public static HouseGatherScreen Create(Transform parent, IList<string> keys, IList<HouseGatherView.Place> places, string to)
        {
            float w = Screen.width, h = Screen.height;
            var holder = new GameObject("gather");
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = new Vector3(Off, 0, 0);
            var camGo = new GameObject("gather camera");
            camGo.transform.SetParent(holder.transform, false);
            camGo.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = h / 2f; cam.depth = 20;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(0xc2, 0x7c, 0x40, 0xff);
            cam.nearClipPlane = -10; cam.farClipPlane = 10;
            cam.allowHDR = false; cam.allowMSAA = false;
            var s = Make<HouseGatherScreen>(holder.transform, "gather screen", w, h);
            s._holder = holder; s._keys = keys; s._places = places; s._to = to;
            return s;
        }

        protected override IScreenView Build(float wDp, float hDp)
        {
            var aspect = new Dictionary<string, float>();
            var stills = SquishSquad.Menu.LevelPassPage.Roster?.stills;
            if (stills != null) foreach (var q in stills) if (q.still?.size != null && q.still.size.Length == 2 && q.still.size[1] > 0) aspect[q.key] = q.still.size[0] / (float)q.still.size[1];
            _view = new HouseGatherView(wDp, hDp, _keys, _places, _to, () => Clock.Now)
            {
                OnBack = Exit, NameOf = NameOf, RoomOf = RoomOf, Send = Send, MoveOut = MoveOut, Max = HouseSave.MaxSquad,
                AspectOf = k => aspect.TryGetValue(k, out var a) ? a : 1,
                Sound = render => SquishSquad.Audio.Snd.Synth(render),
                Haptic = SquishSquad.Audio.Snd.Haptic,
            };
            return _view;
        }

        void OnDisable()
        {
            // (its pictures freed with it, OPTIMIZATION.md: up to 118 stills of ~0.4 MB)
            ScreenHost.ForgetPictures("Characters/still/");
            ScreenHost.ForgetPictures("Yard/page/bg");
        }

        /// <summary>Removes the screen and its camera (the host calls it from OnExit).</summary>
        public void Close() { if (_holder != null) Destroy(_holder); }
    }
}
