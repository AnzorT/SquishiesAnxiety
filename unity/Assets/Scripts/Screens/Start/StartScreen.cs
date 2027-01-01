// The start of the game on screen (StartView; App/AppFlow opens it instead of the log in there was): typing the nickname through
// the phone's keyboard (App/TextEntry), Android's back a question back.
using System;
using System.Threading.Tasks;
using SquishSquad.App;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class StartScreen : ScreenViewHost
    {
        bool _birthdayOnly;
        Func<string, string, string, Task<string>> _begin;
        Func<Task<string>> _find;
        Action _done;
        readonly TextEntry _entry = new TextEntry();

        public static StartScreen Create(Transform parent, bool birthdayOnly, Func<string, string, string, Task<string>> begin, Func<Task<string>> find, Action done, float screenW = 0, float screenH = 0)
        {
            var s = Make<StartScreen>(parent, "Start of the game", screenW, screenH);
            s._birthdayOnly = birthdayOnly; s._begin = begin; s._find = find; s._done = done;
            return s;
        }

        /// <summary>It waits for an answer.</summary>
        public bool Busy => V != null && V.Busy;
        StartView V => (StartView)View;

        protected override IScreenView Build(float w, float h) => new StartView(_birthdayOnly, w, h, Clock) { OnBegin = _begin, OnFind = _find, OnDone = _done };

        protected override void Frame()
        {
            var v = V;
            if (v.Focused != null)
            {
                if (_entry.Field != v.Focused) _entry.Focus(v.Focused, v.TextOf(v.Focused), TextEntry.Kind.Text, Backend.Names.Max, "Your nickname");
                var was = v.TextOf(v.Focused);
                var t = _entry.Poll(was);
                if (t != was) v.SetText(v.Focused, t);
                if (_entry.Field == null) v.Blur();
                v.CaretOn = _entry.CaretOn;
            }
            else if (_entry.Field != null) _entry.Blur();
        }

        protected override bool Covered => _entry.Covered;
        protected override void Back() => V.Back();
        protected override bool TakesTouches => !AppFlow.InDevPanel(ScreenHost.Read().Dp);

        /// <summary>Its pictures drawn a few a frame, the house first (new ones hidden till drawn).</summary>
        protected override double DrawBudgetMs => 8;

        // (the friends' stills are kept for the intro and the menu; the house picture is the start-up screens')
        protected override void Gone() => _entry.Blur();
    }
}
