# Dice Setup Guide - Visual Shuffle Effect

## 🎲 Updated Dice System

The dice now work with your setup:
- **Click**: The player's dice (in Dices folder)
- **Animates**: The dice number sprite (inside the Dice Container)
- **Effect**: Rapid shuffle through 1-6 with scale, rotation, and pop animations

---

## 📋 Setup Instructions

### For Each Dice (Yellow, Green, Red, Blue):

#### 1. Select the Player's Dice
- In hierarchy: `Canvas/Players/Dices/Yellow Dice`

#### 2. Add/Check LudoDiceController Component
- Should already have **LudoDiceController** component
- Should already have **Button** component

#### 3. Configure LudoDiceController Inspector

**Dice Configuration:**
- **Dice Color**: Set to matching color (Yellow/Green/Red/Blue)

**Dice Number Display:**
- **Dice Number Image**: 
  - Drag the dice number Image from **inside** the corresponding Dice Container
  - Example: For Yellow Dice → Drag `Canvas/Yellow's Dice Container/DiceNumberImage`
  - This is the Image component that shows the 1-6 sprites

**Dice Face Sprites (Size 6):**
- Element 0: Drag `1.png` from LODU folder
- Element 1: Drag `2.png` from LODU folder
- Element 2: Drag `3.png` from LODU folder
- Element 3: Drag `4.png` from LODU folder
- Element 4: Drag `5.png` from LODU folder
- Element 5: Drag `6.png` from LODU folder

**Animation Settings:**
- **Roll Duration**: 1 (how long the shuffle lasts)
- **Shuffle Speed**: 0.08 (speed between sprite changes)
- **Scale Curve**: Default (controls size animation)
- **Rotation Curve**: Default (controls spin animation)

**Visual Feedback:**
- **Highlight Effect**: (Optional) GameObject that shows when clickable
- **Active Color**: White (dice color when clickable)
- **Inactive Color**: Gray (dice color when not clickable)

---

## 🎬 Animation Effects

When you click a dice, the dice number inside the container will:

1. **Rapid Shuffle** (0.08s between changes)
   - Randomly cycles through all 6 dice faces
   - Gets slightly slower near the end

2. **Scale & Rotation** (1 second)
   - Scales up to 130% size
   - Rotates 360 degrees
   - Adds pulse effect during shuffle

3. **Dramatic Reveal** (0.4 seconds)
   - Shrinks to zero (0.1s)
   - Shows final result
   - Pops up with overshoot (0.3s)
   - Settles to normal scale (0.2s)

**Total Duration**: ~1.7 seconds

---

## 🔧 Customization

You can adjust these in the Inspector:

### Faster/Slower Roll
- **Roll Duration**: 
  - Shorter (0.5s) = quick roll
  - Longer (1.5s) = dramatic roll

### Shuffle Speed
- **Shuffle Speed**:
  - Smaller (0.05s) = faster blur effect
  - Larger (0.1s) = easier to see individual numbers

### Animation Style
- **Scale Curve**: 
  - Change the curve to control size animation
  - Default: EaseInOut from 1x to 1.3x scale
  
- **Rotation Curve**:
  - Change the curve to control spin
  - Default: Linear 0° to 360°

---

## ✅ Testing Checklist

1. **Click Yellow Dice** (in Dices folder)
   - ✅ Number inside Yellow's Dice Container shuffles
   - ✅ Animates with scale and rotation
   - ✅ Shows final result (1-6)

2. **Repeat for each dice:**
   - Green Dice → Green's Dice Container
   - Red Dice → Red's Dice Container
   - Blue Dice → Blue's Dice Container

3. **Visual Effects:**
   - ✅ Dice number grows larger during shuffle
   - ✅ Dice number spins/rotates
   - ✅ Pulses during shuffle
   - ✅ Shrinks then pops up for final result

---

## 🎯 Hierarchy Structure

```
Canvas/
├── Players/
│   └── Dices/
│       ├── Yellow Dice (has LudoDiceController) ← CLICK HERE
│       ├── Green Dice (has LudoDiceController) ← CLICK HERE
│       ├── Red Dice (has LudoDiceController) ← CLICK HERE
│       └── Blue Dice (has LudoDiceController) ← CLICK HERE
│
├── Yellow's Dice Container/
│   └── DiceNumberImage (Image component) ← ANIMATES HERE
│
├── Green's Dice Container/
│   └── DiceNumberImage (Image component) ← ANIMATES HERE
│
├── Red's Dice Container/
│   └── DiceNumberImage (Image component) ← ANIMATES HERE
│
└── Blue's Dice Container/
    └── DiceNumberImage (Image component) ← ANIMATES HERE
```

---

## 🐛 Troubleshooting

**Dice doesn't shuffle when clicked?**
- Check **Button** component is on the dice
- Check **Dice Number Image** is assigned in Inspector
- Check **Dice Face Sprites** are all assigned (1-6)
- Check Game Manager has enabled the dice

**Wrong container animates?**
- Make sure **Dice Number Image** points to the CORRECT container
- Yellow Dice → Yellow's Container
- Green Dice → Green's Container, etc.

**Animation looks weird?**
- Check **Roll Duration** (try 1.0)
- Check **Shuffle Speed** (try 0.08)
- Reset **Scale Curve** and **Rotation Curve** to defaults

**No sprites showing?**
- Check dice sprites (1-6) are in **Dice Face Sprites** array
- Check **Dice Number Image** has an Image component
- Check sprites are assigned in order: 1.png at index 0, 2.png at index 1, etc.

---

## 🎨 Visual Enhancements (Optional)

You can add these for extra polish:

### Glow Effect During Roll
- Add a **glow Image** behind the dice number
- Animate its alpha during the roll
- Fade out when showing final result

### Sound Effect
- Add **Audio Source** to dice
- Play "roll" sound when shuffle starts
- Play "result" sound when final number shows

### Particle Effect
- Add particles that spawn during shuffle
- Use color matching the player's color

---

**Setup complete! Click your dice in Play Mode to see the shuffle effect! 🎲**
