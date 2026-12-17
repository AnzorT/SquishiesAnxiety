# Squish Squad on iOS: the plan (2026-12-17)

The goal: the Unity app (`unity/`) on the App Store, next to the Google Play release. We go one step at a time; each
step is decided before it starts, and ticked when it's done.

## Where it stands

- The game itself is plain Unity + C# (drawing, games, house, sounds, Firebase over REST): it runs on iOS as it is.
- **Android-only today** (`#if UNITY_ANDROID`, plugins in `unity/Assets/Plugins/Android`):
  - store purchases: `Backend/Billing.cs` + `PlayBilling.androidlib`
  - rewarded ads: `App/Ads.cs` + `RewardedAds.androidlib` (Google's test unit for now)
  - push reminders: `App/Reminders.cs` + `Push.androidlib` (Firebase Messaging)
  - haptics: `Audio/Haptics.Android.cs` (on iOS: no vibration, doesn't block a release)
  - speed helpers `App/Cores.cs`, `App/Display60.cs` (Android-only on purpose, nothing to do)
- **Already ready for iOS:** the server checks App Store purchases (`functions/verifyPurchase.js`, `platform: 'ios'`,
  StoreKit 2 signed transactions, Apple's root CA in `functions/apple`).
- **Social sign-in** (Google / Facebook / TikTok) is drawn on the log-in page but not wired in Unity yet (no deep-link
  handler). Apple's rule 4.8: if the app offers them, it must offer Sign in with Apple too.
- **Builds:** `.github/workflows/unity.yml` builds the Android APK on Linux. GitHub's macOS runners have Xcode, so the
  iOS build and the TestFlight upload can run there too: no Mac needed at home.

## Decisions for the user

- [ ] **D1. The app id:** `com.plushcrush.app` (the server's `BUNDLE_ID`, the oauth return link, the store products
      already match it) or keep `com.plushcrush.unity`. Recommended: `com.plushcrush.app` on iOS.
- [ ] **D2. Children:** is the game in Apple's Kids category? If yes, ads and tracking are restricted a lot.
- [ ] **D3. Social sign-in in the first iOS release:** off (email only, no Sign in with Apple needed) or on (Google /
      Facebook / TikTok + Sign in with Apple). Recommended: off for the first release.
- [ ] **D4. Build machine:** GitHub Actions macOS runner (recommended) or a Mac.
- [ ] **D5. Lowest iOS version:** 15.0 (as set now) or newer.

## Steps

Each step is small enough for one session. Order matters only where it says so.

### 1. Nothing breaks on iOS (no Apple account needed)
- [ ] iOS player settings in `Editor/ProjectSetup.cs`: app id (D1), landscape, iOS 15, IL2CPP ARM64, the icons from
      `Assets/Icons`, a launch screen like Android's (`Editor/AndroidLaunchScreen.cs`), the Firebase config for iOS.
- [ ] Every `#if UNITY_ANDROID` path has a quiet iOS fallback (the shop says "not available yet" instead of failing).
- [ ] A CI job that makes the Xcode project and compiles it on a macOS runner (unsigned): proves it builds.

### 2. The Apple account and the store record (the user)
- [ ] Apple Developer Program ($99/year; as a company it needs a D-U-N-S number: weeks).
- [ ] App Store Connect: the app, its id (D1), the in-app products with the same ids as Google Play
      (`Backend/Billing.cs` `Products`), a sandbox tester.
- [ ] Keys for CI: an App Store Connect API key (upload), signing certificate + profile; an APNs key for Firebase.
      All as GitHub secrets, never in the repo.

### 3. Signed builds to TestFlight (after 2)
- [ ] CI: build, sign, upload to TestFlight on demand.
- [ ] The user installs it from TestFlight: it starts, logs in, the games play.

### 4. Purchases on iOS
- [ ] An iOS StoreKit 2 plugin (Swift, `Assets/Plugins/iOS`) behind the same `Billing` calls: prices, buy, the
      pending ones at sign-in; each sent to `verifyPurchase` as `{ platform: 'ios', productId, jws }`, finished after.
- [ ] A Restore Purchases button in the shop (App Store rule 3.1.1).
- [ ] Tested with the sandbox tester on TestFlight.

### 5. Rewarded ads on iOS
- [ ] Google Mobile Ads for iOS behind `App/Ads.cs`; the iOS AdMob app id and ad unit.
- [ ] The tracking prompt (App Tracking Transparency) and its wording; the SKAdNetwork ids in Info.plist. (D2 may
      change all of this.)

### 6. Push reminders on iOS
- [ ] Firebase Messaging for iOS behind `App/Reminders.cs`: ask permission, send the token as Android does
      (`Backend/PushFields.cs`). The APNs key goes into the Firebase console.
- [ ] Check `functions/reminders.js` sends to iOS tokens unchanged.

### 7. What Apple asks for that Google doesn't
- [ ] Delete account inside the app (rule 5.1.1(v)): a button in Settings, a function that removes the user's data.
- [ ] The privacy file (`PrivacyInfo.xcprivacy`) and the App Store privacy answers.
- [ ] Sign in with Apple, only if D3 is "on".

### 8. Haptics on iOS (optional)
- [ ] `Haptics` on iOS's feedback generators.

### 9. The release
- [ ] Speed on an iPhone (as `OPTIMIZATION.md` does on the A15), screenshots, store page, age rating, privacy policy.
- [ ] Submit for review; fix what Apple sends back.

## Log
- 2026-12-17: the plan written.
