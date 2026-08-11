# How to Place Waypoints with Extreme Ease

## 🎯 New Interactive Waypoint Placement System

You now have a super easy visual editor to place waypoints by clicking directly on the board!

---

## 📖 Step-by-Step Guide

### 1. Open the Path Editor Window
- In Unity, go to menu: **Window → Ludo → Path Editor**
- A new window will open (dock it wherever you want)

### 2. Choose What to Place
In the Path Editor window, click one of these buttons:

- **Place Common Path Waypoints** (green button) - For the 52 waypoints around the board
- **Place Home Stretch Waypoints** (yellow button) - For the 6 waypoints leading to finish (per color)
- **Place Home Base Positions** (cyan button) - For the 4 starting positions (per color)

### 3. Select Color (if needed)
If you're placing Home Stretch or Home Base:
- Select the player color from the dropdown (Yellow, Green, Red, Blue)
- For Home Base, also select which position (0-3)

### 4. Place Waypoints on the Board
- Go to the **Scene View**
- You'll see a box at the top left showing your current mode
- **Hold SHIFT + Left Click** on the board where you want to place a waypoint
- The waypoint will be added instantly!
- Keep clicking to add more waypoints in sequence

### 5. Edit Existing Waypoints
In the Path Editor window, scroll down to see the list of waypoints:
- **Edit coordinates manually** - Change X/Y values directly
- **Select** button - Highlights the waypoint in scene view
- **X** button - Deletes the waypoint
- You can also click "Select" then use the **move handle** in Scene View to drag it

### 6. View Waypoints with Gizmos
In Scene View:
- Make sure **Gizmos are enabled** (top-right button)
- You'll see:
  - **Purple circles** = Common path waypoints (with index numbers)
  - **Green circles** = Safe zones
  - **Yellow/Green/Red/Blue spheres** = Home stretch paths
  - **Colored cubes** = Home base positions

### 7. Adjust Safe Zones
In the Path Editor window:
- Enter an index number (e.g., 0, 8, 13, 26, etc.)
- Click **"Add Safe Zone"**
- That waypoint will turn green in Scene View

### 8. Set Entry Indices
At the bottom of Path Editor window:
- Set where each color enters the common path
- Yellow Entry: Index where yellow starts (e.g., 0)
- Green Entry: Index where green starts (e.g., 13)
- Red Entry: Index where red starts (e.g., 26)
- Blue Entry: Index where blue starts (e.g., 39)

---

## 🎨 Visualization Features

### Gizmos Settings
Select `Canvas/PathManager` in hierarchy:
- **Gizmo Radius**: 0.09 (you've set this - perfect for visibility!)
- **Show Gizmos**: Keep enabled to see waypoints

### Color Coding
- **Purple** = Regular common path
- **Green** = Safe zones (no capture)
- **Yellow** = Yellow's home path/base
- **Green** = Green's home path/base
- **Red** = Red's home path/base
- **Blue** = Blue's home path/base

### Index Numbers
- Each waypoint shows its index number in the Scene View
- Home bases show "H0", "H1", "H2", "H3"

---

## 🔥 Quick Actions

### Clear Everything
In Path Editor window, you can quickly clear:
- **Clear Common Path** - Removes all 52 waypoints
- **Clear All Home Paths** - Removes all home stretch waypoints
- **Clear All Home Bases** - Removes all home base positions
- **Clear Safe Zones** - Removes all safe zone markings

### Start Fresh
1. Click "Clear Common Path"
2. Switch to "Place Common Path Waypoints" mode
3. Hold SHIFT and click around your board 52 times
4. Done!

---

## 💡 Tips

### Best Practice Order
1. **Start with Common Path** - Place all 52 waypoints around the board perimeter
2. **Mark Safe Zones** - Add indices for starting positions and safe spots
3. **Add Home Stretches** - 6 waypoints per color leading to center
4. **Place Home Bases** - 4 positions per color in corner quadrants

### For Perfect Alignment
- Use Unity's **Snap Settings** (Edit → Grid and Snap Settings)
- Enable **Snap to Grid** while placing waypoints
- Set grid size to match your board cells

### Moving Multiple Waypoints
- Edit coordinates in the list (bulk adjust X or Y)
- Or click "Select" and drag with move handle in Scene View

### Undo/Redo
- All actions support **Ctrl+Z (Undo)** and **Ctrl+Y (Redo)**
- Don't worry about mistakes!

---

## 📊 Statistics Panel

The editor shows live stats:
- Common Path: X waypoints
- Yellow Home: X waypoints
- Green Home: X waypoints
- Red Home: X waypoints
- Blue Home: X waypoints

Keep track while you place them!

---

## 🎮 Workflow Example

### Setting up a complete Ludo board:

1. **Open Path Editor** (Window → Ludo → Path Editor)

2. **Place Common Path** (52 waypoints)
   - Click "Place Common Path Waypoints"
   - Hold SHIFT + Click around the board 52 times
   - Start from bottom-left, go clockwise

3. **Mark Safe Zones**
   - Add safe zone index: 0 (Yellow start)
   - Add safe zone index: 13 (Green start)
   - Add safe zone index: 26 (Red start)
   - Add safe zone index: 39 (Blue start)
   - Add 4 more for mid-path safe spots (8, 21, 34, 47)

4. **Yellow's Home Path**
   - Click "Place Home Stretch Waypoints"
   - Select "Yellow"
   - Hold SHIFT + Click 6 times from bottom to center

5. **Repeat for Other Colors**
   - Switch to Green/Red/Blue
   - Place 6 waypoints each leading to center

6. **Place Home Bases**
   - Click "Place Home Base Positions"
   - Select Yellow, Index 0 → Click bottom-left corner
   - Select Yellow, Index 1 → Click next spot
   - Select Yellow, Index 2 → Click next spot
   - Select Yellow, Index 3 → Click next spot
   - Repeat for Green/Red/Blue in their corners

7. **Save** (Ctrl+S)

Done! Your waypoints are ready for the game!

---

## 🐛 Troubleshooting

**Can't place waypoints?**
- Make sure you're holding SHIFT while clicking
- Check that Path Editor window is open
- Make sure you've selected a mode (button should be green/yellow/cyan)

**Waypoints in wrong position?**
- Click "Select" on the waypoint
- Use move handle to drag it
- Or edit X/Y coordinates manually

**Can't see gizmos?**
- Enable Gizmos in Scene View (top-right button)
- Check "Show Gizmos" is enabled on PathManager
- Try increasing Gizmo Radius to 0.1 or 0.2

**Accidentally deleted waypoints?**
- Press Ctrl+Z to undo
- Or place them again with SHIFT+Click

---

**That's it! You can now place waypoints with extreme ease! 🎉**
