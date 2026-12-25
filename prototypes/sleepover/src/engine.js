// Shh! Sleepover: the rules, with no drawing (the page and tools/bots.mjs run this same file).
// Times in ms. step(dt, hold) moves the game on; `events` is what just happened, for the sounds and the drawing.
(function (root) {
  // how long each squishy needs to get under the quilt
  const DIVE = { mittens: 240, nibbles: 320, biscuit: 380, duchess: 460, bao: 640 };
  const POP = 170;                        // and to jump back out
  const PERFECT = 200, CLOSE = 480;       // the last one covered this long before the door opens
  const GRACE = 50;                       // covered this late after it opens still counts
  const A3 = ['mittens', 'nibbles', 'biscuit'], A4 = ['duchess', 'mittens', 'nibbles', 'biscuit'], A5 = ['duchess', 'bao', 'mittens', 'nibbles', 'biscuit'];
  // gap: quiet time between visits; ev: how often each thing walks by; walk: ms a step; stop: how long Mama stands at
  // the door before the handle turns; handle: the last warning; look: how long she looks; base: party a second at ×1
  const LEVELS = [
    { name: 'Lights Out', tier: 'EASY', squad: A3, clock: 42, base: 2, cap: 4, gap: [1500, 2800], ev: { mama: 1 }, steps: [4, 5], walk: 480, stop: [650, 950], handle: 900, look: [1100, 1500],
      tip: 'Hold to pillow fight. Let go and everybody hides. Be under the quilt when the door opens.' },
    { name: 'Just the Cat', tier: 'EASY', squad: A3, clock: 42, base: 1.75, cap: 4, gap: [1200, 2300], ev: { mama: 3, cat: 2 }, steps: [3, 5], walk: 440, stop: [500, 950], handle: 720, look: [1000, 1500],
      tip: 'Four little shadows are only the cat. Hiding for nothing costs your multiplier.' },
    { name: 'Walking By', tier: 'MEDIUM', squad: A4, clock: 42, base: 1.5, cap: 5, gap: [1000, 2000], ev: { mama: 3, cat: 1, walker: 2 }, steps: [3, 4], walk: 390, stop: [450, 900], handle: 600, look: [1000, 1500],
      tip: 'Big feet that never stop walk right past. Wait for the stop.' },
    { name: 'Slow Bao', tier: 'MEDIUM', squad: A5, clock: 44, base: 1.5, cap: 5, gap: [950, 1900], ev: { mama: 3, cat: 1, walker: 2 }, steps: [3, 4], walk: 380, stop: [420, 900], handle: 610, look: [900, 1500],
      tip: 'Bao needs the longest to get under the quilt. Let go for him.' },
    { name: 'She Forgot Something', tier: 'MEDIUM', squad: A5, clock: 44, base: 1.5, cap: 5, gap: [900, 1800], ev: { mama: 3, cat: 1, walker: 1.5, tease: 1 }, back: 0.35, steps: [3, 4], walk: 350, stop: [350, 900], handle: 560, look: [800, 1400],
      tip: 'Shadows still there after the door shuts? She opens it again.' },
    { name: 'Feathers', tier: 'HARD', squad: A5, clock: 44, base: 1.42, cap: 5, gap: [900, 1700], ev: { mama: 3, cat: 1, walker: 1.5, tease: 1 }, back: 0.25, feathers: 1, steps: [3, 4], walk: 340, stop: [290, 900], handle: 510, look: [800, 1400],
      tip: 'Feathers in the air give you away. The longer you fight, the longer they take to land.' },
    { name: 'The Lamp', tier: 'HARD', squad: A5, clock: 46, base: 1.42, cap: 6, gap: [900, 1700], ev: { mama: 3, cat: 1, walker: 1.5, tease: 1 }, back: 0.25, lamp: [5500, 9500], steps: [3, 4], walk: 330, stop: [250, 900], handle: 490, look: [800, 1400],
      tip: 'Somebody keeps knocking the lamp on. Tap it off before the door opens.' },
    { name: 'Alarm Clock', tier: 'HARD', squad: A5, clock: 46, base: 1.42, cap: 6, gap: [850, 1600], ev: { mama: 3, cat: 1, walker: 1.5, tease: 1, chime: 0.7 }, back: 0.25, alarm: [8500, 13500], fuse: 2000, steps: [3, 4], walk: 320, stop: [220, 900], handle: 460, look: [800, 1400],
      tip: 'Tap the alarm clock when it rings, or Mama Paws comes running.' },
    { name: 'Slippers', tier: 'EXPERT', squad: A5, clock: 48, base: 1.4, cap: 6, gap: [800, 1500], ev: { mama: 3, cat: 1, walker: 1.5, tease: 1.2, chime: 0.5 }, soft: 0.55, back: 0.3, feathers: 1, steps: [2, 4], walk: 300, stop: [190, 900], handle: 430, look: [800, 1500],
      tip: 'In slippers she makes no sound. Watch the light under the door.' },
    { name: 'Pillow Riot', tier: 'EXPERT', squad: A5, clock: 50, base: 1.4, cap: 6, gap: [750, 1400], ev: { mama: 3, cat: 1, walker: 1.5, tease: 1.3, chime: 0.5 }, soft: 0.4, back: 0.35, feathers: 1, lamp: [8000, 13000], alarm: [12000, 18000], fuse: 1900, steps: [2, 4], walk: 290, stop: [160, 900], handle: 400, look: [800, 1600],
      tip: 'Everything at once.' },
  ];
  const lerp = (a, b, t) => a + (b - a) * t;
  // BLITZ: no clock, one heart, and it gets faster for as long as you last (d: 0 at the start, 1 = level 10, then past it)
  function blitzAt(d) {
    const k = Math.min(1, d), x = Math.max(0, d - 1);
    return { gap: [lerp(1300, 700, k), lerp(2400, 1300, k)], walk: Math.max(170, lerp(420, 280, k) - x * 70), steps: [k > 0.6 ? (x > 0.5 ? 1 : 2) : 3, x > 1 ? 3 : 4], stop: [Math.max(40, lerp(500, 180, k) - x * 130), 900], handle: Math.max(220, lerp(780, 430, k) - x * 130), look: [800, lerp(1300, 1600, k)],
      ev: { mama: 3, cat: 1, walker: k > 0.15 ? 1.4 : 0, tease: k > 0.35 ? 1.1 : 0, chime: k > 0.5 ? 0.5 : 0 }, back: k > 0.3 ? 0.3 : 0, soft: k > 0.7 ? 0.45 : 0, feathers: d > 0.5 ? 1 : 0, lamp: d > 0.65 ? [8000, 12000] : 0, alarm: d > 0.8 ? [11000, 17000] : 0, fuse: 2000 };
  }
  const BLITZ = { name: 'Blitz', tier: 'ENDLESS', blitz: 1, squad: A5, clock: 0, base: 2, cap: 8, tip: 'One heart, no clock. Every second it gets faster.' };

  function rngOf(seed) { let a = (seed >>> 0) || 1; return () => { a = (a + 0x6D2B79F5) | 0; let t = Math.imul(a ^ (a >>> 15), 1 | a); t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t; return ((t ^ (t >>> 14)) >>> 0) / 4294967296; }; }

  class Game {
    constructor(level, seed) {
      this.L = Object.assign({}, level); if (level.blitz) Object.assign(this.L, blitzAt(0));
      this.rnd = rngOf(seed); this.t = 0; this.left = this.L.clock * 1000; this.party = 0; this.mult = 1; this.relMult = 1; this.hearts = level.blitz ? 1 : 3;
      this.sq = this.L.squad.map(key => ({ key, dive: DIVE[key], c: 1 }));   // c: 0 up and fighting, 1 under the quilt
      this.hold = false; this.feathers = 0; this.lamp = false; this.ring = 0; this.events = []; this.over = null; this.freeze = 0;
      this.V = null; this.next = this.between(this.L.gap) + 900; this.coveredAt = 0; this.wasOut = false;
      this.lampAt = this.L.lamp ? this.between(this.L.lamp) : Infinity; this.alarmAt = this.L.alarm ? this.between(this.L.alarm) : Infinity;
      this.st = { perfect: 0, close: 0, safe: 0, caught: 0, best: 1, checks: 0, fakes: 0, fooled: 0 };
    }
    between(r) { return r[0] + (r[1] - r[0]) * this.rnd(); }
    emit(type, o) { this.events.push(Object.assign({ type }, o)); }
    stars() { return this.L.blitz ? 0 : this.party >= 100 ? 3 : this.party >= 70 ? 2 : this.party >= 40 ? 1 : 0; }
    // who or what would be seen now
    out() {
      const s = this.sq.reduce((m, q) => (q.c < 1 && (!m || q.c < m.c) ? q : m), null);
      if (s) return { why: 'up', key: s.key };
      if (this.feathers > 0.02) return { why: 'feathers' };
      if (this.lamp) return { why: 'lamp' };
      return null;
    }
    tapLamp() { if (this.lamp) { this.lamp = false; this.lampAt = this.t + this.between(this.L.lamp); this.emit('lampOff'); return true; } return false; }
    tapAlarm() { if (this.ring) { this.ring = 0; this.alarmAt = this.t + this.between(this.L.alarm); this.emit('alarmOff'); return true; } return false; }

    spawn() {
      const ev = this.L.ev; let sum = 0; for (const k in ev) sum += ev[k];
      let r = this.rnd() * sum, kind = 'mama'; for (const k in ev) { r -= ev[k]; if (r <= 0) { kind = k; break; } }
      // never three fakes in a row, and the first one is always real
      if (kind !== 'mama') { this.run = (this.run || 0) + 1; if (this.run > 2 || !this.st.checks) kind = 'mama'; }
      if (kind === 'mama') this.run = 0;
      const n = Math.round(this.between(this.L.steps)), side = this.rnd() < 0.5 ? -1 : 1;
      const V = this.V = { kind, side, n, p: 0, i: 0, ph: 'walk', u: 0, soft: (kind === 'mama' || kind === 'tease') && this.rnd() < (this.L.soft || 0), back: kind === 'mama' && this.rnd() < (this.L.back || 0) };
      if (kind === 'cat') { V.dur = this.between([1300, 1800]); this.emit('catIn'); }
      else if (kind === 'walker') { V.dur = (n * 2 - 1) * this.L.walk; }
      else if (kind === 'chime') { V.dur = 2100; this.emit('chime'); }
      else V.dur = n * this.L.walk;
      if (kind !== 'mama') this.st.fakes++;
      V.holdAt = this.hold;
    }
    phase(ph, dur) { const V = this.V; V.ph = ph; V.u = 0; V.dur = dur; }
    endVisit() { const V = this.V; if (V && V.kind !== 'mama' && V.kind !== 'alarm' && V.fooled) { this.st.fooled++; this.emit('fooled', { kind: V.kind }); } this.V = null; this.next = this.between(this.L.gap) * (V && V.kind === 'chime' ? 0.45 : 1); }
    visit(dt) {
      const V = this.V; V.u += dt;
      if (V.kind !== 'mama' && V.kind !== 'alarm' && !this.hold && V.holdAt) V.fooled = true;
      const k = Math.min(1, V.u / V.dur);
      if (V.ph === 'walk') {
        if (V.kind === 'cat') { const i = Math.floor(k * 9); if (i > V.i) { V.i = i; this.emit('paw', { x: V.side * (1 - 2 * k) }); if (i === 5) this.emit('meow'); } V.p = V.side * (1 - 2 * k); }
        else if (V.kind === 'chime') { V.p = 9; }
        else {
          const tot = V.kind === 'walker' ? V.n * 2 - 1 : V.n, s = k * tot, i = Math.floor(s);
          if (i >= V.i && i < tot) { V.i = i + 1; this.emit('step', { near: V.kind === 'walker' ? 1 - Math.abs(1 - (2 * (i + 1)) / tot) : (i + 1) / tot, soft: V.soft, x: V.side * (1 - (V.kind === 'walker' ? 2 : 1) * (i / tot)) }); }
          const e = i + Math.min(1, (s - i) / 0.6); V.p = V.side * (1 - (V.kind === 'walker' ? 2 : 1) * Math.min(1, e / tot));
        }
        if (k >= 1) {
          if (V.kind === 'mama' || V.kind === 'tease') { this.emit('stop'); this.phase('stop', this.between(this.L.stop)); V.p = 0; }
          else this.endVisit();
        }
      } else if (V.ph === 'stop') {
        if (k >= 1) { if (V.kind === 'tease') { this.emit('leave'); this.phase('leave', this.L.walk * 2.4); } else { this.emit('handle', { ms: this.L.handle }); this.phase('handle', V.kind === 'alarm' ? Math.max(this.L.handle, 520) : this.L.handle); } }
      } else if (V.ph === 'handle') {
        if (k >= 1) this.open(this.between(this.L.look), true);
      } else if (V.ph === 'open') {
        if (!V.judged && V.u >= GRACE) { V.judged = true; this.judge(); if (this.freeze) return; }
        if (V.judged && this.out()) { this.caught(this.out()); return; }
        if (k >= 1) {
          this.emit('shut');
          if (V.back) { V.back = false; this.phase('linger', this.between([520, 950])); } else { this.phase('leave', this.L.walk * 2.2); this.emit('leave'); }
        }
      } else if (V.ph === 'linger') { if (k >= 1) { V.again = true; this.open(this.between(this.L.look) * 0.65, false); } }
      else if (V.ph === 'leave') { V.p = -V.side * k * 1.1; if (k >= 1) this.endVisit(); }
    }
    open(ms) { this.phase('open', ms); this.V.judged = false; this.V.openAt = this.t; this.emit('open'); }
    judge() {
      const o = this.out(); if (o) { this.caught(o); return; }
      if (this.V.again) { this.emit('again'); return; }
      this.st.checks++;
      const m = this.V.openAt - this.coveredAt;
      if (m <= PERFECT) { this.mult = Math.min(this.L.cap, this.relMult + 1); this.party += 5; this.st.perfect++; this.emit('perfect', { m }); }
      else if (m <= CLOSE) { this.mult = Math.max(this.mult, this.relMult); this.party += 2; this.st.close++; this.emit('close', { m }); }
      else { this.st.safe++; this.emit('safe', { m }); }
    }
    caught(o) {
      this.hearts--; this.st.caught++; this.party = Math.max(0, this.party - 12); this.mult = 1; this.relMult = 1; this.freeze = 2100; this.ring = 0; this.st.checks++;
      if (this.L.lamp) this.lampAt = this.t + this.between(this.L.lamp); if (this.L.alarm) this.alarmAt = this.t + this.between(this.L.alarm);
      this.emit('caught', o);
    }
    end(how) { this.over = how; this.emit('over', { how }); }

    step(dt, hold) {
      if (this.over) return;
      // caught: everything stands still, then they're all put to bed
      if (this.freeze) {
        this.freeze = Math.max(0, this.freeze - dt); this.hold = false;
        if (!this.freeze) { this.sq.forEach(q => (q.c = 1)); this.feathers = 0; this.lamp = false; this.wasOut = false; this.emit('shut'); this.V = null; this.next = this.between(this.L.gap) + 500; this.mustRelease = hold; if (this.hearts <= 0) this.end('hearts'); }
        return;
      }
      if (this.mustRelease) { if (!hold) this.mustRelease = false; hold = false; } // a finger still down from before doesn't start the next fight
      this.t += dt; const s = dt / 1000;
      if (this.L.blitz) Object.assign(this.L, blitzAt(this.t / 60000)); else this.left -= dt;
      if (this.hold && !hold) { this.relMult = this.mult; this.emit('letgo'); } else if (!this.hold && hold) this.emit('hold');
      this.hold = hold;
      let up = 0;
      for (const q of this.sq) { q.c = hold ? Math.max(0, q.c - dt / POP) : Math.min(1, q.c + dt / q.dive); up += 1 - q.c; }
      up /= this.sq.length;
      if (hold) { this.mult = Math.min(this.L.cap, this.mult + 0.42 * s * up); this.party += this.L.base * Math.floor(this.mult) * up * s; if (this.L.feathers) this.feathers = Math.min(5, this.feathers + 0.85 * s); }
      else { this.mult = Math.max(1, this.mult - 3 * s); this.feathers = Math.max(0, this.feathers - dt / 125); }
      this.st.best = Math.max(this.st.best, Math.floor(this.mult));
      const o = this.out(); if (this.wasOut && !o) this.coveredAt = this.t; this.wasOut = !!o;
      // the lamp and the alarm clock
      if (hold && !this.lamp && this.t >= this.lampAt) { this.lamp = true; this.emit('lampOn'); }
      if (!this.L.lamp) this.lampAt = Infinity; else if (this.lampAt === Infinity) this.lampAt = this.t + this.between(this.L.lamp);
      if (!this.L.alarm) this.alarmAt = Infinity; else if (this.alarmAt === Infinity) this.alarmAt = this.t + this.between(this.L.alarm);
      if (!this.ring && this.t >= this.alarmAt) { this.ring = this.L.fuse; this.emit('alarm'); }
      if (this.ring) {
        this.ring -= dt;
        if (this.ring <= 0) { this.ring = 0; this.alarmAt = this.t + this.between(this.L.alarm); this.emit('alarmFail'); if (!this.V || !/handle|open|linger/.test(this.V.ph)) { this.V = { kind: 'alarm', side: 1, n: 1, p: 0, i: 0, ph: 'handle', u: 0, dur: Math.max(this.L.handle, 520) }; this.emit('handle', { ms: this.V.dur }); } }
      }
      if (this.V) this.visit(dt); else { this.next -= dt; if (this.next <= 0) this.spawn(); }
      if (this.freeze || this.over) return;
      if (!this.L.blitz) { if (this.party >= 100) { this.party = 100; this.end('full'); } else if (this.left <= 0) { this.left = 0; this.end('time'); } }
    }
    // Blitz's score
    score() { return Math.round(this.party * 10); }
  }
  root.Sleepover = { Game, LEVELS, BLITZ, DIVE, PERFECT, CLOSE, rngOf };
})(typeof window !== 'undefined' ? window : globalThis);
