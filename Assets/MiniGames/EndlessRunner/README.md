# 2D ENDLESS RUNNER GAME

A complete, production-ready 2D endless runner game built in Unity with C#.

## 🎮 GAME FEATURES

- **Auto-running gameplay** - Player runs automatically
- **Jump & Double Jump** - Responsive jump mechanics
- **Slide mechanic** - Duck under obstacles
- **Infinite scrolling** - Seamless ground looping
- **Parallax backgrounds** - Multi-layer depth effect
- **Procedural obstacles** - Dynamic difficulty scaling
- **Collectible coins** - Score boosting pickups
- **Score system** - Time-based + coin collection
- **High score tracking** - Persistent via PlayerPrefs
- **Difficulty progression** - Speed and spawn rate increase
- **Game state management** - Menu, Playing, GameOver states
- **Modular architecture** - Easy to extend and customize

## 📁 PROJECT STRUCTURE

```
Assets/
├── Scripts/
│   ├── GameManager.cs          - Core game state and difficulty
│   ├── PlayerController.cs     - Player movement and input
│   ├── ObstacleSpawner.cs      - Procedural obstacle generation
│   ├── Obstacle.cs              - Individual obstacle behavior
│   ├── CoinSpawner.cs           - Coin generation system
│   ├── Coin.cs                  - Coin collection logic
│   ├── GroundScroller.cs        - Infinite ground system
│   ├── ParallaxBackground.cs    - Background scrolling
│   ├── UIManager.cs             - UI state management
│   ├── AudioManager.cs          - Sound effect system
│   └── ObjectPool.cs            - Performance optimization
├── Prefabs/
│   ├── GroundObstacle.prefab
│   ├── AirObstacle.prefab
│   ├── Coin.prefab
│   └── GroundTile.prefab
├── Scenes/
│   └── EndlessRunner.unity
├── SETUP_GUIDE.md               - Complete setup instructions
├── INSPECTOR_VALUES_REFERENCE.md - All inspector settings
├── TESTING_CHECKLIST.md         - QA testing guide
└── README.md                    - This file
```

## 🚀 QUICK START

### Prerequisites
- Unity 2021.3 LTS or newer
- TextMeshPro package (imported automatically)

### Setup Steps
1. **Follow the SETUP_GUIDE.md** - Complete step-by-step instructions
2. **Create game objects** - Build player, ground, obstacles, UI
3. **Assign references** - Connect scripts to game objects
4. **Test and play** - Press Play and enjoy!

### Estimated Setup Time
- **First time**: 30-45 minutes
- **With experience**: 15-20 minutes

## 🎯 CONTROLS

| Input | Action |
|-------|--------|
| **Space** / **Up Arrow** / **W** | Jump / Double Jump |
| **Down Arrow** / **S** | Slide |

## 📊 GAME SYSTEMS

### Player System
- Rigidbody2D physics-based movement
- Ground detection via raycast
- Collider adjustment during slide
- State machine for animations

### Obstacle System
- Multiple obstacle types (ground, air, gaps)
- Procedural spawning with randomization
- Difficulty-based spawn rate
- Automatic cleanup when off-screen

### Scoring System
- Time-based score accumulation
- Coin collection bonuses
- High score persistence
- Real-time UI updates

### Difficulty Scaling
- Gradual speed increase
- Faster obstacle spawning
- Configurable difficulty curve
- Caps at maximum values

## 🔧 CUSTOMIZATION

### Easy Tweaks (Inspector Values)
- **Jump height**: Adjust `Jump Force` in PlayerController
- **Game speed**: Modify `Start/Max Game Speed` in GameManager
- **Obstacle frequency**: Change `Spawn Rate` values
- **Coin spawning**: Adjust `Spawn Interval` and `Spawn Chance`

### Advanced Customization
- Add new obstacle types
- Create power-up system
- Implement combo multipliers
- Add character selection
- Create themed environments

## 📝 DOCUMENTATION

| Document | Purpose |
|----------|---------|
| **SETUP_GUIDE.md** | Complete setup walkthrough |
| **INSPECTOR_VALUES_REFERENCE.md** | All script parameters |
| **TESTING_CHECKLIST.md** | QA and testing procedures |

## 🎨 PLACEHOLDER GRAPHICS

Current implementation uses Unity primitive shapes:
- **Player**: White square
- **Ground**: Brown/green rectangles
- **Obstacles**: Red/orange squares
- **Coins**: Yellow circles
- **Background**: Colored quads

### Replacing Graphics
1. Import your sprites to `Assets/Sprites/`
2. Set Texture Type to `Sprite (2D and UI)`
3. Drag onto GameObject's Sprite Renderer
4. Adjust colliders to match new sprites

## 🔊 AUDIO SYSTEM

AudioManager is implemented with placeholder structure:
- Jump sound trigger
- Coin collection sound trigger
- Death sound trigger
- Background music loop

### Adding Audio
1. Import audio files to `Assets/Audio/`
2. Assign clips in AudioManager inspector
3. Adjust volume levels as needed

## 🏗️ ARCHITECTURE

### Design Patterns Used
- **Singleton**: GameManager, UIManager, AudioManager
- **Object Pooling**: Ready for obstacles and coins
- **State Machine**: Game states and player states
- **Component-based**: Modular, reusable scripts

### Performance Optimizations
- Object pooling system implemented
- Efficient ground tile recycling
- Automatic off-screen object cleanup
- Minimal GetComponent calls
- No Update() loops where unnecessary

## 🐛 TROUBLESHOOTING

### Player falls through ground
- Check Ground layer assignment
- Verify Physics 2D collision matrix
- Check GroundCheck position

### Obstacles don't spawn
- Verify prefabs are assigned
- Check Safe Start Delay
- Ensure GameManager state is Playing

### UI doesn't update
- Check UIManager references
- Verify TextMeshPro is imported
- Check Canvas render mode

See **TESTING_CHECKLIST.md** for comprehensive troubleshooting.

## 📈 PERFORMANCE

### Target Performance
- **60 FPS** on mid-range hardware
- **Minimal memory allocation** during gameplay
- **No garbage collection spikes**

### Optimization Tips
- Enable object pooling for obstacles/coins
- Use sprite atlases for batching
- Limit particle effects
- Optimize collision checks

## 🎓 LEARNING RESOURCES

This project demonstrates:
- 2D physics and collision
- Procedural generation
- Game state management
- UI programming
- Persistent data storage
- Difficulty balancing
- Performance optimization

## 🔮 FUTURE ENHANCEMENTS

### Suggested Features
- [ ] Power-up system (shield, magnet, multiplier)
- [ ] Multiple characters with different abilities
- [ ] Daily challenges
- [ ] Achievement system
- [ ] Leaderboard integration
- [ ] Mobile touch controls
- [ ] Particle effects
- [ ] Screen shake and juice
- [ ] Multiple environments/themes
- [ ] Boss encounters
- [ ] Combo system
- [ ] Shop/upgrade system

## 📱 MOBILE SUPPORT

### Current Status
- Keyboard controls only
- Ready for touch input implementation

### Mobile Adaptation
1. Add touch input detection
2. Create on-screen buttons (optional)
3. Optimize for mobile performance
4. Test on target devices
5. Adjust UI for various screen sizes

## 🤝 CONTRIBUTING

This is a template project. Feel free to:
- Extend functionality
- Add new features
- Improve performance
- Create variants
- Share improvements

## 📄 LICENSE

This project is provided as-is for learning and commercial use.
No attribution required, but appreciated!

## 🎉 CREDITS

**Game Type**: 2D Endless Runner  
**Engine**: Unity  
**Language**: C#  
**Architecture**: Modular, component-based  
**Status**: Production-ready template  

## 💡 TIPS FOR SUCCESS

1. **Start with setup guide** - Follow SETUP_GUIDE.md exactly
2. **Test incrementally** - Verify each system as you build
3. **Use inspector values** - Reference INSPECTOR_VALUES_REFERENCE.md
4. **Customize gradually** - Get it working first, then customize
5. **Keep it simple** - Don't over-complicate initially
6. **Playtest often** - Feel is more important than features
7. **Have fun!** - Experiment and make it your own

## 📞 SUPPORT

If you encounter issues:
1. Check SETUP_GUIDE.md
2. Review TESTING_CHECKLIST.md
3. Verify inspector values
4. Check Unity Console for errors
5. Ensure all references are assigned

## 🎮 ENJOY YOUR GAME!

You now have a complete, working endless runner game.
Customize it, polish it, and make it your own!

**Happy Game Development! 🚀**
