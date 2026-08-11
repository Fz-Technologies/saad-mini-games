# Phase 3: Core Game Scripts - Setup Guide

## ✅ Scripts Created

1. **LudoPlayerPiece.cs** - Individual piece logic (movement, state, interaction)
2. **LudoDiceController.cs** - Dice rolling and animation
3. **LudoGameManager.cs** - Main game controller (rules, turns, win conditions, AI)
4. **LudoGameSetup.cs** - Game setup UI controller

---

## 🎮 Step-by-Step Setup

### Step 1: Add Scripts to Player Pieces

For **each of the 16 player pieces** (Yellow 1-4, Green 1-4, Red 1-4, Blue 1-4):

1. Select the piece in hierarchy (e.g., `Canvas/Players/YellowPlayer/Yellow Piece 1`)
2. **Add Component → LudoPlayerPiece**
3. In the Inspector, configure:
   - **Color**: Set to matching color (Yellow/Green/Red/Blue)
   - **Piece Index**: Set to 0, 1, 2, or 3
   - **Move Speed**: 5 (default)
   - **Jump Height**: 20 (default)

**Quick Assign**:
- Yellow Pieces: Color = Yellow, Index = 0,1,2,3
- Green Pieces: Color = Green, Index = 0,1,2,3
- Red Pieces: Color = Red, Index = 0,1,2,3
- Blue Pieces: Color = Blue, Index = 0,1,2,3

---

### Step 2: Add Scripts to Dice

For **each of the 4 dice**:

1. Select dice (e.g., `Canvas/Players/Dices/Yellow Dice`)
2. **Add Component → LudoDiceController**
3. In the Inspector, configure:
   - **Dice Color**: Set to matching color
   - **Dice Faces**: Assign the 6 dice face sprites (1-6) from LODU folder
     - Drag `1.png` to slot 0
     - Drag `2.png` to slot 1
     - ... through `6.png` to slot 5
   - **Roll Duration**: 0.5
   - **Roll Speed**: 0.05

---

### Step 3: Create Game Manager GameObject

1. In hierarchy, **Right-click → Create Empty**
2. Name it **"GameManager"**
3. **Add Component → LudoGameManager**
4. In the Inspector, configure:

**Game Configuration**:
- **Number of Players**: 4 (default)
- **Player Types** (size 4):
  - Element 0 (Yellow): Human
  - Element 1 (Green): Human
  - Element 2 (Red): Human
  - Element 3 (Blue): AI

**Player Pieces** (drag from hierarchy):
- **Yellow Pieces** (size 4): Drag all 4 yellow pieces
- **Green Pieces** (size 4): Drag all 4 green pieces
- **Red Pieces** (size 4): Drag all 4 red pieces
- **Blue Pieces** (size 4): Drag all 4 blue pieces

**Dice Controllers** (drag from hierarchy):
- **Yellow Dice**: Drag Yellow Dice
- **Green Dice**: Drag Green Dice
- **Red Dice**: Drag Red Dice
- **Blue Dice**: Drag Blue Dice

**UI Elements** (create these first - see Step 4):
- **Turn Text**: Drag Text UI element
- **Message Text**: Drag Text UI element
- **Game Setup Panel**: Drag Panel UI element
- **Start Game Button**: Drag Button UI element

**Game Rules**:
- **Allow Stacking**: True
- **Max Consecutive Sixes**: 3

---

### Step 4: Create Game UI

Create these UI elements under Canvas:

#### A. Turn Display Text
1. Right-click `Canvas` → UI → Text
2. Name it **"TurnText"**
3. Configure:
   - Position: Top-center
   - Font Size: 30
   - Text: "Player's Turn"
   - Alignment: Center

#### B. Message Text
1. Right-click `Canvas` → UI → Text
2. Name it **"MessageText"**
3. Configure:
   - Position: Top-center (below TurnText)
   - Font Size: 24
   - Text: "Roll the dice!"
   - Alignment: Center

#### C. Game Setup Panel
1. Right-click `Canvas` → UI → Panel
2. Name it **"GameSetupPanel"**
3. Make it fullscreen (anchor to stretch)
4. Add a **temporary colored background** (we'll replace later)

#### D. Inside GameSetupPanel, create:

**Player Count Selection:**
1. Create 3 Toggles:
   - "2 Players Toggle"
   - "3 Players Toggle"
   - "4 Players Toggle"

**Player Type Selection (4 sets):**
For each color (Yellow, Green, Red, Blue), create:
1. Panel → Name it "YellowPlayerSelector" (or Green/Red/Blue)
2. Inside panel:
   - Image → Color indicator (set to yellow/green/red/blue)
   - Toggle → "Human Toggle"
   - Toggle → "AI Toggle"

**Start Game Button:**
1. Button → Name it "StartGameButton"
2. Text: "Start Game"

---

### Step 5: Connect Setup UI

1. Select **GameSetupPanel**
2. **Add Component → LudoGameSetup**
3. In the Inspector, configure:

**Number of Players Selection**:
- **Two Players Toggle**: Drag 2 Players Toggle
- **Three Players Toggle**: Drag 3 Players Toggle
- **Four Players Toggle**: Drag 4 Players Toggle

**Player Type Selectors** (size 4):
- Element 0: Drag YellowPlayerSelector panel
- Element 1: Drag GreenPlayerSelector panel
- Element 2: Drag RedPlayerSelector panel
- Element 3: Drag BluePlayerSelector panel

**Human Toggles** (size 4):
- Element 0-3: Drag respective Human toggles

**AI Toggles** (size 4):
- Element 0-3: Drag respective AI toggles

**Player Color Indicators** (size 4):
- Element 0-3: Drag color indicator images

**Start Button**:
- Drag StartGameButton

---

## 🎨 Visual Setup (Optional Enhancements)

### Dice Face Sprites
Make sure your dice in the LODU folder show these sprites:
- `1.png`, `2.png`, `3.png`, `4.png`, `5.png`, `6.png`

If using colored dice (`B D.png`, `G D.png`, etc.), you'll need to extract the 6 faces from each.

### Piece Sprites
Each piece should use its colored sprite:
- Yellow pieces → `YELLOW P.png`
- Green pieces → `GREEN P.png`
- Red pieces → `RED P.png`
- Blue pieces → `BLUE P.png`

---

## 🎯 Testing the Game

### Test Checklist:
1. ✅ **Click Start Game** → Setup panel should hide
2. ✅ **Turn display shows** → "Yellow's Turn"
3. ✅ **Dice is clickable** → Only current player's dice
4. ✅ **Roll dice** → Animation plays, shows result
5. ✅ **Pieces highlight** → Movable pieces glow
6. ✅ **Click piece** → Piece moves along waypoints
7. ✅ **Capture works** → Opponent piece returns to home
8. ✅ **Six gives extra turn** → Roll again message
9. ✅ **AI plays automatically** → If player is AI
10. ✅ **Win condition** → First player with all 4 pieces finished wins

---

## 🤖 AI Player Behavior

The AI automatically:
- Rolls dice after 1-second delay
- Chooses best piece to move:
  1. Priority 1: Finish pieces on home stretch
  2. Priority 2: Start new pieces (if rolled 6)
  3. Priority 3: Move furthest piece

You can test AI by setting Player Types to AI in GameSetupPanel or directly in GameManager.

---

## 🎮 Game Flow

1. **Setup Phase**
   - Choose 2/3/4 players
   - Set each as Human or AI
   - Click Start Game

2. **Gameplay Loop**
   - Current player's dice lights up
   - Player clicks dice → rolls random 1-6
   - Movable pieces highlight
   - Player clicks piece → animates movement
   - Check for captures
   - If rolled 6 → roll again
   - If not → next player's turn

3. **Win Condition**
   - First player to get all 4 pieces to finish wins
   - Game Over screen shows winner

---

## 🐛 Troubleshooting

**Pieces not moving?**
- Check LudoPathManager has initialized waypoints
- Check piece has LudoPlayerPiece component
- Check GameManager has piece references assigned

**Dice not rolling?**
- Check LudoDiceController has dice face sprites assigned
- Check GameManager has dice references

**Can't click anything?**
- Check EventSystem exists in scene
- Check Button components are enabled
- Check pieces have Button component

**AI not playing?**
- Check Player Type is set to "AI" in GameManager
- Check GameManager instance is in scene

---

## 📝 Next Steps

After setup is complete, you can:
1. **Replace temp UI** with your custom sprites
2. **Add sound effects** for dice roll, piece move, capture
3. **Add particle effects** for captures and wins
4. **Create game over screen** with restart button
5. **Add animations** for piece selection and movement
6. **Polish the setup UI** with better graphics

---

**Phase 3 Complete! Time to test and play! 🎲🎮**
