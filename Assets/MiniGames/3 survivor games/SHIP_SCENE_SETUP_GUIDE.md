# Ship Scene Setup Guide

## What Changed

The Enemy script now uses **inspector-driven setup** instead of code-based sprite loading. This means you can duplicate scenes and swap assets without modifying any code.

## How to Set Up Your Ship Scene

### 1. Enemy Death Sprite (Wrecked Ship)

**In your Ship enemy prefab:**
1. Select the enemy prefab (e.g., `ShipEnemy.prefab`)
2. In the Inspector, find the `Enemy` component
3. Look for the **Death Sprite** field
4. Drag your wrecked ship sprite into this field

**That's it!** When enemies die, they'll show your wrecked ship sprite.

### 2. Gem Sprite (Gold)

**Option A: Create a Ship Gem Prefab (Recommended)**
1. Duplicate `Assets/Prefabs/Tank/TankGem.prefab`
2. Rename it to `ShipGem.prefab`
3. Open the prefab
4. Select the gem GameObject
5. In the `Sprite Renderer` component, change the sprite to your GOLD sprite
6. Save the prefab

**Then in your Ship enemy prefab:**
1. Select your ship enemy prefab
2. Find the `Enemy` component
3. In the **Gem Prefab** field, drag in your new `ShipGem.prefab`

**Option B: Modify Existing Gem**
1. Open `TankGem.prefab`
2. Change the sprite to your GOLD sprite
3. This will affect all scenes using TankGem

## Summary

**For each new scene variant:**
1. Duplicate the scene
2. Create new enemy prefab (or duplicate existing)
3. Assign the death sprite in Inspector
4. Create/assign the gem prefab in Inspector
5. Done! No code changes needed.

## What Was Already Set Up

- TankEnemy prefab → Death Sprite = WRACKED JEEP.png
- Zombie prefab → Death Sprite = zombie die sprite

You can verify this by selecting the prefabs and checking the Enemy component's Death Sprite field.
