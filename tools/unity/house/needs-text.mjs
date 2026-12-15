// The catalog's words about the squishies' needs (2026-12-11): they have three, food, bath and sleep. The page's beach
// pieces still name a fourth the app doesn't have, so a piece's line about it is dropped from what export-catalog.mjs
// (shop.json) and export-house.mjs (catalog.json) write:
//   "Restores hunger and fun" -> "Restores hunger",  "Restores fun and gets them clean" -> "Gets them clean",
//   "Restores fun" -> "" (the detail card then shows no line), and the same sentences at a note's end.
export function needsText(s) {
  if (typeof s !== 'string') return s;
  return s
    .replace(/Restores hunger and fun/g, 'Restores hunger')
    .replace(/Restores fun and gets them clean/g, 'Gets them clean')
    .replace(/\s*Restores fun\.?/g, '');
}
// A catalog row with its notes so (every string field, and the strings of a list field: btag).
export function needsRow(r) {
  if (!r || typeof r !== 'object') return r;
  for (const k of Object.keys(r)) {
    if (typeof r[k] === 'string') r[k] = needsText(r[k]);
    else if (Array.isArray(r[k])) r[k] = r[k].map(needsText);
  }
  return r;
}
