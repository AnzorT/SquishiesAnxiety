# The start-up screen's one-line title (Resources/Launch/title.png): SQUISH and SQUAD cut out of the user's picture,
# side by side. The two words share one purple outline there: each word is kept exactly as drawn, except a band along
# the cut, where its outline is made again (the art's purple, grown round its letters as thick as the art's) and the
# pink between the words is left out.
import sys
from PIL import Image, ImageFilter
import numpy as np
t = Image.open('title-cut.png'); CUT = int(sys.argv[1]) if len(sys.argv) > 1 else 176
INK = np.array([75, 36, 126])   # the art's outline purple (#4b247e)
PAD, BAND = 24, 26
def word(y0, y1, cut_at_bottom):
    P = t.crop((0, y0, t.width, y1))
    W, H = P.width, P.height + 2 * PAD
    src = Image.new('RGBA', (W, H), (0, 0, 0, 0)); src.paste(P, (0, PAD))
    s = np.asarray(src).astype(int)
    lum = 0.3*s[...,0]+0.59*s[...,1]+0.11*s[...,2]
    # the picture's magenta behind the letters (hue ~300-322°; the pink letters S and D are ~330°+)
    import colorsys
    hsv = np.asarray(src.convert('RGB').convert('HSV')).astype(int)
    hue = hsv[..., 0] * 360 / 255
    bg = (hue > 285) & (hue < 323) & (s[..., 0] > 150) & (hsv[..., 1] > 50)
    rows = np.arange(H)[:, None]
    band = (rows >= PAD + P.height - BAND) if cut_at_bottom else (rows < PAD + BAND)
    band = np.broadcast_to(band, (H, W))
    letters = ((lum > 120) & (s[..., 3] > 128) & ~bg)
    Lim = Image.fromarray((letters * 255).astype('uint8')).filter(ImageFilter.MinFilter(3)).filter(ImageFilter.MaxFilter(3))
    # only the letters that carry on out of the band (the pink between the words looks like a letter's pink)
    from PIL import ImageDraw
    seed = PAD + P.height - BAND - 1 if cut_at_bottom else PAD + BAND
    m = Lim.copy(); arr = np.asarray(Lim)
    for x in range(W):
        if arr[seed, x] == 255 and m.getpixel((x, seed)) == 255: ImageDraw.floodfill(m, (x, seed), 128)
    Lim = Image.fromarray(((np.asarray(m) == 128) * 255).astype('uint8'))
    grown = np.asarray(Lim.filter(ImageFilter.MaxFilter(29)).filter(ImageFilter.GaussianBlur(1.0))).astype(int)
    keep = np.asarray(Lim.filter(ImageFilter.MaxFilter(5))) > 0
    out = s.copy()
    # the band: outline purple where the grown letters reach, the letters themselves kept, the rest clear
    b_ink = band & ~(keep & ~bg & (s[..., 3] > 128))
    out[b_ink, 0:3] = INK; out[b_ink, 3] = grown[b_ink]
    # (outside the band, as drawn); and nothing left further than the outline from a letter (specks of the pink)
    ok = (np.asarray(Lim) > 0) | (letters & ~band)
    near = np.asarray(Image.fromarray((ok * 255).astype('uint8')).filter(ImageFilter.MaxFilter(33))) > 0
    out[~near, 3] = 0
    img = Image.fromarray(out.astype('uint8'), 'RGBA')
    return img.crop(img.getbbox())
s1 = word(0, CUT, True); s2 = word(CUT + 8, t.height - 22, False)
h = max(s1.height, s2.height); gap = 18
line = Image.new('RGBA', (s1.width + gap + s2.width, h), (0, 0, 0, 0))
line.alpha_composite(s1, (0, h - s1.height)); line.alpha_composite(s2, (s1.width + gap, h - s2.height))
line.save(sys.argv[2] if len(sys.argv) > 2 else 'title-line.png'); print(s1.size, s2.size, line.size)
prev = Image.new('RGBA', line.size, (210, 90, 210, 255)); prev.alpha_composite(line); prev.save('title-line-prev.png')
