// The show build's @react-native-firebase/app: no Firebase at all (see store.js).
export const firebase = { app: () => ({ options: { projectId: 'show' } }), apps: [] };
export default firebase;
