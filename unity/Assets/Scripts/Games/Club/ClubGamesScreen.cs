// The Dance Club's games page in Unity (2026-12-11; ClubGamesView.cs: the page, pure C#): opened from the club's CLUB
// GAMES button (House/View/HouseScreen OpenClub), a screen of its own over MY HOUSE with its own camera (the house's
// switched off under it, as under the bathroom's and the bedroom's games). An open card's PLAY hands the game to the
// house (OnPlay), which closes this and opens the game's own screen (Games/Club/Beat, Machine, Hockey); back from the
// game, the house opens this again.
//   var s = ClubGamesScreen.Create(parent, cards);  s.OnPlay = ...; s.OnExit = ...;
using System;
using System.Collections.Generic;
using SquishSquad.App;
using SquishSquad.Screens;
using UnityEngine;

namespace SquishSquad.Games.Club
{
    public sealed class ClubGamesScreen : ScreenViewHost
    {
        public const float Off = 52000;   // (its world: apart from the house's, the menu's, the other games' and the reveals')
        GameObject _holder;
        ClubGamesView _view;
        List<ClubCard> _cards;

        public Action<string> OnPlay;
        public Action OnExit;

        public static ClubGamesScreen Create(Transform parent, List<ClubCard> cards)
        {
            float w = Screen.width, h = Screen.height;
            var holder = new GameObject("club games");
            holder.transform.SetParent(parent, false);
            holder.transform.localPosition = new Vector3(Off, 0, 0);
            var camGo = new GameObject("club games camera");
            camGo.transform.SetParent(holder.transform, false);
            camGo.transform.localPosition = new Vector3(w / 2f, -h / 2f, -5f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = h / 2f; cam.depth = 20;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(0x5a, 0x34, 0x1c, 0xff);   // (the wood's)
            cam.nearClipPlane = -10; cam.farClipPlane = 10;
            cam.allowHDR = false; cam.allowMSAA = false;   // (OPTIMIZATION.md: no float or multisampled screen)
            var s = Make<ClubGamesScreen>(holder.transform, "club games screen", w, h);
            s._holder = holder; s._cards = cards;
            // (the posters decoded off the main thread now)
            if (Application.isPlaying && cards != null)
            {
                var pics = new List<string>();
                foreach (var c in cards) pics.Add(ClubGamesView.PictureOf(c));
                ScreenHost.DecodeAhead(pics);
            }
            return s;
        }

        protected override IScreenView Build(float wDp, float hDp)
        {
            _view = new ClubGamesView(wDp, hDp, _cards, () => Clock.Now)
            {
                OnBack = () => OnExit?.Invoke(),
                OnPlay = g => OnPlay?.Invoke(g),
                Sound = render => SquishSquad.Audio.Snd.Synth(render),
            };
            return _view;
        }

        protected override void Back() => _view?.Back();

        // (only the poster cards (Resources/Posters/club-*: 1508 x 946 each): the game opened from here loads its own Club/<Game>/ pictures in the same frame)
        void OnDisable() { if (_cards != null) foreach (var c in _cards) { var p = ClubGamesView.PictureOf(c); if (p != null) ScreenHost.ForgetPictures(p); } }

        /// <summary>Removes the screen and its camera (the host calls it from OnExit / OnPlay).</summary>
        public void Close() { if (_holder != null) Destroy(_holder); }
    }
}
