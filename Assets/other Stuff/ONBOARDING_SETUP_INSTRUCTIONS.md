# Onboarding First-Time Launch Setup

## Overview
The game now shows the Onboarding scene only on the first launch. After completing onboarding once, users will go straight to the MainMenu on subsequent launches.

## How It Works

### 1. **GameInitializer.cs** (New Script)
- Place this script on any GameObject in the **Onboarding scene**
- It checks if onboarding has been completed before
- If YES: Immediately redirects to MainMenu
- If NO: Lets the onboarding play normally

### 2. **OnboardingManager.cs** (Modified)
- Now saves a flag when the user completes onboarding (step 3)
- Uses PlayerPrefs to persist the "onboarding completed" status

### 3. **PlayerPrefs Key**
- Key: `"OnboardingCompleted"`
- Value: `1` = completed, `0` or not set = not completed
- This persists across app launches

## Setup Instructions

### Step 1: Add GameInitializer to Onboarding Scene
1. Open the **Onboarding** scene in Unity
2. Create an empty GameObject (or use an existing one)
3. Name it something like "GameInitializer" or "_GameManager"
4. Add the `GameInitializer.cs` component to it
5. In the Inspector, verify:
   - **Main Menu Scene Name**: "MainMenu" (or whatever your main menu scene is called)
   - **Auto Redirect If Completed**: ✓ Checked (this enables the skip feature)

### Step 2: Make Sure Onboarding is the First Scene
1. Go to **File > Build Settings**
2. Make sure **Onboarding** is at index 0 (first scene in the list)
3. **MainMenu** should be at index 1
4. Other game scenes can follow

Example Build Settings order:
```
[0] Onboarding
[1] MainMenu
[2] EndlessRunner
[3] (other game scenes)
```

### Step 3: Test It
1. **First Launch Test**:
   - Build and run the game
   - You should see the full onboarding sequence
   - Complete all 3 steps
   - You'll arrive at MainMenu

2. **Second Launch Test**:
   - Close and reopen the game
   - You should skip onboarding and go straight to MainMenu
   - ✅ SUCCESS!

## Testing & Debugging

### Reset Onboarding (See it again)
If you want to test the onboarding again:

**Method 1: From Unity Inspector**
1. Select the GameObject with `GameInitializer` component
2. In the Inspector, find the component
3. Click the three dots (⋮) menu
4. Select "Reset Onboarding (Test Mode)"
5. Restart the game

**Method 2: From Code**
```csharp
GameInitializer.ResetOnboardingForTesting();
// or
OnboardingManager.ResetOnboarding();
```

**Method 3: Manually**
```csharp
PlayerPrefs.DeleteKey("OnboardingCompleted");
PlayerPrefs.Save();
```

### Force Complete Onboarding (Skip it)
If you want to skip onboarding during testing:

**Method 1: From Unity Inspector**
1. Select the GameObject with `GameInitializer` component
2. Click "Mark Onboarding Complete (Test Mode)"
3. Restart the game

**Method 2: From Code**
```csharp
PlayerPrefs.SetInt("OnboardingCompleted", 1);
PlayerPrefs.Save();
```

### Check Current Status
```csharp
bool hasSeenOnboarding = GameInitializer.IsOnboardingCompleted();
Debug.Log("Has user completed onboarding? " + hasSeenOnboarding);
```

## Troubleshooting

### Issue: Onboarding shows every time
- Check that `GameInitializer` is attached to a GameObject in the Onboarding scene
- Check that "Auto Redirect If Completed" is checked
- Verify PlayerPrefs is working:
  ```csharp
  Debug.Log(PlayerPrefs.GetInt("OnboardingCompleted", 0));
  ```
- Make sure you're completing all 3 steps of onboarding

### Issue: Can never see onboarding
- Check that "Auto Redirect If Completed" is unchecked (temporarily)
- Or call `GameInitializer.ResetOnboardingForTesting()`
- Or delete PlayerPrefs manually

### Issue: Build doesn't work
- Verify Onboarding scene is in Build Settings
- Verify MainMenu scene is in Build Settings
- Check scene names match exactly (case-sensitive)

## Platform Differences

### Android/iOS
- PlayerPrefs persists until the app is uninstalled
- Clearing app data will reset onboarding

### Editor
- PlayerPrefs persists between play sessions
- Use Context Menu to reset for testing

### WebGL
- PlayerPrefs saved to browser localStorage
- Clearing browser data resets onboarding

## Notes
- The onboarding flag is saved when the user clicks "Continue" on step 3
- If the user force-quits during onboarding, they'll see it again next time
- This is intentional - we only mark it complete when they fully finish
