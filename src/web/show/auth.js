// The show build's @react-native-firebase/auth: one player, always signed in. "Log out" has nowhere to go, so it
// starts the app again.
import { UID } from './store';
import { firebase } from './app';

const user = {
  uid: UID,
  email: null,
  emailVerified: true,
  providerData: [],
  getIdToken: async () => UID,
  getIdTokenResult: async () => ({ claims: {} }),
  reload: async () => {},
  sendEmailVerification: async () => {},
};
const no = async () => {
  throw new Error('No accounts here');
};
const one = {
  currentUser: user,
  onAuthStateChanged: (fn) => {
    let live = true;
    setTimeout(() => live && fn(user), 0);
    return () => {
      live = false;
    };
  },
  signOut: async () => window.location.reload(),
  createUserWithEmailAndPassword: no,
  signInWithEmailAndPassword: no,
  signInWithCustomToken: no,
  signInWithCredential: no,
  sendPasswordResetEmail: no,
};
const auth = () => one;
auth.EmailAuthProvider = { credential: () => null };
auth.GoogleAuthProvider = { credential: () => null };

export { firebase };
export default auth;
