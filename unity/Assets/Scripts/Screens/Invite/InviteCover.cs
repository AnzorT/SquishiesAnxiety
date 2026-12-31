// Invite friends' loading cover: the screen's own wood, with nothing on it, while its pictures are drawn a few a frame
// (ScreenViewHost.MakeCover, OPTIMIZATION.md "Opening work goes behind a cover"); then it fades off them.
using System;
using System.Collections.Generic;
using SquishSquad.Ui.Screens;

namespace SquishSquad.Screens
{
    public sealed class InviteCover : ILoadingCover
    {
        const double FadeMs = 180;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(1);
        readonly ScreenPiece _wood;
        double _doneAt = -1;

        public InviteCover(float w, float h) { _wood = Kit.Piece("invite-wood", Kit.WoodBg(w, h), w, h, 0, 0, 1, null, 0); _list.Add(_wood); }

        public void Progress(double done, double ms) { if (done >= 1 && _doneAt < 0) _doneAt = ms; }
        public List<ScreenPiece> Pieces(double ms) { _wood.Opacity = _doneAt < 0 ? 1 : (float)Math.Max(0, 1 - (ms - _doneAt) / FadeMs); return _list; }
        public bool Over(double ms) => _doneAt >= 0 && ms - _doneAt >= FadeMs;
    }
}
