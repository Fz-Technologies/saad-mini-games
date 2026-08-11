# Ludo Game - Quick Start Guide (No UI Version)

## ✅ What's Implemented

The game is now fully functional without UI dependencies:
- ✅ All dice numbers start **invisible**
- ✅ **Only current player's dice is active** (clickable)
- ✅ **Yellow starts first** (Human player)
- ✅ **Other 3 players are AI** (Green, Red, Blue)
- ✅ Roll 6 = roll again, otherwise next player's turn
- ✅ Full Ludo rules (captures, safe zones, home stretch, win condition)
- ✅ **Auto-starts on Play** (no setup UI needed for now)
- ✅ All game logic and AI implemented

---

## 🎮 Setup Steps

### 1. Create GameManager GameObject

1. In hierarchy, **Right-click → Create Empty**
2. Name it **"GameManager"**
3. **Add Component → LudoGameManager**

### 2. Configure GameManager

In the Inspector for GameManager:

**Game Configuration:**
- **Number of Players**: 4
- **Auto Start On Play**: ✅ Checked (auto-starts game without UI)
- **Player Types** (Size 4):
  - Element 0 (Yellow): **Human**
  - Element 1 (Green): **AI**
  - Element 2 (Red): **AI**
  - Element 3 (Blue): **AI**

**Player Pieces** - Drag all 16 pieces:
- **Yellow Pieces** (Size 4): Drag Yellow Piece 1-4
- **Green Pieces** (Size 4): Drag Green Piece 1-4
- **Red Pieces** (Size 4): Drag Red Piece 1-4
- **Blue Pieces** (Size 4): Drag Blue Piece 1-4

**Dice Controllers** - Drag all 4 dice:
- **Yellow Dice**: Drag from `Canvas/Players/Dices/Yellow Dice`
- **Green Dice**: Drag from `Canvas/Players/Dices/Green Dice`
- **Red Dice**: Drag from `Canvas/Players/Dices/Red Dice`
- **Blue Dice**: Drag from `Canvas/Players/Dices/Blue Dice`

**UI Elements** (Optional - leave empty for now):
- Turn Text: None
- Message Text: None
- Game Setup Panel: None
- Start Game Button: None

**Game Rules:**
- **Allow Stacking**: ✅ Checked
- **Max Consecutive Sixes**: 3

---

### 3. Setup Each Player Piece

For **each of the 16 pieces**, do this:

**Example: Yellow Piece 1**
1. Select: `Canvas/Players/YellowPlayer/Yellow Piece 1`
2. **Add Component → LudoPlayerPiece**
3. Configure:
   - **Color**: Yellow
   - **Piece Index**: 0
   - **Move Speed**: 5
   - **Jump Height**: 20

**Repeat for all pieces:**
- Yellow Pieces: Color=Yellow, Index=0,1,2,3
- Green Pieces: Color=Green, Index=0,1,2,3
- Red Pieces: Color=Red, Index=0,1,2,3
- Blue Pieces: Color=Blue, Index=0,1,2,3

---

### 4. Setup Each Dice

For **each of the 4 dice**:

**Example: Yellow Dice**
1. Select: `Canvas/Players/Dices/Yellow Dice`
2. **Add Component → LudoDiceController**
3. **Add Component → Button** (if not already there)
4. Configure LudoDiceController:

**Dice Configuration:**
- **Dice Color**: Yellow

**Dice Number Display:**
- **Dice Number Image**: 
  - Drag the Image inside `Canvas/Yellow's Dice Container`
  - This is the sprite that shows 1-6

**Dice Face Sprites (Size 6):**
- Element 0: Drag `LODU/1.png`
- Element 1: Drag `LODU/2.png`
- Element 2: Drag `LODU/3.png`
- Element 3: Drag `LODU/4.png`
- Element 4: Drag `LODU/5.png`
- Element 5: Drag `LODU/6.png`

**Animation Settings:**
- Roll Duration: 1
- Shuffle Speed: 0.08
- Scale Curve: Default
- Rotation Curve: Default

**Visual Feedback:**
- Highlight Effect: (Optional)
- Active Color: White
- Inactive Color: Gray

**Repeat for Green, Red, Blue dice** with their respective:
- Dice Color
- Dice Number Image (from their containers)
- Same 1-6 sprites

---

### 5. Verify PathManager Setup

Make sure `Canvas/PathManager` has:
- **LudoPathManager** component
- **Board Transform**: Assigned to `Canvas/Board`
- **Waypoints initialized** (you already did this manually)

---

## 🎮 How to Play

### Starting the Game

1. **Press Play** in Unity
2. Game automatically starts (no UI needed)
3. **Console shows**: "[Ludo] Game Started! Yellow (Human) vs Green/Red/Blue (AI)"
4. **Console shows**: "[Ludo] Yellow's Turn"
5. **Only Yellow's dice is clickable**

### Your Turn (Yellow - Human)

1. **Click Yellow Dice** (in Dices folder)
2. Dice number appears in Yellow's Dice Container
3. Shuffles through 1-6 with animation
4. Shows final result (e.g., rolled 6)
5. Console shows what you rolled

**If you rolled 6:**
- You can start a piece from home, OR
- Move an existing piece
- After moving, **roll again** (your dice stays active)

**If you rolled 1-5:**
- Move a piece if possible
- Your turn ends
- Yellow dice becomes inactive
- **AI's turn starts** (Green/Red/Blue)

### AI Turn (Automatic)

1. Console shows: "[Ludo] Green's Turn (AI is rolling...)"
2. After 1 second, AI dice rolls automatically
3. Dice number shuffles in their container
4. AI chooses best piece to move
5. Piece moves automatically
6. If rolled 6, AI rolls again
7. Otherwise, next player's turn

---

## 📊 Game Flow

```
YELLOW (YOU) TURN:
1. Click Yellow Dice
2. See result in Yellow's Dice Container
3. If 6: Roll again OR Next player
4. If 1-5: Next player

↓

GREEN AI TURN:
1. Auto-rolls after 1 second
2. AI chooses piece
3. Piece moves
4. If 6: Roll again OR Next player

↓

RED AI TURN:
(Same as Green)

↓

BLUE AI TURN:
(Same as Green)

↓

Back to YELLOW
```

---

## 🎯 Visual Cues

**Active Player's Dice:**
- ✅ Clickable (if human)
- ✅ Dice number becomes visible when rolling
- ✅ Shuffles with animation

**Inactive Player's Dice:**
- ❌ Not clickable
- ❌ Dice number invisible

**Movable Pieces:**
- Highlighted/glowing
- Clickable (for human player)

**Piece Movement:**
- Animates along waypoints
- Jumps in an arc
- Smooth movement

---

## 🐛 Troubleshooting

**Game doesn't start?**
- Check **Auto Start On Play** is checked in GameManager
- Check GameManager has all pieces assigned
- Check GameManager has all 4 dice assigned

**Yellow dice not clickable?**
- Check Yellow Dice has **Button** component
- Check LudoDiceController is attached
- Check **Dice Number Image** is assigned

**Dice number doesn't show?**
- Check **Dice Face Sprites** (1-6) are assigned
- Check **Dice Number Image** points to correct container
- Check Image component exists on the dice number object

**Pieces don't move?**
- Check all pieces have **LudoPlayerPiece** component
- Check PathManager has waypoints initialized
- Check pieces have correct **Color** and **Piece Index** set

**AI doesn't play?**
- Check Player Types in GameManager (Green/Red/Blue = AI)
- Check console for errors
- AI has 1-second delay before rolling

---

## 📝 Console Messages

Watch the Console for game flow:

```
[Ludo] Game Started! Yellow (Human) vs Green/Red/Blue (AI)
[Ludo] Click Yellow Dice to roll!
[Ludo] Yellow's Turn
[Ludo] Yellow rolled a 6!
[Ludo] Yellow rolled a 6! Roll again!
[Ludo] Yellow rolled a 3!
[Ludo] Moving piece automatically...
[Ludo] Green's Turn (AI is rolling...)
[Ludo] Green rolled a 4!
[Ludo] Red's Turn (AI is rolling...)
[Ludo] Red rolled a 6!
[Ludo] Red rolled a 6! Roll again!
...
```

---

## ✨ What Happens Automatically

**At Game Start:**
- All 16 pieces placed in home bases
- All dice numbers invisible
- Yellow's turn (human)
- Only Yellow dice active
- Console message: "Click Yellow Dice to roll!"

**On Dice Roll:**
- Dice number becomes visible
- Shuffles through 1-6
- Shows final result
- Movable pieces highlight
- If no moves: auto-pass turn
- If 1 piece movable: auto-move it
- If multiple: player selects (or AI chooses)

**On Roll 6:**
- Can start a piece from home
- Can move existing piece
- Get to roll again
- Dice stays active

**On Roll 1-5:**
- Move piece if possible
- Turn ends
- Dice number hides
- Next player's dice becomes active

**AI Behavior:**
- 1 second delay before rolling
- 1 second delay before choosing piece
- Smart piece selection:
  1. Finish pieces on home stretch
  2. Start new pieces on 6
  3. Move furthest pieces
- Automatic everything

---

## 🎉 Ready to Play!

**Once setup is complete:**

1. **Press Play**
2. **Click Yellow Dice** (your dice)
3. Watch the dice shuffle
4. See your result
5. Click highlighted pieces to move
6. Watch AI players take their turns
7. Play until someone gets all 4 pieces finished!

**The game is fully functional without any UI!** All feedback is in the Console window.

---

**When UI is ready, we'll connect it. For now, enjoy playing! 🎲🎮**
