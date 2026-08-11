# Ad Integration: MainMenu Buttons & Hint Button

## Changes Made

### 1. MainMenuButton.cs ✅
**File:** `Assets/MainMenuButton.cs`

**Changes:**
- Added `isLoadingMainMenu` flag to prevent multiple clicks
- Created coroutine `PlayAdThenLoadMainMenu()`
- Shows interstitial ad before loading main menu
- Waits 0.5 seconds for ad to display
- Then loads main menu scene

**Used By:**
- All games that use the standard MainMenuButton component

---

### 2. BackToMenuButton.cs ✅
**File:** `Assets/MiniGames/GrapplingGame/BackToMenuButton.cs`

**Changes:**
- Added `isLoadingMainMenu` flag to prevent multiple clicks
- Created coroutine `PlayAdThenLoadMainMenu()`
- Shows interstitial ad before loading main menu
- Waits 0.5 seconds for ad to display
- Stops all audio sources
- Then loads main menu scene

**Used By:**
- Grappling Game (landscape mode game)

---

### 3. Word Connect Hint Button ✅
**File:** `Assets/MiniGames/WordConnectGame/Scripts/GameManager.cs`

**Method:** `OnHintButtonClicked()`

**Changes:**
- Shows interstitial ad immediately when hint button is clicked
- Then proceeds with hint logic (finding unfound word, highlighting tiles)

**Behavior:**
- User clicks hint button → Ad plays → Hint is shown

---

## How It Works

### Flow for MainMenu Button:
```
User clicks "Main Menu" button
    ↓
Check if already loading (prevent double-click)
    ↓
Reset Time.timeScale to 1
    ↓
Call AdManager.Instance.ShowInterstitialAd()
    ↓
Wait 0.5 seconds (for ad to show)
    ↓
Set screen orientation to Portrait
    ↓
Load "MainMenu" scene
```

### Flow for Hint Button:
```
User clicks "Hint" button
    ↓
Call AdManager.Instance.ShowInterstitialAd()
    ↓
Play hint button sound
    ↓
Find unfound word
    ↓
Show hint animation (highlight tiles)
```

---

## Games Affected

### Using MainMenuButton.cs:
1. ✅ **Brick Breaker** - MainMenu button in game over panel
2. ✅ **Word Connect** - MainMenu button in UI
3. ✅ **Endless Runner** - MainMenu button in game over panel
4. ✅ **Ball Jumper (Off the balls)** - MainMenu button in game over panel
5. ✅ **3 Survivor Games** (survivor.io, Ship Survivor, Tank Survivor) - MainMenu buttons

### Using BackToMenuButton.cs:
6. ✅ **Grappling Game** - MainMenuButton component in GameOverPanel

### With Hint Button:
7. ✅ **Word Connect** - Hint button in game UI

---

## Testing Checklist

### MainMenu Button Test (All Games):
For each game:
1. [ ] Start the game
2. [ ] Play until game over OR find MainMenu button during gameplay
3. [ ] Click "Main Menu" button
4. [ ] **Verify:** Ad appears before returning to main menu
5. [ ] **Verify:** After ad (or if ad skipped), main menu loads correctly
6. [ ] **Verify:** Button doesn't trigger multiple times if clicked rapidly

### Hint Button Test (Word Connect Only):
1. [ ] Start Word Connect game
2. [ ] Find the hint button (usually top-right or bottom of screen)
3. [ ] Click hint button
4. [ ] **Verify:** Ad plays immediately
5. [ ] **Verify:** After ad, hint is shown (word tiles highlighted)
6. [ ] **Verify:** Game continues normally after hint

---

## Ad Configuration Notes

### Ad Manager Setup Required:
- AdManager singleton must be initialized and active
- Interstitial ads must be loaded and ready
- If ads are not ready, the games will still load normally (fail-safe)

### Ad Timing:
- **MainMenu buttons:** 0.5 second wait after ad request
- **Hint button:** Immediate ad request, then continues with hint logic

### User Experience:
- Ad shows before expensive operations (scene loading, hint reveal)
- User gets value (return to menu, hint) after engaging with ad
- Natural placement that doesn't disrupt gameplay flow

---

## Implementation Complete ✅

**Date:** 2026-06-05

**Status:**
- ✅ MainMenu buttons across all games show ads
- ✅ Word Connect hint button shows ads
- ✅ Fail-safe handling if AdManager not available
- ✅ Protection against rapid clicking

**Files Modified:**
1. `Assets/MainMenuButton.cs`
2. `Assets/MiniGames/GrapplingGame/BackToMenuButton.cs`
3. `Assets/MiniGames/WordConnectGame/Scripts/GameManager.cs`
