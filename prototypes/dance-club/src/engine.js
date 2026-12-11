// Drop the Beat: the Dance Room's game, its rules with no drawing and no sound (the page and tools/bots.mjs run this file).
// You build a song, then press PLAY. The BUILD: 8 timeline slots (2 rows of 4, played 1..8), each holding one of the 10
// clips (5 pairs: 1A+1B, 2A+2B ...). No sound effects: only songs. A clip followed directly by its partner (A then B of
// the same pair) joins smoothly and scores; unrelated neighbours still play but clash a little; empty slots are skipped.
// `plan(slots)` turns the build into the song's timeline (which clip when, which effect when), `buildScore(plan)` rates
// the build 0..100, and `Hype` is the crowd's energy while the song plays: it starts from the song, each clip that
// begins (a pair joined most) bumps it, and it sags back to a floor the build sets.
// A slot is `null` or `{ t: clip index }`. Times are seconds of the song (0: its first beat).
(function (root) {
  const clamp = (v, a, b) => Math.max(a, Math.min(b, v));
  const SLOTS = 8;

  // ---- the clips: 5 pairs, A (intro / verse: a build at its end) and B (the chorus: the drop), each pair with its own
  // key, tempo and sound (music.js has the synth for each). Later a clip can be an audio file instead: `src` (see README).
  const PAIRS = [
    { name: 'Bubblegum Bounce', style: 'happy pop', bpm: 100, cols: ['#ff5fa8', '#ffd84a', '#4fe3ff'] },
    { name: 'Neon Paws', style: 'synthwave', bpm: 108, cols: ['#3fe0ff', '#ff3fd0', '#9b6bff'] },
    { name: 'Jelly Jam', style: 'disco funk', bpm: 116, cols: ['#ffa53d', '#5dff8a', '#ff5f7e'] },
    { name: 'Laser Kitty', style: 'rave', bpm: 124, cols: ['#5dff8a', '#b06bff', '#3fe0ff'] },
    { name: 'Moon Mochi', style: 'lo-fi', bpm: 92, cols: ['#b06bff', '#ff9ad0', '#6bd5ff'] },
  ];
  // a clip's form, in bars of four beats
  const FORM = { A: [['intro', 1], ['groove', 2], ['build', 1]], B: [['drop', 6]] };
  const TRACKS = [];
  PAIRS.forEach((P, p) => ['A', 'B'].forEach(side => {
    const form = FORM[side], bars = form.reduce((a, s) => a + s[1], 0);
    // id: the tile's label ("1A"); `src` (an audio file) and `synth` (a function) are filled in by music.js
    TRACKS.push({ id: (p + 1) + side, pair: p, side, name: P.name, part: side === 'A' ? 'verse' : 'chorus', style: P.style, color: P.cols[0], cols: P.cols, bpm: P.bpm, bars, form });
  }));

  const emptySong = () => Array.from({ length: SLOTS }, () => null);
  const newSlot = t => ({ t });
  // a build read back from storage: only what's valid
  function clean(slots) {
    const out = emptySong();
    if (!Array.isArray(slots)) return out;
    for (let i = 0; i < SLOTS; i++) { const s = slots[i]; if (s && Number.isInteger(s.t) && s.t >= 0 && s.t < TRACKS.length) out[i] = newSlot(s.t); }
    return out;
  }

  // ---- the song: the build's timeline -----------------------------------------------------------------------------------------
  // how a clip meets the one before it: 'joined' (its partner B after its A: smooth, a bonus), 'same' (the same pair, the
  // other way round or again: smooth, no bonus), 'clash' (unrelated: a rough transition), null (the first)
  const meet = (a, b) => (!a ? null : a.pair !== b.pair ? 'clash' : a.side === 'A' && b.side === 'B' ? 'joined' : 'same');
  function plan(slots) {
    const clips = []; let t = 0, beat0 = 0, prev = null;
    slots.forEach((s, i) => {
      if (!s) return;
      const T = TRACKS[s.t], spb = 60 / T.bpm, beats = T.bars * 4, dur = beats * spb;
      const c = { slot: i, track: s.t, T, start: t, dur, end: t + dur, spb, bpm: T.bpm, beats, beat0, join: meet(prev && prev.T, T) };
      // the sections' times (for the music and the drawing)
      let b = 0; c.secs = T.form.map(([name, bars]) => { const x = { name, b0: b, bars }; b += bars * 4; return x; });
      clips.push(c); prev = c; t += dur; beat0 += beats;
    });
    return { clips, length: t, beats: beat0 };
  }
  const clipAt = (p, t) => { let c = p.clips[0]; for (const x of p.clips) if (t >= x.start) c = x; return c; };
  // the song's beat at t (counted across the whole song: for the dancers' frames), and the clip it falls in
  function beatAt(p, t) { const c = clipAt(p, Math.max(0, t)); return (c ? c.beat0 + (t - c.start) / c.spb : 0); }
  // how far (s) t is from the nearest beat of the clip playing
  function beatDist(p, t) { const c = clipAt(p, Math.max(0, t)); if (!c) return 9; const x = (t - c.start) / c.spb; return Math.abs(x - Math.round(x)) * c.spb; }

  // ---- how good the song is: 0..100 -------------------------------------------------------------------------------------------
  // clips used (up to 40: 5 each of 8 slots), pairs joined (up to 48: 12 each, A then B, up to 4), minus 4 for each clash
  function buildScore(p) {
    const n = p.clips.length;
    if (!n) return { total: 0, fill: 0, joins: 0, clashes: 0 };
    const joins = p.clips.filter(c => c.join === 'joined').length, clashes = p.clips.filter(c => c.join === 'clash').length;
    const total = clamp(Math.round(40 * n / SLOTS + 12 * Math.min(4, joins) + 12 * (joins >= 1 ? 1 : 0) - 4 * clashes), 0, 100);
    return { total, fill: n, joins, clashes };
  }

  // ---- the crowd's hype while the song plays -----------------------------------------------------------------------------------
  // It starts at, and sags back to, a floor the song sets (the better the song, the higher); each clip that begins gives it
  // a bump (a pair joined most, a clash none). Nothing to tap, nothing to miss.
  const BANDS = [[0, 'low'], [25, 'groove'], [50, 'hype'], [80, 'wild']];
  const bandOf = e => { let b = 'low'; for (const [v, n] of BANDS) if (e >= v) b = n; return b; };
    class Hype {
    constructor(p, build) {
      this.plan = p; this.floor = 0.55 * build; this.h = this.floor; this.t = 0; this.sum = 0; this.clipN = 0; this.band = bandOf(this.h);
    }
    // a clip began (join: 'joined' | 'same' | 'clash' | null)
    clip(join) { this.clipN++; this.h = Math.min(100, this.h + (join === "joined" ? 22 : join === "clash" ? 0 : 8)); }
    // the song moved on to t: the hype sags to its floor
    step(t) {
      const dt = clamp(t - this.t, 0, 0.1); this.t = t;
      this.h = this.floor + (this.h - this.floor) * Math.exp(-0.25 * dt); this.sum += this.h * dt;
      const b = bandOf(this.h), changed = b !== this.band; this.band = b; return changed ? b : null;
    }
    get avg() { return this.t > 0 ? this.sum / this.t : this.floor; }
  }
  // the song's result: stars from the build and the hype (a song played to its end is one star)
  const STAR2 = 45, STAR3 = 70;
  const final = (build, hype) => 0.6 * build + 0.4 * hype;
  const stars = (build, hype) => { const f = final(build, hype); return 1 + (f >= STAR2) + (f >= STAR3); };

  // ---- the rewards (Shh! Sleepover's, SleepRewards.cs as of 2026-12-02; here the fun need `f`) ----------------------------
  // (the sketch has no difficulty step any more: it pays at the MEDIUM rates, x1.15 fun and coins)
  const REWARDS = {
    FUN_BY_STARS: [10, 30, 55, 75], FUN_BOOST: 1.15, SET_COIN_BASE: 10, COIN_STAR: [0, 1, 1.5, 2],
    // (C#'s Math.Round(.., AwayFromZero): Math.round is the same for these positive halves)
    funGain(st) { return Math.min(100, Math.round(this.FUN_BY_STARS[clamp(st, 0, 3)] * this.FUN_BOOST)); },
    funAfter(f, st) { return Math.min(100, Math.max(0, isNaN(f) ? 0 : f) + this.funGain(st)); },
    coins(st) { return Math.round(this.SET_COIN_BASE * this.COIN_STAR[clamp(st, 0, 3)]); },
  };

  root.DropBeat = { SLOTS, PAIRS, TRACKS, FORM, BANDS, bandOf, emptySong, newSlot, clean, plan, clipAt, beatAt, beatDist, buildScore, Hype, final, stars, STAR2, STAR3, REWARDS };
})(typeof window !== 'undefined' ? window : globalThis);
