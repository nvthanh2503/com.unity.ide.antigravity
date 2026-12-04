---
name: unity-ads-iap-firebase-tracking
description: Canonical Studio guide for integrating Ads (Gley Mobile Ads + Google Mobile Ads/AdMob + UMP + DTNAdAssignment + DTNInternetChecker), In-App Purchases (DTNInAppManagement + IapSettings), Firebase (Analytics, Remote Config, Crashlytics, AdModFirebaseLogRevenue ILRD), D0/Level Event Tracking (FirebaseManagerAsync + EventTrackerController), and Safe D0 Direct-Play Loading View based on the arrowpuzzle production standard.
---

# Unity Ads, IAP, Firebase & Event Tracking — Canonical Studio Skill

## 1. When to Activate This Skill
Activate this skill whenever:
1. Scaffolding or integrating **Ads** (Banner, Interstitial, Rewarded Video, App Open, UMP GDPR consent, No-Internet check), **In-App Purchases (IAP)**, **Firebase** (Analytics, Remote Config, Crashlytics, Ad Revenue ILRD), or **Loading / Boot Funnel** in any Unity game.
2. Wiring monetization touchpoints in UI/Gameplay (`ReviveView`, `ResultView` x2/x3 claim, Booster refills, `ShopView`, `RemoveAds` pack, `StarterPack`).
3. Creating compile-safe monetization & analytics wrappers in a brand-new Unity project before third-party `.unitypackage` SDKs (`Firebase`, `GoogleMobileAds`, `Gley`) are imported.

---

## 2. Canonical Architecture & Component Roles (Based on `arrowpuzzle`)

Place monetization & telemetry components under `<Prefix>GameController` (or dedicated `DontDestroyOnLoad` bootstrap objects initialized from `<Prefix>LoadingView`):

```text
[Prefix]GameController (or Bootstrap Persistent Root)
 ├── [Prefix]InAppManagement : DTNInAppManagement (SKU lookup, GetPrice, InApp purchase flow via Resources/IapSettings.asset)
 ├── DTNAdAssignment / [Prefix]AdManagement (Gley + AdMob Banner, Interstitial, Rewarded, AppOpen + RemoveAds binding)
 │        ├── DTNInternetChecker (Smart connectivity check + Localized No-Internet Popup)
 │        └── LoadingAds Indicator (0.25s pre-interstitial notice overlay)
 └── Firebase & Tracking Suite
          ├── DTNFirebaseInit (Async Dependency Check -> Analytics -> Isolated Crashlytics -> Remote Config)
          ├── FirebaseManagerAsync (64-event Pending Queue before init + D0/Level/Booster Funnel APIs)
          ├── EventTrackerController (Dictionary-to-Firebase Parameter bridge)
          └── AdModFirebaseLogRevenue (Gley/AdMob OnPaid ILRD -> Firebase ad_impression; disable if Console-linked)
```

> **Compile-Safe Preprocessor Guard Rule (`Zero Compile Error Before SDK Import`):**
> - Before writing raw `using Firebase...;`, `using Gley.MobileAds;`, or `using GoogleMobileAds...;`, **inspect `Assets/`** (`Assets/Firebase`, `Assets/Gley`, `Assets/GoogleMobileAds`) or `Packages/manifest.json` to check if the SDKs are already imported.
> - If an SDK is **NOT yet imported**, wrap SDK-dependent code inside `#if FIREBASE_INSTALLED` / `#if GLEY_ADS` (or `#if GOOGLE_MOBILE_ADS`) and provide clean Editor/No-SDK fallbacks (`onComplete?.Invoke()` for Interstitial/Rewarded in Editor, `Debug.Log` for analytics) so the project compiles with **0 errors** immediately and activates seamlessly once the `.unitypackage` is imported.

---

## 3. Standard Boot & Loading Flow (`<Prefix>LoadingView : DTNView`)

Follow the non-blocking, fault-tolerant boot sequence from `TAPLoadingView`:

1. **Wrap every SDK init in `SafeRun(stage, action)` (`try/catch`):**
   - Never allow an offline state, missing `google-services.json`, or SDK exception to freeze the loading bar! Log `FirebaseManagerAsync.TrackBootInitError(stage, ex.GetType().Name)` and continue.
2. **Staged Progress Sequence:**
   - `0% -> 25%`: `DTNFirebaseInit.Instance?.Init()` (`TrackBootLoadingStart()` at `0%`)
   - `25% -> 50%`: `DTNAdAssignment.Instance?.Init()` (Gley + AdMob + UMP Consent)
   - `50% -> 90%`: `<Prefix>GameController.Instance?.Init()` (Prewarm pools, load level/save data)
   - `90% -> 100%`: Complete & route entry:
     - **First Launch (`HighestLevel <= 1` and `!HasCompletedFirstLaunchDirectPlay`):** Fast load (`~1.4s`) $\rightarrow$ **Enter Level 1 Gameplay directly (`direct_play_lv1`)** to maximize D0 retention!
     - **Returning Launch (`HighestLevel >= 2`):** Normal load (`~1.8s`) $\rightarrow$ **Enter `<Prefix>MenuView` / `HomeView` (`home_menu`)**.
   - Fire `FirebaseManagerAsync.TrackBootLoadingComplete(isFirstLaunchDirectPlay)`.

---

## 4. Mandatory Ads Rules & AdMob Policy Safeguards (`DTNAdAssignment`)

1. **6 Safety Gates Before Showing Interstitial (`ShowLoadingInterstitialAds(string where, Action onComplete)`):**
   - Check all 6 conditions:
     1. `!HasRemovedAds()` (checks `DTNLiveData<bool> RemoveAds`)
     2. `currentHighestLevel >= levelShowAds` (Tutorial grace period, default `levelShowAds = 10`, Remote Config tunable)
     3. `!IsAnyFullscreenOverlayActive()`
     4. `CanShowFullscreenByInterval()` (`(DateTime.UtcNow - lastTimeShowInterUtc).TotalSeconds >= adInterval`, default `20–30s`, guarded against forward clock skew)
     5. `API.IsInitialized()`
     6. `API.IsInterstitialAvailable()`
   - If ANY check fails $\rightarrow$ **immediately invoke `onComplete?.Invoke()` and return** (never hang game transitions!).
   - If all pass $\rightarrow$ show `obj_LoadingAds` for `0.25s` (`WaitForSecondsRealtime`) to prevent accidental tap-through violations, then call `API.ShowInterstitial(...)`, record `ad_interstitial_show` (`where`), update `lastTimeShowInterUtc` (saved in ISO-8601 UTC `"O"`), and invoke `onComplete`.
2. **Rewarded Video Rules (`ShowRewardedVideo(Action onComplete, Action onFail, string where)`):**
   - If `HasRemovedAds()` is true (or in `#if UNITY_EDITOR` when SDK is uninitialized), grant `onComplete?.Invoke()` cleanly.
   - Check `DTNInternetChecker.Instance.IsHasInternet()` first — if offline, show localized `NoInternetPopup`, call `onFail?.Invoke()`, and log `ad_reward_show_fail` (`reason = "no_internet"`).
   - If ad is not yet ready, trigger `RequestRewardedReloadIfNeeded()` and poll for up to `2.5s` (`obj_LoadingAds` active) before failing gracefully.
   - **STRICT ADMOB POLICY:** **NEVER** show an Interstitial Ad unit as a fallback to grant a Rewarded reward!
   - Track `ad_reward_show_success`, `ad_reward_completed`, `ad_reward_skipped`, and `ad_reward_show_fail` (`where`, `reason`, `level_id`).
3. **App Open Ad & Watchdog Safeguards:**
   - Only show App Open Ad on `AppState.Foreground` when: `!HasRemovedAds()`, `level >= levelShowAds`, genuine background time $\ge 3.0\text{s}$, and `Time.realtimeSinceStartup >= _suppressAppOpenUntilRealtime`.
   - Whenever an Interstitial, Rewarded Ad, IAP dialog, or native permission/Wi-Fi overlay opens/closes, set `_suppressAppOpenUntilRealtime = Time.realtimeSinceStartup + 6.0f` so closing an ad or store dialog **NEVER** triggers a stacked App Open Ad!
   - Include a `90s` realtime watchdog resetting `_isShowingFullscreenAd` in case a native SDK fails to fire its close callback.
4. **Adaptive Banner & `RemoveAds` Reactive Binding:**
   - Bind `RemoveAds` (`DTNLiveData<bool>`) using a named method (`BindingRemoveAds`): when `true`, immediately call `API.RemoveAds(true)` and `HideBanner()` + stop retry coroutines.
   - Auto-retry failed banner loads with exponential backoff (`12s` up to `60s`) and auto-recover on `DTNInternetChecker.OnHasInternet`.
5. **Smart `DTNInternetChecker`:**
   - Auto-polling popup only activates from `minLevelForAutoCheck = 11` (after ad-free tutorial levels), with a `15s` cooldown after user dismisses (`X`), while checking on **all levels** whenever a Rewarded Ad button is tapped.

---

## 5. In-App Purchases (`DTNInAppManagement` + `Resources/IapSettings.asset`)

1. Always use the canonical `DTNInAppManagement` (`Assets/ThirdPartities/DTN/Scripts/Help/DTNInAppManagement.cs`) backed by `IAPSetting` (`Resources/IapSettings.asset`).
2. Standard SKU slots: `keyRemoveAds`, `keyStarterPack`, and `keysCoinPacks[]` (resolved per platform `AndroidId` / `IosId` / `DefaultId`).
3. UI Price Display: Always populate price labels dynamically via `DTNInAppManagement.Instance.GetPrice(skuKey)` (which queries live Store price and falls back cleanly to default USD strings when offline/Editor) rendered on `TextMeshProUGUI` (with ASCII Page-0 pre-populated so `$4.99` causes 0 SubMesh splits).
4. Purchase Execution: Call `DTNInAppManagement.Instance.InApp(skuKey, (bool success) => { ... })`. Notify `DTNAdAssignment.Instance?.NotifyExternalOverlayOpened("iap")` / `Closed("iap")` around store dialogs so App Open Ads stay suppressed! When `RemoveAds` is purchased, set `DataConfig.RemoveAds.Set(true, true)` and `DTNAdAssignment.Instance.RemoveAdsAssignment.Set(true, true)`.

---

## 6. Firebase Init, Remote Config, Crashlytics & Event Tracking

1. **`DTNFirebaseInit`:**
   - Call `FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(...)` once.
   - As soon as `DependencyStatus.Available` is confirmed:
     1. Enable `FirebaseAnalytics.SetAnalyticsCollectionEnabled(true)`, mark `isAnalyticsReady = true`, and call `FirebaseManagerAsync.FlushPendingEvents()` **immediately** (do NOT wait for Remote Config!).
     2. Initialize `Crashlytics` inside its own `try/catch` (`ReportUncaughtExceptionsAsFatal = true`).
     3. Set defaults and fetch **Remote Config** (`<game_prefix>_ad_interval`, `<game_prefix>_level_show_ads`, `<game_prefix>_is_review_mode`), applying fetched values to `DTNAdAssignment`.
2. **Async Event Queue (`FirebaseManagerAsync` & `EventTrackerController`):**
   - Maintain a bounded static queue (`Queue<PendingAnalyticsEvent>`, max `64`) for events logged before `IsAnalyticsReady()` becomes true, flushing them automatically on Main Thread.
   - Standard Core Telemetry Events:
     - **D0 Boot & First-5-Levels Onboarding:** `d0_loading_start`, `d0_loading_complete` (`load_ms`, `entry_route`), `d0_boot_init_error` (`stage`, `error_type`), `d0_board_ready` (`level_id`, `boot_to_board_ms`), `d0_first_tap` (`level_id`, `board_to_tap_ms`).
     - **Level Funnel:** `level_start` (`level_name`, `level`, `level_id`, `difficulty`, `attempt`), `level_win` (`stars`, `time_sec` — with duplicate-call guard), `level_fail` (`fail_reason`, `time_sec`), `level_revive` (`fail_reason`), `level_quit` (`time_sec`), plus User Property `highest_level`.
     - **Boosters & Ads:** `booster_used` (`booster_type`, `level_id`), `ad_mediation_init_success`, `ad_interstitial_show`, `ad_reward_show_success`, `ad_reward_completed`, `ad_reward_show_fail`, `ad_app_open_show`.
3. **Paid Ad Revenue ILRD (`AdModFirebaseLogRevenue`):**
   - Subscribe to `Gley.MobileAds.Events.OnBannerPaid / OnInterstitialPaid / OnRewardedVideoPaid / OnAppOpenPaid` and log `ad_impression` with `value = adValue.Value / 1_000_000.0` and `currency = adValue.CurrencyCode`.
   - **Important:** If AdMob $\leftrightarrow$ Firebase native integration is already linked in AdMob Console, disable `AdModFirebaseLogRevenue` to prevent double-counting `ad_impression` revenue.
