# The start-up screen's squishies as frames (Resources/Launch/squad/<key>/<nn>.png): sit.mjs's `popjump` (POPJUMP=1
# LIFT=4: next to none of the rig's own lift, the screen does the jump), a snapshot every 48 ms (sit.mjs ... popjump 84 3:
# 28 of them, 0 to 1296 ms): the crouch, the take-off, hands and face up, the fall, the squashed landing, the rebound,
# stood. Each cut out by sit-cut.cjs with the rig's own shadow taken out (the screen draws one on the ground). A
# squishy's frames share one box (their feet on its bottom), scaled so its first frame stands STAND px tall.
#   python3 frames.py <out dir of sit.mjs> <Resources/Launch/squad>
import sys, os, re, glob, subprocess
from PIL import Image
src, dst = sys.argv[1], sys.argv[2]
STAND = 380
SHADOW = re.compile(r'<ellipse fill="#6a1b9a" opacity="[0-9.]+"[^>]*>(</ellipse>)?')   # (it fades as they rise)
keys = sorted({os.path.basename(f).split('-popjump')[0] for f in glob.glob(os.path.join(src, '*-popjump*-00.svg'))})
pairs, frames = [], {}
for k in keys:
    fs = sorted(glob.glob(os.path.join(src, f'{k}-popjump*.svg')), key=lambda f: int(f[-6:-4]))
    frames[k] = len(fs)
    for i, f in enumerate(fs):
        clean = os.path.join(src, f'clean-{k}-{i:02d}.svg')
        open(clean, 'w').write(SHADOW.sub('', open(f).read()))
        pairs.append(f'{k}-{i:02d}={clean}')
subprocess.run(['node', 'sit-cut.cjs'] + pairs, check=True)
for k in keys:
    ims = [Image.open(f'cut-{k}-{i:02d}.png') for i in range(frames[k])]
    box = None
    for im in ims:
        b = im.getchannel('A').point(lambda a: 255 if a > 8 else 0).getbbox()
        box = b if box is None else (min(box[0], b[0]), min(box[1], b[1]), max(box[2], b[2]), max(box[3], b[3]))
    sb = ims[0].getchannel('A').point(lambda a: 255 if a > 8 else 0).getbbox()
    f = STAND / (sb[3] - sb[1])
    os.makedirs(os.path.join(dst, k), exist_ok=True)
    for i, im in enumerate(ims):
        c = im.crop(box)
        c.resize((round(c.width * f), round(c.height * f)), Image.LANCZOS).save(os.path.join(dst, k, f'{i:02d}.png'), optimize=True)
    print(f'("{k}", {round((box[2] - box[0]) * f)}, {round((box[3] - box[1]) * f)}, {round(((sb[0] + sb[2]) / 2 - box[0]) * f)}),')
print('frames', set(frames.values()))
