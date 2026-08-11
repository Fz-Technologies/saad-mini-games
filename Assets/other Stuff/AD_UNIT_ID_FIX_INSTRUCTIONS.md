# Ad Unit ID Configuration - CRITICAL FIX NEEDED ⚠️

## 🔴 CRITICAL ISSUE FOUND

**Why ads don't work on mobile**: The Android ad unit ID is set to `"unused"` which is not a valid AdMob ad unit ID.

---

## Current Configuration (BROKEN):

```csharp
#if UNITY_ANDROID
    private string interstitialAdUnitId = "unused"; // ❌ INVALID - THIS IS WHY ADS DON'T WORK ON ANDROID
#elif UNITY_IOS
    private string interstitialAdUnitId = "ca-app-pub-2734657973141340/4577875576"; // ⚠️ Verify this is correct
#else
    private string interstitialAdUnitId = "unused"; // Unity Editor (test ads work automatically)
#endif
```

---

## Why This Happens:

### Unity Editor (Working):
- Google Mobile Ads SDK **automatically uses test ads** in the editor
- Even with "unused" ID, test ads are served for development
- This is why you see ads in Unity but not on devices

### Real Android Devices (NOT Working):
- Require a **valid ad unit ID** from Google AdMob console
- "unused" is not recognized by AdMob servers
- Ad requests fail immediately
- No ads are shown

### Real iOS Devices (Maybe Working):
- If the ad unit ID `ca-app-pub-2734657973141340/4577875576` is valid and configured, it should work
- If not configured in AdMob, it will also fail

---

## ✅ SOLUTION: Get Real Ad Unit IDs

### Step 1: Create Ad Units in Google AdMob

1. **Go to AdMob Console**: https://apps.admob.google.com/

2. **Create/Select Android App**:
   - Click "Apps" in sidebar
   - Click "Add App" (if not already created)
   - Enter your app details
   - Note the **Android App ID** (ca-app-pub-XXXXXXXX~YYYYYYYYYY)

3. **Create Interstitial Ad Unit for Android**:
   - Select your Android app
   - Go to "Ad Units" tab
   - Click "Add Ad Unit"
   - Select "Interstitial"
   - Name it: "MainMenu Interstitial" (or any name)
   - Click "Create Ad Unit"
   - **Copy the Ad Unit ID**: `ca-app-pub-XXXXXXXX/XXXXXXXXXX`

4. **Repeat for iOS** (if needed):
   - Create/Select iOS app
   - Create Interstitial Ad Unit
   - Copy the iOS Ad Unit ID

### Step 2: Update AdManager.cs

Replace the ad unit IDs in `AdManager.cs`:

```csharp
#if UNITY_ANDROID
    private string interstitialAdUnitId = "ca-app-pub-XXXXXXXX/XXXXXXXXXX"; // ✅ Your Android Ad Unit ID
#elif UNITY_IOS
    private string interstitialAdUnitId = "ca-app-pub-XXXXXXXX/YYYYYYYYYY"; // ✅ Your iOS Ad Unit ID
#else
    private string interstitialAdUnitId = "unused"; // Unity Editor - test ads work automatically
#endif
```

### Step 3: Update Google Mobile Ads Settings

1. In Unity, go to: **Assets → Google Mobile Ads → Settings**
2. Check "Enable Google AdMob" for Android and iOS
3. Enter your **Android App ID**: `ca-app-pub-XXXXXXXX~YYYYYYYYYY`
4. Enter your **iOS App ID**: `ca-app-pub-XXXXXXXX~ZZZZZZZZZZ`
5. Click "Save"

### Step 4: Update AndroidManifest.xml

Ensure `Assets/Plugins/Android/AndroidManifest.xml` has your App ID:

```xml
<meta-data
    android:name="com.google.android.gms.ads.APPLICATION_ID"
    android:value="ca-app-pub-XXXXXXXX~YYYYYYYYYY"/> <!-- Your Android App ID -->
```

---

## 🧪 Testing with Test Ads (Before Going Live)

If you want to test on real devices before setting up real ad units, use **test ad unit IDs**:

### Google's Test Ad Unit IDs:

```csharp
#if UNITY_ANDROID
    private string interstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712"; // ✅ Android Test Ad
#elif UNITY_IOS
    private string interstitialAdUnitId = "ca-app-pub-3940256099942544/4411468910"; // ✅ iOS Test Ad
#else
    private string interstitialAdUnitId = "unused"; // Unity Editor
#endif
```

**These test IDs will work on real devices** and show "Test Ad" watermark.

---

## 🔍 How to Verify It's Working:

### Method 1: Check Unity Console Logs

Look for these messages when testing on device:

**SUCCESS** ✅:
```
[AdManager] Google Mobile Ads SDK initialized
[AdManager] Loading interstitial ad...
[AdManager] ✅ Interstitial ad loaded successfully
[AdManager] 📺 Showing interstitial ad
```

**FAILURE** ❌:
```
Interstitial ad failed to load: Invalid ad unit ID
```

### Method 2: Build and Test on Real Device

1. Replace "unused" with either:
   - Your real ad unit ID from AdMob, OR
   - Google's test ad unit ID (see above)
2. Build APK/IPA
3. Install on device
4. Play game and return to main menu
5. **Expected**: Ad should appear

### Method 3: Use ADB Logcat (Android)

```bash
adb logcat | grep "Ads"
```

Look for ad request and response logs.

---

## 🎯 Checklist Before Publishing:

- [ ] Created Android app in AdMob console
- [ ] Created iOS app in AdMob console
- [ ] Created Interstitial ad units for both platforms
- [ ] Replaced "unused" with real Android ad unit ID
- [ ] Verified iOS ad unit ID is correct
- [ ] Updated Google Mobile Ads Settings in Unity
- [ ] Updated AndroidManifest.xml with App ID
- [ ] Tested on real Android device - ads work ✅
- [ ] Tested on real iOS device - ads work ✅
- [ ] Removed test ad unit IDs before publishing
- [ ] Enabled "Optimize ad loading" in AdMob console

---

## ⚠️ Common Mistakes to Avoid:

1. **Using App ID instead of Ad Unit ID**: 
   - App ID: `ca-app-pub-XXXXXXXX~YYYYYYYYYY` (ends with ~)
   - Ad Unit ID: `ca-app-pub-XXXXXXXX/ZZZZZZZZZZ` (has /)
   - Use **Ad Unit ID** in AdManager.cs

2. **Not updating AndroidManifest.xml**:
   - Must have App ID (not ad unit ID) in manifest

3. **Testing with wrong build**:
   - Development builds might cache old ad settings
   - Do a clean build when testing ad changes

4. **AdMob account not approved**:
   - New AdMob accounts need app approval before serving real ads
   - Use test ad unit IDs while waiting for approval

---

## 📊 Expected Behavior After Fix:

### Non-VIP Users:
- ✅ Ads load on app start
- ✅ Ads show when returning to main menu
- ✅ Ads respect 30-second cooldown
- ✅ New ad loads after previous ad is closed

### VIP Subscribers:
- ✅ No ads load at all (saves bandwidth)
- ✅ No ad requests sent to AdMob
- ✅ Instant transitions without ad delays

---

## 🎊 Summary

**Root Cause**: Android ad unit ID is `"unused"` (invalid)  
**Impact**: Ads fail to load on all Android devices  
**Solution**: Replace with real ad unit ID from AdMob console  
**Test Mode**: Use Google's test ad unit IDs for testing  

**Fix Priority**: 🔥 CRITICAL - No ads = No revenue  

---

**File to Modify**: `Assets/AdManager.cs` (Line 13)  
**What to Change**: Replace `"unused"` with your AdMob ad unit ID  
**Time to Fix**: 5 minutes  
**Time to Test**: 10 minutes  

---

**Next Step**: 
1. Get your ad unit ID from AdMob console
2. Replace "unused" in AdManager.cs
3. Build and test on real device
4. ✅ Ads should work!

