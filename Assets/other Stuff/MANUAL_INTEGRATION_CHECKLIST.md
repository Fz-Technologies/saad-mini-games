# VIP Subscription System - Manual Integration Checklist

## 📋 Step-by-Step Integration (30 minutes)

---

## PART 1: MainMenu Scene Setup (10 minutes)

### □ Step 1.1: Add SubscriptionManager
1. Open `MainMenu.unity`
2. Create Empty GameObject → Name: "SubscriptionManager"
3. Add Component → `SubscriptionManager`
4. In Inspector:
   - ✓ Check "Debug Mode" (for testing)
   - ✓ Check "Debug Force Subscribed" (optional, for quick VIP testing)
5. This GameObject will persist across scenes automatically

### □ Step 1.2: Add PurchaseManager (if not exists)
1. Check if "PurchaseManager" or "IAPManager" GameObject exists
2. If NOT exists:
   - Create Empty GameObject → Name: "PurchaseManager"
   - Add Component → `PurchaseManager`
   - In Inspector:
     - ✓ Check "Debug Mode" (for testing)
3. This GameObject will persist across scenes automatically

### □ Step 1.3: Configure VIPPanelManager
1. Find "VIPPanelManager" GameObject (should already exist)
2. In Inspector, assign all references:
   - **VIP Panel** → Drag the VIP panel GameObject
   - **Subscribe Button** → Find and drag the subscribe/purchase button
   - **Restore Button** → Find and drag the restore button
   - **Main Menu Button** → Find and drag the close/maybe later button
   - **Close Button** → Find and drag the X button
   - **Price Text** → Find and drag the TextMeshProUGUI that shows price
   - **Status Text** → Find and drag the TextMeshProUGUI for status messages

---

## PART 2: Premium Game Icons Setup (15 minutes)

### □ Step 2.1: Ship Battle Icon
1. Navigate to: `Canvas/ScrollView/Content/Ship BattleIcon`
2. Select the GameObject
3. Add Component → `PremiumGameLocker`
4. In Inspector:
   - **Is Premium Game** → ✓ Check
   - **Scene Name** → Paste: `Assets/MiniGames/3 survivor games/Scenes of 3 games/Ship Survivor.io.unity`
5. Create Lock Overlay (optional):
   - Right-click Ship BattleIcon → UI → Image
   - Name: "LockOverlay"
   - Add a lock icon sprite
   - Drag to **Lock Icon Overlay** field
6. Create VIP Badge (optional):
   - Right-click Ship BattleIcon → UI → Image
   - Name: "VIPBadge"
   - Add a VIP badge sprite
   - Drag to **VIP Badge** field

### □ Step 2.2: Survivor.io Icon
1. Navigate to: `Canvas/ScrollView/Content/Survivor IOIcon`
2. Select the GameObject
3. Add Component → `PremiumGameLocker`
4. In Inspector:
   - **Is Premium Game** → ✓ Check
   - **Scene Name** → Paste: `Assets/MiniGames/3 survivor games/Scenes of 3 games/survivor.io.unity`
5. Create Lock Overlay + VIP Badge (same as above)

### □ Step 2.3: Dragon Fly / Ball Shooter Icon
1. Navigate to: `Canvas/ScrollView/Content/Ball ShooterIcon` (or `Dragon FlyIcon`)
2. Select the GameObject
3. Add Component → `PremiumGameLocker`
4. In Inspector:
   - **Is Premium Game** → ✓ Check
   - **Scene Name** → Type: `Off the balls`
5. Create Lock Overlay + VIP Badge (same as above)

### □ Step 2.4: Grappling Gun Icon
1. Find the icon with GameCardButton component where sceneName = "GrapplingGame"
   - Look through: `Canvas/ScrollView/Content/[...Icon]` objects
   - Check Inspector → GameCardButton → Scene Name
2. Select that GameObject
3. Add Component → `PremiumGameLocker`
4. In Inspector:
   - **Is Premium Game** → ✓ Check
   - **Scene Name** → Type: `GrapplingGame`
5. Create Lock Overlay + VIP Badge (same as above)

### □ Step 2.5: Save MainMenu Scene
- File → Save (Ctrl/Cmd + S)

---

## PART 3: Add RemoveAdsButton to All Games (15 minutes)

### □ Game 1: BrickBreaker ✅ ALREADY DONE
- ✅ `Canvas/WaveCompletePanel/remove ads`
- ✅ `Canvas/GameOverPanel/remove ads`

### □ Game 2: EndlessRunner
1. Open Scene: `Assets/EndlessRunner.unity`
2. Navigate to: `Canvas/GameOverUI`
3. Find child: `remove ads`
4. Select it
5. Add Component → `RemoveAdsButton`
6. In Inspector:
   - **Hide For VIP** → ✓ Check
7. File → Save

### □ Game 3: WordConnectGame
1. Open Scene: `Assets/WordConnectGame.unity`
2. Search hierarchy for "remove ads" (2 buttons expected)
3. For EACH button found:
   - Select it
   - Add Component → `RemoveAdsButton`
   - **Hide For VIP** → ✓ Check
4. File → Save

### □ Game 4: GrapplingGame
1. Open Scene: `Assets/MiniGames/WordConnectGame/Scenes/GrapplingGame.unity`
2. Search hierarchy for "remove ads"
3. Select it
4. Add Component → `RemoveAdsButton`
5. **Hide For VIP** → ✓ Check
6. File → Save

### □ Game 5: Survivor.io
1. Open Scene: `Assets/MiniGames/3 survivor games/Scenes of 3 games/survivor.io.unity`
2. Search hierarchy for "remove ads"
3. Select it
4. Add Component → `RemoveAdsButton`
5. **Hide For VIP** → ✓ Check
6. File → Save

### □ Game 6: Ship Survivor.io
1. Open Scene: `Assets/MiniGames/3 survivor games/Scenes of 3 games/Ship Survivor.io.unity`
2. Search hierarchy for "remove ads"
3. Select it
4. Add Component → `RemoveAdsButton`
5. **Hide For VIP** → ✓ Check
6. File → Save

### □ Game 7: Tank Survivor.io
1. Open Scene: `Assets/MiniGames/3 survivor games/Scenes of 3 games/Tank Survivor.io.unity`
2. Search hierarchy for "remove ads"
3. Select it
4. Add Component → `RemoveAdsButton`
5. **Hide For VIP** → ✓ Check
6. File → Save

### □ Game 8: Off the balls
1. Open Scene: `Assets/MiniGames/Off the balls/Scene off the balss/Off the balls.unity`
2. Search hierarchy for "remove ads"
3. Select it
4. Add Component → `RemoveAdsButton`
5. **Hide For VIP** → ✓ Check
6. File → Save

---

## PART 4: Testing (10 minutes)

### □ Test 1: Non-Subscriber Flow
1. Open MainMenu scene
2. Select SubscriptionManager in hierarchy
3. Right-click → "Deactivate Subscription (Debug)"
4. Enter Play Mode
5. Click Ship Battle → VIP panel should appear ✓
6. Close panel
7. Click Brick Breaker → Game should load ✓
8. Play until game over
9. Check "Remove Ads" button is visible ✓
10. Click "Remove Ads" → VIP panel should appear ✓

### □ Test 2: VIP Subscriber Flow
1. Stop Play Mode
2. Select SubscriptionManager in hierarchy
3. Right-click → "Activate Subscription (Debug)"
4. Enter Play Mode
5. Click Ship Battle → Game should load (no VIP panel) ✓
6. Play until game over
7. "Remove Ads" button should be INVISIBLE ✓
8. Return to main menu
9. No ad should play ✓

### □ Test 3: Subscription Persistence
1. Select SubscriptionManager → Right-click → "Activate Subscription (Debug)"
2. Enter Play Mode → Exit Play Mode
3. Enter Play Mode again
4. Check subscription is still active ✓

### □ Test 4: All Premium Games
1. Activate subscription (debug)
2. Enter Play Mode
3. Try clicking ALL game icons:
   - Ship Battle ✓
   - Survivor.io ✓
   - Dragon Fly / Ball Shooter ✓
   - Grappling Gun ✓
   - All should load without VIP panel

### □ Test 5: All Free Games
1. Deactivate subscription (debug)
2. Enter Play Mode
3. Try clicking free game icons:
   - Word Connect ✓
   - Brick Breaker ✓
   - Tank Survivor ✓
   - Chess ✓
   - Endless Runner ✓
   - All should load without VIP panel

---

## ✅ Integration Complete Checklist

Mark these when fully tested:

- [ ] SubscriptionManager added to MainMenu
- [ ] PurchaseManager exists and configured
- [ ] VIPPanelManager all references assigned
- [ ] 4 premium games have PremiumGameLocker component
- [ ] Lock overlays created (optional but recommended)
- [ ] VIP badges created (optional but recommended)
- [ ] RemoveAdsButton added to ~10 buttons across 8 games
- [ ] Non-subscriber flow tested ✓
- [ ] VIP subscriber flow tested ✓
- [ ] Subscription persistence tested ✓
- [ ] All premium games locked correctly ✓
- [ ] All free games accessible ✓
- [ ] Ads disabled for VIP users ✓
- [ ] Remove Ads buttons hidden for VIP users ✓

---

## 🎊 You're Done!

If all checkboxes are marked, your VIP subscription system is fully integrated and ready for production!

### Next Steps:
1. Replace test IAP product IDs with real ones
2. Test on real devices
3. Submit to app stores

### Need Help?
- Check `SUBSCRIPTION_INTEGRATION_GUIDE.md` for detailed info
- Check `SUBSCRIPTION_SYSTEM_COMPLETE.md` for system overview
- Use context menu commands for debugging

---

**Estimated Time:** 30-40 minutes total
**Difficulty:** Easy (just adding components and assigning references)
**Status:** Ready to integrate! 🚀
