# Ball Paint - Setup Guide

## Ball Enhancement Setup

### 1. Add Trail Renderer to Ball

1. Select the Ball GameObject in the scene
2. Click "Add Component" → Effects → "Trail Renderer"
3. In the Inspector, configure the Trail Renderer:
   - **Time**: 0.5 (trail lasts half a second)
   - **Min Vertex Distance**: 0.1
   - **Width**: Set to curve starting at 0.5, ending at 0.1
   - **Color**: Will be set automatically by script
   - **Material**: Use a default sprite material or create a new one
   - **Sorting Layer**: Set same as ball (e.g., "Default" or your game layer)
   - **Order in Layer**: Same as ball or slightly behind

4. Drag the Trail Renderer component into the BallController's "Trail Renderer" field in Inspector

### 2. Configure BallController Settings

Select the Ball GameObject and configure these values in the Inspector:

#### Movement Settings:
- **Move Speed**: 25 (increased from 10 for faster movement)
- **Swipe Threshold**: 50

#### Animation Settings:
- **Squash Amount**: 0.3 (30% squash when landing)
- **Stretch Amount**: 0.2 (20% stretch when moving)
- **Movement Curve**: AnimationCurve (EaseInOut for smooth motion)

#### Trail Settings:
- **Trail Width**: 0.5
- **Trail Time**: 0.5
- **Enable Trail**: ✓ Checked

### 3. Trail Material Setup (Optional - for better visuals)

If you want a custom trail material:

1. Create new Material: Right-click in Project → Create → Material
2. Name it "BallTrailMaterial"
3. Set Shader to "Sprites/Default" or "UI/Default"
4. Assign this material to the Trail Renderer's "Materials" slot

### 4. What You'll Get

✅ **Faster Movement**: Ball moves 2.5x faster (25 speed vs 10)
✅ **Smooth Animation**: EaseInOut curve for fluid motion
✅ **Squash & Stretch**: Ball squashes when it stops, stretches when moving
✅ **Bounce Effect**: Slight bounce when landing
✅ **Beautiful Trail**: Colored trail follows the ball with fade-out effect
✅ **Direction-Based Animation**: Ball stretches horizontally for left/right, vertically for up/down

### 5. Test It!

1. Play the scene
2. Swipe or use arrow keys to move the ball
3. Watch the smooth squash/stretch animation
4. See the trail follow behind with your paint color

### Tips:

- If the trail is too long: Decrease "Trail Time" to 0.3
- If the trail is too thin: Increase "Trail Width" to 0.7
- If animations are too exaggerated: Decrease "Squash Amount" and "Stretch Amount" to 0.2
- If ball moves too fast: Decrease "Move Speed" to 20
- If ball moves too slow: Increase "Move Speed" to 30

### Troubleshooting:

**Trail not showing:**
- Make sure Trail Renderer is assigned in BallController
- Check "Enable Trail" is checked
- Verify Trail Renderer component is enabled in Inspector

**Trail wrong color:**
- The script automatically sets trail color to match paint color
- If still wrong, check the SetupTrail() method is being called

**Animation too fast/slow:**
- Adjust stepDuration in SlideToPosition() (currently 0.08s per tile)
- Adjust squashDuration and bounceDuration in animation methods
