# The start-up screen's squishies (Resources/Launch/squad/<key>-up|land|stand.png): sit.mjs's `popjump` (POPJUMP=1)
# at the jump's top (snapshot 07: hands up, face tilted up), its landing (12: squashed) and standing (00, before the
# jump: eyes open; at its end they're still half shut), each cut
# out by sit-cut.cjs, the rig's own shadow taken out (the screen draws one on the ground that stays there as they
# jump). The three of a squishy share one box (their feet on its bottom), scaled so it stands 400 px tall.
#   python3 poses.py <out dir of sit.mjs> <Resources/Launch/squad>
import sys, os, re, glob, subprocess
from PIL import Image
src, dst = sys.argv[1], sys.argv[2]
os.makedirs(dst, exist_ok=True)
SHADOW = re.compile(r'<ellipse fill="#6a1b9a" opacity="[0-9.]+"[^>]*>(</ellipse>)?')   # (it fades as they rise)
keys = sorted({os.path.basename(f).split('-popjump')[0] for f in glob.glob(os.path.join(src, '*-popjump*-20.svg'))})
pairs = []
for k in keys:
    for pose, fr in (('up', '07'), ('land', '12'), ('stand', '00')):
        f = glob.glob(os.path.join(src, f'{k}-popjump*-{fr}.svg'))[0]
        clean = os.path.join(src, f'clean-{k}-{pose}.svg')
        open(clean, 'w').write(SHADOW.sub('', open(f).read()))
        pairs.append(f'{k}-{pose}={clean}')
subprocess.run(['node', 'sit-cut.cjs'] + pairs, check=True)
for k in keys:
    ims = {p: Image.open(f'cut-{k}-{p}.png') for p in ('up', 'land', 'stand')}
    box = None
    for im in ims.values():
        b = im.getchannel('A').point(lambda a: 255 if a > 8 else 0).getbbox()
        box = b if box is None else (min(box[0], b[0]), min(box[1], b[1]), max(box[2], b[2]), max(box[3], b[3]))
    sb = ims['stand'].getchannel('A').point(lambda a: 255 if a > 8 else 0).getbbox()
    f = 400 / (sb[3] - sb[1])
    for p, im in ims.items():
        c = im.crop(box)
        c = c.resize((round(c.width * f), round(c.height * f)), Image.LANCZOS)
        c.save(os.path.join(dst, f'{k}-{p}.png'), optimize=True)
    # the box, and where the stood one's middle is in it (its x), for the screen's table
    print(f'("{k}", {round((box[2] - box[0]) * f)}, {round((box[3] - box[1]) * f)}, {round(((sb[0] + sb[2]) / 2 - box[0]) * f)}),')
