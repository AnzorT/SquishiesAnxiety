// Drop the Beat's music: the four tracks of the booth's SOUNDTRACK and the booth's own sounds, all made here with Web
// Audio (oscillators and noise; no samples, nothing loads). The tracks are originals written for the game.
// The set is played from the rules' segments (engine.js: each a track at a tempo, its sections in bars), scheduled a
// little ahead on the audio clock; that clock is also what the moves are judged against (now()).
// What the booth does to the music: the left fader brings the arpeggio in and out, the right one the melody, the
// crossfader swaps deck A's groove for deck B's, the build thins the bass out and the BASS knob on the drop slams it back
// (missed, it comes back slowly), the pads play stabs, zaps, claps and a "woo" in the track's key, and the record
// scratches under the finger.
window.DropMusic = (() => {
  let A = null, master, comp, bus, hp, lp, sfx, layerArp, layerLead, deckB, noise, muted = false;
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
      layerArp = A.createGain(); layerArp.gain.value = 0; layerArp.connect(bus);
      layerLead = A.createGain(); layerLead.gain.value = 0; layerLead.connect(bus);
      deckB = A.createGain(); deckB.gain.value = 0; deckB.connect(bus);
      sfx = A.createGain(); sfx.gain.value = 0.9; sfx.connect(comp);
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
    kick(t, v, to) { const g = gain(to || bus); env(g, t, 0.002, v, 0.34); const o = osc('sine', 150, t, t + 0.45, g); o.frequency.exponentialRampToValueAtTime(46, t + 0.11); const c = gain(to || bus); env(c, t, 0.001, v * 0.35, 0.018); nz(t, t + 0.03, filt('highpass', 2500, 0.7, c)); },
    snare(t, v, to) { const g = gain(to || bus); env(g, t, 0.002, v, 0.17); nz(t, t + 0.22, filt('bandpass', 1900, 0.8, g)); const b = gain(to || bus); env(b, t, 0.002, v * 0.55, 0.09); const o = osc('triangle', 210, t, t + 0.12, b); o.frequency.exponentialRampToValueAtTime(150, t + 0.09); },
    clap(t, v, to) { const f = filt('bandpass', 1250, 1.3, to || bus); for (let i = 0; i < 3; i++) { const g = gain(f); env(g, t + i * 0.011, 0.001, v, i < 2 ? 0.012 : 0.16); nz(t + i * 0.011, t + 0.25, g); } },
    hat(t, v, open, to) { const g = gain(to || bus); env(g, t, 0.001, v, open ? 0.2 : 0.035); nz(t, t + (open ? 0.26 : 0.06), filt('highpass', 7500, 0.8, g)); },
    shaker(t, v, to) { const g = gain(to || bus); env(g, t, 0.006, v, 0.05); nz(t, t + 0.08, filt('bandpass', 5200, 1.5, g)); },
    bass(t, m, dur, v, type, cut, to) {
      const g = gain(to || bus); env(g, t, 0.004, v, Math.max(0.05, dur), 0); const f = filt('lowpass', cut || 900, 4, g);
      f.frequency.setValueAtTime((cut || 900) * 2.2, t); f.frequency.exponentialRampToValueAtTime(cut || 900, t + 0.09);
      osc(type || 'sawtooth', mtof(m), t, t + dur + 0.1, f);
      const s = gain(to || bus); env(s, t, 0.004, v * 0.8, Math.max(0.05, dur)); osc('sine', mtof(m - 12), t, t + dur + 0.1, s);
    },
    pad(t, ms, dur, v, to, bright) { const g = gain(to || bus); g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(v, t + 0.12); g.gain.setValueAtTime(v, t + dur - 0.05); g.gain.exponentialRampToValueAtTime(0.0001, t + dur + 0.35); const f = filt('lowpass', bright || 1500, 0.8, g); for (const m of ms) for (const dt of [-7, 7]) { const o = osc('sawtooth', mtof(m), t, t + dur + 0.45, f); o.detune.value = dt; } },
    stab(t, ms, v, to, d) { const g = gain(to || bus); env(g, t, 0.003, v, d || 0.2); const f = filt('lowpass', 3600, 2, g); f.frequency.setValueAtTime(4200, t); f.frequency.exponentialRampToValueAtTime(700, t + (d || 0.2)); for (const m of ms) for (const dt of [-9, 9]) { const o = osc('sawtooth', mtof(m), t, t + (d || 0.2) + 0.1, f); o.detune.value = dt; } },
    pluck(t, m, v, to, type) { const g = gain(to || layerArp); env(g, t, 0.002, v, 0.16); const f = filt('lowpass', 5000, 3, g); f.frequency.setValueAtTime(5000, t); f.frequency.exponentialRampToValueAtTime(900, t + 0.14); osc(type || 'square', mtof(m), t, t + 0.25, f); },
    lead(t, m, dur, v, type, to) {
      const g = gain(to || layerLead); g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(v, t + 0.01); g.gain.setValueAtTime(v * 0.85, t + Math.max(0.02, dur - 0.03)); g.gain.exponentialRampToValueAtTime(0.0001, t + dur + 0.12);
      const f = filt('lowpass', type === 'triangle' ? 5000 : 2800, 1, g), o = osc(type || 'sawtooth', mtof(m), t, t + dur + 0.2, f);
      const lfo = A.createOscillator(), lg = A.createGain(); lfo.frequency.value = 5.5; lg.gain.setValueAtTime(0, t); lg.gain.linearRampToValueAtTime(9, t + Math.min(0.3, dur)); lfo.connect(lg); lg.connect(o.detune); lfo.start(t); lfo.stop(t + dur + 0.2);
      if (type !== 'triangle') { const o2 = osc(type || 'sawtooth', mtof(m), t, t + dur + 0.2, f); o2.detune.value = 11; }
    },
    riser(t, dur, v) { const g = gain(bus); g.gain.setValueAtTime(0.0001, t); g.gain.exponentialRampToValueAtTime(v, t + dur); g.gain.linearRampToValueAtTime(0.0001, t + dur + 0.02); const f = filt('bandpass', 400, 2.5, g); f.frequency.setValueAtTime(400, t); f.frequency.exponentialRampToValueAtTime(7000, t + dur); nz(t, t + dur + 0.05, f); const s = gain(bus); s.gain.setValueAtTime(0.0001, t); s.gain.exponentialRampToValueAtTime(v * 0.25, t + dur); s.gain.linearRampToValueAtTime(0.0001, t + dur + 0.02); const o = osc('sawtooth', 110, t, t + dur + 0.05, filt('lowpass', 2400, 1, s)); o.frequency.exponentialRampToValueAtTime(880, t + dur); },
    crash(t, v, to) { const g = gain(to || bus); env(g, t, 0.002, v, 1.3); nz(t, t + 1.4, filt('highpass', 4200, 0.6, g)); },
    boom(t, v, to) { const g = gain(to || sfx); env(g, t, 0.004, v, 1.1); const o = osc('sine', 90, t, t + 1.2, g); o.frequency.exponentialRampToValueAtTime(32, t + 0.9); const n = gain(to || sfx); env(n, t, 0.002, v * 0.6, 0.5); nz(t, t + 0.6, filt('lowpass', 260, 0.7, n)); },
  };

  // ---- the tracks -----------------------------------------------------------------------------------------------------------
  // chords: four bars (MIDI notes), bass: the bar's root; a drum pattern is 16 steps a bar: k kick, s snare, c clap, h hat,
  // o open hat, x shaker; lead: [bar of four, step, note, steps long]; arp: the chord tones' order (16 steps; +3 = an
  // octave up the first)
  const ARP_UP = [0, 1, 2, 3, 2, 1, 0, 1, 2, 3, 4, 3, 2, 1, 2, 3];
  const TRACKS = {
    // happy pop: bouncy, bright, a cute triangle hook (C major, I-vi-IV-V)
    bubblegum: {
      chords: [[60, 64, 67], [57, 60, 64], [53, 57, 60], [55, 59, 62]], bass: [48, 45, 41, 43], bassType: 'square', bassCut: 1100,
      drums: { a: 'k.h.c.h.k.hkc.h.', b: 'k.hxc.hxk.hkcxhx', build: 'k...s...k...s...', intro: 'k.h...h.k.h...h.' },
      bassPat: [0, 12, 0, 12, 0, 12, 0, 12], bassEvery: 2, padV: 0.07, stabs: [], arpType: 'triangle', arp: ARP_UP, leadType: 'triangle',
      lead: [[0, 0, 76, 2], [0, 2, 79, 2], [0, 4, 81, 2], [0, 6, 79, 2], [0, 8, 76, 4], [0, 12, 72, 4], [1, 0, 72, 2], [1, 2, 76, 2], [1, 4, 79, 4], [1, 8, 76, 2], [1, 10, 72, 2], [1, 12, 69, 4],
        [2, 0, 72, 2], [2, 2, 74, 2], [2, 4, 77, 4], [2, 8, 76, 2], [2, 10, 74, 2], [2, 12, 72, 4], [3, 0, 74, 4], [3, 4, 71, 4], [3, 8, 74, 2], [3, 10, 76, 2], [3, 12, 79, 4]],
    },
    // synthwave: four on the floor, a big snare, driving eighth bass, a saw melody with vibrato (A minor)
    neon: {
      chords: [[57, 60, 64], [57, 60, 65], [55, 60, 64], [55, 59, 62]], bass: [45, 41, 48, 43], bassType: 'sawtooth', bassCut: 700,
      drums: { a: 'k.h.s.h.k.h.s.h.', b: 'khhhskhhkhhhskhh', build: 'k...k...k...k...', intro: 'k...k...k...k...' },
      bassPat: [0, 0, 0, 0, 0, 0, 0, 0], bassEvery: 2, padV: 0.08, stabs: [], arpType: 'square', arp: [0, 1, 2, 4, 2, 1, 0, 1, 2, 4, 5, 4, 2, 1, 2, 4], leadType: 'sawtooth',
      lead: [[0, 0, 76, 6], [0, 6, 74, 2], [0, 8, 72, 4], [0, 12, 69, 4], [1, 0, 72, 6], [1, 6, 74, 2], [1, 8, 76, 8],
        [2, 0, 79, 6], [2, 6, 76, 2], [2, 8, 72, 4], [2, 12, 76, 4], [3, 0, 74, 8], [3, 8, 71, 4], [3, 12, 74, 4]],
    },
    // disco funk: open hats on the off-beat, an octave bass, chord stabs on the "and"s, a swung square melody (D dorian)
    jelly: {
      chords: [[62, 65, 69, 72], [62, 65, 67, 71], [64, 67, 71, 74], [61, 64, 67, 69]], bass: [50, 43, 52, 45], bassType: 'sawtooth', bassCut: 1000, swing: 0.1,
      drums: { a: 'k.o.c.o.k.o.c.o.', b: 'kho.chohkho.choh', build: 'k.h.k.h.k.h.k.h.', intro: 'k.o.k.o.k.o.k.o.' },
      bassPat: [0, 12, 0, 12, 0, 12, 10, 12], bassEvery: 2, padV: 0.0, stabs: [6, 14], arpType: 'square', arp: [0, 2, 1, 3, 0, 2, 1, 3, 0, 2, 1, 3, 0, 2, 3, 1], leadType: 'square',
      lead: [[0, 0, 74, 2], [0, 3, 77, 2], [0, 6, 79, 2], [0, 10, 77, 2], [0, 12, 74, 4], [1, 0, 77, 2], [1, 2, 76, 2], [1, 4, 74, 2], [1, 8, 71, 4], [1, 14, 74, 2],
        [2, 0, 76, 2], [2, 3, 79, 2], [2, 6, 83, 2], [2, 10, 79, 2], [2, 12, 76, 4], [3, 0, 73, 4], [3, 4, 76, 2], [3, 8, 79, 4], [3, 12, 81, 4]],
    },
    // rave: rolling off-beat bass, sixteenth hats, supersaw stabs, laser zaps in the melody (F minor)
    laser: {
      chords: [[65, 68, 72], [65, 68, 73], [63, 68, 72], [63, 67, 70]], bass: [53, 49, 56, 51], bassType: 'sawtooth', bassCut: 800,
      drums: { a: 'khhhckhhkhhhckhh', b: 'khxhckxhkhxhckxh', build: 'k...k...k...k...', intro: 'k.h.k.h.k.h.k.h.' },
      bassPat: [null, null, 0, 0, null, null, 0, 0, null, null, 0, 0, null, null, 0, 0], bassEvery: 1, padV: 0.05, stabs: [0, 3, 6, 10], arpType: 'sawtooth', arp: [0, 1, 2, 4, 5, 4, 2, 1, 0, 1, 2, 4, 5, 6, 5, 4], leadType: 'sawtooth', zap: true,
      lead: [[0, 0, 77, 3], [0, 3, 80, 3], [0, 6, 84, 2], [0, 8, 82, 4], [0, 12, 80, 4], [1, 0, 77, 3], [1, 3, 80, 3], [1, 6, 85, 2], [1, 8, 84, 8],
        [2, 0, 75, 3], [2, 3, 80, 3], [2, 6, 84, 2], [2, 8, 82, 4], [2, 12, 80, 4], [3, 0, 79, 6], [3, 6, 82, 2], [3, 8, 79, 4], [3, 12, 75, 4]],
    },
  };
  const ORDER = ['bubblegum', 'neon', 'jelly', 'laser'];

  // ---- the set: scheduled a little ahead on the audio clock ------------------------------------------------------------------
  let set = null, timer = 0;
  const AHEAD = 0.16;
  // game: the rules' Game (its segs grow in Blitz); t0: the audio time of the set's 0
  function start(game, t0) {
    stop(); if (!on()) return;
    set = { game, t0, seg: 0, step: 0, dropAt: [], bassFix: 0 };
    layerArp.gain.cancelScheduledValues(0); layerArp.gain.value = 0; layerLead.gain.cancelScheduledValues(0); layerLead.gain.value = 0; deckB.gain.value = 0;
    hp.frequency.cancelScheduledValues(0); hp.frequency.value = 20; lp.frequency.cancelScheduledValues(0); lp.frequency.value = 20000; bus.gain.cancelScheduledValues(0); bus.gain.value = 0.9;
    timer = setInterval(tick, 25); tick();
  }
  function stop() { if (timer) clearInterval(timer); timer = 0; set = null; }
  function tick() {
    if (!set || !A) return;
    const g = set.game, horizon = A.currentTime + AHEAD;
    for (let guard = 0; guard < 64; guard++) {
      const sg = g.segs[set.seg]; if (!sg) return;
      const sd = sg.spb / 4, steps = sg.beats * 4;
      if (set.step >= steps) { set.seg++; set.step = 0; if (!g.segs[set.seg]) { stop(); return; } continue; }
      const T = TRACKS[ORDER[sg.track]], sw = T.swing && set.step % 2 ? T.swing * sd : 0;
      const t = set.t0 + sg.start + set.step * sd + sw;
      if (t > horizon) return;
      if (t > A.currentTime - 0.05) play(sg, T, set.step, t, sd);
      set.step++;
    }
  }
  // one sixteenth of a segment
  function play(sg, T, step, t, sd) {
    const bar = Math.floor(step / 16), s = step % 16;
    let sec = sg.secs[0]; for (const x of sg.secs) if (bar * 4 >= x.b0) sec = x;
    const bIn = bar - sec.b0 / 4, name = sec.name, last = bIn === sec.bars - 1;
    const ci = name === 'build' ? 3 : bar % 4, ch = T.chords[ci], root = T.bass[ci], beatLen = sd * 4;
    const pat = name === 'drop' || name === 'groove' ? T.drums.a : name === 'build' ? T.drums.build : name === 'intro' || name === 'outro' ? T.drums.intro : null;
    const end = name === 'outro' && last;
    // drums (deck B adds its own groove over A's: the crossfader)
    if (pat && !(end && s > 0)) {
      const c = pat[s], loud = name === 'drop' ? 1 : name === 'groove' ? 0.85 : 0.7;
      if (c === 'k') I.kick(t, 0.95 * loud);
      if (c === 's') I.snare(t, 0.5 * loud);
      if (c === 'c') I.clap(t, 0.42 * loud);
      if (c === 'h') I.hat(t, (s % 4 === 2 ? 0.16 : 0.09) * loud);
      if (c === 'o') I.hat(t, 0.13 * loud, true);
      if (c === 'x') I.shaker(t, 0.07 * loud);
      if (name === 'drop' || name === 'groove') { const b = T.drums.b[s]; if (b === 'x') I.shaker(t, 0.08, deckB); else if (b === 'h') I.hat(t, 0.08, false, deckB); else if (b === 'o') I.hat(t, 0.1, true, deckB); else if (b === 'k' && s === 14) I.kick(t, 0.6, deckB); }
    }
    // the build: a snare roll getting faster, the riser, the bass thinning out
    if (name === 'build') {
      const every = bIn === 0 ? 4 : s < 8 ? 2 : 1;
      if (s % every === 0) I.snare(t, 0.18 + 0.3 * ((bIn * 16 + s) / (sec.bars * 16)));
      if (bIn === 0 && s === 0) { I.riser(t, sec.bars * 4 * beatLen, 0.22); hp.frequency.cancelScheduledValues(t); hp.frequency.setValueAtTime(Math.max(20, hp.frequency.value), t); hp.frequency.exponentialRampToValueAtTime(520, t + sec.bars * 4 * beatLen - 0.02); }
    }
    // the drop's first beat: a crash (the knob's boom and the bass are the player's: drop())
    if (name === 'drop' && bIn === 0 && s === 0) { I.crash(t, 0.32); set.dropAt.push(t); }
    if (name === 'outro' && last && s === 0) { I.crash(t, 0.3); I.kick(t, 1); I.pad(t, ch.map(m => m - 12).concat(ch), beatLen * 3, 0.06); }
    // bass
    if (name !== 'break' && name !== 'intro' && !end) {
      const bp = T.bassPat, k = T.bassEvery === 1 ? s : (s % 2 ? -1 : s / 2);
      if (k >= 0 && bp[k] != null) I.bass(t, root + bp[k], sd * (T.bassEvery === 1 ? 0.9 : 1.6), name === 'build' ? 0.28 : 0.34, T.bassType, T.bassCut);
    }
    if (name === 'break' && s === 0) I.bass(t, root, beatLen * 3.5, 0.22, 'sine');
    // chords: a pad a bar (the break and the intro softer), the track's stabs in the groove and the drop
    if (s === 0 && T.padV && name !== 'outro') I.pad(t, ch, beatLen * 4, name === 'break' ? 0.09 : name === 'drop' ? T.padV : T.padV * 0.8, bus, name === 'drop' ? 2400 : 1400);
    if (name === 'break' && !T.padV && s === 0) I.pad(t, ch, beatLen * 4, 0.08);
    if ((name === 'drop' || name === 'groove') && T.stabs.indexOf(s) >= 0) I.stab(t, ch.map(m => m + 12), name === 'drop' ? 0.06 : 0.04);
    // the arpeggio (the left fader) and the melody (the right fader)
    if (name !== 'intro' && !end) { const a = T.arp[s], m = ch[a % ch.length] + 12 * Math.floor(a / ch.length); I.pluck(t, m + 12, 0.07, layerArp, T.arpType); }
    if (name === 'drop' || name === 'break' || name === 'groove') {
      for (const n of T.lead) if (n[0] === bar % 4 && n[1] === s) { I.lead(t, n[2], n[3] * sd, 0.1, T.leadType); if (T.zap && n[3] >= 4 && name === 'drop') sfxZap(t + n[3] * sd * 0.5, 0.04, layerLead); }
    }
  }

  // ---- what the booth does to the music ---------------------------------------------------------------------------------------
  const now = () => (A ? A.currentTime : 0);
  // the audio time a sound made now is heard (what the player's ears go by)
  const heard = () => (A ? A.currentTime - (A.outputLatency || A.baseLatency || 0) : 0);
  function fader(which, up) { if (!A) return; const L = which === 'faderL' ? layerArp : layerLead; L.gain.cancelScheduledValues(A.currentTime); L.gain.setTargetAtTime(up ? 1 : 0, A.currentTime, 0.06); }
  function cross(right) { if (!A) return; deckB.gain.cancelScheduledValues(A.currentTime); deckB.gain.setTargetAtTime(right ? 1 : 0, A.currentTime, 0.05); }
  // the drop: the bass back at once with a boom (hit), or slowly over a bar (missed); at: the drop's audio time
  function drop(hit, at, spb) {
    if (!A) return; const t = Math.max(A.currentTime + 0.005, at || 0);
    hp.frequency.cancelScheduledValues(A.currentTime); hp.frequency.setValueAtTime(Math.max(20, hp.frequency.value), A.currentTime);
    if (hit) { hp.frequency.setValueAtTime(hp.frequency.value, t); hp.frequency.exponentialRampToValueAtTime(20, t + 0.03); I.boom(t, 0.55); }
    else { hp.frequency.setValueAtTime(520, t); hp.frequency.exponentialRampToValueAtTime(20, t + 4 * (spb || 0.5)); fizz(t); }
  }
  // the party ran out of energy: the record winds down to a stop
  function windDown() {
    if (!A) return; const t = A.currentTime; stop();
    lp.frequency.cancelScheduledValues(t); lp.frequency.setValueAtTime(lp.frequency.value, t); lp.frequency.exponentialRampToValueAtTime(120, t + 1.2);
    bus.gain.cancelScheduledValues(t); bus.gain.setValueAtTime(bus.gain.value, t); bus.gain.linearRampToValueAtTime(0.0001, t + 1.4);
    const g = gain(sfx); env(g, t, 0.01, 0.2, 1.2); const o = osc('sawtooth', 220, t, t + 1.4, filt('lowpass', 900, 1, g)); o.frequency.exponentialRampToValueAtTime(30, t + 1.2);
  }
  function fadeOut(d) { if (!A) return; const t = A.currentTime; bus.gain.cancelScheduledValues(t); bus.gain.setValueAtTime(bus.gain.value, t); bus.gain.linearRampToValueAtTime(0.0001, t + (d || 0.4)); setTimeout(stop, (d || 0.4) * 1000 + 50); }

  // ---- the booth's sounds -------------------------------------------------------------------------------------------------------
  const ok = () => A && !muted;
  const curChord = () => { if (!set || !A) return [60, 64, 67]; const g = set.game, t = A.currentTime - set.t0, sg = g.segAt(t), T = TRACKS[ORDER[sg.track]]; const bar = Math.floor((t - sg.start) / sg.spb / 4); return T.chords[((bar % 4) + 4) % 4]; };
  function sfxZap(t, v, to) { const g = gain(to || sfx); env(g, t, 0.002, v, 0.16); const o = osc('square', 1800, t, t + 0.2, filt('lowpass', 4000, 2, g)); o.frequency.exponentialRampToValueAtTime(220, t + 0.15); }
  function fizz(t) { const g = gain(sfx); env(g, t, 0.01, 0.18, 0.7); const o = osc('sawtooth', 160, t, t + 0.8, filt('lowpass', 600, 1, g)); o.frequency.exponentialRampToValueAtTime(55, t + 0.7); }
  // the scratch under the finger: a voice that follows the record's speed
  let scr = null;
  const S = {
    on, now, heard, start, stop, fader, cross, drop, windDown, fadeOut, ORDER, TRACKS,
    get muted() { return muted; }, mute(m) { muted = m; if (master) master.gain.value = m ? 0 : 0.85; },
    get running() { return !!set; },
    // (for the checks: what comes out, after the compressor)
    analyser() { if (!on()) return null; if (!S._an) { S._an = A.createAnalyser(); S._an.fftSize = 2048; master.connect(S._an); } return S._an; },
    pad(i) {
      if (!ok()) return; const t = A.currentTime + 0.003, ch = curChord();
      if (i === 0) I.stab(t, ch.map(m => m + 12), 0.16, sfx, 0.22);
      else if (i === 1) { sfxZap(t, 0.14); sfxZap(t + 0.07, 0.07); }
      else if (i === 2) { I.clap(t, 0.5, sfx); const g = gain(sfx); env(g, t, 0.002, 0.09, 0.12); const f = filt('bandpass', 800, 3, g); osc('square', 562, t, t + 0.16, f); osc('square', 845, t, t + 0.16, f); }
      else { const g = gain(sfx); env(g, t, 0.02, 0.16, 0.32, 0.05); const f1 = filt('bandpass', 700, 6, g), f2 = filt('bandpass', 1200, 6, g); f1.frequency.linearRampToValueAtTime(1000, t + 0.3); const o = osc('sawtooth', mtof(ch[0]), t, t + 0.45, f1); o.connect(f2); o.frequency.exponentialRampToValueAtTime(mtof(ch[0] + 7), t + 0.3); }
    },
    swoosh(up) { if (!ok()) return; const t = A.currentTime, g = gain(sfx); env(g, t, 0.03, 0.16, 0.22); const f = filt('bandpass', up ? 500 : 4000, 2, g); f.frequency.exponentialRampToValueAtTime(up ? 4000 : 500, t + 0.25); nz(t, t + 0.3, f); },
    swish(right) { if (!ok()) return; const t = A.currentTime, p = A.createStereoPanner ? A.createStereoPanner() : null, g = gain(p || sfx); if (p) { p.connect(sfx); p.pan.setValueAtTime(right ? -0.8 : 0.8, t); p.pan.linearRampToValueAtTime(right ? 0.8 : -0.8, t + 0.25); } env(g, t, 0.02, 0.15, 0.22); nz(t, t + 0.3, filt('bandpass', 2200, 1.5, g)); },
    scratchStart() { if (!ok() || scr) return; const t = A.currentTime, g = gain(sfx); g.gain.value = 0; const f = filt('bandpass', 900, 3, g), o = osc('sawtooth', 200, t, t + 30, f), n = nz(t, t + 30, filt('bandpass', 1500, 1.2, g)); scr = { g, f, o, n }; },
    scratch(v) { if (!scr) return; const t = A.currentTime, a = Math.min(1, Math.abs(v) / 900); scr.g.gain.setTargetAtTime(0.22 * a, t, 0.015); scr.o.frequency.setTargetAtTime(120 + Math.abs(v) * 0.9 * (v < 0 ? 0.7 : 1), t, 0.012); scr.f.frequency.setTargetAtTime(500 + Math.abs(v) * 2, t, 0.012); },
    scratchEnd() { if (!scr) return; const t = A.currentTime, s = scr; scr = null; s.g.gain.cancelScheduledValues(t); s.g.gain.setTargetAtTime(0, t, 0.02); try { s.o.stop(t + 0.15); s.n.stop(t + 0.15); } catch (e) { /* stopped */ } },
    knob() { if (!ok()) return; const t = A.currentTime, g = gain(sfx); env(g, t, 0.01, 0.1, 0.25); const o = osc('sawtooth', 80, t, t + 0.3, filt('lowpass', 500, 4, g)); o.frequency.exponentialRampToValueAtTime(240, t + 0.25); },
    miss() { if (!ok()) return; const t = A.currentTime, g = gain(sfx); env(g, t, 0.005, 0.1, 0.16); const o = osc('square', 200, t, t + 0.2, filt('lowpass', 700, 1, g)); o.frequency.exponentialRampToValueAtTime(90, t + 0.16); },
    stray() { if (!ok()) return; const t = A.currentTime, g = gain(sfx); env(g, t, 0.002, 0.05, 0.05); osc('triangle', 330, t, t + 0.08, g); },
    tap() { if (!ok()) return; const t = A.currentTime, g = gain(sfx); env(g, t, 0.003, 0.09, 0.06); const o = osc('triangle', 720, t, t + 0.1, g); o.frequency.exponentialRampToValueAtTime(980, t + 0.06); },
    cheer(size) {
      if (!ok()) return; const t = A.currentTime, k = size || 1, g = gain(sfx); g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(0.12 * k, t + 0.15); g.gain.exponentialRampToValueAtTime(0.0001, t + 1.4 * k);
      const f = filt('bandpass', 1300, 0.9, g); nz(t, t + 1.6 * k, f); const lfo = A.createOscillator(), lg = A.createGain(); lfo.frequency.value = 7; lg.gain.value = 400; lfo.connect(lg); lg.connect(f.frequency); lfo.start(t); lfo.stop(t + 1.6 * k);
      for (let i = 0; i < Math.round(2 * k); i++) { const w = gain(sfx), t1 = t + 0.1 + Math.random() * 0.5; env(w, t1, 0.03, 0.035, 0.35); const o = osc('sine', 1900 + Math.random() * 500, t1, t1 + 0.45, w); o.frequency.linearRampToValueAtTime(2700 + Math.random() * 300, t1 + 0.25); }
    },
    star(i) { if (!ok()) return; const t = A.currentTime, g = gain(sfx); env(g, t, 0.005, 0.14, 0.35); osc('triangle', 784 * Math.pow(2, i * 4 / 12), t, t + 0.45, g); },
    coins() { if (!ok()) return; for (let i = 0; i < 5; i++) { const t = A.currentTime + i * 0.06, g = gain(sfx); env(g, t, 0.003, 0.06, 0.12); const o = osc('triangle', 1320 + i * 110, t, t + 0.16, g); o.frequency.exponentialRampToValueAtTime(1760 + i * 110, t + 0.12); } },
    sad() { if (!ok()) return; [0, -3, -8].forEach((s, i) => { const t = A.currentTime + i * 0.16, g = gain(sfx); env(g, t, 0.005, 0.12, 0.3); osc('sawtooth', 392 * Math.pow(2, s / 12), t, t + 0.35, filt('lowpass', 1400, 1, g)); }); },
    // a few bars of a track for the list (a tap on a track in the SOUNDTRACK): its groove's first bar, quietly
    preview(id) {
      if (!ok()) return; const T = TRACKS[id], g = gain(sfx); g.gain.value = 0.5; const t0 = A.currentTime + 0.03, bpm = { bubblegum: 100, neon: 108, jelly: 116, laser: 124 }[id], sd = 60 / bpm / 4;
      for (let s = 0; s < 16; s++) { const t = t0 + s * sd, c = T.drums.a[s]; if (c === 'k') I.kick(t, 0.6, g); if (c === 'c' || c === 's') I.clap(t, 0.3, g); if (c === 'h' || c === 'o') I.hat(t, 0.07, c === 'o', g); const bp = T.bassPat, k = T.bassEvery === 1 ? s : (s % 2 ? -1 : s / 2); if (k >= 0 && bp[k] != null) I.bass(t, T.bass[0] + bp[k], sd * 1.5, 0.22, T.bassType, T.bassCut, g); }
      I.pad(t0, T.chords[0], sd * 16, 0.05, g);
    },
  };
  return S;
})();
