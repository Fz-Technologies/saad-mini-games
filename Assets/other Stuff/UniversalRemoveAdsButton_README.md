# Universal Remove Ads Button - Implementation Guide

## Overview

`UniversalRemoveAdsButton.cs` is a single script that handles "Remove Ads" buttons across all 17 games. When clicked, it **directly initiates the subscription purchase process** instead of showing the VIP panel.

## Features

✅ **Direct Purchase** - Clicking the button starts the subscription purchase immediately (no VIP panel)
✅ **Auto-Hide for VIP Users** - Button automatically disappears for subscribed users
✅ **Instant Disappear on Purchase** - Button vanishes immediately after successful purchase
✅ **Universal** - Works across all 17 games with the same code
✅ **No Ads for VIP** - Existing ad blocking logic remains unchanged
✅ **Purchase Feedback** - Handles success and failure states
✅ **Prevent Double-Click** - Prevents multiple purchase attempts

## How to Use

### Step 1: Add Component to Remove Ads Buttons

For each "Remove Ads" button in your 17 games:

1. Select the Remove Ads button GameObject in the scene
2. Remove the old `RemoveAdsButton` component (if present)
3. Click "Add Component" in Inspector
4. Search for `UniversalRemoveAdsButton`
5. Add it to the button

### Step 2: Configure Settings (Optional)

In the Inspector for `UniversalRemoveAdsButton`:

- **Hide For VIP**: (default = true)
  - `true` = Button becomes completely invisible for VIP users
  - `false` = Button is just disabled (grayed out) for VIP users

### Step 3: Test

The component includes context menu options for testing:
- Right-click component in Inspector
- Select "Test as Non-Subscriber" to show button
- Select "Test as Subscriber" to hide button
- Select "Simulate Button Click" to test purchase flow

## How It Works

### For Non-VIP Users:

```
User clicks "Remove Ads" button
↓
UniversalRemoveAdsButton.OnRemoveAdsClicked()
↓
Calls PurchaseManager.Instance.BuyVIP()
↓
Purchase dialog appears (Apple/Google)
↓
User completes purchase
↓
OnPurchaseSuccess() fires
↓
Button instantly disappears
↓
No more ads!
```

### For VIP Users:

```
Scene loads
↓
UniversalRemoveAdsButton.Start()
↓
Checks SubscriptionManager.IsSubscribed()
↓
User is VIP → Button automatically hidden
```

## Integration Points

The script integrates with existing systems:

1. **SubscriptionManager** - Checks if user is subscribed
   - Listens to `OnSubscriptionChanged` event
   - Auto-updates button visibility

2. **PurchaseManager** - Handles purchase process
   - Calls `BuyVIP()` to initiate purchase
   - Listens to `OnPurchaseSuccess` and `OnPurchaseFailure` events

3. **AdManager** - No changes needed
   - Existing ad blocking logic remains unchanged
   - VIP users already don't see ads

## Differences from Old RemoveAdsButton

| Feature | Old RemoveAdsButton | UniversalRemoveAdsButton |
|---------|---------------------|--------------------------|
| Button click action | Returns to MainMenu → Shows VIP panel | Directly starts purchase process |
| Purchase flow | Navigate to MainMenu → VIP panel → Purchase | Instant purchase dialog |
| User experience | 2 steps (navigate + purchase) | 1 step (purchase) |
| Scene dependency | Requires MainMenu scene | Works in any scene |
| Code reuse | Need to modify per game | Universal script for all games |

## Games Checklist

Use this checklist to track which games have been updated:

- [ ] Basketball Flap
- [ ] Tower Game
- [ ] Bull Jump
- [ ] ColorFill 1
- [ ] ColorFill 2
- [ ] Number Connect
- [ ] Number Merge
- [ ] Test Tube Color
- [ ] Find It
- [ ] Ship Battle
- [ ] Brick Breaker
- [ ] Word Find
- [ ] Ball Shooter
- [ ] Hammer Bang
- [ ] Dragon Fly
- [ ] Tank Battle
- [ ] Chess
- [ ] Survivor IO
- [ ] Grappling Game
- [ ] Endless Runner
- [ ] Off the Balls

## Troubleshooting

### Button doesn't hide for VIP users
- Check that `SubscriptionManager.Instance` exists in scene
- Verify subscription status with `SubscriptionManager.Instance.IsSubscribed()`
- Check console for "[UniversalRemoveAdsButton]" logs

### Purchase doesn't start
- Verify `PurchaseManager.Instance` exists in scene
- Check Unity IAP is properly configured
- Look for error logs in console

### Button reappears after hiding
- Make sure `hideForVIP` is set to `true`
- Check if there are multiple RemoveAdsButton scripts on same GameObject
- Verify no other script is re-enabling the button

## Debug Context Menu Options

Right-click the component in Inspector to access:

1. **Test as Non-Subscriber** - Shows button (deactivates subscription)
2. **Test as Subscriber** - Hides button (activates subscription)
3. **Simulate Button Click** - Triggers purchase flow
4. **Simulate Purchase Success** - Tests successful purchase behavior
5. **Simulate Purchase Failure** - Tests failed purchase behavior

## Code Location

- Script: `Assets/other Stuff/UniversalRemoveAdsButton.cs`
- This guide: `Assets/other Stuff/UniversalRemoveAdsButton_README.md`

## Notes

- The script is marked with `[RequireComponent(typeof(Button))]` so it automatically ensures a Button component exists
- The old `RemoveAdsButton.cs` is still available if needed for backward compatibility
- No changes needed to `SubscriptionManager`, `PurchaseManager`, or `AdManager`
- Purchase success immediately triggers button to disappear (no manual refresh needed)
