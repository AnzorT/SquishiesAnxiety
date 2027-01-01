// What a nickname may be (2027-01-01): 2 to 10 letters, digits and a few signs, and no rude words (children play this).
// The app checks the same (Backend/Names.cs, the same lists: start.test.js compares them), so a player hears of it while
// typing; here is where it counts.

const MIN = 2, MAX = 10;
// anywhere in the name, also spelled with digits or signs (sh1t) or with letters repeated (shiiit)
const ANYWHERE = [
  'fuck', 'fuk', 'fck', 'shit', 'bitch', 'biatch', 'cunt', 'nigg', 'nigar', 'faggot', 'whore', 'slut', 'penis', 'vagina', 'dildo', 'porn', 'pussy', 'nazi',
  'hitler', 'bastard', 'wank', 'jizz', 'boob', 'bollock', 'twat', 'retard', 'pedo', 'hentai', 'asshole', 'arsehole', 'dickhead', 'motherf', 'blowjob', 'orgasm',
  'masturb', 'rapist', 'sexy', 'kkk', 'suicid', 'cocain',
];
// only as a word of its own (an innocent name can hold it: Grape, Peacock, Cassie)
const WORDS = ['ass', 'arse', 'sex', 'cum', 'tit', 'tits', 'dick', 'cock', 'anal', 'anus', 'rape', 'fag', 'hoe', 'stfu', 'wtf', 'xxx', 'heroin', 'milf', 'thot', 'nude', 'nudes', 'kys'];
const LOOKS = { 0: 'o', 1: 'i', 3: 'e', 4: 'a', 5: 's', 7: 't', 8: 'b', '@': 'a', $: 's', '!': 'i' };

const plain = (s) => [...s.toLowerCase()].map((c) => LOOKS[c] || c).join('');
const twice = (w) => /(.)\1/.test(w);

function isRude(name) {
  const s = plain(String(name || ''));
  const letters = s.replace(/[^a-z]/g, '');
  const once = letters.replace(/(.)\1+/g, '$1');
  if (ANYWHERE.some((w) => letters.includes(w) || (!twice(w) && once.includes(w)))) return true;
  return [...s.split(/[^a-z]+/), letters].some((w) => WORDS.includes(w));
}

/** The nickname as it's kept, or null if it can't be one. */
function cleanName(name) {
  const s = String(name == null ? '' : name).trim().replace(/\s+/g, ' ');
  const n = [...s].length;
  if (n < MIN || n > MAX || !/^[\p{L}\p{M}\p{N} ._'!-]+$/u.test(s) || !/[\p{L}\p{N}]/u.test(s) || isRude(s)) return null;
  return s;
}

module.exports = { MIN, MAX, ANYWHERE, WORDS, isRude, cleanName };
