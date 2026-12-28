# The LEVEL UP cards' chests (Resources/LevelPass/card/chest-<group>-<size>.png.bytes, cut out of the old app by
# export-pages.mjs) brought up to a change of the chests' own pictures (assets/squad/gchests/<group>-<size>-grow.webp):
# finds where the picture as it was at commit <old> stands in the card, then changes only the pixels that changed.
#   python3 tools/unity/card-chests.py <old commit> <out dir | write> <group>-<size> ...
import io, os, subprocess, sys
import numpy as np
from PIL import Image

old, out, keys = sys.argv[1], sys.argv[2], sys.argv[3:]
PAD = 40


def load(b): return np.asarray(Image.open(io.BytesIO(b)).convert('RGBA')).astype(float)


def pm(a): a = a / 255; return np.dstack([a[..., :3] * a[..., 3:], a[..., 3]])


def size(img, w, h):   # resized premultiplied (no dark fringe)
    return np.dstack([np.asarray(Image.fromarray(img[..., c].astype('f4'), 'F').resize((w, h), Image.LANCZOS)) for c in range(4)]).clip(0, 1)


def find(card, g):     # the picture's place: the least squared difference over its solid part
    H, W = card.shape[:2]; s = (H, W); rf = np.fft.rfft2; a = (g[..., 3] > .98).astype(float); fa = np.conj(rf(a, s)); m = 0
    for c in range(3):
        q = g[..., c] * a
        m = m + np.fft.irfft2(rf(card[..., c] ** 2) * fa - 2 * rf(card[..., c]) * np.conj(rf(q, s)), s) + (q * q).sum()
    m = m[:H - g.shape[0] + 1, :W - g.shape[1] + 1]; i = np.unravel_index(m.argmin(), m.shape)
    return m[i] / a.sum() / 3 * 65025, i


for k in keys:
    f = f'unity/Assets/Resources/LevelPass/card/chest-{k}.png.bytes'; p = f'assets/squad/gchests/{k}-grow.webp'
    was = pm(load(subprocess.run(['git', 'show', f'{old}:{p}'], capture_output=True, check=True).stdout)); now = pm(load(open(p, 'rb').read()))
    if np.abs(was - now).max() < .12: print(k, 'the same'); continue
    raw = load(open(f, 'rb').read()); card = np.pad(pm(raw), ((PAD, PAD), (PAD, PAD), (0, 0))); best = None; r = was.shape[0] / was.shape[1]
    for w in range(414, 441, 2):
        e, i = find(card, size(was, w, round(w * r)))
        if best is None or e < best[0]: best = (e, i, w)
    e, (y, x), w = best; h = round(w * r)
    if e > 120: sys.exit(f'{k}: not found in its card ({e:.0f})')
    o, n = size(was, w, h), size(now, w, h); c = card[y:y + h, x:x + w]
    d = np.abs(n - o).max(2) > .06
    for _ in range(2): d = d | np.roll(d, 1, 0) | np.roll(d, -1, 0) | np.roll(d, 1, 1) | np.roll(d, -1, 1)
    d &= ~((o[..., 3] > .98) & (np.abs(c - o).max(2) > .25))   # (the chest's name over it stays)
    gain = np.clip((n[..., 3] - o[..., 3]) / np.maximum(1 - o[..., 3], .02), 0, 1)[..., None]
    new = c * (1 - gain) + n - o * (1 - gain)
    gone = o[..., 3] - n[..., 3] > .04   # (a part taken off: what was behind it, from the bare card to its left and right)
    for _ in range(2): gone = gone | np.roll(gone, 1, 0) | np.roll(gone, -1, 0) | np.roll(gone, 1, 1) | np.roll(gone, -1, 1)
    gone[h // 2:] = False   # (never down by the chest's name)
    bare = (o[..., 3] < .02) & ~gone
    for yy in np.flatnonzero(gone.any(1)):
        q = np.flatnonzero(bare[yy])
        if len(q) < 2: continue
        for ch in range(4): new[yy, :, ch] = np.where(gone[yy], np.interp(np.arange(w), q, c[yy, q, ch]) * (1 - n[yy, :, 3]) + n[yy, :, ch], new[yy, :, ch])
    d |= gone & (np.abs(n - o).max(2) > .01)
    c[d] = new[d].clip(0, 1)
    card[y:y + h, x:x + w] = c; card = card[PAD:-PAD, PAD:-PAD]
    a = card[..., 3:]; res = np.dstack([np.where(a > 0, card[..., :3] / np.maximum(a, 1e-6), 0), a]) * 255
    res = np.where(np.abs(pm(raw) - card).max(2, keepdims=True) < 1e-6, raw, res).round().clip(0, 255).astype('u1')
    to = f if out == 'write' else os.path.join(out, k + '.png'); Image.fromarray(res, 'RGBA').save(to, 'PNG', optimize=True)
    print(k, f'at {x - PAD},{y - PAD}, {w} wide, off by {e:.0f}; {int(d.sum())} pixels')
