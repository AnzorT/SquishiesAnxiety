# python3 tools/unity/tutorial/xp-collage.py
#   The first-run tutorial's games collage (step 3, TUTORIAL_PLAN.md: "how to get XP": every game gives XP and coins):
#   the games level 2 opens, their own park cards on one picture, so the tutorial loads one texture
#   (Resources/Tutorial/xp-games.png.bytes, 1240 x 760 px: 440 x 270 dp at the A15's 2.8125 px a dp).
import os
from PIL import Image

R = os.path.join(os.path.dirname(__file__), '../../../unity/Assets/Resources')
def img(p): return Image.open(os.path.join(R, p)).convert('RGBA')

W, H = 1240, 760
out = Image.new('RGBA', (W, H), (0, 0, 0, 0))
# the three games level 2 opens (2027-01-01: the ones still locked aren't shown to a new player; Screens/Common/Unlocks.cs),
# two up and one in front, each a little turned
CW = 690   # a card's picture across
for name, cx, cy, turn in (('sort', 335, 225, -4), ('stack', 905, 225, 4), ('hug', 620, 530, -2)):
    pic = img('Park/cards/' + name + '.png')
    k = CW / pic.width
    p = pic.resize((CW, round(pic.height * k)), Image.LANCZOS).rotate(turn, Image.BICUBIC, expand=True)
    x, y = round(cx - p.width / 2), round(cy - p.height / 2)
    layer = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    layer.paste(p, (x, y))
    out.alpha_composite(layer)
dst = os.path.join(R, 'Tutorial')
os.makedirs(dst, exist_ok=True)
out.save(os.path.join(dst, 'xp-games.png.bytes'), 'PNG', optimize=True)
print('wrote', os.path.join(dst, 'xp-games.png.bytes'), out.size)
