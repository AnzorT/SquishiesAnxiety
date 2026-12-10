// Drop the Beat's music, all made here with Web Audio (oscillators and noise; no samples, nothing loads unless a clip
// has an audio file). The 10 clips of the library are 5 pairs (1A+1B ... 5A+5B): each pair has its own key, tempo and
// sound; A is the intro / verse (ending in a build), B the chorus (the drop). The song is the player's build (engine.js
// `plan`): its clips one after another, scheduled a little ahead on the audio clock (sample-accurate), the placed effects
// fired at their spots, a rough transition where unrelated clips meet. The audio clock is also what the page's song time
// follows (heard()).
// A clip can be swapped for a recording: give its entry in DropBeat.TRACKS a `src` ('audio/1A.mp3'; the owner's long
// songs cut into clips): it is fetched and decoded with decodeAudioData at load, and played in place of the synth (its
// `bpm` and `bars` in engine.js must match the recording so the slots join on the beat).
window.DropMusic = (() => {
  const TR = window.DropBeat.TRACKS, EFFECTS = window.DropBeat.EFFECTS;
  let A = null, master, comp, bus, hp, lp, sfx, layerArp, layerLead, deckB, noise, muted = false;
  // where the instruments send their sound: the song's buses, or a preview's own (see preview)
  const SONG = {}; let R = SONG;
  const mtof = m => 440 * Math.pow(2, (m - 69) / 12);

  function on() {
    if (!A) {
      const C = window.AudioContext || window.webkitAudioContext; if (!C) return null;
      A = new C({ latencyHint: 'interactive' });
      comp = A.createDynamicsCompressor(); comp.threshold.value = -14; comp.knee.value = 8; comp.ratio.value = 4; comp.attack.value = 0.004; comp.release.value = 0.18;
      master = A.createGain(); master.gain.value = muted ? 0 : 0.85; comp.connect(master); master.connect(A.destination);
      lp = A.createBiquadFilter(); lp.type = 'lowpass'; lp.frequency.value = 20000; lp.Q.value = 0.7; lp.connect(comp);
      hp = A.createBiquadFilter(); hp.type = 'highpass'; hp.frequency.value = 20; hp.Q.value = 0.9; hp.connect(lp);
      bus = A.createGain(); bus.gain.value = 0.9; bus.connect(hp);
      layerArp = A.createGain(); layerArp.gain.value = 0.9; layerArp.connect(bus);
      layerLead = A.createGain(); layerLead.gain.value = 1; layerLead.connect(bus);
      deckB = A.createGain(); deckB.gain.value = 1; deckB.connect(bus);
      sfx = A.createGain(); sfx.gain.value = 0.9; sfx.connect(comp);
      Object.assign(SONG, { bus, arp: layerArp, lead: layerLead, deckB });
      noise = A.createBuffer(1, A.sampleRate * 2, A.sampleRate); const d = noise.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1;
    }
    if (A.state === 'suspended') A.resume().catch(() => {});
    return A;
  }

  // ---- instruments (t: audio time) -----------------------------------------------------------------------------------------
  const env = (g, t, a, v, d, hold) => { g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(v, t + a); if (hold) g.gain.setValueAtTime(v, t + a + hold); g.gain.exponentialRampToValueAtTime(0.0001, t + a + (hold || 0) + d); };
  function osc(type, f, t, end, to) { const o = A.createOscillator(); o.type = type; o.frequency.setValueAtTime(f, t); o.connect(to); o.start(t); o.stop(end); return o; }
  function nz(t, end, to) { const s = A.createBufferSource(); s.buffer = noise; s.loop = true; s.connect(to); s.start(t, Math.random() * 1.5); s.stop(end); return s; }
  function filt(type, f, q, to) { const x = A.createBiquadFilter(); x.type = type; x.frequency.value = f; x.Q.value = q || 0.7; x.connect(to); return x; }
  function gain(to) { const g = A.createGain(); g.connect(to); return g; }
  const I = {
    kick(t, v, to) { const g = gain(to || R.bus); env(g, t, 0.002, v, 0.34); const o = osc('sine', 150, t, t + 0.45, g); o.frequency.exponentialRampToValueAtTime(46, t + 0.11); const c = gain(to || R.bus); env(c, t, 0.001, v * 0.35, 0.018); nz(t, t + 0.03, filt('highpass', 2500, 0.7, c)); },
    snare(t, v, to) { const g = gain(to || R.bus); env(g, t, 0.002, v, 0.17); nz(t, t + 0.22, filt('bandpass', 1900, 0.8, g)); const b = gain(to || R.bus); env(b, t, 0.002, v * 0.55, 0.09); const o = osc('triangle', 210, t, t + 0.12, b); o.frequency.exponentialRampToValueAtTime(150, t + 0.09); },
    clap(t, v, to) { const f = filt('bandpass', 1250, 1.3, to || R.bus); for (let i = 0; i < 3; i++) { const g = gain(f); env(g, t + i * 0.011, 0.001, v, i < 2 ? 0.012 : 0.16); nz(t + i * 0.011, t + 0.25, g); } },
    hat(t, v, open, to) { const g = gain(to || R.bus); env(g, t, 0.001, v, open ? 0.2 : 0.035); nz(t, t + (open ? 0.26 : 0.06), filt('highpass', 7500, 0.8, g)); },
    shaker(t, v, to) { const g = gain(to || R.bus); env(g, t, 0.006, v, 0.05); nz(t, t + 0.08, filt('bandpass', 5200, 1.5, g)); },
    bass(t, m, dur, v, type, cut, to) {
      const g = gain(to || R.bus); env(g, t, 0.004, v, Math.max(0.05, dur), 0); const f = filt('lowpass', cut || 900, 4, g);
      f.frequency.setValueAtTime((cut || 900) * 2.2, t); f.frequency.exponentialRampToValueAtTime(cut || 900, t + 0.09);
      osc(type || 'sawtooth', mtof(m), t, t + dur + 0.1, f);
      const s = gain(to || R.bus); env(s, t, 0.004, v * 0.8, Math.max(0.05, dur)); osc('sine', mtof(m - 12), t, t + dur + 0.1, s);
    },
    pad(t, ms, dur, v, to, bright) { const g = gain(to || R.bus); g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(v, t + 0.12); g.gain.setValueAtTime(v, t + dur - 0.05); g.gain.exponentialRampToValueAtTime(0.0001, t + dur + 0.35); const f = filt('lowpass', bright || 1500, 0.8, g); for (const m of ms) for (const dt of [-7, 7]) { const o = osc('sawtooth', mtof(m), t, t + dur + 0.45, f); o.detune.value = dt; } },
    stab(t, ms, v, to, d) { const g = gain(to || R.bus); env(g, t, 0.003, v, d || 0.2); const f = filt('lowpass', 3600, 2, g); f.frequency.setValueAtTime(4200, t); f.frequency.exponentialRampToValueAtTime(700, t + (d || 0.2)); for (const m of ms) for (const dt of [-9, 9]) { const o = osc('sawtooth', mtof(m), t, t + (d || 0.2) + 0.1, f); o.detune.value = dt; } },
    pluck(t, m, v, to, type) { const g = gain(to || R.arp); env(g, t, 0.002, v, 0.16); const f = filt('lowpass', 5000, 3, g); f.frequency.setValueAtTime(5000, t); f.frequency.exponentialRampToValueAtTime(900, t + 0.14); osc(type || 'square', mtof(m), t, t + 0.25, f); },
    lead(t, m, dur, v, type, to) {
      const g = gain(to || R.lead); g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(v, t + 0.01); g.gain.setValueAtTime(v * 0.85, t + Math.max(0.02, dur - 0.03)); g.gain.exponentialRampToValueAtTime(0.0001, t + dur + 0.12);
      const f = filt('lowpass', type === 'triangle' ? 5000 : 2800, 1, g), o = osc(type || 'sawtooth', mtof(m), t, t + dur + 0.2, f);
      const lfo = A.createOscillator(), lg = A.createGain(); lfo.frequency.value = 5.5; lg.gain.setValueAtTime(0, t); lg.gain.linearRampToValueAtTime(9, t + Math.min(0.3, dur)); lfo.connect(lg); lg.connect(o.detune); lfo.start(t); lfo.stop(t + dur + 0.2);
      if (type !== 'triangle') { const o2 = osc(type || 'sawtooth', mtof(m), t, t + dur + 0.2, f); o2.detune.value = 11; }
    },
    riser(t, dur, v) { const g = gain(R.bus); g.gain.setValueAtTime(0.0001, t); g.gain.exponentialRampToValueAtTime(v, t + dur); g.gain.linearRampToValueAtTime(0.0001, t + dur + 0.02); const f = filt('bandpass', 400, 2.5, g); f.frequency.setValueAtTime(400, t); f.frequency.exponentialRampToValueAtTime(7000, t + dur); nz(t, t + dur + 0.05, f); const s = gain(R.bus); s.gain.setValueAtTime(0.0001, t); s.gain.exponentialRampToValueAtTime(v * 0.25, t + dur); s.gain.linearRampToValueAtTime(0.0001, t + dur + 0.02); const o = osc('sawtooth', 110, t, t + dur + 0.05, filt('lowpass', 2400, 1, s)); o.frequency.exponentialRampToValueAtTime(880, t + dur); },
    crash(t, v, to) { const g = gain(to || R.bus); env(g, t, 0.002, v, 1.3); nz(t, t + 1.4, filt('highpass', 4200, 0.6, g)); },
    boom(t, v, to) { const g = gain(to || sfx); env(g, t, 0.004, v, 1.1); const o = osc('sine', 90, t, t + 1.2, g); o.frequency.exponentialRampToValueAtTime(32, t + 0.9); const n = gain(to || sfx); env(n, t, 0.002, v * 0.6, 0.5); nz(t, t + 0.6, filt('lowpass', 260, 0.7, n)); },
  };

  // ---- the pairs' sounds -----------------------------------------------------------------------------------------------------------
  // chords: four bars (MIDI notes), bass: the bar's root; a drum pattern is 16 steps a bar: k kick, s snare, c clap, h hat,
  // o open hat, x shaker; lead: [bar of four, step, note, steps long]; arp: the chord tones' order (16 steps; +3 = an
  // octave up the first)
  const ARP_UP = [0, 1, 2, 3, 2, 1, 0, 1, 2, 3, 4, 3, 2, 1, 2, 3];
  const DATA = [
    // happy pop: bouncy, bright, a cute triangle hook (C major, I-vi-IV-V)
    {
      chords: [[60, 64, 67], [57, 60, 64], [53, 57, 60], [55, 59, 62]], bass: [48, 45, 41, 43], bassType: 'square', bassCut: 1100,
      drums: { a: 'k.h.c.h.k.hkc.h.', b: 'k.hxc.hxk.hkcxhx', build: 'k...s...k...s...', intro: 'k.h...h.k.h...h.' },
      bassPat: [0, 12, 0, 12, 0, 12, 0, 12], bassEvery: 2, padV: 0.07, stabs: [], arpType: 'triangle', arp: ARP_UP, leadType: 'triangle',
      lead: [[0, 0, 76, 2], [0, 2, 79, 2], [0, 4, 81, 2], [0, 6, 79, 2], [0, 8, 76, 4], [0, 12, 72, 4], [1, 0, 72, 2], [1, 2, 76, 2], [1, 4, 79, 4], [1, 8, 76, 2], [1, 10, 72, 2], [1, 12, 69, 4],
        [2, 0, 72, 2], [2, 2, 74, 2], [2, 4, 77, 4], [2, 8, 76, 2], [2, 10, 74, 2], [2, 12, 72, 4], [3, 0, 74, 4], [3, 4, 71, 4], [3, 8, 74, 2], [3, 10, 76, 2], [3, 12, 79, 4]],
    },
    // synthwave: four on the floor, a big snare, driving eighth bass, a saw melody with vibrato (A minor)
    {
      chords: [[57, 60, 64], [57, 60, 65], [55, 60, 64], [55, 59, 62]], bass: [45, 41, 48, 43], bassType: 'sawtooth', bassCut: 700,
      drums: { a: 'k.h.s.h.k.h.s.h.', b: 'khhhskhhkhhhskhh', build: 'k...k...k...k...', intro: 'k...k...k...k...' },
      bassPat: [0, 0, 0, 0, 0, 0, 0, 0], bassEvery: 2, padV: 0.08, stabs: [], arpType: 'square', arp: [0, 1, 2, 4, 2, 1, 0, 1, 2, 4, 5, 4, 2, 1, 2, 4], leadType: 'sawtooth',
      lead: [[0, 0, 76, 6], [0, 6, 74, 2], [0, 8, 72, 4], [0, 12, 69, 4], [1, 0, 72, 6], [1, 6, 74, 2], [1, 8, 76, 8],
        [2, 0, 79, 6], [2, 6, 76, 2], [2, 8, 72, 4], [2, 12, 76, 4], [3, 0, 74, 8], [3, 8, 71, 4], [3, 12, 74, 4]],
    },
    // disco funk: open hats on the off-beat, an octave bass, chord stabs on the "and"s, a swung square melody (D dorian)
    {
      chords: [[62, 65, 69, 72], [62, 65, 67, 71], [64, 67, 71, 74], [61, 64, 67, 69]], bass: [50, 43, 52, 45], bassType: 'sawtooth', bassCut: 1000, swing: 0.1,
      drums: { a: 'k.o.c.o.k.o.c.o.', b: 'kho.chohkho.choh', build: 'k.h.k.h.k.h.k.h.', intro: 'k.o.k.o.k.o.k.o.' },
      bassPat: [0, 12, 0, 12, 0, 12, 10, 12], bassEvery: 2, padV: 0.0, stabs: [6, 14], arpType: 'square', arp: [0, 2, 1, 3, 0, 2, 1, 3, 0, 2, 1, 3, 0, 2, 3, 1], leadType: 'square',
      lead: [[0, 0, 74, 2], [0, 3, 77, 2], [0, 6, 79, 2], [0, 10, 77, 2], [0, 12, 74, 4], [1, 0, 77, 2], [1, 2, 76, 2], [1, 4, 74, 2], [1, 8, 71, 4], [1, 14, 74, 2],
        [2, 0, 76, 2], [2, 3, 79, 2], [2, 6, 83, 2], [2, 10, 79, 2], [2, 12, 76, 4], [3, 0, 73, 4], [3, 4, 76, 2], [3, 8, 79, 4], [3, 12, 81, 4]],
    },
    // rave: rolling off-beat bass, sixteenth hats, supersaw stabs, laser zaps in the melody (F minor)
    {
      chords: [[65, 68, 72], [65, 68, 73], [63, 68, 72], [63, 67, 70]], bass: [53, 49, 56, 51], bassType: 'sawtooth', bassCut: 800,
      drums: { a: 'khhhckhhkhhhckhh', b: 'khxhckxhkhxhckxh', build: 'k...k...k...k...', intro: 'k.h.k.h.k.h.k.h.' },
      bassPat: [null, null, 0, 0, null, null, 0, 0, null, null, 0, 0, null, null, 0, 0], bassEvery: 1, padV: 0.05, stabs: [0, 3, 6, 10], arpType: 'sawtooth', arp: [0, 1, 2, 4, 5, 4, 2, 1, 0, 1, 2, 4, 5, 6, 5, 4], leadType: 'sawtooth', zap: true,
      lead: [[0, 0, 77, 3], [0, 3, 80, 3], [0, 6, 84, 2], [0, 8, 82, 4], [0, 12, 80, 4], [1, 0, 77, 3], [1, 3, 80, 3], [1, 6, 85, 2], [1, 8, 84, 8],
        [2, 0, 75, 3], [2, 3, 80, 3], [2, 6, 84, 2], [2, 8, 82, 4], [2, 12, 80, 4], [3, 0, 79, 6], [3, 6, 82, 2], [3, 8, 79, 4], [3, 12, 75, 4]],
    },
    // lo-fi: slow and swung, soft kick, rim-ish snare, a mellow sine bass, a warm pad and a slow triangle tune (F major 7ths)
    {
      chords: [[65, 69, 72, 76], [62, 65, 69, 72], [58, 62, 65, 69], [60, 64, 67, 70]], bass: [41, 38, 46, 36], bassType: 'triangle', bassCut: 600, swing: 0.12,
      drums: { a: 'k..hs..hk.khs..h', b: 'h.x.h.x.h.x.h.xh', build: 'k...s...k...ss..', intro: 'k..h...hk..h...h' },
      bassPat: [0, 0, 7, 0, 0, 12, 7, 0], bassEvery: 2, padV: 0.1, stabs: [], arpType: 'triangle', arp: [0, 1, 2, 3, 2, 1, 2, 3, 0, 1, 2, 3, 2, 3, 1, 2], leadType: 'triangle',
      lead: [[0, 0, 79, 6], [0, 6, 77, 2], [0, 8, 76, 4], [0, 12, 72, 4], [1, 0, 77, 4], [1, 4, 74, 4], [1, 8, 72, 8],
        [2, 0, 74, 6], [2, 6, 77, 2], [2, 8, 81, 4], [2, 12, 77, 4], [3, 0, 79, 4], [3, 4, 76, 4], [3, 8, 72, 4], [3, 12, 76, 4]],
    },
  ];


  // ---- one sixteenth of a clip (the synth) -----------------------------------------------------------------------------------------
  // c: the plan's clip (its secs), D: the pair's sound, step: the sixteenth in the clip, t: audio time, sd: a sixteenth's length;
  // `song`: on the song's own buses (the build's thinning filter belongs to it alone)
  function play(c, D, step, t, sd, song) {
    const bar = Math.floor(step / 16), s = step % 16;
    let sec = c.secs[0]; for (const x of c.secs) if (bar * 4 >= x.b0) sec = x;
    const bIn = bar - sec.b0 / 4, name = sec.name, beatLen = sd * 4;
    const ci = name === 'build' ? 3 : bar % 4, ch = D.chords[ci], root = D.bass[ci];
    const pat = name === 'drop' || name === 'groove' ? D.drums.a : name === 'build' ? D.drums.build : D.drums.intro;
    // drums (a second groove joins them in the groove and the drop)
    const k = pat[s], loud = name === 'drop' ? 1 : name === 'groove' ? 0.85 : 0.7;
    if (k === 'k') I.kick(t, 0.95 * loud);
    if (k === 's') I.snare(t, 0.5 * loud);
    if (k === 'c') I.clap(t, 0.42 * loud);
    if (k === 'h') I.hat(t, (s % 4 === 2 ? 0.16 : 0.09) * loud);
    if (k === 'o') I.hat(t, 0.13 * loud, true);
    if (k === 'x') I.shaker(t, 0.07 * loud);
    if (name === 'drop' || name === 'groove') { const b = D.drums.b[s]; if (b === 'x') I.shaker(t, 0.08, R.deckB); else if (b === 'h') I.hat(t, 0.08, false, R.deckB); else if (b === 'o') I.hat(t, 0.1, true, R.deckB); else if (b === 'k' && s === 14) I.kick(t, 0.6, R.deckB); }
    // the build: a snare roll getting faster, the riser, the bass thinning out (and back at the drop)
    if (name === 'build') {
      const every = bIn === 0 ? 4 : s < 8 ? 2 : 1;
      if (s % every === 0) I.snare(t, 0.18 + 0.3 * ((bIn * 16 + s) / (sec.bars * 16)));
      if (bIn === 0 && s === 0) { I.riser(t, sec.bars * 4 * beatLen, 0.22); if (song) { hp.frequency.cancelScheduledValues(t); hp.frequency.setValueAtTime(20, t); hp.frequency.exponentialRampToValueAtTime(520, t + sec.bars * 4 * beatLen - 0.02); } }
    }
    // the drop's first beat: a crash (and, when the build led into it, the boom: the bass slams back)
    if (name === 'drop' && bIn === 0 && s === 0) { I.crash(t, 0.32); if (c.join === 'joined') I.boom(t, 0.5); }
    // bass
    if (name !== 'intro') {
      const bp = D.bassPat, kk = D.bassEvery === 1 ? s : (s % 2 ? -1 : s / 2);
      if (kk >= 0 && bp[kk] != null) I.bass(t, root + bp[kk], sd * (D.bassEvery === 1 ? 0.9 : 1.6), name === 'build' ? 0.28 : 0.34, D.bassType, D.bassCut);
    }
    // chords: a pad a bar, the track's stabs in the groove and the drop
    if (s === 0 && D.padV) I.pad(t, ch, beatLen * 4, name === 'drop' ? D.padV : D.padV * 0.8, R.bus, name === 'drop' ? 2400 : 1400);
    if ((name === 'drop' || name === 'groove') && D.stabs.indexOf(s) >= 0) I.stab(t, ch.map(m => m + 12), name === 'drop' ? 0.06 : 0.04);
    // the arpeggio and the melody
    if (name !== 'intro') { const a = D.arp[s], m = ch[a % ch.length] + 12 * Math.floor(a / ch.length); I.pluck(t, m + 12, 0.07, R.arp, D.arpType); }
    if (name === 'drop' || name === 'groove') {
      for (const n of D.lead) if (n[0] === bar % 4 && n[1] === s) { I.lead(t, n[2], n[3] * sd, 0.1, D.leadType); if (D.zap && n[3] >= 4 && name === 'drop') zap(t + n[3] * sd * 0.5, 0.04, R.lead); }
    }
  }
  // the clips' synths, one per track (the library's entries; a track with a `src` plays its recording instead)
  TR.forEach(tr => { const D = DATA[tr.pair]; tr.synth = (c, step, t, sd, song) => play(c, D, step, t, sd, song); });

  // ---- recordings (a clip's `src`) ---------------------------------------------------------------------------------------------------
  function load() {
    if (!on()) return Promise.resolve();
    return Promise.all(TR.filter(tr => tr.src && !tr.buf).map(tr => fetch(tr.src).then(r => r.arrayBuffer()).then(b => A.decodeAudioData(b)).then(buf => { tr.buf = buf; }).catch(e => console.warn('clip', tr.id, e))));
  }
  const buffered = tr => !!tr.buf;

  // ---- the song: scheduled a little ahead on the audio clock ----------------------------------------------------------------------
  let set = null, timer = 0, pv = null;
  const AHEAD = 0.16;
  // plan: engine.js's plan(); t0: the audio time of the song's 0
  function start(plan, t0) {
    stop(); stopPreview(); if (!on()) return;
    const marks = [];
    // the placed effects, and a rough transition ahead of each clash
    for (const e of plan.effects) marks.push({ t: t0 + e.t, run: t => fxAt(e.id, t) });
    for (const c of plan.clips) if (c.join === 'clash') marks.push({ t: t0 + c.start - 0.33, run: () => rough(t0 + c.start) });
    marks.push({ t: t0 + plan.length - 0.01, run: t => { I.crash(t, 0.3, sfx); I.kick(t, 0.9, sfx); } });
    marks.sort((a, b) => a.t - b.t);
    set = { plan, t0, seg: 0, step: 0, marks, buf: null };
    lp.frequency.cancelScheduledValues(0); lp.frequency.value = 20000; hp.frequency.cancelScheduledValues(0); hp.frequency.value = 20; bus.gain.cancelScheduledValues(0); bus.gain.value = 0.9;
    timer = setInterval(tick, 25); tick();
  }
  function stop() { if (timer) clearInterval(timer); timer = 0; set = null; }
  function tick() {
    if (!set || !A) return;
    const horizon = A.currentTime + AHEAD, cs = set.plan.clips;
    while (set.marks.length && set.marks[0].t <= horizon) { const m = set.marks.shift(); if (m.t > A.currentTime - 0.05) m.run(m.t); }
    for (let guard = 0; guard < 64; guard++) {
      const c = cs[set.seg];
      if (!c) { if (!set.marks.length) stop(); return; }
      const sd = c.spb / 4, steps = c.beats * 4, T = c.T;
      if (set.step >= steps) { set.seg++; set.step = 0; set.buf = null; continue; }
      const t = set.t0 + c.start + set.step * sd + (DATA[T.pair].swing && set.step % 2 ? DATA[T.pair].swing * sd : 0);
      if (t > horizon) return;
      if (set.step === 0) hp.frequency.setValueAtTime(20, t);   // (a build cut short by a clash doesn't carry on into the next clip)
      if (T.src && buffered(T)) { if (set.step === 0) { const g = gain(bus); g.gain.value = 1; const s = A.createBufferSource(); s.buffer = T.buf; s.connect(g); s.start(Math.max(t, A.currentTime), 0, c.dur); } }
      else if (T.synth && t > A.currentTime - 0.05) T.synth(c, set.step, t, sd, true);
      set.step++;
    }
  }

  // ---- a clip for the library: its two best bars, twice, on buses of their own ---------------------------------------------------------
  function stopPreview() { if (!pv || !A) { pv = null; return; } const t = A.currentTime; pv.g.gain.cancelScheduledValues(t); pv.g.gain.setValueAtTime(pv.g.gain.value, t); pv.g.gain.linearRampToValueAtTime(0, t + 0.06); pv = null; }
  function preview(i) {
    if (!on() || muted) return; stopPreview();
    const T = TR[i], c = window.DropBeat.plan([window.DropBeat.newSlot(i)]).clips[0], g = A.createGain(); g.gain.value = 0.8; g.connect(comp);
    const t0 = A.currentTime + 0.04;
    if (T.src && buffered(T)) { const s = A.createBufferSource(); s.buffer = T.buf; s.connect(g); s.start(t0, 0, 8); pv = { g }; return; }
    const route = { bus: g, arp: gain(g), lead: gain(g), deckB: gain(g) }, sd = c.spb / 4, b0 = T.side === 'A' ? 1 : 0, prev = R;
    R = route;
    try { for (let L = 0; L < 2; L++) for (let s = 0; s < 32; s++) { const step = b0 * 16 + s, sw = DATA[T.pair].swing && s % 2 ? DATA[T.pair].swing * sd : 0; T.synth(c, step, t0 + (L * 32 + s) * sd + sw, sd, false); } } finally { R = prev; }
    pv = { g };
  }

  // ---- the effects (sound made now, or at an audio time) -----------------------------------------------------------------------------------
  function zap(t, v, to) { const g = gain(to || sfx); env(g, t, 0.002, v, 0.16); const o = osc('square', 1800, t, t + 0.2, filt('lowpass', 4000, 2, g)); o.frequency.exponentialRampToValueAtTime(220, t + 0.15); }
  const FX = {
    horn(t) { const g = gain(sfx); g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(0.2, t + 0.015); g.gain.setValueAtTime(0.2, t + 0.62); g.gain.exponentialRampToValueAtTime(0.0001, t + 0.9); const f = filt('lowpass', 2600, 1, g); for (const m of [70, 74, 77]) for (const dt of [-8, 8]) { const o = osc('sawtooth', mtof(m), t, t + 0.95, f); o.detune.value = dt; o.frequency.setValueAtTime(mtof(m), t + 0.6); o.frequency.exponentialRampToValueAtTime(mtof(m) * 0.93, t + 0.9); } },
    clap(t) { I.clap(t, 0.6, sfx); I.clap(t + 0.015, 0.25, sfx); },
    scratch(t) { const g = gain(sfx); env(g, t, 0.01, 0.2, 0.34); const f = filt('bandpass', 1400, 3, g); const o = osc('sawtooth', 220, t, t + 0.4, f); o.frequency.exponentialRampToValueAtTime(1000, t + 0.12); o.frequency.exponentialRampToValueAtTime(160, t + 0.24); o.frequency.exponentialRampToValueAtTime(700, t + 0.34); f.frequency.exponentialRampToValueAtTime(3200, t + 0.12); f.frequency.exponentialRampToValueAtTime(700, t + 0.3); nz(t, t + 0.36, filt('bandpass', 2400, 1.2, g)); },
    siren(t) { const g = gain(sfx); g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(0.13, t + 0.05); g.gain.setValueAtTime(0.13, t + 1.2); g.gain.exponentialRampToValueAtTime(0.0001, t + 1.5); const o = osc('sawtooth', 860, t, t + 1.55, filt('lowpass', 2400, 1, g)), l = A.createOscillator(), lg = A.createGain(); l.frequency.value = 2.4; lg.gain.value = 260; l.connect(lg); lg.connect(o.frequency); l.start(t); l.stop(t + 1.55); },
    woo(t) { const g = gain(sfx); g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(0.22, t + 0.06); g.gain.setValueAtTime(0.2, t + 0.3); g.gain.exponentialRampToValueAtTime(0.0001, t + 0.58); const f1 = filt('bandpass', 330, 7, g), f2 = filt('bandpass', 760, 7, g); f1.frequency.linearRampToValueAtTime(520, t + 0.28); f2.frequency.linearRampToValueAtTime(1150, t + 0.28); const o = osc('sawtooth', 300, t, t + 0.62, f1); o.connect(f2); o.frequency.exponentialRampToValueAtTime(560, t + 0.3); o.frequency.exponentialRampToValueAtTime(480, t + 0.55); },
    zap(t) { zap(t, 0.14); zap(t + 0.12, 0.1); zap(t + 0.24, 0.07); },
    riser(t) { const p = R; R = { bus: sfx }; try { I.riser(t, 1.5, 0.3); } finally { R = p; } },
    roll(t) { let x = t, d = 0.1; for (let i = 0; x < t + 0.95; i++) { I.snare(x, 0.14 + 0.32 * (x - t) / 0.95, sfx); x += d; d = Math.max(0.035, d * 0.88); } },
  };
  function fxAt(id, t) { if (A && !muted && FX[id]) FX[id](t); }
  // a rough transition into the clip that starts at tb: a filter sweep closing and a record stopping
  function rough(tb) {
    lp.frequency.cancelScheduledValues(tb - 0.33); lp.frequency.setValueAtTime(20000, tb - 0.33); lp.frequency.exponentialRampToValueAtTime(300, tb - 0.03); lp.frequency.setValueAtTime(20000, tb);
    if (muted) return;
    const g = gain(sfx); env(g, tb - 0.3, 0.02, 0.16, 0.28); const o = osc('sawtooth', 520, tb - 0.3, tb + 0.02, filt('lowpass', 1800, 1, g)); o.frequency.exponentialRampToValueAtTime(40, tb - 0.02);
    const n = gain(sfx); env(n, tb - 0.05, 0.004, 0.14, 0.1); nz(tb - 0.05, tb + 0.08, filt('bandpass', 900, 1.2, n));
  }

  // ---- everything else ---------------------------------------------------------------------------------------------------------------
  const now = () => (A ? A.currentTime : 0);
  // the audio time a sound made now is heard (what the player's ears go by)
  const heard = () => (A ? A.currentTime - (A.outputLatency || A.baseLatency || 0) : 0);
  function fadeOut(d) { if (!A) return; const t = A.currentTime; stopPreview(); bus.gain.cancelScheduledValues(t); bus.gain.setValueAtTime(bus.gain.value, t); bus.gain.linearRampToValueAtTime(0.0001, t + (d || 0.4)); const s = set; setTimeout(() => { if (set === s) stop(); }, (d || 0.4) * 1000 + 50); }
  const ok = () => A && !muted;
  const S = {
    on, now, heard, start, stop, load, preview, stopPreview, fadeOut, TRACKS: TR,
    get muted() { return muted; }, mute(m) { muted = m; if (master) master.gain.value = m ? 0 : 0.85; },
    get running() { return !!set; }, get state() { return A ? A.state : 'none'; },
    // an effect now (a live pad, or a tap in the palette)
    fx(id) { if (on() && !muted && FX[id]) FX[id](A.currentTime + 0.003); },
    tap() { if (!ok()) return; const t = A.currentTime, g = gain(sfx); env(g, t, 0.003, 0.09, 0.06); const o = osc('triangle', 720, t, t + 0.1, g); o.frequency.exponentialRampToValueAtTime(980, t + 0.06); },
    // a drop that didn't land and a good place: little clicks for the build
    place() { if (!ok()) return; const t = A.currentTime, g = gain(sfx); env(g, t, 0.002, 0.12, 0.09); const o = osc('square', 440, t, t + 0.12, filt('lowpass', 2400, 1, g)); o.frequency.exponentialRampToValueAtTime(660, t + 0.05); },
    link() { if (!ok()) return; [0, 0.07].forEach((d, i) => { const t = A.currentTime + d, g = gain(sfx); env(g, t, 0.003, 0.1, 0.2); osc('triangle', i ? 1175 : 880, t, t + 0.25, g); }); },
    clash() { if (!ok()) return; const t = A.currentTime, g = gain(sfx); env(g, t, 0.003, 0.08, 0.14); const o = osc('square', 190, t, t + 0.18, filt('lowpass', 700, 1, g)); o.frequency.exponentialRampToValueAtTime(95, t + 0.14); },
    cheer(size) {
      if (!ok()) return; const t = A.currentTime, k = size || 1, g = gain(sfx); g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(0.12 * k, t + 0.15); g.gain.exponentialRampToValueAtTime(0.0001, t + 1.4 * k);
      const f = filt('bandpass', 1300, 0.9, g); nz(t, t + 1.6 * k, f); const lfo = A.createOscillator(), lg = A.createGain(); lfo.frequency.value = 7; lg.gain.value = 400; lfo.connect(lg); lg.connect(f.frequency); lfo.start(t); lfo.stop(t + 1.6 * k);
      for (let i = 0; i < Math.round(2 * k); i++) { const w = gain(sfx), t1 = t + 0.1 + Math.random() * 0.5; env(w, t1, 0.03, 0.035, 0.35); const o = osc('sine', 1900 + Math.random() * 500, t1, t1 + 0.45, w); o.frequency.linearRampToValueAtTime(2700 + Math.random() * 300, t1 + 0.25); }
    },
    star(i) { if (!ok()) return; const t = A.currentTime, g = gain(sfx); env(g, t, 0.005, 0.14, 0.35); osc('triangle', 784 * Math.pow(2, i * 4 / 12), t, t + 0.45, g); },
    coins() { if (!ok()) return; for (let i = 0; i < 5; i++) { const t = A.currentTime + i * 0.06, g = gain(sfx); env(g, t, 0.003, 0.06, 0.12); const o = osc('triangle', 1320 + i * 110, t, t + 0.16, g); o.frequency.exponentialRampToValueAtTime(1760 + i * 110, t + 0.12); } },
  };
  return S;
})();
