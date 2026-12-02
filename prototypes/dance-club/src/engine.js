// Drop the Beat: the Dance Room's game, its rules with no drawing (the page and tools/bots.mjs run this same file).
// You're the DJ. A set is one track (REGULAR, on EASY / MEDIUM / HARD) or a mix that never ends (BLITZ); its prompts
// land on the beat on the booth's controls (the four pads, the two channel faders, the crossfader, the turntable, the
// BASS knob on the drop), and each one judged moves the crowd's energy. Times in seconds of the set (0: its first beat).
// `step(t)` moves the set on to t (a prompt let pass is a miss); `input(ctl, t, how)` judges a move on one control;
// `events` is what just happened, for the sounds and the drawing. The rewards are Shh! Sleepover's (2026-12-02):
// unity/Assets/Scripts/Games/Sleep/SleepRewards.cs, with the fun need `f` in place of sleep.
(function (root) {
  const clamp = (v, a, b) => Math.max(a, Math.min(b, v));
  const rngOf = s => { let x = (Math.abs(s | 0) % 2147483646) + 1; return () => (x = (x * 16807) % 2147483647) / 2147483647; };

  // ---- the soundtrack (the music itself: music.js, by id) -----------------------------------------------------------------
  const TRACKS = [
    { id: 'bubblegum', name: 'Bubblegum Bounce', bpm: 100, style: 'happy pop', col: ['#ff5fa8', '#ffd84a', '#4fe3ff'] },
    { id: 'neon', name: 'Neon Paws', bpm: 108, style: 'synthwave', col: ['#ff3fd0', '#3fe0ff', '#9b6bff'] },
    { id: 'jelly', name: 'Jelly Jam', bpm: 116, style: 'disco funk', col: ['#ff9a3d', '#5dff8a', '#ff5f7e'] },
    { id: 'laser', name: 'Laser Kitty', bpm: 124, style: 'rave', col: ['#3fe0ff', '#b06bff', '#7dff5a'] },
  ];
  // a track's form, in bars of four beats; Blitz plays each track of its mix straight to its drop
  const FORM = [['intro', 2], ['groove', 4], ['build', 2], ['drop', 6], ['break', 2], ['build', 2], ['drop', 6], ['outro', 2]];
  const BLITZ_FORM = [['groove', 2], ['build', 2], ['drop', 6]];
  const DIFFS = ['easy', 'medium', 'hard'], DIFF_NAME = ['EASY', 'MEDIUM', 'HARD'];

  // ---- how each difficulty plays (level 3: Blitz late in the mix) --------------------------------------------------------
  // win: the timing windows (s, either side) for PERFECT / GREAT / OK; lead: how long a prompt's ring takes to close;
  // drain: energy lost a second at 112 bpm, plus `fall` x the energy (the crowd tires faster the wilder it is), both by
  // the beat (x bpm / 112: a slow track isn't harder); miss / stray: energy lost on a prompt let pass / a move with
  // nothing due
  const LV = [
    { win: [0.085, 0.15, 0.22], lead: 1.6, drain: 0.8, fall: 0.03, miss: 6, stray: 1 },
    { win: [0.06, 0.11, 0.165], lead: 1.3, drain: 1.4, fall: 0.035, miss: 9, stray: 2 },
    { win: [0.045, 0.085, 0.13], lead: 1.08, drain: 2, fall: 0.04, miss: 12, stray: 3 },
    { win: [0.04, 0.075, 0.115], lead: 0.95, drain: 2.6, fall: 0.045, miss: 14, stray: 3 },
  ];
  const GAIN = { perfect: 5, great: 3, ok: 1 }, DROP_GAIN = 18, DROP_MISS = 14, DROP_WIN = 1.6;
  const POINTS = { perfect: 7, great: 5, ok: 2 }, DROP_POINTS = 5;   // (a drop is worth five)
  const VALUE = { perfect: 1, great: 0.8, ok: 0.5, miss: 0 };
  const LATE = 0.1;   // s: how late a touch's event may reach the page (game.js judges it at its own time stamp)
  const STAR2 = 0.7, STAR3 = 0.88;   // the share of a perfect set for 2 and 3 stars (any finished set: 1)
  // the energy's bands (the drawing follows them)
  const BANDS = [[0, 'low'], [25, 'groove'], [50, 'hype'], [80, 'wild']];
  const bandOf = e => { let b = 'low'; for (const [v, n] of BANDS) if (e >= v) b = n; return b; };

  // the beats (in a bar) where prompts land, by section and level; specials (faders, crossfader, scratches, the drop) are
  // put in after
  const RHY = {
    intro: [[[], [0, 2]], [[2], [0, 1, 2]], [[0, 2], [0, 1, 2, 3]], [[0, 2], [0, 1, 2, 3]]],
    groove: [[[0, 2]], [[0, 2], [0, 1, 2]], [[0, 1, 2, 3], [0, 1, 2, 2.5]], [[0, 1, 1.5, 2, 3], [0, 1, 2, 3, 3.5]]],
    build: [[[0, 2], []], [[0, 1, 2, 3], [0]], [[0, 1, 2, 3, 3.5], [0, 0.5]], [[0, 0.5, 1, 2, 2.5, 3, 3.5], [0, 0.5]]],
    drop: [[[0, 2]], [[0, 1, 2, 3], [0, 1, 2], [0, 2, 3]], [[0, 1, 1.5, 2, 3], [0, 0.5, 1, 2, 3], [0, 1, 2, 2.5, 3, 3.5]], [[0, 0.5, 1, 1.5, 2, 3, 3.5], [0, 1, 1.5, 2, 2.5, 3, 3.5]]],
    break: [[[], []], [[2], [2]], [[2, 3], [2, 3]], [[2, 3], [2, 2.5, 3]]],
    outro: [[[0, 2], []], [[0, 1, 2], []], [[0, 1, 2, 3], [2]], [[0, 1, 2, 3], [2]]],
  };
  // the pads' walks a bar (kids follow a line across, not jumps; HARD jumps)
  const WALKS = [
    [[0, 1], [1, 2], [2, 3], [3, 2], [2, 1], [1, 0]],
    [[0, 1, 2, 3], [3, 2, 1, 0], [0, 1, 0, 1], [2, 3, 2, 3], [1, 2, 3, 2], [2, 1, 0, 1]],
    [[0, 1, 2, 3, 2, 1], [3, 2, 1, 0, 1, 2], [0, 3, 1, 2, 0, 3], [1, 2, 0, 3, 1, 2], [0, 0, 1, 1, 2, 3]],
  ];

  // one track's prompts, at a level, from its segment's first beat (beats of the set: seg.b0 + ...)
  function chart(seg, rnd) {
    const lv = seg.level, out = [], walks = WALKS[Math.min(2, lv)];
    let bar = 0, faderR = 'down', faderL = 'down', xf = 'left', dropN = 0;
    const add = (beat, kind, ctl, dir) => out.push({ beat, kind, ctl, dir });
    for (let si = 0; si < seg.form.length; si++) {
      const [sec, bars] = seg.form[si], R = RHY[sec][lv];
      for (let b = 0; b < bars; b++, bar++) {
        const opts = sec === 'intro' || sec === 'build' || sec === 'break' || sec === 'outro' ? [R[Math.min(b, R.length - 1)]] : R;
        const beats = opts[Math.floor(rnd() * opts.length)].slice(), walk = walks[Math.floor(rnd() * walks.length)], at = bar * 4;
        const specials = [];
        // the drop: the BASS knob on its first beat
        if (sec === 'drop' && b === 0) { specials.push([0, 'drop', 'bass']); dropN++; }
        // the melody in (the right fader) on the drop's second bar, out at the break; the arps (the left fader) in the
        // groove (MEDIUM and up) and out at the end
        if (sec === 'drop' && b === 1 && faderR === 'down') { specials.push([0, 'fader', 'faderR', 'up']); faderR = 'up'; }
        if (sec === 'break' && b === 0 && faderR === 'up') { specials.push([0, 'fader', 'faderR', 'down']); faderR = 'down'; }
        if (sec === 'groove' && b === 1 && lv >= 1 && faderL === 'down') { specials.push([0, 'fader', 'faderL', 'up']); faderL = 'up'; }
        if (sec === 'outro' && b === 0 && faderL === 'up') { specials.push([2, 'fader', 'faderL', 'down']); faderL = 'down'; }
        // the crossfader into the build (deck B for the build and the drop, back to A after)
        if (sec === 'groove' && b === bars - 1) { specials.push([lv ? 3 : 2, 'xf', 'xf', xf === 'left' ? 'right' : 'left']); xf = xf === 'left' ? 'right' : 'left'; }
        if (sec === 'break' && b === 1 && lv >= 1) { specials.push([0, 'xf', 'xf', xf === 'left' ? 'right' : 'left']); xf = xf === 'left' ? 'right' : 'left'; }
        // scratches: in the drops (more the harder), the break, and the set's last bar
        if (sec === 'drop' && b >= 2 && (lv === 0 ? b === 3 : lv === 1 ? b % 2 === 1 : b % 2 === 1 || b === 4)) specials.push([lv >= 2 && b === 4 ? 2 : 0, 'scratch', 'deck']);
        if (sec === 'break' && b === 1 && lv === 0) specials.push([0, 'scratch', 'deck']);
        if (sec === 'break' && b === 0 && lv >= 1) specials.push([2, 'scratch', 'deck']);
        if (sec === 'outro' && b === bars - 1) specials.push([0, 'scratch', 'deck']);
        if (sec === 'groove' && lv >= 2 && b === 2) specials.push([2, 'scratch', 'deck']);
        // the countdown's bar before a drop stays clear after its first beat (the BASS knob counts 3, 2, 1)
        let keep = beats;
        if (sec === 'build' && b === bars - 1) keep = keep.filter(x => x < 1);
        // a special takes the hand a moment: nothing a beat after it (half on HARD), nor half a beat before
        for (const s of specials) { const after = s[1] === 'drop' ? 1.5 : lv >= 2 ? 0.5 : 1; keep = keep.filter(x => x < s[0] - 0.5 || x >= s[0] + after); }
        let wi = 0; for (const x of keep) add(at + x, 'pad', 'pad' + walk[wi++ % walk.length]);
        for (const s of specials) add(at + s[0], s[1], s[2], s[3]);
      }
    }
    // (two on one beat: the special wins)
    out.sort((a, b) => a.beat - b.beat || (a.kind === 'pad') - (b.kind === 'pad'));
    return out.filter((p, i) => i === 0 || p.beat > out[i - 1].beat + 1e-6);
  }
  const barsOf = form => form.reduce((a, s) => a + s[1], 0);

  // ---- a set ----------------------------------------------------------------------------------------------------------------
  // opts: { track, diff } (REGULAR: 0 easy .. 2 hard) or { blitz: true }; seed: Blitz's mix and the charts' variations
  class Game {
    constructor(opts) {
      this.blitz = !!opts.blitz; this.diff = this.blitz ? 1 : clamp(opts.diff | 0, 0, 2); this.track = opts.track | 0;
      this.seed = opts.seed == null ? 1 : opts.seed; this.rnd = rngOf(this.seed * 31 + 7);
      this.t = 0; this.energy = 55; this.score = 0; this.combo = 0; this.best = 0; this.over = null; this.events = [];
      this.n = { perfect: 0, great: 0, ok: 0, miss: 0, stray: 0, drops: 0, dropsHit: 0 }; this.val = 0; this.cnt = 0; this.minE = 55;
      this.segs = []; this.prompts = []; this.band = bandOf(this.energy); this.started = Infinity; this.round = 0;
      this.mix = this.blitz ? this.shuffle() : null;
      this.addSeg();
      if (this.blitz) this.addSeg();
    }
    shuffle() { const a = TRACKS.map((_, i) => i); for (let i = a.length - 1; i > 0; i--) { const j = Math.floor(this.rnd() * (i + 1)); [a[i], a[j]] = [a[j], a[i]]; } return a; }
    // the next track of the set: its tempo, form and chart (Blitz: the next of the mix, a little faster and harder each)
    addSeg() {
      const prev = this.segs[this.segs.length - 1], r = this.segs.length;
      const track = this.blitz ? this.mix[r % this.mix.length] : this.track, T = TRACKS[track];
      const level = this.blitz ? (r < 1 ? 0 : r < 3 ? 1 : r < 4 ? 2 : 3) : this.diff;
      const bpm = this.blitz ? Math.min(150, T.bpm + 5 * r) : T.bpm, form = this.blitz ? BLITZ_FORM : FORM;
      // (Blitz: the crowd tires faster and a miss costs more each track, so every run ends)
      const hot = this.blitz ? 1 + 0.35 * Math.max(0, r - 1) : 1;
      const start = prev ? prev.end : 0, beats = barsOf(form) * 4, spb = 60 / bpm;
      const seg = { i: r, track, bpm, spb, form, level, hot, start, beats, end: start + beats * spb };
      // the sections' times (for the music and the drawing)
      let b = 0; seg.secs = form.map(([name, bars]) => { const s = { name, b0: b, bars, t0: start + b * spb, t1: start + (b + bars * 4) * spb }; b += bars * 4; return s; });
      const L = LV[level];
      for (const p of chart(seg, this.rnd)) {
        const drop = p.kind === 'drop', k = drop ? DROP_WIN : 1;
        this.prompts.push(Object.assign(p, { id: this.prompts.length, seg: r, t: start + p.beat * spb, lead: Math.max(L.lead, drop ? 4 * spb : 0), win: L.win.map(w => w * k), st: 0, j: null }));
      }
      this.segs.push(seg);
      return seg;
    }
    get L() { return LV[this.segAt(this.t).level]; }
    segAt(t) { let s = this.segs[0]; for (const x of this.segs) if (t >= x.start) s = x; return s; }
    secAt(t) { const s = this.segAt(t); let c = s.secs[0]; for (const x of s.secs) if (t >= x.t0) c = x; return c; }
    beatAt(t) { const s = this.segAt(t); return (t - s.start) / s.spb; }
    get end() { return this.segs[this.segs.length - 1].end; }
    // the prompt on a control that's showing at t (its ring closing, or still inside its window)
    // (a drop's ring closes over the whole bar before it: longer than the others', so the list is walked a little past)
    due(ctl, t) { for (const p of this.prompts) { if (p.t - 8 > t) break; if (p.t - p.lead > t) continue; if (!p.st && p.ctl === ctl && t <= p.t + p.win[2]) return p; } return null; }
    live(t) { const out = []; for (const p of this.prompts) { if (p.t - 8 > t) break; if (p.t - p.lead > t) continue; if (!p.st && t <= p.t + p.win[2]) out.push(p); } return out; }
    ev(e) { this.events.push(e); return e; }
    gain(d) {
      this.energy = clamp(this.energy + d, 0, 100); this.minE = Math.min(this.minE, this.energy);
      const b = bandOf(this.energy); if (b !== this.band) { this.ev({ type: 'band', from: this.band, to: b }); this.band = b; }
      if (this.energy <= 0 && !this.over) { this.over = 'fizzle'; this.ev({ type: 'fizzle' }); }
    }
    mult() { return 1 + 0.1 * Math.min(5, Math.floor(this.combo / 10)); }
    judge(p, dt) {
      const a = Math.abs(dt), j = a <= p.win[0] ? 'perfect' : a <= p.win[1] ? 'great' : 'ok';
      p.st = 'hit'; p.j = j; p.dt = dt; this.n[j]++; this.combo++; this.best = Math.max(this.best, this.combo);
      const w = p.kind === 'drop' ? 3 : 1; this.val += VALUE[j] * w; this.cnt += w;
      this.score += Math.round(POINTS[j] * (p.kind === 'drop' ? DROP_POINTS : 1) * this.mult());
      const hot = Math.sqrt(this.segs[p.seg].hot);
      if (p.kind === 'drop') { this.n.drops++; this.n.dropsHit++; this.gain(DROP_GAIN / hot); }
      else this.gain(GAIN[j] / hot);
      return this.ev({ type: 'hit', p, j, dt });
    }
    miss(p, why) {
      p.st = 'miss'; p.j = 'miss'; this.n.miss++; this.combo = 0;
      const w = p.kind === 'drop' ? 3 : 1; this.cnt += w;
      // (the intro is the warm-up: a miss there costs half)
      const warm = this.secAt(p.t).name === 'intro' ? 0.5 : 1;
      if (p.kind === 'drop') { this.n.drops++; this.gain(-DROP_MISS); } else this.gain(-LV[this.segs[p.seg].level].miss * this.segs[p.seg].hot * warm);
      return this.ev({ type: 'miss', p, why: why || 'late' });
    }
    // a move on a control at time t: `how` is the gesture (a fader's / the crossfader's 'up' 'down' 'left' 'right', the
    // turntable's 'scratch', the knob's 'twist'; null: a plain tap where a slide was asked)
    input(ctl, t, how) {
      if (this.over) return null;
      this.events.length = 0;
      let best = null, bd = Infinity;
      for (const p of this.prompts) {
        if (p.t - p.win[2] > t) break;
        if (p.st || p.ctl !== ctl) continue;
        const d = Math.abs(t - p.t); if (d <= p.win[2] && d < bd) { best = p; bd = d; }
      }
      if (!best) {
        const L = LV[this.segAt(t).level]; this.n.stray++;
        if (this.segAt(t).level > 0) this.combo = 0;
        this.gain(-L.stray); return this.ev({ type: 'stray', ctl });
      }
      const want = best.kind === 'pad' ? null : best.kind === 'scratch' ? 'scratch' : best.kind === 'drop' ? 'twist' : best.dir;
      if (want && how !== want) { this.miss(best, how ? 'wrong' : 'tap'); return this.events[this.events.length - 1]; }
      return this.judge(best, t - best.t);
    }
    // move the set on to t: the prompts let pass, the crowd tiring, Blitz's next track, the end
    step(t) {
      this.events.length = 0;
      if (this.over) return this.events;
      const dt = Math.max(0, t - this.t); this.t = t;
      // (a prompt is let pass LATE after its window: a touch is judged at its own time, and its event can reach the page
      // a little after a frame has moved the set on)
      for (const p of this.prompts) { if (p.t > t) break; if (!p.st && t > p.t + p.win[2] + LATE) this.miss(p); }
      if (this.prompts.length && t >= this.prompts[0].t - this.prompts[0].lead) this.started = Math.min(this.started, t);
      if (t > this.started && this.secAt(t).name !== 'intro') { const s = this.segAt(t), L = LV[s.level]; this.gain(-(L.drain * s.hot + L.fall * this.energy) * s.bpm / 112 * dt); }
      if (this.blitz) { const last = this.segs[this.segs.length - 1]; if (t > last.start) { this.round = last.i; this.ev({ type: 'seg', seg: this.addSeg() }); } }
      else if (t >= this.end && !this.over) { this.over = 'end'; this.ev({ type: 'end' }); }
      return this.events;
    }
    // how well it went: 0..1 of a perfect set
    get acc() { return this.cnt ? this.val / this.cnt : 0; }
    stars() { if (this.over !== 'end') return 0; const a = this.acc; return 1 + (a >= STAR2) + (a >= STAR3); }
  }

  // ---- the rewards (Shh! Sleepover's, SleepRewards.cs as of 2026-12-02; here the fun need `f`) ----------------------------
  const REWARDS = {
    FUN_BY_STARS: [10, 30, 55, 75], FUN_BOOST: [1, 1.15, 1.3], SET_COIN_BASE: [0, 10, 15], COIN_STAR: [0, 1, 1.5, 2],
    COIN_PER: 20, COIN_MAX: 500, COIN_MIN: 5,
    // (C#'s Math.Round(.., AwayFromZero): Math.round is the same for these positive halves)
    funGain(stars, d) { return Math.min(100, Math.round(this.FUN_BY_STARS[clamp(stars, 0, 3)] * this.FUN_BOOST[clamp(d, 0, 2)])); },
    funAfter(f, stars, d) { return Math.min(100, Math.max(0, isNaN(f) ? 0 : f) + this.funGain(stars, d)); },
    setCoins(stars, d) { return Math.round(this.SET_COIN_BASE[clamp(d, 0, 2)] * this.COIN_STAR[clamp(stars, 0, 3)]); },
    blitzCoins(score) { return score <= 0 ? 0 : Math.max(this.COIN_MIN, Math.min(this.COIN_MAX, Math.floor(score / this.COIN_PER))); },
  };

  root.DropBeat = { Game, TRACKS, FORM, BLITZ_FORM, DIFFS, DIFF_NAME, LV, BANDS, bandOf, REWARDS, rngOf, chart, VALUE };
})(typeof window !== 'undefined' ? window : globalThis);
