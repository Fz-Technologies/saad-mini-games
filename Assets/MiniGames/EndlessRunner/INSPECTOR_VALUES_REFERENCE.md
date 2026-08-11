# INSPECTOR VALUES QUICK REFERENCE

## GameManager.cs
```
Score Settings:
- Score Multiplier: 10
- Coin Value: 10

Game Speed Settings:
- Start Game Speed: 5
- Max Game Speed: 15
- Speed Increase Rate: 0.5

Difficulty Settings:
- Start Spawn Rate: 2
- Min Spawn Rate: 0.8
- Spawn Rate Decrease Speed: 0.05
```

## PlayerController.cs
```
Movement:
- Move Speed: 5

Jump Settings:
- Jump Force: 12
- Max Jumps: 2

Slide Settings:
- Slide Duration: 0.5
- Slide Collider Size: (1, 0.5)
- Slide Collider Offset: (0, -0.25)

Ground Detection:
- Ground Check: [Assign GroundCheck child object]
- Ground Check Radius: 0.2
- Ground Layer: Ground
```

## Rigidbody2D (Player)
```
- Body Type: Dynamic
- Mass: 1
- Linear Drag: 0
- Angular Drag: 0
- Gravity Scale: 3
- Collision Detection: Continuous
- Constraints: Freeze Rotation Z ✓
```

## GroundScroller.cs
```
Ground Settings:
- Ground Width: 10
- Auto Find Tiles: ✓
```

## ObstacleSpawner.cs
```
Spawn Settings:
- Spawn Distance: 15

Obstacle Types:
- Ground Obstacles: [Array of ground obstacle prefabs]
- Air Obstacles: [Array of air obstacle prefabs]

Spawn Probabilities:
- Ground Obstacle Chance: 0.5
- Air Obstacle Chance: 0.5
- Gap Chance: 0.2 (if using gaps)

Safety:
- Min Distance Between Obstacles: 3
- Safe Start Delay: 2
```

## Obstacle.cs
```
Settings:
- Despawn X: -15
```

## CoinSpawner.cs
```
Spawn Settings:
- Coin Prefab: [Assign Coin prefab]

Spawn Rate:
- Spawn Interval: 3
- Spawn Chance: 0.7

Spawn Patterns:
- Min Coins In Row: 1
- Max Coins In Row: 5
- Coin Spacing: 1

Height Variation:
- Min Height: 0
- Max Height: 3
```

## Coin.cs
```
Settings:
- Despawn X: -15
- Rotation Speed: 180
```

## ParallaxBackground.cs
```
Parallax Settings:
- Parallax Speed: 0.3
- Background Width: 20
- Auto Find Layers: ✓
```

## Camera Settings
```
- Position: (0, 2, -10)
- Projection: Orthographic
- Size: 5
- Background Color: (135, 206, 235, 255) - Sky Blue
```

## Canvas Settings
```
- Render Mode: Screen Space - Overlay
- UI Scale Mode: Scale With Screen Size
- Reference Resolution: 1920 x 1080
```

## Physics 2D Settings
```
- Gravity Y: -20
```

## Tags Required
```
- Player
- Ground
- Obstacle
- Coin
```

## Layers Required
```
- Layer 6: Ground
- Layer 7: Obstacle
- Layer 8: Coin
```

## Prefab Collider Settings

### GroundObstacle
```
BoxCollider2D:
- Is Trigger: ✓
- Size: Auto (based on sprite)
```

### AirObstacle
```
BoxCollider2D:
- Is Trigger: ✓
- Size: Auto (based on sprite)
```

### Coin
```
CircleCollider2D:
- Is Trigger: ✓
- Radius: Auto (based on sprite)
```

### GroundTile
```
BoxCollider2D:
- Is Trigger: ✗
- Size: Auto (based on sprite)
```

## Recommended Tweaks for Different Game Feels

### EASY MODE
```
GameManager:
- Start Game Speed: 4
- Max Game Speed: 10
- Speed Increase Rate: 0.3
- Start Spawn Rate: 2.5
- Min Spawn Rate: 1.2

PlayerController:
- Jump Force: 14
- Max Jumps: 3
```

### HARD MODE
```
GameManager:
- Start Game Speed: 6
- Max Game Speed: 20
- Speed Increase Rate: 0.8
- Start Spawn Rate: 1.5
- Min Spawn Rate: 0.5

PlayerController:
- Jump Force: 11
- Max Jumps: 2
```

### FLOATY JUMP
```
PlayerController:
- Jump Force: 15

Rigidbody2D:
- Gravity Scale: 2
```

### SNAPPY JUMP
```
PlayerController:
- Jump Force: 12

Rigidbody2D:
- Gravity Scale: 4
```

### MORE COINS
```
CoinSpawner:
- Spawn Interval: 2
- Spawn Chance: 0.9
- Max Coins In Row: 8
```

### FEWER OBSTACLES
```
ObstacleSpawner:
- Safe Start Delay: 3
- Min Distance Between Obstacles: 5

GameManager:
- Start Spawn Rate: 3
- Min Spawn Rate: 1.5
```
