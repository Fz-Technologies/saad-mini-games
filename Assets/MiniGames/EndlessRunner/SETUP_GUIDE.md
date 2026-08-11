# ENDLESS RUNNER - COMPLETE SETUP GUIDE

## OVERVIEW
This guide will walk you through setting up the complete 2D endless runner game in Unity.
All scripts have been created. Follow these steps to build the game.

---

## PHASE 1: PROJECT SETTINGS

### 1.1 Configure 2D Settings
1. Go to **Edit > Project Settings > Editor**
2. Set **Default Behavior Mode** to **2D**

### 1.2 Configure Physics 2D Layers
1. Go to **Edit > Project Settings > Tags and Layers**
2. Add these tags:
   - `Player`
   - `Ground`
   - `Obstacle`
   - `Coin`

3. Add these layers:
   - Layer 6: `Ground`
   - Layer 7: `Obstacle`
   - Layer 8: `Coin`

### 1.3 Physics 2D Settings
1. Go to **Edit > Project Settings > Physics 2D**
2. Set Gravity Y to `-20` (or adjust for desired jump feel)

---

## PHASE 2: SCENE SETUP

### 2.1 Camera Setup
1. Select **Main Camera** in Hierarchy
2. Set Position: `(0, 2, -10)`
3. Set **Projection** to **Orthographic**
4. Set **Size** to `5`
5. Set **Background Color** to a sky blue `(135, 206, 235, 255)`

### 2.2 Create Game Manager
1. Create Empty GameObject: **GameObject > Create Empty**
2. Rename to `GameManager`
3. Add Script: `GameManager.cs`
4. Inspector Settings:
   - Score Multiplier: `10`
   - Coin Value: `10`
   - Start Game Speed: `5`
   - Max Game Speed: `15`
   - Speed Increase Rate: `0.5`
   - Start Spawn Rate: `2`
   - Min Spawn Rate: `0.8`
   - Spawn Rate Decrease Speed: `0.05`

### 2.3 Create Audio Manager
1. Create Empty GameObject
2. Rename to `AudioManager`
3. Add Script: `AudioManager.cs`
4. Add Component: **Audio Source** (for music)
5. Add Component: **Audio Source** (for SFX)
6. Assign the Audio Sources in the AudioManager script inspector

---

## PHASE 3: PLAYER SETUP

### 3.1 Create Player GameObject
1. **GameObject > 2D Object > Sprite > Square**
2. Rename to `Player`
3. Position: `(-5, 1, 0)`
4. Scale: `(1, 1, 1)`
5. Set Tag: `Player`
6. Set Layer: `Default`

### 3.2 Add Player Components
1. Add **Rigidbody2D**:
   - Body Type: `Dynamic`
   - Mass: `1`
   - Linear Drag: `0`
   - Angular Drag: `0`
   - Gravity Scale: `3`
   - Collision Detection: `Continuous`
   - Constraints: Freeze Rotation Z ✓

2. **BoxCollider2D** (should already exist):
   - Size: `(0.9, 0.9)`
   - Offset: `(0, 0)`

3. Add Script: `PlayerController.cs`

### 3.3 Create Ground Check
1. Create Empty GameObject as child of Player
2. Rename to `GroundCheck`
3. Position: `(0, -0.5, 0)` (relative to player)

### 3.4 Configure PlayerController
1. Select Player
2. In PlayerController Inspector:
   - Move Speed: `5`
   - Jump Force: `12`
   - Max Jumps: `2`
   - Slide Duration: `0.5`
   - Slide Collider Size: `(1, 0.5)`
   - Slide Collider Offset: `(0, -0.25)`
   - Ground Check: Drag `GroundCheck` object here
   - Ground Check Radius: `0.2`
   - Ground Layer: Select `Ground` layer

---

## PHASE 4: GROUND SETUP

### 4.1 Create Ground Tile Prefab
1. **GameObject > 2D Object > Sprite > Square**
2. Rename to `GroundTile`
3. Scale: `(10, 1, 1)`
4. Set Tag: `Ground`
5. Set Layer: `Ground`
6. Change color to brown/green (via Sprite Renderer)
7. Add **BoxCollider2D**
8. Drag to **Assets/Prefabs** folder to create prefab
9. Delete from scene

### 4.2 Create Ground System
1. Create Empty GameObject
2. Rename to `GroundSystem`
3. Position: `(0, -1, 0)`
4. Add Script: `GroundScroller.cs`

### 4.3 Add Ground Tiles
1. Drag `GroundTile` prefab from Prefabs folder into scene 3 times
2. Make them children of `GroundSystem`
3. Position them:
   - Tile 1: `(-10, 0, 0)`
   - Tile 2: `(0, 0, 0)`
   - Tile 3: `(10, 0, 0)`

4. Select `GroundSystem`
5. In GroundScroller Inspector:
   - Ground Width: `10`
   - Auto Find Tiles: ✓

---

## PHASE 5: OBSTACLE SETUP

### 5.1 Create Ground Obstacle Prefab
1. **GameObject > 2D Object > Sprite > Square**
2. Rename to `GroundObstacle`
3. Scale: `(1, 2, 1)`
4. Position: `(0, 0.5, 0)` (half height above ground)
5. Set Tag: `Obstacle`
6. Set Layer: `Obstacle`
7. Change color to red (via Sprite Renderer)
8. Add **BoxCollider2D**:
   - Is Trigger: ✓
9. Add Script: `Obstacle.cs`
   - Despawn X: `-15`
10. Drag to **Assets/Prefabs** folder
11. Delete from scene

### 5.2 Create Air Obstacle Prefab
1. **GameObject > 2D Object > Sprite > Square**
2. Rename to `AirObstacle`
3. Scale: `(2, 1, 1)`
4. Set Tag: `Obstacle`
5. Set Layer: `Obstacle`
6. Change color to orange (via Sprite Renderer)
7. Add **BoxCollider2D**:
   - Is Trigger: ✓
8. Add Script: `Obstacle.cs`
   - Despawn X: `-15`
9. Drag to **Assets/Prefabs** folder
10. Delete from scene

### 5.3 Create Obstacle Spawner
1. Create Empty GameObject
2. Rename to `ObstacleSpawner`
3. Position: `(15, 0, 0)` (off-screen right)
4. Add Script: `ObstacleSpawner.cs`
5. Inspector Settings:
   - Spawn Distance: `15`
   - Ground Obstacles: Size `1`, drag `GroundObstacle` prefab
   - Air Obstacles: Size `1`, drag `AirObstacle` prefab
   - Ground Obstacle Chance: `0.5`
   - Air Obstacle Chance: `0.5`
   - Min Distance Between Obstacles: `3`
   - Safe Start Delay: `2`

---

## PHASE 6: COIN SETUP

### 6.1 Create Coin Prefab
1. **GameObject > 2D Object > Sprite > Circle**
2. Rename to `Coin`
3. Scale: `(0.5, 0.5, 1)`
4. Set Tag: `Coin`
5. Set Layer: `Coin`
6. Change color to yellow/gold (via Sprite Renderer)
7. Add **CircleCollider2D**:
   - Is Trigger: ✓
8. Add Script: `Coin.cs`
   - Despawn X: `-15`
   - Rotation Speed: `180`
9. Drag to **Assets/Prefabs** folder
10. Delete from scene

### 6.2 Create Coin Spawner
1. Create Empty GameObject
2. Rename to `CoinSpawner`
3. Position: `(15, 2, 0)`
4. Add Script: `CoinSpawner.cs`
5. Inspector Settings:
   - Coin Prefab: Drag `Coin` prefab here
   - Spawn Interval: `3`
   - Spawn Chance: `0.7`
   - Min Coins In Row: `1`
   - Max Coins In Row: `5`
   - Coin Spacing: `1`
   - Min Height: `0`
   - Max Height: `3`

---

## PHASE 7: BACKGROUND SETUP

### 7.1 Create Background Layer 1 (Far)
1. **GameObject > 2D Object > Sprite > Square**
2. Rename to `BackgroundLayer1`
3. Position: `(0, 3, 10)`
4. Scale: `(20, 10, 1)`
5. Change color to light blue/purple (via Sprite Renderer)
6. Set Sorting Layer: `Background` (create if needed)
7. Order in Layer: `-2`

### 7.2 Create Background Layer 2 (Mid)
1. Duplicate `BackgroundLayer1`
2. Rename to `BackgroundLayer2`
3. Position: `(20, 3, 9)`
4. Change color to slightly darker shade
5. Order in Layer: `-1`

### 7.3 Create Parallax System
1. Create Empty GameObject
2. Rename to `ParallaxBackground`
3. Position: `(0, 0, 0)`
4. Make `BackgroundLayer1` and `BackgroundLayer2` children of it
5. Add Script: `ParallaxBackground.cs`
6. Inspector Settings:
   - Parallax Speed: `0.3`
   - Background Width: `20`
   - Auto Find Layers: ✓

---

## PHASE 8: UI SETUP

### 8.1 Create Canvas
1. **GameObject > UI > Canvas**
2. Canvas Settings:
   - Render Mode: `Screen Space - Overlay`
   - UI Scale Mode: `Scale With Screen Size`
   - Reference Resolution: `1920 x 1080`

3. Add **EventSystem** (should auto-create)

### 8.2 Create Gameplay UI
1. Create Empty GameObject as child of Canvas
2. Rename to `GameplayUI`
3. Add **Vertical Layout Group** (optional for organization)

#### Score Text
1. **GameObject > UI > Text - TextMeshPro** (as child of GameplayUI)
2. Rename to `ScoreText`
3. Rect Transform:
   - Anchor: Top Left
   - Position: `(150, -50, 0)`
4. Text: `Score: 0`
5. Font Size: `36`
6. Color: White

#### Coins Text
1. Duplicate `ScoreText`
2. Rename to `CoinsText`
3. Position: `(150, -100, 0)`
4. Text: `Coins: 0`

### 8.3 Create Main Menu UI
1. Create Empty GameObject as child of Canvas
2. Rename to `MainMenuUI`

#### Title Text
1. **GameObject > UI > Text - TextMeshPro** (as child of MainMenuUI)
2. Rename to `TitleText`
3. Rect Transform:
   - Anchor: Middle Center
   - Position: `(0, 200, 0)`
4. Text: `ENDLESS RUNNER`
5. Font Size: `72`
6. Alignment: Center
7. Color: White

#### Start Button
1. **GameObject > UI > Button - TextMeshPro** (as child of MainMenuUI)
2. Rename to `StartButton`
3. Rect Transform:
   - Anchor: Middle Center
   - Position: `(0, 0, 0)`
   - Size: `(300, 80)`
4. Button Text: `START GAME`
5. Font Size: `36`

### 8.4 Create Game Over UI
1. Create Empty GameObject as child of Canvas
2. Rename to `GameOverUI`
3. Set Active: ✗ (unchecked)

#### Game Over Text
1. **GameObject > UI > Text - TextMeshPro** (as child of GameOverUI)
2. Rename to `GameOverText`
3. Rect Transform:
   - Anchor: Middle Center
   - Position: `(0, 200, 0)`
4. Text: `GAME OVER`
5. Font Size: `72`
6. Alignment: Center
7. Color: Red

#### Final Score Text
1. **GameObject > UI > Text - TextMeshPro** (as child of GameOverUI)
2. Rename to `FinalScoreText`
3. Position: `(0, 100, 0)`
4. Text: `Score: 0`
5. Font Size: `48`
6. Alignment: Center

#### High Score Text
1. Duplicate `FinalScoreText`
2. Rename to `HighScoreText`
3. Position: `(0, 50, 0)`
4. Text: `High Score: 0`

#### Restart Button
1. **GameObject > UI > Button - TextMeshPro** (as child of GameOverUI)
2. Rename to `RestartButton`
3. Position: `(0, -50, 0)`
4. Size: `(300, 80)`
5. Button Text: `RESTART`
6. Font Size: `36`

### 8.5 Create UI Manager
1. Create Empty GameObject in scene root
2. Rename to `UIManager`
3. Add Script: `UIManager.cs`
4. Inspector Settings:
   - Gameplay UI: Drag `GameplayUI` here
   - Score Text: Drag `ScoreText` here
   - Coins Text: Drag `CoinsText` here
   - Main Menu UI: Drag `MainMenuUI` here
   - Start Button: Drag `StartButton` here
   - Game Over UI: Drag `GameOverUI` here
   - Final Score Text: Drag `FinalScoreText` here
   - High Score Text: Drag `HighScoreText` here
   - Restart Button: Drag `RestartButton` here

---

## PHASE 9: FINAL CONFIGURATION

### 9.1 Scene Hierarchy Check
Your hierarchy should look like:
```
- Main Camera
- GameManager
- AudioManager
- UIManager
- Canvas
  - GameplayUI
    - ScoreText
    - CoinsText
  - MainMenuUI
    - TitleText
    - StartButton
  - GameOverUI
    - GameOverText
    - FinalScoreText
    - HighScoreText
    - RestartButton
- EventSystem
- Player
  - GroundCheck
- GroundSystem
  - GroundTile (1)
  - GroundTile (2)
  - GroundTile (3)
- ParallaxBackground
  - BackgroundLayer1
  - BackgroundLayer2
- ObstacleSpawner
- CoinSpawner
```

### 9.2 Build Settings
1. **File > Build Settings**
2. Click **Add Open Scenes**
3. Ensure your scene is at index 0

### 9.3 Save Scene
1. **File > Save Scene As**
2. Name: `EndlessRunner`
3. Save in `Assets/Scenes/`

---

## PHASE 10: TESTING

### 10.1 Initial Test
1. Press **Play** button
2. Click **START GAME** button
3. Test controls:
   - **Space/Up Arrow**: Jump
   - **Down Arrow/S**: Slide

### 10.2 Expected Behavior
- Player should auto-run in place
- Ground should scroll left
- Background should parallax scroll
- Obstacles should spawn and move left
- Coins should spawn and move left
- Collecting coins increases score
- Hitting obstacles triggers game over
- Game over shows final score and high score
- Restart button reloads the game

---

## TROUBLESHOOTING

### Player Falls Through Ground
- Check Ground layer is set on ground tiles
- Check PlayerController has correct Ground Layer selected
- Check Physics 2D collision matrix (Edit > Project Settings > Physics 2D)

### Player Won't Jump
- Check Rigidbody2D Gravity Scale (should be 2-3)
- Check Jump Force value (try 12-15)
- Check Ground Check position (should be below player)

### Obstacles Don't Spawn
- Check ObstacleSpawner has prefabs assigned
- Check Safe Start Delay has passed
- Check GameManager state is "Playing"

### UI Doesn't Update
- Check UIManager has all UI elements assigned
- Check TextMeshPro package is imported
- Check Canvas is set to Screen Space Overlay

### Game Speed Issues
- Adjust GameManager speed settings
- Check Time.timeScale is 1
- Adjust obstacle spawn rates

---

## CUSTOMIZATION GUIDE

### Adjusting Difficulty
In GameManager:
- Increase `Speed Increase Rate` for faster difficulty ramp
- Decrease `Min Spawn Rate` for more obstacles
- Increase `Max Game Speed` for higher top speed

### Changing Jump Feel
In PlayerController:
- Increase `Jump Force` for higher jumps
- Increase Rigidbody2D `Gravity Scale` for faster falling
- Increase `Max Jumps` for triple jump

### Modifying Coin Spawning
In CoinSpawner:
- Decrease `Spawn Interval` for more frequent coins
- Increase `Max Coins In Row` for longer coin trails
- Adjust `Min/Max Height` for coin placement

---

## REPLACING PLACEHOLDER GRAPHICS

### For Sprites
1. Import your sprite sheets to `Assets/Sprites/`
2. Select sprite in Project window
3. Set Texture Type to `Sprite (2D and UI)`
4. Click Apply
5. Drag sprite onto GameObject's Sprite Renderer component

### For Player
1. Replace Player's Sprite Renderer sprite
2. Adjust BoxCollider2D size to match new sprite
3. Adjust GroundCheck position if needed

### For Obstacles
1. Open prefab in Prefab Mode
2. Replace Sprite Renderer sprite
3. Adjust collider size
4. Save prefab

### For UI
1. Replace TextMeshPro with custom fonts
2. Add UI images for buttons
3. Customize colors and layouts

---

## ADDING ANIMATIONS (OPTIONAL)

### Player Animation
1. Create Animator Controller: `Assets/Animations/PlayerAnimator`
2. Add to Player GameObject
3. Create animation clips: Idle, Run, Jump, Slide
4. Set up transitions based on PlayerController states

### Coin Animation
1. Create simple rotation animation
2. Or use the built-in rotation in Coin.cs script

---

## PERFORMANCE OPTIMIZATION

### Current Optimizations
- Object pooling ready (ObjectPool.cs created)
- Efficient ground looping
- Automatic cleanup of off-screen objects

### Future Optimizations
- Implement ObjectPool for obstacles and coins
- Use sprite atlases
- Reduce draw calls with batching

---

## NEXT STEPS

1. **Add Power-ups**: Create shield, magnet, score multiplier
2. **Add Particle Effects**: Coin collection, death explosion
3. **Add Sound Effects**: Import audio files and assign to AudioManager
4. **Mobile Controls**: Add touch input support
5. **More Obstacle Types**: Create varied challenges
6. **Difficulty Modes**: Easy, Normal, Hard
7. **Achievements System**: Track player milestones
8. **Leaderboards**: Integrate online scoring

---

## SUPPORT

If you encounter issues:
1. Check Console for errors (Window > General > Console)
2. Verify all script references are assigned
3. Check tags and layers are correctly set
4. Ensure Physics 2D settings are configured
5. Test in 2D mode (Scene view should show 2D button pressed)

---

## CREDITS

Game Type: 2D Endless Runner
Scripts: Complete C# implementation
Setup: Modular and expandable
Ready for: Art replacement and polish

**ENJOY YOUR ENDLESS RUNNER!**
