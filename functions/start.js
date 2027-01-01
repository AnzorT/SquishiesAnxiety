// Starting the game (2027-01-01, the user: "drop the login and registration"): no email, no password. The app signs in by
// itself (Google Play Games, or a guest's account of its own) and asks a new player three things: their birthday, a
// nickname, and their first friend, one of the Commons that are out. The profile is made here from them (index.js
// startGame), so the birthday can't be changed later and the friend is one they may have.
//
// A player from before, whose birthday was never asked: only that is written.
const { isBirthday } = require('./birthday');
const { cleanName } = require('./names');
const { ROSTER, BY_ID, isOut } = require('./squad');

/** The friends to choose from (ids): every Common that's out (config/roster's `hidden`). */
const friends = (hidden) => ROSTER.filter((c) => c.rar === 0 && !c.reward && !c.pass && isOut(c, hidden)).map((c) => c.id);

/**
 * `p` the profile there is (null: none), `data` what the app sends, `day` the player's day.
 *   { error }          why not ('birthday', 'nickname', 'friend')
 *   { make: who }      a new player: newProfile(who), its friend in the squad
 *   { set }            only the birthday of one from before
 *   { already: true }  nothing to do (the answer got lost, or a second tap)
 */
function startWith(p, data, { day, hidden }) {
  const isNew = !p || p.fresh === true;
  if (!isNew && p.birthday) return { already: true };
  if (!isBirthday(data.birthday, day)) return { error: 'birthday' };
  if (!isNew) return { set: { birthday: data.birthday } };
  const nickname = cleanName(data.nickname);
  if (!nickname) return { error: 'nickname' };
  const friend = String(data.friend == null ? '' : data.friend);
  if (!friends(hidden).includes(friend)) return { error: 'friend' };
  return { make: { birthday: data.birthday, nickname, friend } };
}

/** The squad a new player starts with: the friend they chose (Mittens without one: an account of the older app), in use. */
const firstSquad = (friend) => {
  const id = friend && BY_ID[friend] ? friend : '1';
  // (Nimbo, 0, is every player's: his group can be switched off, config/roster)
  return { ownedIds: ['0', id], ...(friend ? { lobby: { sel: id, seen: ['0', id] } } : {}) };
};

module.exports = { friends, startWith, firstSquad };
