# python3 tools/unity/tutorial/gems-shop.py <gems-tut.png>
#   The first-run tutorial's picture of the Shop's Gems page (step 3: "Need more gems? Get them in the Shop", the user,
#   2026-12-16: "show a screenshot that shows they can purchase them via the shop"): the page as the Unity code draws it
#   for a new player (dotnet tools/unity/shop-test/bin/Release/net8.0/ShopTest.dll render <dir> gems-tut: 1664 x 768,
#   300 coins and 600 gems), in a cream frame with rounded corners and a soft shadow, its Gems tab ringed in gold.
#   Writes Resources/Tutorial/gems-shop.png.bytes (1160 x 560 px: ~412 x 199 dp at the A15's 2.8125 px a dp).
import os, sys
from PIL import Image, ImageDraw, ImageFilter

R = os.path.join(os.path.dirname(__file__), '../../../unity/Assets/Resources')
shot = Image.open(sys.argv[1]).convert('RGBA')
k = 1100 / shot.width
shot = shot.resize((1100, round(shot.height * k)), Image.LANCZOS)   # 1100 x 508
# the Gems tab (1108..1352 x 120..198 of the 1664 render): a gold ring round it
plain = shot.copy()
d = ImageDraw.Draw(shot)
tx0, ty0, tx1, ty1 = [round(v * k) for v in (1100, 112, 1360, 206)]
for w, col in ((12, (255, 210, 58, 90)), (7, (255, 210, 58, 170)), (4, (255, 243, 176, 255))):
    d.rounded_rectangle((tx0 - w // 2, ty0 - w // 2, tx1 + w // 2, ty1 + w // 2), 30, outline=col, width=w)
# (its "2X" badge, at the tab's top right corner, back over the ring)
bx, by, br = [round(v * k) for v in (1340, 125, 24)]
bm = Image.new('L', shot.size, 0)
ImageDraw.Draw(bm).rounded_rectangle((bx - br - 6, by - br + 2, bx + br + 6, by + br - 2), br, fill=255)
shot.paste(plain, (0, 0), bm)

W, H, B, PAD = 1160, 560, 12, 18   # the picture; the frame's width; room for the shadow
out = Image.new('RGBA', (W, H), (0, 0, 0, 0))
fw, fh = shot.width + 2 * B, shot.height + 2 * B
fx, fy = (W - fw) // 2, (H - fh) // 2 - 4
sh = Image.new('RGBA', (W, H), (0, 0, 0, 0))
ImageDraw.Draw(sh).rounded_rectangle((fx + 2, fy + 10, fx + fw + 2, fy + fh + 10), 34, fill=(40, 20, 10, 150))
out.alpha_composite(sh.filter(ImageFilter.GaussianBlur(9)))
fr = ImageDraw.Draw(out)
fr.rounded_rectangle((fx - 3, fy - 3, fx + fw + 3, fy + fh + 3), 37, fill=(107, 68, 38, 255))
fr.rounded_rectangle((fx, fy, fx + fw, fy + fh), 34, fill=(255, 246, 226, 255))
mask = Image.new('L', shot.size, 0)
ImageDraw.Draw(mask).rounded_rectangle((0, 0, shot.width - 1, shot.height - 1), 24, fill=255)
out.paste(shot, (fx + B, fy + B), mask)
dst = os.path.join(R, 'Tutorial')
os.makedirs(dst, exist_ok=True)
out.save(os.path.join(dst, 'gems-shop.png.bytes'), 'PNG', optimize=True)
print('wrote', os.path.join(dst, 'gems-shop.png.bytes'), out.size, PAD)
