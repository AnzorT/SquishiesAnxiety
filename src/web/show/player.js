// The show build's two players. 'mid': some way in, so there is something to see everywhere (creatures of every
// rarity, coins and gems to spend, games part-way, prizes waiting on the Level Pass). 'new': what a new account gets
// (src/firebase/firestore.js createUserProfile), so the launch goes as it does for a new player.
import { NEW_PLAYER_CREATURE_IDS } from '../../data/creatures';
import { todayKey } from '../../dailySpin';
import { challengesFor } from '../../progression';
import { playerLevel, xpToReach } from '../../playerXp';

const daysAgo = (n) => {
  const d = new Date();
  d.setDate(d.getDate() - n);
  return todayKey(d);
};
// levels beaten so far, mostly three stars
const stars = (upTo) => Object.fromEntries(Array.from({ length: upTo - 1 }, (_, i) => [i + 1, i % 5 === 3 ? 2 : 3]));

// today's challenges: one claimed, one done and waiting, the rest half-way
function daily() {
  const date = todayKey();
  const prog = {};
  const claimed = {};
  challengesFor(date).forEach((c, i) => {
    prog[c.ev] = i < 2 ? c.goal : Math.floor(c.goal / 2);
    if (i === 0) claimed[c.id] = true;
  });
  return { date, prog, claimed, chest: false };
}

export function makePlayer(kind) {
  const base = {
    nickname: 'Squisher',
    coins: 250,
    totalEarned: 250,
    adsFree: false,
    generationCredits: 1,
    ownedIds: NEW_PLAYER_CREATURE_IDS,
    stats: { presses: 0, longestHoldMs: 0, playTime: {} },
    achievements: { speedTap: false, watchAd: false },
    level: 1,
    pxp: 0,
    createdAt: Date.now(),
  };
  if (kind === 'new') return base;
  const pxp = xpToReach(12) + 140;
  const { level } = playerLevel(pxp);
  return {
    ...base,
    coins: 48500,
    gems: 2400,
    totalEarned: 96000,
    ownedIds: ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '10', '11', '12', '17', '22', '23', '24', '26', '28', '29', '30', '37', '39', '45', '46', '49', '56', '57', '62', '66', '72', '86', '101', '106', '112'],
    copies: { 14: 3, 16: 2, 25: 4, 31: 1, 36: 2, 42: 4, 53: 1, 68: 3, 87: 2 },
    chestOpens: 18,
    epic: 4,
    freeAt: 0,
    stats: { presses: 642, longestHoldMs: 12400, playTime: { 1: 754000, 12: 302000, 7: 95000, 22: 41000 } },
    spins: 9,
    lastSpinDay: todayKey(),
    pxp,
    level,
    lvSeen: level,
    levelGot: Object.fromEntries(Array.from({ length: level - 3 }, (_, i) => [i + 1, true])),
    lobby: { sel: '1', seen: [] },
    streak: 3,
    bestStreak: 5,
    lastFull: daysAgo(1),
    streakSeen: todayKey(),
    chests: 7,
    daily: daily(),
    sdk: { lv: 18, plays: 24, solves: 19, best: stars(18), blitz: { top: 6, runs: 5 } },
    sort: { seen: true, plays: 16, wins: 12, fridge: { lv: 12, best: stars(12) }, blitz: { top: 5, runs: 3 } },
    stack: { seen: true, lv: 14, plays: 19, wins: 15, best: stars(14), blitz: { top: 4, runs: 3 } },
    hop: { seen: true, lv: 16, plays: 20, wins: 16, best: stars(16), blitz: { top: 7, runs: 4 } },
  };
}
