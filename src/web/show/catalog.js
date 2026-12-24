// The show build's creature catalog, in place of Firestore's `creatures`: every creature that is out, its still in the
// default border look, and the picture Squish Time squishes (front and back side by side: tools/web/show.mjs draws them
// from the design's own art, as tools/rig/cards.mjs does for the app).
import { ROSTER, hiddenOf, isOut } from '../../squad/data';
import { LOOK_DEFAULT, lookUri } from '../../squad/looks';

export function catalogDocs() {
  const hidden = hiddenOf(null);
  return ROSTER.filter((c) => isOut(c, hidden)).map((c) => ({
    id: String(c.id),
    data: { name: c.name, key: c.key, order: Number(c.id), description: '', thumb: { url: lookUri(c.key, LOOK_DEFAULT) }, card: { url: `/android_asset/cards/${c.key}.webp` } },
  }));
}
