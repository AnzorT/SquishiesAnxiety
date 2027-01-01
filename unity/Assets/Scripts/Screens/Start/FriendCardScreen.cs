// FriendCardView on screen, over the menu (App/FriendCards opens it).
using System;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class FriendCardScreen : ScreenViewHost
    {
        string _friend;
        FriendCardView.Page _page;

        public static FriendCardScreen Create(Transform parent, string friend, FriendCardView.Page page, float screenW = 0, float screenH = 0)
        {
            var s = Make<FriendCardScreen>(parent, "Friend's card", screenW, screenH);
            s._friend = friend; s._page = page;
            return s;
        }

        protected override IScreenView Build(float w, float h) => new FriendCardView(_friend, _page, w, h, Clock) { OnClose = Exit };
        protected override void Back() => ((FriendCardView)View).Back();
        protected override double DrawBudgetMs => 8;
    }
}
