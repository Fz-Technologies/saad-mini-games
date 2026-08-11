# VIP Subscription System - Integration Guide

## ✅ What's Already Complete

### Core Scripts Created:
1. **SubscriptionManager.cs** - Manages subscription state
2. **PurchaseManager.cs** - Handles IAP purchases
3. **PremiumGameLocker.cs** - Locks premium games
4. **RemoveAdsButton.cs** - Shows/hides remove ads buttons
5. **VIPPanelManager.cs** - Manages VIP subscription panel
6. **AdManager.cs** - Updated to respect VIP status

---

## 📋 Manual Integration Steps

### Step 1: Add Manager GameObjects to MainMenu Scene

In MainMenu scene, create these GameObjects (if not already present):

1. **SubscriptionManager GameObject**
   - Add Component: `SubscriptionManager`
   - Enable `debugMode` for testing
   - This will persist across scenes (DontDestroyOnLoad)

2. **PurchaseManager GameObject**  
   - Add Component: `PurchaseManager`
   - Enable `debugMode` for testing
   - This will persist across scenes (DontDestroyOnLoad)

3. **VIPPanelManager** (should already exist)
   - Verify Component: `VIPPanelManager`
   - Assign all UI references:
     - vipPanel (GameObject)
     - subscribeButton (Button)
     - restoreButton (Button - iOS only)
     - closeButton (Button)
     - priceText (TextMeshProUGUI)
     - statusText (TextMeshProUGUI)

---

### Step 2: Configure Premium Game Cards in MainMenu

Add `PremiumGameLocker` component to these game icons:

#### Premium Games (Require VIP):

1. **Ship BattleIcon** (`Canvas/ScrollView/Content/Ship BattleIcon`)
   - Add Component: `PremiumGameLocker`
   - Set `isPremiumGame` = true
   - Set `sceneName` = "Assets/MiniGames/3 survivor games/Scenes of 3 games/Ship Survivor.io.unity"
   - Assign `lockIconOverlay` (create a lock icon GameObject as child)
   - Assign `vipBadge` (create a VIP badge GameObject as child)

2. **Survivor IOIcon** (`Canvas/ScrollView/Content/Survivor IOIcon`)
   - Add Component: `PremiumGameLocker`
   - Set `isPremiumGame` = true
   - Set `sceneName` = "Assets/MiniGames/3 survivor games/Scenes of 3 games/survivor.io.unity"
   - Assign `lockIconOverlay`
   - Assign `vipBadge`

3. **Dragon FlyIcon / Ball ShooterIcon** (`Canvas/ScrollView/Content/Ball ShooterIcon` OR `Dragon FlyIcon`)
   - Add Component: `PremiumGameLocker`
   - Set `isPremiumGame` = true
   - Set `sceneName` = "Off the balls"
   - Assign `lockIconOverlay`
   - Assign `vipBadge`

4. **Grappling Game Icon** (Find the one with sceneName "GrapplingGame")
   - Add Component: `PremiumGameLocker`
   - Set `isPremiumGame` = true
   - Set `sceneName` = "GrapplingGame"
   - Assign `lockIconOverlay`
   - Assign `vipBadge`

#### Free Games (Keep as is):

- Word FindIcon 2 (Word Connect) - No changes needed
- Brick BreakerIcon - No changes needed
- Tank BattleIcon - No changes needed
- ChessIcon - No changes needed
- Hammer BangIcon (Endless Runner) - No changes needed

---

### Step 3: Add RemoveAdsButton Component to All Games

**YOU WILL DO THIS MANUALLY**

For each game scene, find all "remove ads" buttons and add `RemoveAdsButton` component:

#### Scenes with Remove Ads Buttons:

1. **BrickBreaker.unity** ✅ DONE
   - `Canvas/WaveCompletePanel/remove ads` ✅
   - `Canvas/GameOverPanel/remove ads` ✅

2. **EndlessRunner.unity**
   - `Canvas/GameOverUI/remove ads`

3. **WordConnectGame.unity**
   - 2x "remove ads" buttons (likely level complete + game over)

4. **GrapplingGame.unity**
   - `remove ads` button in game over panel

5. **survivor.io.unity**
   - `remove ads` button in game over panel

6. **Ship Survivor.io.unity**
   - `remove ads` button in game over panel

7. **Tank Survivor.io.unity**
   - `remove ads` button in game over panel

8. **Off the balls.unity**
   - `remove ads` button in game over panel

#### For Each Button:
1. Select the "remove ads" GameObject
2. Add Component → `RemoveAdsButton`
3. Set `hideForVIP` = true (button will be invisible for VIP users)
4. Save the scene

---

### Step 4: Testing Workflow

#### Test Non-Subscriber Flow:

1. **Start Game**
   - Select SubscriptionManager in hierarchy
   - Right-click → "Deactivate Subscription (Debug)"

2. **Test Premium Game Lock**
   - Click on Ship Battle icon
   - VIP panel should appear ✓
   - Click on Survivor.io icon
   - VIP panel should appear ✓

3. **Test Free Games**
   - Click on Brick Breaker
   - Game should load normally ✓
   - Click on Word Connect
   - Game should load normally ✓

4. **Test Remove Ads Buttons**
   - Play any game until game over
   - "Remove Ads" button should be visible ✓
   - Click "Remove Ads"
   - VIP panel should appear ✓

5. **Test Ads**
   - Return to main menu
   - Ad should show ✓

#### Test VIP Subscriber Flow:

1. **Activate Subscription**
   - Select SubscriptionManager in hierarchy
   - Right-click → "Activate Subscription (Debug)"

2. **Test Premium Game Access**
   - Click on Ship Battle icon
   - Game should load (no VIP panel) ✓
   - Click on Survivor.io icon
   - Game should load (no VIP panel) ✓

3. **Test Remove Ads Buttons**
   - Play any game until game over
   - "Remove Ads" button should be INVISIBLE ✓

4. **Test Ads**
   - Return to main menu
   - NO ad should show ✓
   - Play multiple games
   - NO ads anywhere ✓

---

## 🎯 Quick Testing Checklist

### Non-Subscriber (Default State):
- [ ] Can access free games (Brick Breaker, Word Connect, Tank Survivor, Chess, Endless Runner)
- [ ] CANNOT access premium games (VIP panel blocks them)
- [ ] Sees "Remove Ads" buttons in all games
- [ ] Clicking "Remove Ads" shows VIP panel
- [ ] Sees ads when returning to main menu

### VIP Subscriber:
- [ ] Can access ALL games (free + premium)
- [ ] Does NOT see "Remove Ads" buttons
- [ ] Does NOT see any ads
- [ ] Does NOT see VIP panel during gameplay

### Purchase Flow:
- [ ] VIP panel shows subscription price
- [ ] "Subscribe" button triggers purchase (or debug activation)
- [ ] Successful purchase unlocks all features immediately
- [ ] Purchase state persists after app restart

---

## 🔧 Debug Commands

### SubscriptionManager Context Menu:
- **Activate Subscription (Debug)** - Simulate VIP purchase
- **Deactivate Subscription (Debug)** - Revert to non-subscriber
- **Clear Subscription Data (Debug)** - Reset all subscription data
- **Check Subscription Status** - Log current status

### PurchaseManager Context Menu:
- **Test Purchase (Debug)** - Simulate successful purchase
- **Get Subscription Price** - Log current price from IAP

### PremiumGameLocker Context Menu (on each game card):
- **Test Locked Click** - Simulate non-subscriber click
- **Test Unlocked Click** - Simulate VIP subscriber click
- **Toggle Premium Status** - Switch between premium/free

### RemoveAdsButton Context Menu (on each button):
- **Test as Non-Subscriber** - Show button
- **Test as Subscriber** - Hide button
- **Simulate Button Click** - Test VIP panel appearance

---

## 📝 Game Icon to Scene Name Mapping

| Icon Name | Scene Name | Premium? |
|-----------|------------|----------|
| Ship BattleIcon | Assets/MiniGames/3 survivor games/Scenes of 3 games/Ship Survivor.io.unity | ✅ YES |
| Survivor IOIcon | Assets/MiniGames/3 survivor games/Scenes of 3 games/survivor.io.unity | ✅ YES |
| Ball ShooterIcon / Dragon FlyIcon | Off the balls | ✅ YES |
| [Grappling Icon] | GrapplingGame | ✅ YES |
| Word FindIcon 2 | Assets/MiniGames/WordConnectGame/Scenes/WordConnectGame.unity | ❌ Free |
| Brick BreakerIcon | BrickBreaker | ❌ Free |
| Tank BattleIcon | Assets/MiniGames/3 survivor games/Scenes of 3 games/Tank Survivor.io.unity | ❌ Free |
| ChessIcon | Assets/MiniGames/Chess Game/Scene chess/ChessGame.unity | ❌ Free |
| Hammer BangIcon | EndlessRunner | ❌ Free |

---

## ⚠️ Common Issues & Solutions

### Issue: VIP panel doesn't show when clicking locked game
**Solution:** Make sure VIPPanelManager exists in MainMenu scene and is properly referenced

### Issue: Remove Ads button still visible for VIP users
**Solution:** Verify RemoveAdsButton component is attached and SubscriptionManager.IsSubscribed() returns true

### Issue: Ads still showing for VIP users
**Solution:** Check AdManager.ShouldShowAds() method and verify SubscriptionManager is initialized

### Issue: Premium game unlocks before purchase
**Solution:** Verify PremiumGameLocker.isPremiumGame is set to true

### Issue: Subscription doesn't persist after restart
**Solution:** Check PlayerPrefs are being saved correctly in SubscriptionManager

---

## 🚀 Next Steps After Manual Integration

1. Test all flows thoroughly
2. Replace test IAP IDs with real product IDs
3. Add real subscription pricing
4. Add receipt validation (optional but recommended)
5. Add analytics tracking (optional)
6. Build and test on real devices
7. Submit to app stores!

---

## 📞 Support

If you encounter any issues:
1. Check Unity Console for error messages
2. Use debug context menu commands
3. Verify all components are properly assigned
4. Check that SubscriptionManager and PurchaseManager are in the scene

---

**Status:** Core system complete, manual scene integration required ✅
