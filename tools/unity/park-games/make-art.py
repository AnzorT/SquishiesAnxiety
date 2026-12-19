#!/usr/bin/env python3
"""The Game Park quick games' pictures made ahead (2026-12-12), so the phone draws no masks or filters
(OPTIMIZATION.md): into unity/Assets/Resources/Park/games/
  shadow/<key>.png   Who's Squished?'s "only its shadow" twist: each squishy's body as a dark silhouette
  sleepy/<key>.png   Seesaw Snooze's sleepers: the body with its eyes closed (seesaw.html's sleepyArt, in numpy)
  walls/<style>-<shape>[-gold].png   Squeeze Through's walls with the hole cut out (squeeze.html's art, mask and gold filter)
  lift-bg.png        Squish Elevator's building: sky, the five floors' rooms, the shaft (lift.html's CSS, drawn in SVG)
  lawn.png           Squeeze Through's lawn strip (scrolls under the runner)
The SVG ones are rendered by Chrome (render.mjs, the background kept clear). A new picture gets a .meta (a copy of
Park/halo.png's with a new guid), so the import rule (ProjectSetup.MenuArtImport, Park/) applies.
  python3 tools/unity/park-games/make-art.py [shadow|sleepy|walls|lift|lawn ...]
"""
import os, re, sys, json, math, uuid, subprocess, tempfile
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, '../../..'))
RES = os.path.join(ROOT, 'unity/Assets/Resources')
OUT = os.path.join(RES, 'Park/games')
SCRIPTS = os.path.join(ROOT, 'unity/Assets/Scripts/Games/Park')
RENDER = os.path.join(HERE, 'render.mjs')
TMP = tempfile.mkdtemp(prefix='parkart')


def meta(path, folder=False):
    m = path + '.meta'
    if os.path.exists(m):
        return
    if folder:
        open(m, 'w').write(f"fileFormatVersion: 2\nguid: {uuid.uuid4().hex}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n")
        return
    src = open(os.path.join(RES, 'Park/halo.png.meta')).read()
    open(m, 'w').write(re.sub(r'guid: [0-9a-f]+', 'guid: ' + uuid.uuid4().hex, src, count=1))


def folder(*parts):
    p = OUT
    for x in [''] + list(parts):
        p = os.path.join(p, x) if x else p
        os.makedirs(p, exist_ok=True)
        meta(p.rstrip('/'), folder=True)
    return p


def keys():
    src = open(os.path.join(SCRIPTS, 'ParkCanvas.cs')).read()
    return re.search(r'Keys = \("([^"]+)"\)', src).group(1).split()


def pool(cls):
    src = open(os.path.join(SCRIPTS, cls + '.cs')).read()
    return re.findall(r'"([a-z]+)"', re.search(r'string\[\] POOL = \{([^}]+)\}', src).group(1))


def save(img, path):
    img.save(path, optimize=True)
    meta(path)
    print('made', os.path.relpath(path, ROOT), img.size)


def render(svg, out, scale):
    p = os.path.join(TMP, os.path.basename(out).replace('.png', '.svg'))
    open(p, 'w').write(svg)
    env = dict(os.environ)
    subprocess.run(['node', RENDER, p, out, str(scale)], check=True, env=env, stdout=subprocess.DEVNULL)
    meta(out)
    print('made', os.path.relpath(out, ROOT), Image.open(out).size)


# ---- shadows: the body's shape, a deep night-purple, a lighter rim so it reads as a cut-out
def shadows():
    d = folder('shadow')
    for k in keys():
        im = Image.open(os.path.join(RES, f'Squishdoku/bodies/{k}-idle.png')).convert('RGBA')
        a = np.array(im)[:, :, 3]
        out = np.zeros((im.height, im.width, 4), np.uint8)
        out[:, :, 0], out[:, :, 1], out[:, :, 2] = 0x2a, 0x16, 0x4e
        out[:, :, 3] = a
        sil = Image.fromarray(out)
        # a soft inner glow toward the top, like a back-lit cut-out
        glow = Image.fromarray((a > 8).astype(np.uint8) * 255).filter(ImageFilter.GaussianBlur(6))
        g = np.array(glow).astype(np.float32) / 255
        edge = np.clip((1 - g) * 2.2, 0, 1) * (a / 255.0)
        arr = np.array(sil).astype(np.float32)
        for c, v in enumerate((0x6a, 0x4c, 0xb0)):
            arr[:, :, c] = arr[:, :, c] * (1 - edge * 0.7) + v * edge * 0.7
        save(Image.fromarray(arr.clip(0, 255).astype(np.uint8)), os.path.join(d, k + '.png'))


# ---- sleepy eyes (seesaw.html sleepyArt): the two big dark round blobs painted over with the fur next to them, a closed
# eye drawn on top. Falls back to the open eyes.
def sleepy_one(k, loose=0):
    im = Image.open(os.path.join(RES, f'Squishdoku/bodies/{k}-idle.png')).convert('RGBA')
    w, h = im.size
    d = np.array(im).astype(np.int32)
    r, g, b, al = d[:, :, 0], d[:, :, 1], d[:, :, 2], d[:, :, 3]
    dark = (al > 200) & (r + g + b < 210 + 60 * loose) & (b >= r - 12 - 60 * loose)
    seen = np.zeros_like(dark)
    comps = []
    for y0 in range(h):
        for x0 in range(w):
            if not dark[y0, x0] or seen[y0, x0]:
                continue
            st = [(y0, x0)]; seen[y0, x0] = True; n = 0; xa, xb, ya, yb = w, 0, h, 0
            while st:
                y, x = st.pop(); n += 1
                xa, xb, ya, yb = min(xa, x), max(xb, x), min(ya, y), max(yb, y)
                for yy, xx in ((y, x - 1), (y, x + 1), (y - 1, x), (y + 1, x)):
                    if 0 <= yy < h and 0 <= xx < w and dark[yy, xx] and not seen[yy, xx]:
                        seen[yy, xx] = True; st.append((yy, xx))
            bw, bh = xb - xa + 1, yb - ya + 1
            if n > w * h * 0.0025 and 0.6 < bw / bh < 1.6 and bh < h * 0.3 and n / (bw * bh) > 0.45 - 0.1 * loose:
                comps.append(dict(n=n, cx=(xa + xb) / 2, cy=(ya + yb) / 2, rx=bw / 2, ry=bh / 2))
    comps.sort(key=lambda c: -c['n'])
    pair = None
    for i in range(len(comps)):
        for j in range(i + 1, len(comps)):
            p, q = comps[i], comps[j]
            if max(p['n'], q['n']) / min(p['n'], q['n']) < 1.7 and abs(p['cy'] - q['cy']) < (p['ry'] + q['ry']) * 0.6 and abs(p['cx'] - q['cx']) > (p['rx'] + q['rx']) * 1.1:
                pair = (p, q); break
        if pair:
            break
    if not pair:
        return im, False
    S = 4   # drawn big, then down: smooth edges
    big = im.resize((w * S, h * S), Image.LANCZOS)
    for e in pair:
        rs = gs = bs = m = 0
        for ang in range(-170, -9, 10):
            x = round(e['cx'] + math.cos(math.radians(ang)) * e['rx'] * 1.45); y = round(e['cy'] + math.sin(math.radians(ang)) * e['ry'] * 1.45)
            if x < 0 or y < 0 or x >= w or y >= h or al[y, x] < 200 or dark[y, x]:
                continue
            rs += r[y, x]; gs += g[y, x]; bs += b[y, x]; m += 1
        if not m:
            continue
        col = (rs // m, gs // m, bs // m, 255)
        # the fur over the eye, its edge soft
        patch = Image.new('L', big.size, 0)
        ImageDraw.Draw(patch).ellipse([(e['cx'] - e['rx'] * 1.14) * S, (e['cy'] - e['ry'] * 1.14) * S, (e['cx'] + e['rx'] * 1.14) * S, (e['cy'] + e['ry'] * 1.14) * S], fill=255)
        patch = patch.filter(ImageFilter.GaussianBlur(e['rx'] * 0.25 * S))
        patch = Image.fromarray(np.minimum(np.array(patch).astype(np.int32) * 2, 255).astype(np.uint8))
        fill = Image.new('RGBA', big.size, col)
        a0 = big.split()[3]
        big = Image.composite(fill, big, patch)
        big.putalpha(a0)
        dr = ImageDraw.Draw(big)
        lw = max(3, e['rx'] * 0.26) * S
        cx, cy, rx, ry = e['cx'] * S, e['cy'] * S, e['rx'] * S, e['ry'] * S
        pts = []
        for i in range(21):   # the closed eye: a smile-shaped curve
            t = i / 20
            x0, y0 = cx - rx * 0.82, cy - ry * 0.05; x2, y2 = cx + rx * 0.82, cy - ry * 0.05; x1, y1 = cx, cy + ry * 0.62
            pts.append(((1 - t) ** 2 * x0 + 2 * (1 - t) * t * x1 + t * t * x2, (1 - t) ** 2 * y0 + 2 * (1 - t) * t * y1 + t * t * y2))
        dr.line(pts, fill=(0x3b, 0x23, 0x52, 255), width=int(lw), joint='curve')
        for p0 in (pts[0], pts[-1]):
            dr.ellipse([p0[0] - lw / 2, p0[1] - lw / 2, p0[0] + lw / 2, p0[1] + lw / 2], fill=(0x3b, 0x23, 0x52, 255))
        lw2 = max(2, e['rx'] * 0.14) * S
        for s in (-1, 1):
            dr.line([(cx + s * rx * 0.72, cy + ry * 0.12), (cx + s * rx * 1.0, cy + ry * 0.32)], fill=(0x3b, 0x23, 0x52, 255), width=int(lw2))
    return big.resize((w, h), Image.LANCZOS), True


def sleepy():
    d = folder('sleepy')
    for k in pool('SeesawGame'):
        im, ok = sleepy_one(k)
        if not ok:
            im, ok = sleepy_one(k, 1)
        if not ok:
            print('  (no eyes found:', k, '- open eyes kept)')
        save(im, os.path.join(d, k + '.png'))


# ---- Squeeze Through's walls (squeeze.html)
# (the wall stands on the ground the runner stands on, and each hole is cut right through its foot: nothing under the
# doorway - the user, 2026-12-14: "i want them to be on the ground ... there is currently a gap between the character
# and the ground". The cut goes on past the wall's bottom, through its outline)
GY, TOPY, PW = 600, 118, 340
WH = GY - TOPY
gy = GY - TOPY
gb = gy + 30
HOLE = {
    'tall': f'M116 {gb} V{gy - 246} A54 54 0 0 1 224 {gy - 246} V{gb} Z',
    'flat': f'M44 {gb} V{gy - 80} Q44 {gy - 116} 80 {gy - 116} H260 Q296 {gy - 116} 296 {gy - 80} V{gb} Z',
    'tiny': f'M110 {gb} V{gy - 58} A60 60 0 0 1 230 {gy - 58} V{gb} Z',
}


def mulberry(a):
    st = [a & 0xffffffff]
    def f():
        st[0] = (st[0] + 0x6D2B79F5) & 0xffffffff
        t = st[0]
        t = ((t ^ (t >> 15)) * (1 | t)) & 0xffffffff
        t = (t + (((t ^ (t >> 7)) * (61 | t)) & 0xffffffff) ^ t) & 0xffffffff
        return ((t ^ (t >> 14)) & 0xffffffff) / 4294967296
    return f


def hedge(seed):
    r = mulberry(seed); s = f'<rect x="6" y="26" width="328" height="{WH - 26}" rx="34" fill="#4caf50" stroke="#2f7d35" stroke-width="5"/>'
    for x in range(22, 319, 37):
        s += f'<circle cx="{x}" cy="{30 + r() * 8:.1f}" r="{24 + r() * 6:.1f}" fill="#4caf50" stroke="#2f7d35" stroke-width="5"/>'
    s += '<rect x="11" y="34" width="318" height="40" fill="#4caf50"/>'
    for i in range(46):
        s += f'<circle cx="{20 + r() * 300:.1f}" cy="{30 + r() * (WH - 70):.1f}" r="{7 + r() * 12:.1f}" fill="{"#6cc964" if r() < .6 else "#3f9c44"}" opacity="{.55 + r() * .4:.2f}"/>'
    for i in range(9):
        x, y = 26 + r() * 288, 40 + r() * (WH - 110)
        s += f'<circle cx="{x:.1f}" cy="{y:.1f}" r="5" fill="{"#ffb3d1" if r() < .5 else "#fff3a6"}"/><circle cx="{x:.1f}" cy="{y:.1f}" r="2" fill="#fff"/>'
    return s


def fence():
    s = ''; cols = ['#e0a466', '#d69a5c']
    for i in range(5):
        x = 6 + i * 66
        s += f'<path d="M{x} 50 L{x + 32} 14 L{x + 64} 50 V{WH} H{x} Z" fill="{cols[i % 2]}" stroke="#7a4a26" stroke-width="5" stroke-linejoin="round"/>'
        s += f'<path d="M{x + 20} 70 V{WH - 20}" stroke="#c48448" stroke-width="4" stroke-linecap="round" opacity=".7"/>'
        s += f'<path d="M{x + 44} 120 q6 14 0 28" stroke="#b07038" stroke-width="3" fill="none" opacity=".6"/>'
    for y in (96, gy - 170):
        s += f'<rect x="0" y="{y}" width="340" height="30" rx="8" fill="#b97a45" stroke="#7a4a26" stroke-width="5"/>'
        for i in range(5):
            s += f'<circle cx="{38 + i * 66}" cy="{y + 15}" r="4" fill="#6b3d1e"/>'
    return s


def pillow(seed):
    r = mulberry(seed); fills = ['#ffd0e8', '#e3d3ff', '#c9f2dc', '#fff1b8', '#cfe6ff']
    s = f'<clipPath id="pc"><rect x="4" y="6" width="332" height="{WH - 6}" rx="26"/></clipPath><rect x="4" y="6" width="332" height="{WH - 6}" rx="26" fill="#f3d9ec"/><g clip-path="url(#pc)">'
    row = 0; y = 10
    while y < WH:
        x = -46 if row % 2 else 8
        while x < 336:
            f = fills[int(r() * len(fills))]
            s += f'<rect x="{x + 3}" y="{y + 3}" width="102" height="66" rx="28" fill="{f}" stroke="#9a5f8a" stroke-width="4"/>'
            s += f'<rect x="{x + 13}" y="{y + 13}" width="82" height="46" rx="20" fill="none" stroke="#fff" stroke-width="2.5" stroke-dasharray="5 5" opacity=".9"/>'
            s += f'<circle cx="{x + 54}" cy="{y + 36}" r="4" fill="#9a5f8a" opacity=".6"/>'
            x += 108
        y += 72; row += 1
    return s + f'</g><rect x="4" y="6" width="332" height="{WH - 6}" rx="26" fill="none" stroke="#9a5f8a" stroke-width="5"/>'


def walls():
    d = folder('walls')
    for si, style in enumerate(['hedge', 'fence', 'pillow']):
        art = hedge(7919 * (si + 3)) if style == 'hedge' else fence() if style == 'fence' else pillow(7919 * (si + 3))
        # the pillow fort's clipped to its rounded box, as the others' art stays inside theirs
        for shape in HOLE:
            for gold in (False, True):
                filt = ' style="filter: sepia(1) saturate(3.2) hue-rotate(-8deg) brightness(1.12)"' if gold else ''
                svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{PW + 40}" height="{WH + 50}" viewBox="-20 -20 {PW + 40} {WH + 50}">'
                       f'<defs><mask id="m" maskUnits="userSpaceOnUse" x="-20" y="-20" width="{PW + 40}" height="{WH + 60}"><rect x="-20" y="-20" width="{PW + 40}" height="{WH + 60}" fill="#fff"/><path d="{HOLE[shape]}" fill="#000"/></mask></defs>'
                       f'<ellipse cx="170" cy="{WH + 4}" rx="190" ry="20" fill="rgba(40,80,20,.28)"/>'
                       f'<g mask="url(#m)"><g{filt}>{art}</g></g></svg>')
                render(svg, os.path.join(d, f'{style}-{shape}{"-gold" if gold else ""}.png'), 1.5)


# ---- Squish Elevator's building (lift.html's CSS)
ROOMS = [('living', 0.51), ('kitchen', 0.585), ('bath', 0.6), ('bed', 0.53), ('dance', 0.5)]
BROWN = '#5b3a29'


def lift():
    folder()
    FH, BOT = 123, 715
    feet = lambda i: BOT - 14 - FH * i
    strip = lambda i: BOT - FH * (i + 1)
    rooms = os.path.join(RES, 'Squishdoku/rooms')
    s = ('<defs><linearGradient id="sky" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#8fd3ff"/><stop offset=".6" stop-color="#c9ecff"/><stop offset="1" stop-color="#fbe8ff"/></linearGradient>'
         '<linearGradient id="roof" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ff8fb8"/><stop offset="1" stop-color="#d9487e"/></linearGradient>'
         '<linearGradient id="fl" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#c98a5a"/><stop offset=".6" stop-color="#9c5f37"/><stop offset="1" stop-color="#7a4526"/></linearGradient>'
         '<linearGradient id="shade" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#3c1428" stop-opacity=".18"/><stop offset=".4" stop-color="#3c1428" stop-opacity="0"/></linearGradient>'
         '<linearGradient id="shaft" x1="0" x2="1"><stop offset="0" stop-color="#2e1a3a"/><stop offset=".5" stop-color="#4a2c5c"/><stop offset="1" stop-color="#2e1a3a"/></linearGradient>'
         '<linearGradient id="lip" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#c98a5a"/><stop offset="1" stop-color="#7a4526"/></linearGradient>'
         '<pattern id="rail" width="6" height="12" patternUnits="userSpaceOnUse"><rect width="6" height="10" fill="#8a7a9a"/><rect y="10" width="6" height="2" fill="#6a5a7a"/></pattern>')
    for i in range(5):
        s += f'<clipPath id="c{i}"><rect x="19" y="{strip(i)}" width="1242" height="{FH}"/></clipPath>'
    s += '</defs>'
    s += '<rect x="-140" y="0" width="1560" height="720" fill="url(#sky)"/>'
    # the building's wall
    s += f'<path d="M16.5 723 V116.5 Q16.5 98.5 34.5 98.5 H1245.5 Q1263.5 98.5 1263.5 116.5 V723" fill="#f6c99a" stroke="{BROWN}" stroke-width="5"/>'
    # (2026-12-19, the user: "the rooms UI isn't there at all": a 1280-wide room showed only a band of its wallpaper)
    # each floor a whole room either side of the shaft, small enough that its wall (the shelves, the window, the clock)
    # shows down to its floor, its top trimmed a little
    RW = 540
    rh = RW * 786 / 1704
    for i, (room, f) in enumerate(ROOMS):
        y = strip(i) + round((FH - 18) - f * rh)
        for x in (13, 727):
            for part in ('base', 'over-day'):
                s += f'<image href="file://{rooms}/{room}-{part}.png" x="{x}" y="{y}" width="{RW}" height="{rh:.2f}" preserveAspectRatio="none" clip-path="url(#c{i})"/>'
        s += f'<rect x="19" y="{strip(i)}" width="1242" height="{FH}" fill="url(#shade)"/>'
        s += f'<rect x="19" y="{strip(i) + FH - 14}" width="1242" height="14" fill="url(#fl)"/><rect x="19" y="{strip(i) + FH - 14}" width="1242" height="3" fill="{BROWN}"/>'
    s += f'<rect x="6" y="90" width="1268" height="14" rx="10" fill="url(#roof)" stroke="{BROWN}" stroke-width="4"/>'
    # the shaft, its rails and the floors' lips
    s += f'<rect x="547.5" y="104" width="185" height="620" fill="url(#shaft)"/><rect x="545" y="104" width="5" height="620" fill="{BROWN}"/><rect x="730" y="104" width="5" height="620" fill="{BROWN}"/>'
    s += '<rect x="556" y="104" width="6" height="620" fill="url(#rail)"/><rect x="718" y="104" width="6" height="620" fill="url(#rail)"/>'
    for i in range(5):
        y = feet(i) + 1
        s += f'<g opacity=".55"><rect x="540" y="{y}" width="200" height="14" fill="url(#lip)"/><rect x="540" y="{y}" width="200" height="3" fill="{BROWN}"/><rect x="540" y="{y + 11}" width="200" height="3" fill="{BROWN}"/></g>'
    svg = f'<svg xmlns="http://www.w3.org/2000/svg" width="1560" height="720" viewBox="-140 0 1560 720">{s}</svg>'
    render(svg, os.path.join(OUT, 'lift-bg.png'), 1.5)


def lawn():
    folder()
    W, H = 1880, 328
    s = ('<defs><pattern id="st" width="293.2" height="10" patternUnits="userSpaceOnUse"><rect width="146.6" height="10" fill="#a2d481"/><rect x="146.6" width="146.6" height="10" fill="#96cb74"/></pattern>'
         '<pattern id="dt" width="36.65" height="36.6" patternUnits="userSpaceOnUse"><circle cx="18.3" cy="18.3" r="2.5" fill="#fff" fill-opacity=".28"/></pattern>'
         '<linearGradient id="sh" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#3c7828" stop-opacity=".22"/><stop offset="1" stop-color="#3c7828" stop-opacity="0"/></linearGradient></defs>'
         f'<rect width="{W}" height="{H}" fill="url(#st)"/><rect width="{W}" height="18" fill="url(#sh)"/><rect width="{W}" height="{H}" fill="url(#dt)"/>')
    render(f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}">{s}</svg>', os.path.join(OUT, 'lawn.png'), 1.5)


if __name__ == '__main__':
    todo = sys.argv[1:] or ['shadow', 'sleepy', 'walls', 'lift', 'lawn']
    for t in todo:
        {'shadow': shadows, 'sleepy': sleepy, 'walls': walls, 'lift': lift, 'lawn': lawn}[t]()
