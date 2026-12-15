"""The Game Park posters' title lettering (the Squish Hop / Squish Stack cards' logos), drawn from a font: chunky round
capitals, one candy colour a letter (pink, orange, yellow, green, blue, purple, again from pink after a space), each
letter puffy (lighter at the top, a darker rim), a white dashed stitch running inside its edge, the word wrapped in one
thick purple outline with a darker purple edge under it and a soft shadow, a few white sparkles about it.

    from lettering import title
    img = title("HOOP SHOT", height=150)        # RGBA, `height` px from the top of the caps to their baseline

Plain Pillow + numpy + scipy (+ contourpy for the stitches). Used by make-posters.py.
"""
import math
import os

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont
from scipy import ndimage
import contourpy

HERE = os.path.dirname(os.path.abspath(__file__))
FONT = os.path.join(HERE, "..", "..", "..", "android", "app", "src", "main", "assets", "chest", "fonts", "Fredoka_700Bold.ttf")

COLOURS = ["#f0609f", "#fd963c", "#f8c934", "#4cbd5c", "#4aa6ec", "#a15fe6"]
OUTLINE, EDGE = "#4a2a7e", "#2c1552"


def _rgb(h):
    h = h.lstrip("#")
    return np.array([int(h[i:i + 2], 16) for i in (0, 2, 4)], dtype=np.float32)


def _mix(a, b, t):
    return a + (b - a) * t


def _glyph(ch, size, font):
    """A letter's coverage (0..1) at `size` px, its box in the pen's frame: (mask, left, top, advance)."""
    l, t, r, b = font.getbbox(ch, anchor="ls")
    pad = int(size * 0.3)
    w, h = r - l + 2 * pad, b - t + 2 * pad
    im = Image.new("L", (max(1, w), max(1, h)), 0)
    ImageDraw.Draw(im).text((pad - l, pad - t), ch, font=font, fill=255, anchor="ls")
    return np.asarray(im, dtype=np.float32) / 255.0, l - pad, t - pad, font.getlength(ch)


def _fatten(mask, r):
    """The coverage grown by r px (round corners kept): a signed distance, thresholded softly."""
    inside = mask > 0.5
    d_out = ndimage.distance_transform_edt(~inside)
    d_in = ndimage.distance_transform_edt(inside)
    sd = np.where(inside, -d_in, d_out) - r
    return np.clip(0.5 - sd, 0, 1), sd


def _rotate(mask, deg):
    if abs(deg) < 1e-3:
        return mask
    im = Image.fromarray((mask * 255).astype(np.uint8))
    im = im.rotate(deg, resample=Image.BICUBIC, expand=False)
    return np.asarray(im, dtype=np.float32) / 255.0


def _dashes(draw, sd, level, dash, gap, width, colour, ox=0, oy=0):
    """White stitches: the contour `level` px inside the letter (sd = signed distance, negative inside), dashed."""
    gen = contourpy.contour_generator(z=sd, name="serial")
    for line in gen.lines(-level):
        pts = np.asarray(line)
        if len(pts) < 3:
            continue
        seg = np.hypot(np.diff(pts[:, 0]), np.diff(pts[:, 1]))
        total = seg.sum()
        if total < (dash + gap) * 1.5:
            continue
        # whole dashes round a closed line
        n = max(1, int(round(total / (dash + gap))))
        per = total / n
        d = dash / (dash + gap) * per
        acc = np.concatenate([[0], np.cumsum(seg)])
        for k in range(n):
            s0, s1 = k * per, k * per + d
            ts = np.linspace(s0, s1, max(2, int(d / 2)))
            xs = np.interp(ts, acc, pts[:, 0]) + ox
            ys = np.interp(ts, acc, pts[:, 1]) + oy
            xy = list(zip(xs.tolist(), ys.tolist()))
            draw.line(xy, fill=colour, width=int(round(width)), joint="curve")
            r = width / 2
            for (x, y) in (xy[0], xy[-1]):
                draw.ellipse((x - r, y - r, x + r, y + r), fill=colour)


def _sparkle(draw, cx, cy, r, colour=(255, 255, 255, 235)):
    """A four-point twinkle."""
    pts = []
    for i in range(8):
        a = math.pi / 4 * i - math.pi / 2
        rr = r if i % 2 == 0 else r * 0.28
        pts.append((cx + rr * math.cos(a), cy + rr * math.sin(a)))
    draw.polygon(pts, fill=colour)


def title(text, height=150, arch=0.0, tilt=2.5, sparkles=True, outline=OUTLINE, edge=EDGE, ss=2, seed=7):
    """The title as an RGBA picture: `height` px caps; `arch`: how far the middle rises (a fraction of the cap
    height, 0 = a straight line); `tilt`: the letters' alternating lean (degrees)."""
    rnd = np.random.RandomState(seed)
    text = text.upper()
    font = ImageFont.truetype(FONT, 10)
    cap = -font.getbbox("H", anchor="ls")[1]
    size = int(round(height * ss * 10 / cap))
    font = ImageFont.truetype(FONT, size)
    H = height * ss
    fat = 0.022 * H                 # the letters made chunkier (their holes kept open)
    ol = 0.15 * H                   # the purple outline's width
    drop = 0.075 * H                # the darker edge under the outline
    gapx = 0.012 * H                # the letters' spacing (a sliver of outline between them: one outline wraps them)
    # the pen: each letter's coverage, where it goes, its colour
    letters, x, ci = [], 0.0, 0
    for ch in text:
        if ch == " ":
            x += font.getlength(" ") * 1.2
            ci = 0
            continue
        m, l, t, adv = _glyph(ch, size, font)
        m, _ = _fatten(m, fat)
        letters.append({"m": m, "x": x + l, "y": t, "c": COLOURS[ci % len(COLOURS)], "w": adv})
        x += adv + gapx + fat * 2 * 0.6
        ci += 1
    width = x
    # the arch and the lean
    for i, L in enumerate(letters):
        mid = (L["x"] + L["m"].shape[1] / 2) / max(1, width) * 2 - 1   # -1..1
        L["y"] += arch * H * (mid * mid - 1) * 1.0
        lean = (tilt if i % 2 == 0 else -tilt) * (0.6 + 0.4 * rnd.rand()) - arch * 14 * mid
        L["m"] = _rotate(L["m"], lean)
    # the canvas
    x0 = min(L["x"] for L in letters) - ol - H * 0.25
    y0 = min(L["y"] for L in letters) - ol - H * 0.25
    x1 = max(L["x"] + L["m"].shape[1] for L in letters) + ol + H * 0.25
    y1 = max(L["y"] + L["m"].shape[0] for L in letters) + ol + drop + H * 0.3
    W, Hc = int(math.ceil(x1 - x0)), int(math.ceil(y1 - y0))
    union = np.zeros((Hc, W), np.float32)
    for L in letters:
        L["ox"], L["oy"] = int(round(L["x"] - x0)), int(round(L["y"] - y0))
        h, w = L["m"].shape
        union[L["oy"]:L["oy"] + h, L["ox"]:L["ox"] + w] = np.maximum(union[L["oy"]:L["oy"] + h, L["ox"]:L["ox"] + w], L["m"])
    ring, _ = _fatten(union, ol)
    out = np.zeros((Hc, W, 4), np.float32)

    def over(rgb, a):
        a = a[..., None]
        out[..., :3] = rgb * a + out[..., :3] * (1 - a)
        out[..., 3:] = a + out[..., 3:] * (1 - a)

    # the soft shadow, the darker edge, the outline
    sh = np.roll(ring, int(drop * 1.8), axis=0)
    sh = ndimage.gaussian_filter(sh, H * 0.06)
    over(_rgb("#1a0830"), sh * 0.35)
    over(_rgb(edge), np.roll(ring, int(drop), axis=0))
    over(_rgb(outline), ring)
    # a thin lighter line round the outline's top (its bevel)
    hi = np.clip(ring - np.roll(ring, int(H * 0.025), axis=0), 0, 1)
    over(np.array([140, 100, 200], np.float32), hi * 0.45)
    # the letters, left to right
    yy = np.arange(Hc, dtype=np.float32)[:, None]
    for L in letters:
        h, w = L["m"].shape
        cov = np.zeros((Hc, W), np.float32)
        cov[L["oy"]:L["oy"] + h, L["ox"]:L["ox"] + w] = L["m"]
        inside = cov > 0.5
        if not inside.any():
            continue
        rows = np.where(inside.any(axis=1))[0]
        top, bot = rows.min(), rows.max()
        t = np.clip((yy - top) / max(1, bot - top), 0, 1)                         # 0 at the top, 1 at the foot
        base = _rgb(L["c"])
        light, dark = _mix(base, np.array([255, 255, 255], np.float32), 0.42), _mix(base, np.array([0, 0, 0], np.float32), 0.12)
        tt = np.broadcast_to(t, (Hc, W))[..., None]
        col = np.where(tt < 0.45, light + (base - light) * (tt / 0.45), base + (dark - base) * ((tt - 0.45) / 0.55))
        # the puffy rim: darker near the edge (more so lower down), a soft glow in the middle
        d_in = ndimage.distance_transform_edt(inside)
        rim = np.clip(1 - d_in / (0.07 * H), 0, 1) ** 1.5
        col = col * (1 - (0.10 + 0.12 * tt) * rim[..., None])
        over(col, cov)
        # the gloss: a soft white sheen on the upper part, inside the letter
        gl = np.clip(1 - t / 0.42, 0, 1) * np.clip((d_in - 0.03 * H) / (0.05 * H), 0, 1)
        over(np.array([255, 255, 255], np.float32), np.broadcast_to(gl, (Hc, W)) * 0.22 * cov)
        # the stitches: inside the edge
        _, sd = _fatten(cov, 0)
        L["sd"] = sd
    rgba = np.zeros((Hc, W, 4), np.uint8)
    rgba[..., :3] = np.clip(out[..., :3], 0, 255).astype(np.uint8)
    rgba[..., 3] = np.clip(out[..., 3] * 255, 0, 255).astype(np.uint8)
    img = Image.fromarray(rgba, "RGBA")
    stitch = Image.new("RGBA", img.size, (0, 0, 0, 0))
    dr = ImageDraw.Draw(stitch)
    for L in letters:
        _dashes(dr, L["sd"], level=0.075 * H, dash=0.08 * H, gap=0.05 * H, width=0.025 * H, colour=(255, 255, 255, 240))
    img = Image.alpha_composite(img, stitch)
    if sparkles:
        sp = ImageDraw.Draw(img)
        r = H * 0.16
        for (fx, fy, k) in [(0.015, 0.22, 1.0), (0.985, 0.18, 0.85), (0.5, 0.02, 0.6), (0.93, 0.95, 0.55), (0.06, 0.9, 0.45)]:
            _sparkle(sp, fx * W, fy * Hc, r * k)
    if ss != 1:
        img = img.resize((int(round(W / ss)), int(round(Hc / ss))), Image.LANCZOS)
    return img


if __name__ == "__main__":
    import sys
    t = sys.argv[1] if len(sys.argv) > 1 else "SQUISH HOP"
    out = sys.argv[2] if len(sys.argv) > 2 else "title.png"
    arch = float(sys.argv[3]) if len(sys.argv) > 3 else 0.0
    title(t, 150, arch=arch).save(out)
    print(out)
