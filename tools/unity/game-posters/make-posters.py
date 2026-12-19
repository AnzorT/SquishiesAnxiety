"""Every mini-game's poster card, made like the Game Park's (2026-12-11, the user: "i wanna do the same for all the
minigames we have so far, instead of having widgets of text and play i want a simple image that has the name with the
same text format as the ones in the game park and the image of the game").

A poster = the park card's own frame (Resources/Park/cards/hop.png with its window cut out: the wood, the gold rings,
its shadow; 1508 x 946, the window 1268 x 715 at 120, 83, its corners Park/cards/squish-mask.png), a moment of the game in
the window (cut to fill it), the window's inner shadow (Park/cards/squish-over.png), and the game's name in the park's
lettering (lettering.py) over the scene. A locked game's poster (`-lock`) has its window greyed as the old cards did
(saturate .3, brightness .78); Unity draws the padlock over it.

    python -I tools/unity/game-posters/make-posters.py [ids...]
    python -I tools/unity/game-posters/make-posters.py relock:feed relock:bath   (a -lock from the open poster alone)

Scenes (made first, kept out of the repo in webgame/test/out/game-posters, see README.md):
    yard/<id>.png      export-yard-scenes.mjs (the yard games' intro posters, Mittens in them, their old title hidden)
    sleep.png          bedroom-test shots 7-fight.svg drawn x4 by render-svg.mjs
    feed.png           feed-test scene (the game's world alone at the window's shape, 2026-12-19), drawn by
                       tools/unity/card-scenes/render.mjs at 2536 x 1430 (its README lines: feed-test/Scene.cs)
    bath.png           bath-test shots: poster/poster.svg widened to the window's shape, drawn x4
    club/<game>.png    export-club-scenes.mjs (the Dance Club games' sketches: prototypes/dance-club, dance-machine,
                       air-hockey, shot at the window's shape)
Out: unity/Assets/Resources/Posters/<id>.png.bytes (the rooms' games; the club's as club-<game>, into CLUB_REPO's when
that is set: the club's games were made in a worktree of their own) and Resources/Yard/page/posters/<id>.png.bytes (the
yard's, beside the Yard Games page's other pictures), with <id>-lock.png.bytes for a game that can be locked: TextAssets
decoded at run time off the main thread (ScreenHost.DecodeAhead, the yard page's CharactersPageView.Ahead), full size.
"""
import json
import os
import sys

import numpy as np
from PIL import Image, ImageEnhance

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, "..", "..", ".."))
sys.path.insert(0, HERE)
from lettering import title  # noqa: E402

PARK = os.path.join(REPO, "unity", "Assets", "Resources", "Park", "cards")
SCENES = os.path.join(REPO, "webgame", "test", "out", "game-posters")
OUT = os.path.join(REPO, "unity", "Assets", "Resources", "Posters")
OUT_CLUB = os.path.join(os.environ.get("CLUB_REPO") or REPO, "unity", "Assets", "Resources", "Posters")
OUT_YARD = os.path.join(REPO, "unity", "Assets", "Resources", "Yard", "page", "posters")
WX, WY, WW, WH = 120, 83, 1268, 715          # the window in the card picture (park.json: card.at + win + mask.at)
CAP = 100                                     # the title's cap height in the window (px; the park's Squish Hop: ~100)

# each poster: its scene, the part of it to show (x, y, w, h as fractions of the scene; None: all, cut to fill), the
# name and where its middle goes (fractions of the window), its widest (a fraction of the window's width)
YARD = {"hoop": "Hoop Shot", "dunk": "Bounce Dunk", "climb": "Hoop Climb", "soccer": "Penalty Kick", "hop": "Hopscotch",
        "tramp": "Bounce Up!", "slide": "Slide & Splash!", "corn": "Cornhole", "pong": "Ping-Pong"}
POSTERS = {
    "sleepover": {"scene": "sleep.png", "crop": (170 / 832, 52 / 384, 492 / 832, 277.5 / 384), "name": "Shh! Sleepover", "at": (0.5, 0.13), "max": 0.66, "lock": True},
    "feed": {"scene": "feed.png", "crop": None, "name": "Feed the Squad", "at": (0.56, 0.13), "max": 0.62, "lock": True},
    "bath": {"scene": "bath.png", "crop": None, "name": "Bubble Scrub", "at": (0.5, 0.12), "max": 0.6, "lock": True},
}
CLUB = {
    "club-beat": {"scene": "club/beat.png", "crop": (0.07, 0.0, 0.86, 0.86), "name": "Drop the Beat", "at": (0.5, 0.12), "max": 0.62},
    "club-machine": {"scene": "club/machine.png", "crop": None, "name": "Dance Machine", "at": (0.5, 0.12), "max": 0.62},
    # (the name on the table's near end: Mittens's face at the top)
    "club-hockey": {"scene": "club/hockey.png", "crop": (0.0, 0.0, 1.0, 1.0), "name": "Air Hockey", "at": (0.5, 0.86), "max": 0.55},
}
for gid, P in CLUB.items():
    POSTERS[gid] = dict(P, lock=True, club=True)
for gid, nm in YARD.items():
    POSTERS[gid] = {"scene": "yard/" + gid + ".png", "crop": None, "name": nm, "yard": True, "lock": True}


def cover(img, w, h, crop=None):
    """The scene cut to `crop` (fractions), then scaled to fill w x h (cut at the sides or top and bottom, centred)."""
    if crop:
        x, y, cw, ch = crop
        img = img.crop((round(x * img.width), round(y * img.height), round((x + cw) * img.width), round((y + ch) * img.height)))
    s = max(w / img.width, h / img.height)
    nw, nh = max(w, round(img.width * s)), max(h, round(img.height * s))
    img = img.resize((nw, nh), Image.LANCZOS)
    l, t = (nw - w) // 2, (nh - h) // 2
    return img.crop((l, t, l + w, t + h))


def grey(img):
    """The locked look (CSS saturate(.3) brightness(.78))."""
    a = img.getchannel("A")
    rgb = ImageEnhance.Color(img.convert("RGB")).enhance(0.3)
    rgb = ImageEnhance.Brightness(rgb).enhance(0.78)
    out = rgb.convert("RGBA")
    out.putalpha(a)
    return out


def make(gid, P, frame, mask, inner):
    scene = Image.open(os.path.join(SCENES, P["scene"])).convert("RGBA")
    # (the yard scenes: a row or two of the page under the box's last line; cut a sliver off the foot first)
    if P.get("yard"):
        scene = scene.crop((0, 0, scene.width, scene.height - 6))
    win = cover(scene, WW, WH, P.get("crop"))
    win = Image.alpha_composite(win, inner)
    # the name: where the poster had its own (the yard's), or the poster's place for it
    if P.get("yard"):
        tj = json.load(open(os.path.join(SCENES, "yard", gid + ".json")))["title"]
        bx, by, bw, bh = tj["box"]
        at, widest = (bx + bw / 2, max(0.12, by + bh / 2)), min(0.64, max(0.5, bw * 1.25))
    else:
        at, widest = P["at"], P["max"]
    # (the park's cards: their names arched, the letters leaning, as the park's first cards had them)
    cap, arch, tilt = P.get("cap", CAP), P.get("arch", 0.0), P.get("tilt", 2.5)
    t = title(P["name"], cap, arch=arch, tilt=tilt)
    if t.width > widest * WW:
        t = title(P["name"], cap * widest * WW / t.width, arch=arch, tilt=tilt)
    tx = int(round(at[0] * WW - t.width / 2))
    ty = int(round(at[1] * WH - t.height / 2))
    tx, ty = max(4 - int(t.width * 0.04), min(WW - t.width + int(t.width * 0.04) - 4, tx)), max(-int(t.height * 0.12), ty)
    lay = Image.new("RGBA", win.size, (0, 0, 0, 0))
    lay.paste(t, (tx, ty), t)
    win = Image.alpha_composite(win, lay)
    out = {}
    for kind, w in (("", win), ("-lock", grey(win))):
        if kind and not P.get("lock"):
            continue
        card = Image.new("RGBA", frame.size, (0, 0, 0, 0))
        w = w.copy()
        w.putalpha(Image.fromarray((np.asarray(w.getchannel("A"), np.float32) * np.asarray(mask, np.float32) / 255).astype(np.uint8)))
        card.paste(w, (WX, WY), w)
        card = Image.alpha_composite(card, frame)
        out[kind] = card
    return out


def relock(gid, frame, mask):
    """A locked poster made from the open one (its scene not at hand): the window greyed, the frame put back over it.
    (2026-12-16: Feed Squad's and Bubble Scrub's were made this way when a fridge and a tub started opening them.)"""
    path = os.path.join(OUT, gid + ".png.bytes")
    card = Image.open(path).convert("RGBA")
    w = grey(card.crop((WX, WY, WX + WW, WY + WH)))
    w.putalpha(Image.fromarray((np.asarray(w.getchannel("A"), np.float32) * np.asarray(mask, np.float32) / 255).astype(np.uint8)))
    out = Image.new("RGBA", card.size, (0, 0, 0, 0))
    out.paste(w, (WX, WY), w)
    out = Image.alpha_composite(out, frame)
    lp = os.path.join(OUT, gid + "-lock.png.bytes")
    out.save(lp, format="PNG", optimize=True)
    print(gid + "-lock (relock)", out.size, os.path.getsize(lp) // 1024, "KB")


def main(ids):
    relocks = [i[len("relock:"):] for i in ids if i.startswith("relock:")]
    ids = [i for i in ids if not i.startswith("relock:")]
    park = Image.open(os.path.join(PARK, "hop.png")).convert("RGBA")
    mask = Image.open(os.path.join(PARK, "squish-mask.png")).getchannel("A")
    inner = Image.open(os.path.join(PARK, "squish-over.png")).convert("RGBA")
    # the frame: the park card with its window cut out
    fa = np.asarray(park, np.float32).copy()
    m = np.asarray(mask, np.float32) / 255
    fa[WY:WY + WH, WX:WX + WW, 3] *= (1 - m)
    frame = Image.fromarray(fa.clip(0, 255).astype(np.uint8), "RGBA")
    os.makedirs(OUT, exist_ok=True)
    if relocks:
        for gid in relocks:
            relock(gid, frame, mask)
        return
    os.makedirs(OUT_YARD, exist_ok=True)
    os.makedirs(OUT_CLUB, exist_ok=True)
    for gid, P in POSTERS.items():
        if ids and gid not in ids:
            continue
        if not os.path.exists(os.path.join(SCENES, P["scene"])):
            print(gid, ": no scene", P["scene"])
            continue
        for kind, card in make(gid, P, frame, mask, inner).items():
            path = os.path.join(OUT_YARD if P.get("yard") else OUT_CLUB if P.get("club") else OUT, gid + kind + ".png.bytes")
            card.save(path, format="PNG", optimize=True)
            print(gid + kind, card.size, os.path.getsize(path) // 1024, "KB")


if __name__ == "__main__":
    main(sys.argv[1:])
