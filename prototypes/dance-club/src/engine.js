// Drop the Beat: the Dance Room's game, its rules with no drawing and no sound (the page and tools/bots.mjs run this file).
// You build a song, then press PLAY. The BUILD: 4 timeline slots, each holding one of the 10 clips (5 pairs: 1A+1B,
// 2A+2B ...) and 4 beat spots where a sound effect can be placed. A clip followed directly by its partner (A then B of
// the same pair) joins smoothly and scores; unrelated neighbours still play but clash a little; empty slots are skipped.
// `plan(slots)` turns the build into the song's timeline (which clip when, which effect when), `buildScore(plan)` rates
// the build 0..100, and `Hype` is the crowd's energy while the song plays: it starts from the build, effects fire
// bumps it, and the player's live taps lift it when they land on the beat (no prompts, no misses).
// A slot is `null` or `{ t: clip index, fx: [4 x effect id | null] }`. Times are seconds of the song (0: its first beat).
(function (root) {
  const clamp = (v, a, b) => Math.max(a, Math.min(b, v));
  const SLOTS = 4, SPOTS = 4;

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

  // ---- the effects palette (music.js has the synth for each; `len`: about how long it rings, s) ------------------------------
  const EFFECTS = [
    { id: 'horn', name: 'AIR HORN', col: '#ffd23f', len: 0.9 },
    { id: 'clap', name: 'CLAP', col: '#ff7ac8', len: 0.3 },
    { id: 'scratch', name: 'SCRATCH', col: '#c9a6ff', len: 0.4 },
    { id: 'siren', name: 'SIREN', col: '#ff6a6a', len: 1.5 },
    { id: 'woo', name: 'WOO!', col: '#5dff8a', len: 0.6 },
    { id: 'zap', name: 'LASER', col: '#36e0ff', len: 0.5 },
    { id: 'riser', name: 'RISER', col: '#ffa53d', len: 1.6 },
    { id: 'roll', name: 'DRUM ROLL', col: '#f4f4ff', len: 1 },
  ];

  const emptySong = () => Array.from({ length: SLOTS }, () => null);
  const newSlot = t => ({ t, fx: Array.from({ length: SPOTS }, () => null) });
  // a build read back from storage: only what's valid
  function clean(slots) {
    const ids = EFFECTS.map(e => e.id), out = emptySong();
    if (!Array.isArray(slots)) return out;
    for (let i = 0; i < SLOTS; i++) { const s = slots[i]; if (s && Number.isInteger(s.t) && s.t >= 0 && s.t < TRACKS.length) { out[i] = newSlot(s.t); for (let k = 0; k < SPOTS; k++) if (s.fx && ids.indexOf(s.fx[k]) >= 0) out[i].fx[k] = s.fx[k]; } }
    return out;
  }

  // ---- the song: the build's timeline -----------------------------------------------------------------------------------------
  // how a clip meets the one before it: 'joined' (its partner B after its A: smooth, a bonus), 'same' (the same pair, the
  // other way round or again: smooth, no bonus), 'clash' (unrelated: a rough transition), null (the first)
  const meet = (a, b) => (!a ? null : a.pair !== b.pair ? 'clash' : a.side === 'A' && b.side === 'B' ? 'joined' : 'same');
  function plan(slots) {
    const clips = [], effects = []; let t = 0, beat0 = 0, prev = null;
    slots.forEach((s, i) => {
      if (!s) return;
      const T = TRACKS[s.t], spb = 60 / T.bpm, beats = T.bars * 4, dur = beats * spb;
      const c = { slot: i, track: s.t, T, start: t, dur, end: t + dur, spb, bpm: T.bpm, beats, beat0, join: meet(prev && prev.T, T) };
      // the sections' times (for the music and the drawing)
      let b = 0; c.secs = T.form.map(([name, bars]) => { const x = { name, b0: b, bars }; b += bars * 4; return x; });
      for (let k = 0; k < SPOTS; k++) if (s.fx[k]) effects.push({ t: t + k * dur / SPOTS, id: s.fx[k], slot: i, spot: k, clip: clips.length });
      clips.push(c); prev = c; t += dur; beat0 += beats;
    });
    return { clips, effects, length: t, beats: beat0 };
  }
  const clipAt = (p, t) => { let c = p.clips[0]; for (const x of p.clips) if (t >= x.start) c = x; return c; };
  // the song's beat at t (counted across the whole song: for the dancers' frames), and the clip it falls in
  function beatAt(p, t) { const c = clipAt(p, Math.max(0, t)); return (c ? c.beat0 + (t - c.start) / c.spb : 0); }
  // how far (s) t is from the nearest beat of the clip playing
  function beatDist(p, t) { const c = clipAt(p, Math.max(0, t)); if (!c) return 9; const x = (t - c.start) / c.spb; return Math.abs(x - Math.round(x)) * c.spb; }

  // ---- how good the build is: 0..100 --------------------------------------------------------------------------------------------
  // clips in (up to 24), pairs joined (up to 32: 16 each, A then B), different effects (up to 32: 8 each, four kinds),
  // effects placed (up to 12), minus 5 for each clash
  function buildScore(p) {
    const n = p.clips.length;
    if (!n) return { total: 0, fill: 0, joins: 0, clashes: 0, kinds: 0, fx: 0 };
    const joins = p.clips.filter(c => c.join === 'joined').length, clashes = p.clips.filter(c => c.join === 'clash').length, kinds = new Set(p.effects.map(e => e.id)).size, fx = p.effects.length;
    const total = clamp(Math.round(24 * n / SLOTS + 16 * Math.min(2, joins) + 8 * Math.min(4, kinds) + Math.min(12, fx) - 5 * clashes), 0, 100);
    return { total, fill: n, joins, clashes, kinds, fx };
  }

  // ---- the crowd's hype while the song plays -----------------------------------------------------------------------------------
  // It starts at, and sags back to, a floor the build sets (the better the build, the higher); each placed effect that fires
  // gives it a bump; a live tap on the beat lifts it (a run of them more), a tap off the beat a little. Nothing is ever missed.
  const BANDS = [[0, 'low'], [25, 'groove'], [50, 'hype'], [80, 'wild']];
  const bandOf = e => { let b = 'low'; for (const [v, n] of BANDS) if (e >= v) b = n; return b; };
  const WIN = 0.11;   // s: how close to a beat counts as on the beat
  class Hype {
    constructor(p, build) {
      this.plan = p; this.floor = 0.4 * build; this.h = this.floor; this.t = 0; this.sum = 0; this.last = -9; this.combo = 0; this.best = 0; this.on = 0; this.off = 0; this.fxN = 0; this.band = bandOf(this.h);
    }
    // a placed effect fired
    effect() { this.fxN++; this.h = Math.min(100, this.h + 5); }
    // a live tap at song time t; returns 'on' | 'off' | null (too soon after the last one)
    tap(t) {
      if (t - this.last < 0.1) return null; this.last = t;
      if (beatDist(this.plan, t) <= WIN) { this.on++; this.combo++; this.best = Math.max(this.best, this.combo); this.h = Math.min(100, this.h + 6 + 0.5 * Math.min(8, this.combo)); return 'on'; }
      this.off++; this.combo = 0; this.h = Math.min(100, this.h + 1.5); return 'off';
    }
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

  root.DropBeat = { SLOTS, SPOTS, PAIRS, TRACKS, EFFECTS, FORM, BANDS, bandOf, emptySong, newSlot, clean, plan, clipAt, beatAt, beatDist, buildScore, Hype, final, stars, STAR2, STAR3, WIN, REWARDS };
})(typeof window !== 'undefined' ? window : globalThis);
