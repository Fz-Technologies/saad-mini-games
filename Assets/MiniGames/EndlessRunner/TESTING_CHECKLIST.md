# ENDLESS RUNNER - TESTING CHECKLIST

## PRE-PLAY CHECKLIST

### Scene Setup
- [ ] Main Camera is positioned at (0, 2, -10)
- [ ] Camera is set to Orthographic with Size 5
- [ ] GameManager exists in scene
- [ ] UIManager exists in scene
- [ ] AudioManager exists in scene
- [ ] Canvas exists with EventSystem

### Player Setup
- [ ] Player GameObject exists
- [ ] Player has Rigidbody2D component
- [ ] Player has BoxCollider2D component
- [ ] Player has PlayerController script
- [ ] Player tag is set to "Player"
- [ ] GroundCheck child object exists
- [ ] GroundCheck is assigned in PlayerController
- [ ] Ground Layer is selected in PlayerController

### Ground Setup
- [ ] GroundSystem exists
- [ ] At least 3 ground tiles are children of GroundSystem
- [ ] Ground tiles are tagged "Ground"
- [ ] Ground tiles are on "Ground" layer
- [ ] Ground tiles have BoxCollider2D
- [ ] GroundScroller script is on GroundSystem

### Obstacle Setup
- [ ] ObstacleSpawner exists in scene
- [ ] ObstacleSpawner is positioned off-screen right (x: 15)
- [ ] Ground obstacle prefab exists in Prefabs folder
- [ ] Air obstacle prefab exists in Prefabs folder
- [ ] Obstacle prefabs are tagged "Obstacle"
- [ ] Obstacle prefabs have trigger colliders
- [ ] Obstacle prefabs have Obstacle.cs script
- [ ] Prefabs are assigned in ObstacleSpawner

### Coin Setup
- [ ] CoinSpawner exists in scene
- [ ] Coin prefab exists in Prefabs folder
- [ ] Coin prefab is tagged "Coin"
- [ ] Coin prefab has trigger collider
- [ ] Coin prefab has Coin.cs script
- [ ] Coin prefab is assigned in CoinSpawner

### UI Setup
- [ ] GameplayUI exists and has ScoreText and CoinsText
- [ ] MainMenuUI exists and has StartButton
- [ ] GameOverUI exists and has RestartButton
- [ ] All UI elements are assigned in UIManager
- [ ] TextMeshPro is imported (if using TMP)

### Background Setup
- [ ] ParallaxBackground exists
- [ ] At least 2 background layers exist as children
- [ ] Background layers are positioned correctly

---

## PLAY MODE TESTS

### Test 1: Main Menu
- [ ] Press Play
- [ ] Main Menu appears
- [ ] Start button is visible
- [ ] Start button is clickable
- [ ] Clicking Start button starts the game

### Test 2: Player Movement
- [ ] Player is visible on screen
- [ ] Player stays in place (doesn't move left/right automatically)
- [ ] Ground scrolls from right to left
- [ ] Background scrolls with parallax effect

### Test 3: Jump Mechanics
- [ ] Press Space - Player jumps
- [ ] Press Space again in air - Player double jumps
- [ ] Press Space third time - Nothing happens (max 2 jumps)
- [ ] Player lands back on ground
- [ ] Jump count resets when grounded

### Test 4: Slide Mechanics
- [ ] Press Down Arrow while grounded - Player slides
- [ ] Player collider shrinks during slide
- [ ] Slide lasts approximately 0.5 seconds
- [ ] Player returns to normal after slide
- [ ] Cannot jump while sliding

### Test 5: Obstacle Spawning
- [ ] Wait 2 seconds after game start
- [ ] Obstacles begin spawning from right side
- [ ] Obstacles move left with game speed
- [ ] Ground obstacles appear on ground level
- [ ] Air obstacles appear higher up
- [ ] Obstacles despawn when off-screen left

### Test 6: Obstacle Collision
- [ ] Run into ground obstacle - Game Over triggers
- [ ] Jump over ground obstacle - Player survives
- [ ] Slide under air obstacle - Player survives
- [ ] Jump into air obstacle - Game Over triggers

### Test 7: Coin System
- [ ] Coins spawn from right side
- [ ] Coins move left with game speed
- [ ] Coins rotate visually
- [ ] Touching coin collects it
- [ ] Coin disappears when collected
- [ ] Score increases when coin collected
- [ ] Coin counter updates in UI

### Test 8: Scoring System
- [ ] Score increases over time automatically
- [ ] Score display updates in real-time
- [ ] Collecting coins adds to score
- [ ] Coin count displays separately

### Test 9: Difficulty Progression
- [ ] Game speed increases gradually
- [ ] Obstacles spawn more frequently over time
- [ ] Game becomes noticeably harder after 30 seconds

### Test 10: Game Over
- [ ] Colliding with obstacle triggers Game Over
- [ ] Game Over UI appears
- [ ] Final score is displayed
- [ ] High score is displayed
- [ ] Time stops (Time.timeScale = 0)
- [ ] Restart button appears

### Test 11: Restart Functionality
- [ ] Click Restart button
- [ ] Scene reloads
- [ ] Score resets to 0
- [ ] Game starts fresh
- [ ] High score persists

### Test 12: High Score System
- [ ] Play game and get a score
- [ ] Trigger Game Over
- [ ] Note the high score
- [ ] Restart and get lower score
- [ ] High score remains unchanged
- [ ] Restart and beat high score
- [ ] High score updates to new value
- [ ] Close and reopen Unity
- [ ] High score persists (PlayerPrefs)

---

## PERFORMANCE TESTS

### Frame Rate
- [ ] Game runs at stable 60 FPS
- [ ] No stuttering during gameplay
- [ ] No lag when spawning obstacles
- [ ] No lag when collecting coins

### Memory
- [ ] No memory leaks over extended play
- [ ] Objects properly destroyed when off-screen
- [ ] No excessive object creation

---

## EDGE CASE TESTS

### Test 1: Rapid Input
- [ ] Spam Space key rapidly
- [ ] Player doesn't break or glitch
- [ ] Jump count still respects max jumps

### Test 2: Simultaneous Input
- [ ] Press Space and Down Arrow together
- [ ] Game handles input gracefully
- [ ] No unexpected behavior

### Test 3: Pause During Actions
- [ ] Jump and immediately pause (if pause implemented)
- [ ] Resume - Player continues jump arc correctly

### Test 4: Multiple Collisions
- [ ] Position player to hit multiple obstacles
- [ ] Game Over triggers only once
- [ ] No duplicate Game Over screens

### Test 5: Coin Spam
- [ ] Create many coins in a row
- [ ] Collect all rapidly
- [ ] Score updates correctly
- [ ] No missing coins
- [ ] No performance issues

### Test 6: Long Play Session
- [ ] Play for 5+ minutes
- [ ] Game speed caps at max
- [ ] Spawn rate caps at minimum
- [ ] No crashes or freezes
- [ ] Score continues to increase

---

## VISUAL TESTS

### Graphics
- [ ] All sprites render correctly
- [ ] No z-fighting or layering issues
- [ ] Background is behind gameplay elements
- [ ] UI is on top of everything
- [ ] Colors are distinguishable

### UI
- [ ] All text is readable
- [ ] Buttons have clear labels
- [ ] Score updates smoothly
- [ ] No UI elements overlap incorrectly
- [ ] UI scales properly with screen size

### Animation (if implemented)
- [ ] Player animations transition smoothly
- [ ] Coin rotation is smooth
- [ ] No animation glitches

---

## AUDIO TESTS (When Audio Added)

### Sound Effects
- [ ] Jump sound plays on jump
- [ ] Coin sound plays on collection
- [ ] Death sound plays on Game Over
- [ ] No audio clipping or distortion

### Music
- [ ] Background music plays on start
- [ ] Music loops seamlessly
- [ ] Music volume is appropriate
- [ ] Music doesn't overpower SFX

---

## MOBILE TESTS (If Implementing Touch)

### Touch Controls
- [ ] Tap screen to jump
- [ ] Swipe down to slide
- [ ] Touch input is responsive
- [ ] No input lag

### Performance
- [ ] Game runs smoothly on target device
- [ ] No overheating
- [ ] Battery drain is reasonable

---

## BUILD TESTS

### Standalone Build
- [ ] Game builds without errors
- [ ] Built game launches correctly
- [ ] All features work in build
- [ ] High score persists between sessions
- [ ] No console errors in build

---

## KNOWN ISSUES TO CHECK

### Common Problems
- [ ] Player doesn't fall through ground
- [ ] Player doesn't get stuck in obstacles
- [ ] Obstacles don't spawn inside player
- [ ] Coins don't spawn inside obstacles
- [ ] UI doesn't block gameplay view
- [ ] Game Over doesn't trigger multiple times
- [ ] Restart fully resets game state

---

## POLISH CHECKLIST (Optional)

### Juice & Feel
- [ ] Add screen shake on death
- [ ] Add particle effects on coin collection
- [ ] Add particle effects on death
- [ ] Add trail effect on player
- [ ] Add smooth camera follow (if desired)

### Audio Polish
- [ ] Add footstep sounds
- [ ] Add wind/ambient sounds
- [ ] Add UI click sounds
- [ ] Add whoosh sound for obstacles passing

### Visual Polish
- [ ] Add sprite animations for player
- [ ] Add animated obstacles
- [ ] Add background details
- [ ] Add foreground elements
- [ ] Add color variation to obstacles

---

## FINAL APPROVAL

- [ ] All core features working
- [ ] No critical bugs
- [ ] Performance is acceptable
- [ ] Game is fun to play
- [ ] Ready for art replacement
- [ ] Ready for audio implementation
- [ ] Ready for UI designer

---

## NOTES SECTION

Use this space to note any issues found during testing:

```
Issue: 
Severity: 
Steps to Reproduce:
Expected Behavior:
Actual Behavior:
Status:
```

---

## TESTING TIPS

1. **Test incrementally** - Test each system as you build it
2. **Use Debug.Log** - Add logs to track game state
3. **Watch the Console** - Check for errors and warnings
4. **Test edge cases** - Try to break the game
5. **Get feedback** - Have others playtest
6. **Document issues** - Keep track of bugs found
7. **Retest after fixes** - Verify fixes don't break other things

---

## DEBUGGING COMMANDS

Add these to GameManager for testing:

```csharp
// In Update() method, add:
if (Input.GetKeyDown(KeyCode.G)) // God mode
{
    // Disable player collision
}

if (Input.GetKeyDown(KeyCode.K)) // Kill player
{
    GameOver();
}

if (Input.GetKeyDown(KeyCode.P)) // Add 100 points
{
    score += 100;
}

if (Input.GetKeyDown(KeyCode.R)) // Reset high score
{
    PlayerPrefs.DeleteKey("HighScore");
}
```

---

**HAPPY TESTING!**
