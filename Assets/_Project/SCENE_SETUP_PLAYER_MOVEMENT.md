# Scene Setup - Player Movement

Quick setup guide to configure MainScene for player movement testing.

---

## 1. Set Up Layers

**Edit > Project Settings > Tags and Layers**

Add new layer at index 7:
- Layer 7: `Ground`

---

## 2. Create Player GameObject

### In Hierarchy:

1. Right-click > Create Empty
2. Name: `Player`
3. Transform:
   - Position: (0, 0, 0)
   - Rotation: (0, 0, 0)
   - Scale: (1, 1, 1)

### Add Components:

**Rigidbody2D:**
- Body Type: Dynamic
- Gravity Scale: 1.0
- Mass: 1.0
- Linear Drag: 0.0
- Angular Drag: 0.05
- Collision Detection: Discrete
- Sleeping Mode: Start Asleep

**BoxCollider2D:**
- Size: (0.8, 0.8)
- Offset: (0, 0)
- Is Trigger: unchecked

**PlayerInput:**
- (Auto-adds when script is added)

**PlayerMovement:**
- Move Speed: 5.0
- Move Smooth Time: 0.1

**PlayerJump:**
- Jump Force: 7.0
- Ground Check Distance: 0.1
- Ground Layer: Ground (Layer 7)

**PlayerController:**
- (Auto-adds when script is added)

---

## 3. Create Ground GameObject

### In Hierarchy:

1. Right-click > 2D Object > Sprite > Square
2. Name: `Ground`
3. Transform:
   - Position: (0, -2, 0)
   - Rotation: (0, 0, 0)
   - Scale: (10, 1, 1)
   - Order in Layer: 0

### Add Components:

**BoxCollider2D:**
- Size: (1, 1) (default)
- Offset: (0, 0)
- Is Trigger: unchecked

### Set Layer:
- Layer: Ground (Layer 7)

---

## 4. Configure Main Camera

### In Hierarchy:

Select Main Camera, then:

**Inspector > Camera:**
- Projection: Orthographic
- Size: 10
- Background Color: Dark Gray (50, 50, 50, 255)

**Inspector > Transform:**
- Position: (0, 0, -10)

---

## 5. Test Controls

**Play Mode Controls:**
- **A / D** - Move left/right
- **Spacebar** - Jump (only when on ground)

---

## 6. Verify Setup

Before playing, verify:

- [x] Player GameObject has all required components
- [x] Player position is above ground (0, 0)
- [x] Ground position is below player (0, -2)
- [x] Ground has BoxCollider2D
- [x] Ground layer is set to Ground (Layer 7)
- [x] PlayerJump Ground Layer is set to Ground (Layer 7)
- [x] No errors in Console
- [x] All scripts are compiled

---

## Common Issues & Fixes

### Player falls through ground immediately:
**Fix:** Check Ground Check Distance in PlayerJump (try 0.2)

### Player doesn't move:
**Fix:** Check PlayerController is enabled and components are linked

### Player jumps infinitely:
**Fix:** Check Ground Layer is set correctly in PlayerJump

### Movement is jerky:
**Fix:** Increase Move Smooth Time in PlayerMovement (try 0.2)

### Player moves too fast:
**Fix:** Decrease Move Speed in PlayerMovement (try 3.0)

---

## Save Scene

**File > Save** or **Ctrl+S / Cmd+S**

---

**Ready to test player movement!** 🎮

---

*Next: Implement Camera Follow system*
