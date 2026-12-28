# python3 tools/unity/tutorial/xp-collage.py
#   The first-run tutorial's games collage (step 3, TUTORIAL_PLAN.md: "how to get XP": every game gives XP and coins):
#   twelve of the games' own cards, as the app shows them, a little turned, four across and three down on one picture, so
#   the tutorial loads one texture (Resources/Tutorial/xp-games.png.bytes, 1240 x 760 px: 440 x 270 dp at the A15's
#   2.8125 px a dp) instead of twelve 1508 x 946 cards: the park's, the puzzles', the yard's, the club's and the house's.
import os
from PIL import Image

R = os.path.join(os.path.dirname(__file__), '../../../unity/Assets/Resources')
def img(p): return Image.open(os.path.join(R, p)).convert('RGBA')

def squish():
    c = img('Park/cards/squish.png')
    c.alpha_composite(Image.open(os.path.join(os.path.dirname(__file__), 'squish-creature.png')).convert('RGBA'), (round(84.229 + 253.34 + 203.71), round(46 + 163 + 51.14)))
    c.alpha_composite(img('Park/cards/squish-over.png'), (round(84.229 + 35.73 + 0.05), round(46 + 35.73 + 1.27)))
    return c

W, H = 1240, 760
out = Image.new('RGBA', (W, H), (0, 0, 0, 0))
# twelve games (the user, 2026-12-16: "present more games, about 12"): the park's, the puzzles', the yard's, the club's
# and the house's, four across and three down, each a little turned; drawn in this order (the later over the earlier)
names = [
    'Park/cards/seesaw.png', 'Posters/club-beat.png.bytes', 'Park/cards/stack.png', 'Yard/page/posters/slide.png.bytes',
    'Yard/page/posters/hoop.png.bytes', 'Park/cards/squishdoku.png', 'Posters/feed.png.bytes', 'Park/cards/squeeze.png',
    'Park/cards/sort.png', 'Yard/page/posters/soccer.png.bytes', 'Posters/club-hockey.png.bytes', None,
]
turns = [-4, 3, -2, 4, 3, -3, 2, -4, 2, -3, 4, -5]
CW = 340   # a card's picture across
for i, name in enumerate(names):
    pic = squish() if name is None else img(name)
    cx, cy = 160 + (i % 4) * 306, 140 + (i // 4) * 240
    k = CW / pic.width
    p = pic.resize((CW, round(pic.height * k)), Image.LANCZOS).rotate(turns[i], Image.BICUBIC, expand=True)
    out.alpha_composite(p, (round(cx - p.width / 2), round(cy - p.height / 2)))
dst = os.path.join(R, 'Tutorial')
os.makedirs(dst, exist_ok=True)
out.save(os.path.join(dst, 'xp-games.png.bytes'), 'PNG', optimize=True)
print('wrote', os.path.join(dst, 'xp-games.png.bytes'), out.size)
