#!/usr/bin/env python3
"""The Game Park's cards for its quick games (2026-12-12): each one made as the others' (the park card's frame, a moment
of the game in its window, its name in the park's lettering: tools/unity/game-posters/make-posters.py), into
unity/Assets/Resources/Park/cards/<id>.png with its -over and -mask (the window's inner shadow and its corners, the same
for every card), each with a .meta.
Scenes: dotnet run --project tools/unity/park-games -- scenes <dir>; VW=1560 VH=720 SCALE=1 node tools/unity/park-games/shots.mjs <dir>
    python3 tools/unity/park-games/make-cards.py <scene dir>
"""
import os, re, sys, uuid, shutil, importlib.util
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, '../../..'))
CARDS = os.path.join(ROOT, 'unity/Assets/Resources/Park/cards')
spec = importlib.util.spec_from_file_location('posters', os.path.join(ROOT, 'tools/unity/game-posters/make-posters.py'))
P = importlib.util.module_from_spec(spec); spec.loader.exec_module(P)

# the scene's part to show (x, y, w, h: fractions), the name, where its middle goes, its widest
GAMES = {
    'hug': ((0.0, 0.0, 0.82, 1.0), 'Hug It Out', (0.5, 0.13), 0.6),
    'guess': ((0.2, 0.06, 0.6, 0.9), "Who's Squished?", (0.5, 0.92), 0.6),
    'seesaw': ((0.0, 0.08, 0.9, 0.92), 'Seesaw Snooze', (0.5, 0.13), 0.62),
    'lift': ((0.12, 0.0, 0.76, 1.0), 'Squish Elevator', (0.5, 0.12), 0.62),
    'squeeze': ((0.0, 0.0, 0.84, 1.0), 'Squeeze Through', (0.5, 0.13), 0.66),
}


def meta(path):
    m = path + '.meta'
    if os.path.exists(m):
        return
    src = open(os.path.join(CARDS, 'hop.png.meta')).read()
    open(m, 'w').write(re.sub(r'guid: [0-9a-f]+', 'guid: ' + uuid.uuid4().hex, src, count=1))


def main(scenes):
    park = Image.open(os.path.join(CARDS, 'hop.png')).convert('RGBA')
    mask = Image.open(os.path.join(CARDS, 'hop-mask.png')).getchannel('A')
    inner = Image.open(os.path.join(CARDS, 'hop-over.png')).convert('RGBA')
    import numpy as np
    fa = np.asarray(park, np.float32).copy()
    m = np.asarray(mask, np.float32) / 255
    fa[P.WY:P.WY + P.WH, P.WX:P.WX + P.WW, 3] *= (1 - m)
    frame = Image.fromarray(fa.clip(0, 255).astype(np.uint8), 'RGBA')
    P.SCENES = scenes
    for gid, (crop, name, at, widest) in GAMES.items():
        card = P.make(gid, {'scene': gid + '.png', 'crop': crop, 'name': name, 'at': at, 'max': widest}, frame, mask, inner)['']
        out = os.path.join(CARDS, gid + '.png')
        card.save(out, optimize=True); meta(out)
        for part in ('over', 'mask'):
            o = os.path.join(CARDS, f'{gid}-{part}.png')
            shutil.copyfile(os.path.join(CARDS, f'hop-{part}.png'), o); meta(o)
        print('made', os.path.relpath(out, ROOT), card.size)


if __name__ == '__main__':
    main(os.path.abspath(sys.argv[1]))
