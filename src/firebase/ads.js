import { Platform } from 'react-native';
import { TestIds } from 'react-native-google-mobile-ads';

// Squish Squad's AdMob ad units (2026-12-15; the app id is androidAppId in app.json). A development build (__DEV__)
// uses Google's sample units, which serve test ads and earn nothing, so the people making the game never tap a real
// ad on their own phones. iOS and the interstitial have no real units yet: Google's sample ones until they're made.
const REAL = {
  android: { rewarded: 'ca-app-pub-7039199253281427/8161264185', banner: 'ca-app-pub-7039199253281427/5705124257' },
  ios: {},
};
const real = REAL[Platform.OS] || {};

export const REWARDED_AD_UNIT_ID = !__DEV__ && real.rewarded ? real.rewarded : TestIds.REWARDED;
export const BANNER_AD_UNIT_ID = !__DEV__ && real.banner ? real.banner : TestIds.BANNER;
export const INTERSTITIAL_AD_UNIT_ID = !__DEV__ && real.interstitial ? real.interstitial : TestIds.INTERSTITIAL;
