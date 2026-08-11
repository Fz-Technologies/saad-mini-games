# Ad Integration - Quick Start Guide

## ✅ What's Done

Google Mobile Ads have been integrated into **ALL 7 mini-games**:
1. Word Connect
2. Brick Breaker  
3. Endless Runner
4. Ship Battle
5. Chess Game
6. Grappling Game
7. 3 Survivor Games

Ads show when users press **Retry** (after game over) or **Next** (after level complete).

---

## 🎯 How to Test (3 Steps)

### Step 1: Verify AdManager Exists
1. Open **MainMenu** scene
2. Find **AdManager** GameObject in hierarchy
3. It should have `AdManager.cs` component attached
4. ✅ If it exists, you're good!

### Step 2: Build & Play
1. Build to your device or emulator
2. Play any mini-game until **Game Over** or **Level Complete**
3. Press **Retry** or **Next**
4. **Test ad should appear!**

### Step 3: Check Debug Logs (Unity Console)
Look for these messages:
```
[AdManager] Google Mobile Ads SDK initialized
[AdManager] Interstitial ad loaded successfully
[AdManager] Showing interstitial ad (Attempt #1)
[AdManager] Interstitial ad closed by user
```

---

## 🚀 Production Setup (When Ready to Publish)

### Replace Test Ad IDs with Real Ones

1. **Get Your Ad Unit IDs** from AdMob Dashboard:
   - Go to https://apps.admob.com
   - Create App → Create Ad Unit → Select "Interstitial"
   - Copy the Ad Unit ID

2. **Update AdManager.cs**:
   ```csharp
   // Find this in Assets/AdManager.cs (lines 8-14)
   #if UNITY_ANDROID
       private string interstitialAdUnitId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY"; // Your Android ID
   #elif UNITY_IOS
       private string interstitialAdUnitId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY"; // Your iOS ID
   #endif
   ```

3. **Replace the test IDs** with your real Ad Unit IDs

4. **Done!** Build and publish your app

---

## ⚙️ Settings (Optional)

### Change Ad Frequency
1. Select `AdManager` GameObject in MainMenu scene
2. Adjust `Ad Cooldown Time` in Inspector
   - **Default**: 30 seconds
   - **Recommended**: 30-60 seconds
   - **Minimum**: 20 seconds (for good UX)

### Disable Debug Logs (For Release)
1. Select `AdManager` GameObject
2. Uncheck `Show Debug Logs`

---

## 🎮 Where Ads Show

| Game | Trigger Points |
|------|----------------|
| **Word Connect** | Level Complete → Next, Game Over → Retry |
| **Brick Breaker** | Wave Complete → Next, Game Over → Retry |
| **Endless Runner** | Game Over → Restart |
| **Ship Battle** | Game Over → Restart |
| **Chess Game** | Game Over → Restart |
| **Grappling Game** | Game Over → Restart |
| **3 Survivor Games** | Game Over → Restart |

---

## 🐛 Troubleshooting

### "Ads not showing!"

**Problem**: Cooldown active
- **Solution**: Wait 30 seconds between attempts

**Problem**: Ad not loaded yet
- **Solution**: Wait a few seconds, try again

**Problem**: No internet
- **Solution**: Connect device to internet

**Problem**: AdManager missing
- **Solution**: Check MainMenu scene has AdManager GameObject

### "I want to test without waiting 30 seconds!"

Reduce the cooldown temporarily:
1. Select AdManager in MainMenu scene
2. Change `Ad Cooldown Time` to `5` (5 seconds)
3. Test faster!
4. **Remember to change back to 30+ before release**

---

## 📊 Monitoring Performance

After publishing with real ads:

1. **Open AdMob Dashboard**: https://apps.admob.com
2. **Check Metrics**:
   - Impressions (how many ads shown)
   - eCPM (earnings per 1000 impressions)
   - Fill rate (how often ads load successfully)
3. **Optimize**:
   - If eCPM is low, try different ad placements
   - If fill rate is low, check app settings in AdMob

---

## ✅ Checklist Before Publishing

- [ ] Test ads work in all 7 games
- [ ] Replace test ad IDs with real production IDs
- [ ] Set cooldown time to 30-60 seconds
- [ ] Disable debug logs (optional)
- [ ] Test on real devices (Android & iOS)
- [ ] Submit app to AdMob for approval
- [ ] Monitor AdMob dashboard after launch

---

## 📝 Quick Reference

**Show an ad:**
```csharp
if (AdManager.Instance != null)
{
    AdManager.Instance.ShowInterstitial();
}
```

**Check if ad is ready:**
```csharp
if (AdManager.Instance != null && AdManager.Instance.IsAdReady())
{
    // Ad is ready and cooldown has passed
}
```

**Force show (bypass cooldown - for testing only):**
```csharp
if (AdManager.Instance != null)
{
    AdManager.Instance.ForceShowInterstitial();
}
```

---

## 🎉 That's It!

Your ad integration is complete and ready to generate revenue. For detailed information, see **AD_INTEGRATION_SUMMARY.md**.

**Current Status**: ✅ Using test ads
**Next Step**: Replace with production ad IDs from AdMob
