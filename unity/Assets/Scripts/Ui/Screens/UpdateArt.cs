// The "Update needed" pop-up (Backend/AppVersion.cs: this app is older than config/version's `latest`), drawn as the
// verify screen is (VerifyArt): the start-up screens' house backdrop, Mittens and the logo, and a wood card: a download
// icon and "Update needed" in gold lettering, the X at its corner, the versions, and the gold CLOSE APP button. The X
// and the button both close the app (App/UpdateView.cs): there is nothing else to do with an old version.
using System;
using System.Collections.Generic;
using Facebook.Yoga;
using SquishSquad.Vector;

namespace SquishSquad.Ui.Screens
{
    public sealed class UpdateUi
    {
        public string Pressed;          // "close" / "x" while held
        public double GlintMs;          // the button's light sweeping across
        public bool CreatureShown;
    }

    public sealed class UpdateArt
    {
        const string ICON = "M12 3.5v11 M7 10l5 5 5-5 M4.5 19.5h15";
        const string X = "M7 7l10 10 M17 7L7 17";
        const float XSize = 40;
        static readonly Shadow[] SoftInk = { new Shadow("rgba(80,40,12,0.75)", 0, 1, 0) };
        static readonly TextStyle TextSt = new TextStyle { Font = AuthArt.Heavy, Size = 14.5f, LineHeight = 20, Color = AuthArt.CREAM, Shadows = SoftInk };
        static readonly TextStyle VerSt = new TextStyle { Font = AuthArt.Black, Size = 14.5f, LineHeight = 20, Color = AuthArt.GOLD_TXT, Shadows = SoftInk };
        public const string Title = "Update needed";
        const string Label = "CLOSE APP";   // (an en space: the thick outline closes up a plain one)

        public readonly float W, H;
        readonly AuthSizes Z;
        public UpdateArt(float w, float h) { W = w; H = h; Z = AuthSizes.For(w, h); }
        float TitleSize => Z.H < 376 ? 21 : 23;

        public static TextFlow Body(string current, string latest) => new TextFlow(TextSt, 0.5f,
            new Run("This version of Squish Squad (", TextSt), new Run(current ?? "", VerSt),
            new Run(") is no longer supported. Please update to the latest version (", TextSt), new Run(latest ?? "", VerSt),
            new Run(") to keep playing.", TextSt));

        public Dictionary<string, Frame> Layout(string current, string latest)
        {
            var z = Z;
            var root = new FlexNode("root").AlignItems(YGAlign.Center).Padding(YGEdge.Top, z.Top).Padding(YGEdge.Bottom, z.Top);
            var header = root.Add(new FlexNode("header").Row().AlignItems(YGAlign.Center).Justify(YGJustify.Center).Gap(6).Height(z.Head));
            header.Add(new FlexNode("mittens").Size(z.Head, z.Head));
            header.Add(new FlexNode("logo").Size(z.LogoW, z.LogoW / (981f / 133)));
            var area = root.Add(new FlexNode("area").Flex(1).AlignSelf(YGAlign.Stretch).AlignItems(YGAlign.Center).Justify(YGJustify.Center));
            float cardW = Math.Min(z.CardW, z.H < 376 ? 470 : 500);
            var card = area.Add(new FlexNode("card").Width(cardW).PadH(z.PadH).Padding(YGEdge.Top, z.PadT).Padding(YGEdge.Bottom, z.PadB).Gap(z.Gap + 4));
            var title = card.Add(new FlexNode("title").Row().AlignItems(YGAlign.Center).Justify(YGJustify.Center).Gap(8));
            title.Add(new FlexNode("icon").Size(26, 26));
            var (tw, th) = SquishSquad.Screens.Kit.LetteringSize(Title, TitleSize);
            title.Add(new FlexNode("title-t").Size(tw, th));
            card.Add(FlexNode.Leaf("text", Body(current, latest).Measure).PadH(6));
            var btn = card.Add(new FlexNode("btn-ring").Height(z.Btn).AlignItems(YGAlign.Center).Justify(YGJustify.Center));
            var (lw, lh) = SquishSquad.Screens.Kit.LetteringSize(Label, z.BtnFont);
            btn.Add(new FlexNode("label").Size(lw, lh));
            root.Layout(W, H);
            var f = new Dictionary<string, Frame>();
            root.Walk(n => f[n.Name] = n.Frame);
            var cf = f["card"];
            f["x"] = new Frame(cf.X + cf.W - XSize * 0.72f, cf.Y - XSize * 0.28f, XSize, XSize);   // over the card's top-right corner
            return f;
        }

        public List<ScreenPiece> Pieces(string current, string latest, UpdateUi ui, Dictionary<string, Frame> f)
        {
            var z = Z;
            var list = new List<ScreenPiece>();
            AuthArt.Backdrop(list, W, H);
            AuthArt.Header(list, f["mittens"], f["logo"], ui.CreatureShown);
            void Add(string id, UiSvg s, Frame at, Affine? extra = null, float margin = 6) =>
                list.Add(new ScreenPiece { Id = id, Svg = s.Markup, W = s.W, H = s.H, Opacity = 1, Margin = margin, Transform = Affine.Translate(Screens.Pieces.Snap(at.X), Screens.Pieces.Snap(at.Y)) * (extra ?? Affine.Identity) });
            Affine Shrink(bool on, Frame at, float cx, float cy)
            {
                if (!on) return Affine.Identity;
                double lx = cx - Screens.Pieces.Snap(at.X), ly = cy - Screens.Pieces.Snap(at.Y);
                return Affine.Translate(lx, ly) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-lx, -ly);
            }
            var cf = f["card"];
            Add("card", AuthArt.PlaqueSvg(cf.W, cf.H, "vel", 22, 3.5f, 2, 4), new Frame(cf.X - 2, cf.Y - 2, 0, 0), null, 2);
            var icf = f["icon"];
            { var s = new UiSvg(26, 28); SquishSquad.Screens.Kit.Icon(s, ICON, 0, 0, 26, AuthArt.GOLD_TXT, 2.4f); Add("icon", s, icf); }
            var tf = f["title-t"];
            { var s = new UiSvg(tf.W, tf.H); SquishSquad.Screens.Kit.Lettering(s, Title, "gold", TitleSize, 0, 0); Add("title", s, tf); }
            var xf = f["text"];
            { var s = new UiSvg(xf.W, xf.H); Body(current, latest).Draw(s, 6, 0, xf.W - 12); Add("text", s, xf); }
            bool held = ui.Pressed == "close";
            var rf = f["btn-ring"];
            float bcx = rf.X + rf.W / 2, bcy = rf.Y + rf.H / 2 + 1.5f;
            var bf = new Frame(rf.X - 1.6f, rf.Y - 1.6f, 0, 0);
            Add("btn", AuthArt.PlaqueSvg(rf.W, rf.H, "gold", 15), bf, Shrink(held, bf, bcx, bcy), 2);
            Add("glint", AuthArt.GlintSvg(rf.W, rf.H, ui.GlintMs), rf, Shrink(held, rf, bcx, bcy), 0);
            var lb = f["label"];
            { var s = new UiSvg(lb.W, lb.H); SquishSquad.Screens.Kit.Lettering(s, Label, "whiteB", z.BtnFont, 0, 0); Add("label", s, lb, Shrink(held, lb, bcx, bcy)); }
            var xb = f["x"];
            {
                var s = AuthArt.PlaqueSvg(xb.W, xb.H, "vel", xb.W / 2);
                SquishSquad.Screens.Kit.Icon(s, X, 1.6f + (xb.W - 22) / 2, 1.6f + (xb.H - 22) / 2 - 1.5f, 22, "#ffffff", 3f);
                var at = new Frame(xb.X - 1.6f, xb.Y - 1.6f, 0, 0);
                Add("x", s, at, Shrink(ui.Pressed == "x", at, xb.X + xb.W / 2, xb.Y + xb.H / 2), 2);
            }
            return list;
        }

        public string HitTest(Dictionary<string, Frame> f, float x, float y)
        {
            if (f["x"].Inset(8).Contains(x, y)) return "x";   // (a bigger target than it looks)
            if (f["btn-ring"].Contains(x, y)) return "close";
            return null;
        }
    }
}
