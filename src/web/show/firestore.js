// The show build's @react-native-firebase/firestore: the page's own documents (store.js).
import { db, FieldValue } from './store';
import { firebase } from './app';

const firestore = () => db;
firestore.FieldValue = FieldValue;
firestore.Timestamp = { now: () => Date.now(), fromMillis: (ms) => ms };

export { firebase };
export default firestore;
