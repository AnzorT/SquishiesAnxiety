# python3 tools/unity/tutorial/screens.py <characters.png> <drawer-closed.png> <drawer-open.png>
#   The guides' pictures (Screens/Tutorial/Guides.cs, App/TutorialGuides.cs), each in a cream frame with rounded corners and a
#   soft shadow, 1160 x 560 px (~412 x 199 dp at the A15's 2.8125 px a dp), into Resources/Tutorial/<name>.png.bytes:
#     characters   the Characters page (pages-test `shape 2340 1080`: shape-ch-three-2340x1080.png)
#     house-arrow  the living room (house-test `tutshots`: room-3.png) with the drawer closed, its arrow ringed in gold
#     house-tools  the same with the drawer up, closer: CATALOG and RENOVATE (both: drawer.cjs)
import os, sys
from PIL import Image, ImageDraw, ImageFilter

OUT = os.path.join(os.path.dirname(__file__), '../../../unity/Assets/Resources/Tutorial')
SW, SH, W, H, B = 1100, 508, 1160, 560, 12

def crop(path, box):
    """box: x, y, w in shares of the picture's width / height / width; the height follows (SW x SH)."""
    im = Image.open(path).convert('RGBA'); x, y, w = box
    pw = im.width * w; ph = pw * SH / SW; x0, y0 = im.width * x, im.height * y
    return im.crop((round(x0), round(y0), round(x0 + pw), round(y0 + ph))).resize((SW, SH), Image.LANCZOS), lambda px, py: ((px * im.width - x0) * SW / pw, (py * im.height - y0) * SW / pw)

def ring(shot, x0, y0, x1, y1, r):
    d = ImageDraw.Draw(shot)
    for w, col in ((12, (255, 210, 58, 90)), (8, (255, 210, 58, 200)), (4, (255, 243, 176, 255))):
        d.rounded_rectangle((x0 - w, y0 - w, x1 + w, y1 + w), r + w, outline=col, width=w)

def save(name, shot):
    out = Image.new('RGBA', (W, H), (0, 0, 0, 0)); fw, fh = SW + 2 * B, SH + 2 * B; fx, fy = (W - fw) // 2, (H - fh) // 2 - 4
    sh = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    ImageDraw.Draw(sh).rounded_rectangle((fx + 2, fy + 10, fx + fw + 2, fy + fh + 10), 34, fill=(40, 20, 10, 150))
    out.alpha_composite(sh.filter(ImageFilter.GaussianBlur(9)))
    fr = ImageDraw.Draw(out)
    fr.rounded_rectangle((fx - 3, fy - 3, fx + fw + 3, fy + fh + 3), 37, fill=(107, 68, 38, 255))
    fr.rounded_rectangle((fx, fy, fx + fw, fy + fh), 34, fill=(255, 246, 226, 255))
    mask = Image.new('L', shot.size, 0); ImageDraw.Draw(mask).rounded_rectangle((0, 0, SW - 1, SH - 1), 24, fill=255)
    out.paste(shot, (fx + B, fy + B), mask)
    dst = os.path.join(OUT, name + '.png.bytes'); out.save(dst, 'PNG', optimize=True); print(dst, os.path.getsize(dst))

ch, arrow, tools = sys.argv[1:4]
save('characters', crop(ch, (0, 0, 1))[0])
FW, FH = 852.0, 393.0   # the house's frame px
shot, at = crop(arrow, (0.27, 0.539, 0.46))
x0, y0 = at(390 / FW, (299.1 + 72) / FH); x1, y1 = at(462 / FW, 392 / FH); ring(shot, x0, y0, x1, y1, 16); save('house-arrow', shot)
shot, at = crop(tools, (0.3, 0.6, 0.4)); save('house-tools', shot)
