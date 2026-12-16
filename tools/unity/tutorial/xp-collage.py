# python3 tools/unity/tutorial/xp-collage.py
#   The first-run tutorial's games collage (step 3, TUTORIAL_PLAN.md: "how to get XP": every game gives XP): six of the
#   games' own cards, as the app shows them, tilted and overlapping on one picture, so the tutorial loads one texture
#   (Resources/Tutorial/xp-games.png.bytes, 1240 x 760 px: 440 x 270 dp at the A15's 2.8125 px a dp) instead of six
#   1508 x 946 cards. Stress Squish (the Game Park's card with its creature, as ParkModel puts it), Seesaw Snooze (the
#   park), Hoop Shot (the yard's poster), Beat Floor (the club's), Squish Sort and Squishdoku (the puzzles).
import os
from PIL import Image

R = os.path.join(os.path.dirname(__file__), '../../../unity/Assets/Resources')
def img(p): return Image.open(os.path.join(R, p)).convert('RGBA')

def squish():
    c = img('Park/cards/squish.png')
    c.alpha_composite(img('Park/cards/squish-creature.png'), (round(84.229 + 253.34 + 203.71), round(46 + 163 + 51.14)))
    c.alpha_composite(img('Park/cards/squish-over.png'), (round(84.229 + 35.73 + 0.05), round(46 + 35.73 + 1.27)))
    return c

W, H = 1240, 760
out = Image.new('RGBA', (W, H), (0, 0, 0, 0))
cards = [   # (picture, centre x, centre y, turn °), drawn in this order (the later over the earlier)
    (img('Park/cards/seesaw.png'), 640, 175, 4),
    (img('Yard/page/posters/hoop.png.bytes'), 1040, 205, -5),
    (img('Park/cards/sort.png'), 225, 555, -4),
    (img('Posters/club-beat.png.bytes'), 1020, 560, 5),
    (img('Park/cards/squishdoku.png'), 630, 590, -2),
    (squish(), 235, 200, -6),
]
CW = 470   # a card's picture across (its frame ~420)
for pic, cx, cy, turn in cards:
    k = CW / pic.width
    p = pic.resize((CW, round(pic.height * k)), Image.LANCZOS).rotate(turn, Image.BICUBIC, expand=True)
    out.alpha_composite(p, (round(cx - p.width / 2), round(cy - p.height / 2)))
dst = os.path.join(R, 'Tutorial')
os.makedirs(dst, exist_ok=True)
out.save(os.path.join(dst, 'xp-games.png.bytes'), 'PNG', optimize=True)
print('wrote', os.path.join(dst, 'xp-games.png.bytes'), out.size)
