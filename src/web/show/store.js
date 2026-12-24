// The show build (tools/web/show.mjs, EXPO_PUBLIC_SHOW=1): the whole app on a web page with no account and no server,
// to show the game from a link. metro.config.js swaps Firebase for the files in this folder. This one is the database:
// the few documents the app reads and writes, kept in the page (and in the browser, so a reload carries on).
// It does what src/firebase/firestore.js and src/game/gameData.js ask of Firestore: get / set / update (dotted paths,
// increment, arrayUnion, serverTimestamp, delete) / add / onSnapshot / orderBy / limit / runTransaction.
import { catalogDocs } from './catalog';
import { makePlayer } from './player';

export const UID = 'show';
const SAVE = 'squishshow.v1';

// which player the page asked for: 'mid' (a player well on their way) or 'new' (src/web/show/frame.html's switch)
export function wantedPlayer() {
  try {
    if (window.parent !== window && window.parent.__squishShow) return window.parent.__squishShow.player === 'new' ? 'new' : 'mid';
  } catch (e) {}
  return /[?&]player=new/.test(window.location.search) ? 'new' : 'mid';
}

const docs = new Map(); // 'users/show' -> data
const subs = new Set(); // { path, collection, fire }

function restore(player) {
  try {
    const s = JSON.parse(window.localStorage.getItem(SAVE) || 'null');
    return s && s.player === player && s.docs && s.docs[`users/${UID}`] ? s.docs : null;
  } catch (e) {
    return null;
  }
}
const player = wantedPlayer();
const saved = restore(player);
if (saved) Object.entries(saved).forEach(([k, v]) => docs.set(k, v));
else docs.set(`users/${UID}`, makePlayer(player));
catalogDocs().forEach((d) => docs.set(`creatures/${d.id}`, d.data));

let saveTimer = null;
function saveSoon() {
  clearTimeout(saveTimer);
  saveTimer = setTimeout(() => {
    try {
      const keep = {};
      docs.forEach((v, k) => {
        if (k.startsWith('users/')) keep[k] = v;
      });
      window.localStorage.setItem(SAVE, JSON.stringify({ player, docs: keep }));
    } catch (e) {
      // no storage here: the page still plays, a reload starts over
    }
  }, 300);
}

// --- values ---
const op = (kind, v) => ({ __op: kind, v });
export const FieldValue = {
  increment: (n) => op('inc', n),
  arrayUnion: (...v) => op('union', v),
  arrayRemove: (...v) => op('remove', v),
  serverTimestamp: () => op('now'),
  delete: () => op('delete'),
};
function applied(value, old) {
  if (!value || typeof value !== 'object' || !value.__op) return value;
  if (value.__op === 'inc') return (Number(old) || 0) + value.v;
  if (value.__op === 'union') return [...new Set([...(Array.isArray(old) ? old : []), ...value.v])];
  if (value.__op === 'remove') return (Array.isArray(old) ? old : []).filter((x) => !value.v.includes(x));
  if (value.__op === 'now') return Date.now();
  return undefined;
}
function put(obj, path, value) {
  const [k, ...rest] = path;
  const here = obj && typeof obj === 'object' && !Array.isArray(obj) ? obj : {};
  const next = rest.length ? put(here[k], rest, value) : applied(value, here[k]);
  const out = { ...here };
  if (next === undefined) delete out[k];
  else out[k] = next;
  return out;
}
const merged = (data, fields, dotted) => Object.entries(fields).reduce((d, [k, v]) => put(d, dotted ? k.split('.') : [k], v), data);

// --- snapshots ---
const snapOf = (path) => {
  const data = docs.get(path);
  return { id: path.split('/').pop(), exists: data !== undefined, data: () => data, get: (k) => (data ? data[k] : undefined) };
};
function listOf(col, order, max) {
  const depth = col.split('/').length + 1;
  let list = [...docs.keys()].filter((k) => k.startsWith(`${col}/`) && k.split('/').length === depth).map(snapOf);
  if (order) {
    const [field, dir] = order;
    const v = (s) => s.data()[field] ?? 0;
    list.sort((a, b) => (v(a) < v(b) ? -1 : v(a) > v(b) ? 1 : 0) * (dir === 'desc' ? -1 : 1));
  }
  if (max) list = list.slice(0, max);
  return { docs: list, empty: !list.length, size: list.length, forEach: (f) => list.forEach(f) };
}
function changed(path) {
  const parent = path.split('/').slice(0, -1).join('/');
  subs.forEach((s) => {
    if (s.path === path || s.path === parent) s.fire();
  });
  if (path.startsWith('users/')) saveSoon();
}
function watch(path, read, onNext) {
  const sub = { path, live: true, waiting: false };
  // (a moment later, as a server's answer comes, and once for several writes in a row)
  sub.fire = () => {
    if (sub.waiting) return;
    sub.waiting = true;
    setTimeout(() => {
      sub.waiting = false;
      if (sub.live) onNext(read());
    }, 0);
  };
  subs.add(sub);
  sub.fire();
  return () => {
    sub.live = false;
    subs.delete(sub);
  };
}

// --- references ---
function docRef(path) {
  const ref = {
    path,
    id: path.split('/').pop(),
    collection: (name) => colRef(`${path}/${name}`),
    get: async () => snapOf(path),
    set: async (data, opts) => {
      docs.set(path, merged(opts && opts.merge ? docs.get(path) || {} : {}, data, false));
      changed(path);
    },
    update: async (fields) => {
      if (!docs.has(path)) throw new Error('not-found');
      docs.set(path, merged(docs.get(path), fields, true));
      changed(path);
    },
    delete: async () => {
      docs.delete(path);
      changed(path);
    },
    onSnapshot: (onNext) => watch(path, () => snapOf(path), onNext),
  };
  return ref;
}
let added = 0;
function colRef(path, order = null, max = 0) {
  return {
    doc: (id) => docRef(`${path}/${id ?? `auto${Date.now()}${added++}`}`),
    add: async (data) => {
      const ref = docRef(`${path}/auto${Date.now()}${added++}`);
      await ref.set(data);
      return ref;
    },
    orderBy: (field, dir) => colRef(path, [field, dir], max),
    limit: (n) => colRef(path, order, n),
    where: () => colRef(path, order, max),
    get: async () => listOf(path, order, max),
    onSnapshot: (onNext) => watch(path, () => listOf(path, order, max), onNext),
  };
}
export const db = {
  collection: (name) => colRef(name),
  doc: (path) => docRef(path),
  runTransaction: (fn) => fn({ get: (ref) => ref.get(), set: (ref, d, o) => ref.set(d, o), update: (ref, f) => ref.update(f), delete: (ref) => ref.delete() }),
};
export const playerRef = () => docRef(`users/${UID}`);
export const creatureIds = () => [...docs.keys()].filter((k) => k.startsWith('creatures/')).map((k) => k.slice(10));

// the page's "Start over" (src/web/show/frame.html)
if (typeof window !== 'undefined') window.__showSave = SAVE;
