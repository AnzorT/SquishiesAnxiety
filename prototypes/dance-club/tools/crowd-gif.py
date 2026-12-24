# The crowd moving, from tools/shots.cjs's frames (shots/frames/f*.png, the crowd at WILD, 0.11 s apart):
#   python3 tools/crowd-gif.py   -> shots/22-crowd-moving.gif (1x) and shots/23-crowd-3-frames.jpg (2x); the frames removed
import glob, os, shutil
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'shots')
fs = sorted(glob.glob(os.path.join(D, 'frames', 'f*.png')))
ims = [Image.open(f).convert('RGB') for f in fs]
small = [im.resize((im.width // 2, im.height // 2), Image.LANCZOS).quantize(colors=200, method=Image.Quantize.MEDIANCUT) for im in ims]
small[0].save(os.path.join(D, '22-crowd-moving.gif'), save_all=True, append_images=small[1:], duration=110, loop=0, optimize=True)
pick = [ims[0], ims[len(ims) // 3], ims[2 * len(ims) // 3]]
w, h = pick[0].size
strip = Image.new('RGB', (w, h * 3 + 16), (20, 10, 38))
for i, im in enumerate(pick): strip.paste(im, (0, i * (h + 8)))
strip.save(os.path.join(D, '23-crowd-3-frames.jpg'), quality=86)
shutil.rmtree(os.path.join(D, 'frames'))
print('22-crowd-moving.gif', len(small), 'frames;', '23-crowd-3-frames.jpg', strip.size)
