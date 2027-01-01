// Invite friends' loading cover: the screen's own lawn (a picture, nothing drawn) with nothing on it, while the party's
// pictures are drawn a few a frame (ScreenViewHost.MakeCover, OPTIMIZATION.md "Opening work goes behind a cover"); then
// it fades off them.
using System;
using System.Collections.Generic;
using SquishSquad.Ui.Screens;

namespace SquishSquad.Screens
{
    public sealed class InviteCover : ILoadingCover
    {
        const double FadeMs = 180;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(1);
        readonly ScreenPiece _lawn;
        double _doneAt = -1;

        public InviteCover(InviteView view)
        {
            var p = view.Lawn();
            _lawn = new ScreenPiece { Id = "invite-cover", Picture = p.Picture, W = p.W, H = p.H, Margin = 0, Transform = p.Transform };
            _list.Add(_lawn);
        }

        public void Progress(double done, double ms) { if (done >= 1 && _doneAt < 0) _doneAt = ms; }
        public List<ScreenPiece> Pieces(double ms) { _lawn.Opacity = _doneAt < 0 ? 1 : (float)Math.Max(0, 1 - (ms - _doneAt) / FadeMs); return _list; }
        public bool Over(double ms) => _doneAt >= 0 && ms - _doneAt >= FadeMs;
    }
}
