# Character model fixes: the Duchess playbook

Everything we changed to get Duchess's body looking right (Dec 5–6, 2026), why, and how to apply the same fixes to the other characters. Mittens was done next (Dec 6). Section 5 lists what Duchess got from his fixes. Later on Dec 6 the fixes went out to every character in the Pet Shop, Snack Shack and Fruit Patch groups (section 6).

The code lives in `rive-rig.js` (the shared Pet Shop rig), `pet-defs.js` (each character's settings) and `pet-anims.js` (the moves). These changes are in the design project only, not yet in the Unity app.

---

## 1. What was wrong and how it was fixed

### 1.1 Paws vanishing, popping or sitting on her back when she turns

**What you saw:**
- From the side and back, her near front paw sat on her back.
- The paws vanished or popped from one frame to the next at about 115° and 245°.
- After the first fix, the paws also disappeared in the front view.

**Why:** each paw was sorted in front of or behind the body by comparing it with the body's *centre*. On a big round fluffy body, a paw can be behind the centre and still be outside the body, or in front of the centre and still inside it. So the paw flipped layers in one frame.

**First try (rejected):** "arm cut" moved the arm behind the body past a fixed depth. That depth was measured at rest, where her arms sit shallow, so the cut also hid the paws when she faced you.

**Fix: surface occlusion (`armOcc`).** Each frame, each paw is tested against the *surface* of the body and the head at the paw's spot on screen:
- **In front of the surface:** the paw is drawn normally.
- **Passing through the edge:** the real arm moves behind the body. A copy of the paw is drawn where it would normally sit, with its transparency following how deep it is. The paw fades through the body edge instead of popping.
- **Sticking out past the body:** nothing changes, so it never flickers.

**Settings for Duchess:**
- `armOcc: true`.
- `armZ: 15` (was 6), so from the side her paws sit at the front of her chest, not in the middle of her side.

**How it was checked:** a turn frozen every 2°. Before, the paw popped in one frame. After, it slides behind the body edge over about 130–170°, and the paws stay in front in the front view.

**Fade vs hard edge (Dec 6):** a hard-edged version was tried (the paw stayed solid and the body's edge slid over it). You chose to keep the **fade**: a paw passing the body's edge fades through it, and so does the strip where an ear meets the head.

**Tail fade (Dec 6):** the whole tail used to jump from behind the body to in front of it in one frame as the character turned (about 122° and 302°). With `tailFade: true` it fades in front of the body over about 18° of turning, the same way the paws do. Mittens and Duchess have it.

**Follow-up fix (Dec 6, found while doing Mittens):** the test used the paw's *resting* depth. A paw brought in front of the tummy or the face (eating, bathing, waving, yawning, rubbing an eye) counted as inside the body and was hidden. Duchess ate with no paw, and the cookie floated by her cheek. Now, for this test only, a front paw always counts as sitting just outside the body or head surface behind it. At rest nothing changes, and both characters' turns are identical to before.

### 1.2 Feet showing as pale ovals in front of her coat

**What you saw:** when turned, a foot came in front of her fluffy body and looked like a pale oval with no line on top.

**Fix:** `footK: -20` (default -10) keeps her feet behind the coat. Only the toes peek out below it, with their outline. You said the legs were fine after this.

**Mittens had the same problem** ("the legs pop up to the front and don't stay under the body, and they're missing their black border"). From about 10° his near foot jumped in front of his body, and the body hid the top of its line. He now has `footK: -20` too. Look for this on every character: turn them slowly and watch the feet between 0° and 60°.

### 1.2b Ears jumping up when turning (Mittens, Dec 6)

**What you saw:** while turning, an ear suddenly popped up and looked higher.

**Why:** a standing ear was in front of or behind the head depending on where its root was. It switched in one frame (Mittens at about 28°, 160°, 208° and 342°), and its whole root suddenly showed on the head.

**Fix: sliding ears (`earSlide`).** The ear is always drawn in front of the head, through a "mask" in the head's shape:
- **Mask in place:** the ear looks exactly as when it was behind the head.
- **As the ear's root turns toward you:** the mask slides away, so the root comes out from behind the head's edge gradually (over about 15°).
- **The mask's dark rim:** it fades as soon as the mask moves, or it would show as a line crossing the ear.

Floppy ears already had their own sliding version (fixed from behind on Dec 6, section 6.2). Duchess's ears switched the same way (around 22°); she has `earSlide` too since Dec 6.

### 1.3 Borders (outlines) in the wrong places

| What you saw | Cause | Fix (rig-wide) |
|---|---|---|
| A brown line along the tail | The tail's white shine stripe had its own outline | The shine stripe has no outline (`data-nol`) |
| Ghost rings at the shoulders | An arm's stretch tube faded in and out, but its outline stayed solid | The tube's outline copies the tube's transparency |
| A dark oval showing through her back (inside the tail curl) | The arm's shadow on the body showed even when the arm was behind her | The arm shadow only shows while that arm is in front of the body |
| A ring at the tail root | The soft fur blob over the root had an outline | The blob has no outline and is off on 3D tails |
| The line thicker at the tail root than along the tail | Extra "root flare" strokes were outlined alongside the tail | Root flare off on 3D tails |
| No line around the end of the tail where it meets the body | A rule skipped the outline for the first 16% of the tail | Removed: a 3D tail is outlined all the way round again |
| Dunkie's donut had no line at all (Dec 6) | His body sits in a group masked to cut the hole and the bite, and masked shapes got no line | The mask is marked as a hole cut: the body gets its line, and the hole's rim and the bite get one too (Snack Shack rig) |
| Dunkie's bite looked like a window (Dec 6) | The bite was a thin circle cut through the whole donut, flat to the screen, so turning him showed a round hole through his side | The bite is deeper and shows bitten dough (crumb, air pockets, a crust line where the glaze broke). The see-through notch only shows where the front and back of the cut line up, so it closes as he turns, and side-on you see the bitten wall instead |
| Dunkie's bite looked round (Dec 6) | The bite was 3 big round scoops | One bite with 5 tooth marks along its edge (little scallops with points between them), and the glaze no longer sticks out at its points |
| Dunkie's bite, turning (Dec 6) | Side-on, the crumb covered a big block of the top that was never bitten; two loose crumbs floated in the bite; the tooth notches shrank to dark beads | The crumb follows the real cut: a band on the face along the tooth-mark edge, and the bitten wall through the thickness only where it faces you. The loose crumbs are gone, and a tooth notch too thin to see through is no longer drawn |
| Dunkie's bite still looked round (Dec 6) | One big round cut with small tooth marks | The classic cartoon bite: three scallops close together, with points between them, fitted so enough dough is left between the bite and the hole. A see-through spot only shows where it opens to the outside of the donut |
| Dunkie's bite looked doubled when he turned a little (Dec 6) | The glaze inside the bite on the front was never removed, so in his idle look-around a pink strip and a second scalloped edge showed beside the bite | Inside the bite is now the darker bitten dough (no line); the light crumb edge and its crust line are only where the glaze breaks off |
| Dunkie's bite closed up when he turned (Dec 6) | The see-through part needed the front and back of the cut to line up, and the donut is thick, so a few degrees of turn closed it; the body's outline still went round the bitten rim, so the donut looked round again with little windows | The body's outline leaves out the bitten rim. The bite is cut along its front edge wherever it is also open a quarter of the way in, with a thin strip of bitten wall between, so it stays a deep notch in the outline while he looks around. At big turns (spins) the depth goes to the far side, and the bite's far edge becomes the outline |

### 1.4 Tail shape

- **Too thick:** use `tailK`, not `tailW`. `tailW` only thins the stroke. The root fur blob follows `tailK`, so with `tailW` the blob stuck out as a ring and the tail lost its line. Duchess `tailK 8 → 5`; Mittens `7 → 4.6`.
- **Too high, "looks broken, not a rounded corner":** the root moved lower, and the path turns sideways while it drops. From behind, a drop that is all depth collapses into a straight line and a sharp corner. From the side the tail is now a J, not a V.
- **Too long (twice):** now 7 points, a short upward flick by her right hip.

### 1.5 Jumps

- **No arm stretch at all in a jumping move.** In any move where the body lifts 1.5 or more, the paws stay within reach of the shoulder for the whole move, including the crouch and the landing. The stretch tube never shows. Rig-wide.
- **Air tilt:** when a character tilts in the air, the side that goes up raises its paw and foot a little. Rig-wide.
- **Duchess's own jumps:** Dainty hops, Side hops, Twirl jump, Pounce and Startled jump.
- **Mittens has the same five jumps** (Dec 6), with his own wording. They are in the Jumps group for both of them.
- **Twirl jump** (a real jump turn, from ballet and figure skating):
  - **Get ready:** her eyes find a spot, she bends deep and twists the other way first.
  - **Take-off:** the turn starts as she pushes off.
  - **In the air:** she turns at one even speed, with no whip and no blur.
  - **The pose:** one paw raised at about 70°, the other paw down, one foot tucked and the other pointed down.
  - **The head:** it stays toward you, then whips round first.
  - **Landing:** her arms open to slow the turn, and she lands facing you with a ta-da.

### 1.6 Poppy and Prickle (head is the whole body)

Their paws now turn with the head when they look left and right. Rig-wide, for characters whose head is the body.

### 1.7 Space between the paws and the body

Distances are in rig units, the same units used for the hand distances on Nov 14.

**History:**
- **Nov 14:** the paws of Mittens, Biscuit, Waffles, Truffle, Ribbit, Bean, Zippy and Duchess were set to the same distance, 38 apart. Your choices went "same as Duchess", then 45, then 38.
- **Then Duchess alone:** you asked to change only her hand distance, so she went back to 52 apart (her original). The other seven stay at 38.
- **Dec 6, Mittens:** you asked for 5 more space between his hands and his body. Each paw moved 5 further out, so he is now about 48.8 apart (was 38.8). Setting: `armGap: 5`.

**How `armGap` works:**
- **Every regular pose** (standing, waving, turning, jumping): the paw sits 5 further from the body. The whole arm moves out, so a raised paw keeps the gap too.
- **Reaching moves** (eating, rubbing an eye, touching the tummy): the gap closes as the paw reaches in, and is gone by the time the paw has moved 8 inward. These moves end exactly where they did before. Without this, his arm stretched and a small arm tube showed while he ate.
- **The arm's length** (for the stretch tube and the no-stretch rule in jumps) is measured without the gap, so the gap alone never shows a tube.

**Checked:** all 69 of Mittens' moves show the arm tube in exactly the same frames as before (scratch `fry/tubegap.js`).

**For another character:** set `armGap` to the extra space you want. Their hand moves already adapt.

### 1.8 No arm extensions in Yawn, Wave left and Wave right (Dec 6)

- **What was wrong:** as an arm swung up for the yawn or the wave, the paw went out to the arm's full reach and a stretched tube joined it to the shoulder. Passing the side on the way up and down, it showed as a long rod.
- **The fix:** for the whole of these three moves, every arm keeps its own length, the same rule as in jumps. Pet Shop paws stay within 8 of the shoulder; the other groups' paws stay at their resting distance. The arms still rise and wave; the tube never shows.
- **Rig-wide:** every character, plus the house fidgets with the same names, and the yawn that creatures without a habit of their own use.
- **Checked:** the tube in all characters, before (visible) and after (none).
- **Follow-up (Dec 6, yawn height):** the user asked for the yawn's arms not to go all the way up. The stretch now peaks with the arms out and a little up (100 instead of 150), so the paws stay below the head. One shared yawn, so every character and the house fidget change together.

---

## 2. Already on for everyone vs turned on per character

**Rig-wide (already applies to every Pet Shop character):**
- Outline fixes: the tail shine line, ghost rings, the arm shadow through the back, the tail root ring, the root flare, and the outlined root end.
- No arm stretch in jumps.
- No arm stretch in Yawn, Wave left and Wave right (every group, Dec 6).
- The air-tilt paw and foot.
- Poppy and Prickle's paws turning with the head.

**Per character (turned on in `pet-defs.js` or that character's settings):**

| Setting | What it does | Duchess | Mittens |
|---|---|---|---|
| `armOcc: true` | Paws fade through the body edge when turning (no pops, no paws on the back) | on | on |
| `armZ` | How far forward the paws sit (seen from the side). About 0.6 × the body's width radius | 15 | 13 (was 9) |
| `footK` | Feet drawn behind the coat (lower = further behind) | -20 | -20 |
| `earSlide: true` | Standing ears come out from behind the head gradually instead of jumping | on (Dec 6 rollout) | on |
| `tailFade: true` | The tail fades in front of / behind the body when turning instead of jumping | on | on |
| `armGap` | Extra space between the paws and the body (closes when a paw reaches in to eat, rub an eye...) | - | 5 |
| `tail3` | The 3D tail path (root low, round bend, length) | 7 points | unchanged |
| `tailK` | Tail thickness (use this, not `tailW`) | 5 | 4.6 |

Since Dec 6 the rest of the Pet Shop has these too, wherever they apply. Section 6.1 has each character's values.

Mittens' and Duchess's own settings live in different files. Mittens' are in `rive-rig.js` (`DEFS.mittens`); the other Pet Shop characters' are in `pet-defs.js`.

---

## 3. Checklist for applying it to a character

1. **Film the turn** with time frozen, every 2° (scratch `fry/turnstatic.js`), from the front, side, back and the angles in between. Note where:
   - a paw pops;
   - a paw sits on the back;
   - a paw vanishes in the front view;
   - a foot shows as a pale oval;
   - the tail line breaks.
2. **Turn on `armOcc`.** Check:
   - the front view still has both paws in front;
   - the paws fade through the body edge, not in one frame;
   - nothing that sticks out past the body flickers.
3. **Set `armZ`** so that from the side the paws sit at the front of the chest. Too low (Mittens at 9) and the paws look see-through in the front view.
4. **Check every move, not only the turn.** Run scratch `fry/occscan.js` (or `fry/occscan2.js`, which also covers the Snack Shack and Fruit Patch rigs). It plays every move and lists the frames where a paw fades while the character faces you. Only paws tucking at the body edge during looks and spins should remain. Anything in eating, bathing, waving or yawning is a bug. Compare it with `armOcc` off (`fry/occshot.js`).
5. **Feet:** if a foot shows in front of the body without its top line, lower `footK` (Duchess and Mittens -20). Check 0–60° and 250–340° frame by frame (`fry/partflips.js` lists every angle where a part changes layer).
5b. **Ears:** if an ear switches in front of the head in one frame (`fry/partflips.js` shows `head < earL` appearing), turn on `earSlide`.
6. **Tail** (only for characters with a 3D `tail3`):
   - thickness with `tailK`;
   - root low and the bend round from behind;
   - the outline goes all the way round the root end;
   - no brown line and no ring.
7. **Jumps:** no stretch tube in any jumping move (scratch `fry/tubes.js`). Tilted jumps raise the right paw.
8. **Pages:** All Creatures, Loading Screens, Main Menu, Squad House v6, Squad Lobby v2, Squad Select v2, Yard Mini Games and film-studio all load with no errors. Bump the `?v=` and add a dated note to `CLAUDE.md`.

**About the tail fold:** any tail that lies along the floor shows a tight fold from one or two angles (Mittens and Duchess around 75° and 255°). At that angle the tail's lowest part points straight at you. Moving the fold to the back view is what made Duchess's tail look broken. Mittens' smooth 4-point curve was kept, because rebuilding it with more points made an L shape in the side views.

**Gotchas:**
- In `pet-defs.js`, keep comments on their own line. A `//` placed mid-line once commented out the colour settings after it.
- The paw copies use ids from a counter, not `Math.random`. Using `Math.random` shifted the idle look-arounds.
- Pin `Math.random` when filming before and after, or the idle moves differ between the two.

---

## 4. Status per character

| Character | Paws when turning (`armOcc`, `armZ`) | Feet (`footK`) | Ears (`earSlide`) | Tail | Space between paws and body | Jumps |
|---|---|---|---|---|---|---|
| Duchess | done (on, 15); paws at the face fixed Dec 6 | done (-20) | done Dec 6 (rollout) | done, with tail fade | 52 apart (her own distance), no `armGap` | done, with her own 5 jumps |
| Mittens | done Dec 6 (on, 13) | done Dec 6 (-20) | done Dec 6 | thinner (tailK 4.6), shared tail fixes, path kept, tail fade | `armGap: 5` (about 48.8 apart, was 38.8) | no stretch, air tilt (rig-wide) |
| Rest of the Pet Shop (Dec 6) | done (section 6.1; Tilly, Pico and Puddles have wings) | done where the feet sat behind (Nibbles, Clover, Chilla, Mimi and Ribbit keep theirs in front) | done for standing ears; Biscuit's and Mama Paws' floppy ears fixed from behind (6.2) | tail fade on every 3D tail | 38 apart (Nov 14) | no stretch, air tilt (rig-wide) |
| Snack Shack + Fruit Patch (Dec 6) | done: paws fade behind the body (6.3) | - | - | - | unchanged | no stretch, air tilt (rig-wide) |
| Other groups | not yet | not yet | not yet | - | - | no stretch, air tilt (rig-wide) |

---

## 5. Did the Mittens work help Duchess too? (Dec 6)

**What Duchess got from it:**
- **Paws at her face and tummy:** fixed. Since the first paw fix she had been eating with no paw (the cookie floated by her cheek), and bathing, waving and yawning had the same problem. Her paws now show properly in all of these.
- **Tail fade:** turned on for her too (`tailFade` in `pet-defs.js`). Her tail fades in front of and behind her body as she turns, instead of jumping at about 118°.

**What she already had from her own fixes:** the paw fade through the body edge (`armOcc`) and her feet staying under her coat (`footK -20`).

**What she did not get:**
- **Gradual ears (`earSlide`):** at the time her ears still flipped in front of her head at about 22°. Turned on for her later on Dec 6 with the rollout (section 6).
- **Extra paw space (`armGap`):** that was only for Mittens. Her paws stay at the 52 apart you chose for her.

---

## 6. Rolled out to Pet Shop, Snack Shack and Fruit Patch (Dec 6)

You asked for the Mittens and Duchess fixes on every character in the Pet Shop, Snack Shack and Fruit Patch groups. Each character was turned all the way round with time frozen, every 2° (scratch `fry/turnpop.js`: a contact sheet per character plus a list of "pops", where the picture changes far more in one 2° step than in the steps around it). The same scan ran on the old files and the new files.

### 6.1 Pet Shop (the rig in `rive-rig.js`)

Their turns had the same problems as Mittens and Duchess:
- The far paw went behind the body in one frame (about 20°), and the near paw sat on the back (about 90–150°).
- The near foot jumped in front of the body (about 4–12°).
- Standing ears flipped in front of the head in one frame (about 15° and 160°).
- The 3D tail jumped in front of the body (about 118°).

What each character got (settings in `pet-defs.js`, and at the end of `pet2-defs.js` for the newer ones):

| Character | `armOcc` | `armZ` | `footK` | `earSlide` | `tailFade` |
|---|---|---|---|---|---|
| Biscuit | on | 12.5 (was 9) | -20 | floppy ears (see 6.2) | on |
| Truffle | on | 14 (was 9) | -20 | on | on |
| Nibbles | on | 14.5 (was 13) | kept (+2) | on | no 3D tail |
| Quill | on | kept (12.5) | -20 | not used (his ears sit under the spines) | no 3D tail |
| Waffles | on | 12.5 (was 9) | -20 | on | on |
| Poppy | on | kept (13) | -20 | on | no 3D tail |
| Mama Paws | on | 17 (was 13) | -20 | floppy ears (see 6.2) | no 3D tail |
| Ribbit | on | 14 (was 9) | kept | no ears | no 3D tail |
| Clover, Chilla, Mimi | on | kept (15 / 14 / 13) | kept (+4) | on | on |
| Bean | on | 12.5 (was 9) | -20 | floppy ears behind the head (already fine) | on |
| Zippy | on | 11.5 (was 9) | -20 | on | on |
| Tilly, Pico, Puddles | wings, not paws | - | kept | - | on |
| Duchess | (already) | (already) | (already) | **now on** | (already) |
| Mittens | already done | | | | |

- `armZ` is about 0.6 × the body's width radius, so from the side the paws sit at the front of the chest. It was only ever raised, never lowered.
- Nibbles, Clover, Chilla and Mimi keep their feet: their big feet sit in front of the body on purpose, and `footK -20` would hide them from the front.
- Ribbit keeps his feet too: a frog's feet are meant to show in front.

**Oval heads (found during the rollout):** the paw test treated every head as a ball as tall as it is wide. Poppy's head is 38 wide and only 27 tall, so a paw by her side (in Stinky) counted as inside her head and vanished; Quill's paw faded a little in his idle. The test now uses each head's own height (also Duchess and the other oval heads).

**Checked:** every move of every Pet Shop character (scratch `fry/occscan2.js`). The only paws that fade or go behind while the character faces you are in look, spin, Look left and right, dances and the pokes that turn them round. That is the far paw tucking at the body edge, the same as on Mittens and Duchess. Stinky and the eating moves look the same as before.

### 6.2 Floppy ears from behind (Biscuit, Mama Paws)

Their floppy ears (the round "lobe" ears) are drawn through a mask in the shape of the head, and the mask slides away so the ear comes out from behind the head. From behind, the ear is on the other side of the screen, but the mask still slid the same way, toward the ear. It cut a white crescent between the ear and the head (about 170° and 192°) and left slivers of ear. Now the slide flips direction when the head faces away. The front views don't change.

### 6.3 Snack Shack and Fruit Patch (the rig in `rive-generic.js`)

These characters are drawn by a different rig, so the paw fix was rebuilt there as `occArm` (for the 40 characters in `OCCA`, all with paws that hinge like Mittens').

**What was wrong:**
- Mallow, Bao, Dunkie, Frybo, Bunbun, Scoop, Boba and Chef Bun: a paw going round the back simply vanished (at about 170°) and popped back (at about 190°).
- The 3D-kit snacks and fruits, Choco, Pina, Avo, Berri and Kiwi: a paw jumped from in front of the body to behind it in one frame.

**The fix (same idea as `armOcc`):**
- While a paw goes behind the middle of the body (over two paw radii), the paw itself goes behind the body, and a copy of it fades out in front. Where the paw was in front before, it is still fully in front (Melo's paws rest right at the middle, on the rind edge).
- Where the paw sticks out past the body, both are drawn, so it stays solid. Over the body only the fading copy shows, so the paw slides behind the edge instead of popping.
- Once behind, the paw stays drawn behind the body, never hidden. From the back you see the paws peeking out at the sides, like the Pet Shop.
- In front, the paw sits exactly where it always did, so the front view doesn't change.

Shelly (Pet Shop, drawn by this rig) has no paws, so nothing changed for her. Lemmy, Melo, Peachy, Pitaya and Tutti are drawn by their own fruit code; see the status table for their results.
