# Phase 1: Player Movement - Quick Start

Get player movement working in Unity in 10 minutes.

---

## What You Need

✅ All scripts are created  
✅ Setup guides are written  
✅ Ready to configure Unity scene

---

## 5-Minute Setup

### 1. Add Ground Layer (1 minute)

**Edit > Project Settings > Tags and Layers**
- Add Layer 7: `Ground`
- Click Save

### 2. Create Input Actions Asset (2 minutes)

**IMPORTANT:** Follow `Assets/_Project/FIX_INPUT_SYSTEM.md` for detailed steps

**Quick Version:**
1. **Right-click** in Assets/Scripts/Player/ folder
2. **Create > Input Actions**
3. **Name it:** `PlayerInputActions`
4. **Double-click** to open editor
5. **Create Player action map**
6. **Add Move action** (Vector2, WASD bindings)
7. **Add Jump action** (Button, Spacebar binding)
8. **Save** and **Generate C# Class**

### 3. Create Player GameObject (2 minutes)

**In Hierarchy:**
1. Right-click > Create Empty
2. Name: `Player`

**Add Components (in this order):**

**Rigidbody2D:**
- Body Type: Dynamic
- Gravity Scale: 1.0

**BoxCollider2D:**
- Size: (0.8, 0.8)

**PlayerInput:**
- Drag `PlayerInputActions.inputactions` to Input Action Asset field
- (Asset created in step 2)

**PlayerMovement:**
- Move Speed: 5.0
- Move Smooth Time: 0.1

**PlayerJump:**
- Jump Force: 7.0
- Ground Check Distance: 0.1
- Ground Layer: Ground

**PlayerController:**
- (auto-finds when added)

### 3. Create Ground GameObject (1 minute)

**In Hierarchy:**
1. Right-click > 2D Object > Sprite > Square
2. Name: `Ground`
3. Position: (0, -2, 0)
4. Scale: (10, 1, 1)
5. Add BoxCollider2D
6. Set Layer: Ground

### 4. Test (1 minute)

**Click Play**

Controls:
- **A / D** - Move left/right
- **Spacebar** - Jump (when on ground)

---

## Verify It Works

Before playing, check:

- [ ] PlayerInputActions.asset created (step 2)
- [ ] Player position: (0, 0, 0)
- [ ] Ground position: (0, -2, 0)
- [ ] Player has Rigidbody2D
- [ ] Player has BoxCollider2D
- [ ] Player has PlayerInput component
- [ ] PlayerInput Input Action Asset assigned
- [ ] Player has PlayerMovement component
- [ ] Player has PlayerJump component
- [ ] Player has PlayerController component
- [ ] Ground has BoxCollider2D
- [ ] Ground layer is set to "Ground"
- [ ] PlayerJump Ground Layer is set to "Ground"
- [ ] No errors in Console

---

## Troubleshooting

**Compile errors about PlayerInputActions:**
- See: `Assets/_Project/FIX_INPUT_SYSTEM.md`
- Create Input Actions asset properly in Unity Editor
- Generate C# class after creating asset

**Player doesn't move:**
- Check PlayerController is enabled
- Check PlayerInput is enabled
- Check Input Action Asset is assigned in PlayerInput component
- Check Console for errors

**Player doesn't jump:**
- Check PlayerJump Ground Layer is set to "Ground"
- Check Ground Check Distance (try 0.2)
- Check Ground has correct layer

**Player falls through ground:**
- Increase Ground Check Distance to 0.2
- Check Collider2D size and position

---

## Next Steps

### After It Works:

1. **Create Player Prefab**
   - Drag Player to `Assets/Prefabs/Player/`
   - Name: `PlayerPrefab.prefab`

2. **Add Player Sprite**
   - Import 32x32 sprite
   - Add SpriteRenderer component
   - Set to Point filter, 32 PPU

3. **Implement Camera Follow**
   - Create CameraController.cs
   - Smooth follow player

---

## Files Created

### Scripts
- `Assets/Scripts/Core/GameConstants.cs`
- `Assets/Scripts/Player/PlayerInput.cs` (updated to accept InputActionAsset)
- `Assets/Scripts/Player/PlayerMovement.cs`
- `Assets/Scripts/Player/PlayerJump.cs`
- `Assets/Scripts/Player/PlayerController.cs`

### Documentation
- `Assets/Scripts/Player/README.md` - Detailed setup guide
- `Assets/_Project/SCENE_SETUP_PLAYER_MOVEMENT.md` - Scene configuration
- `Assets/_Project/PLAYER_MOVEMENT_COMPLETE.md` - Implementation summary
- `Assets/_Project/FIX_INPUT_SYSTEM.md` - Input System fix guide
- `Assets/_Project/INPUT_SYSTEM_FIX_SUMMARY.md` - Fix summary

**Note:** PlayerInputActions.asset must be created in Unity Editor (see FIX_INPUT_SYSTEM.md)

---

## Controls

| Action | Key |
|---------|-----|
| Move Left | A |
| Move Right | D |
| Jump | Spacebar |

---

## Configuration

If you want different feel:

**Faster movement:** Increase Move Speed (try 7.0)  
**Slower movement:** Decrease Move Speed (try 3.0)  
**Higher jump:** Increase Jump Force (try 10.0)  
**Lower jump:** Decrease Jump Force (try 5.0)  
**Smoother movement:** Increase Move Smooth Time (try 0.2)  

---

## Need Help?

**Input System Fix:** `Assets/_Project/FIX_INPUT_SYSTEM.md` ⭐ START HERE FIRST
**Detailed Setup:** `Assets/Scripts/Player/README.md`  
**Scene Configuration:** `Assets/_Project/SCENE_SETUP_PLAYER_MOVEMENT.md`  
**Implementation Details:** `Assets/_Project/PLAYER_MOVEMENT_COMPLETE.md`  

---

**Status:** ✅ Ready to use  
**Time to Setup:** 5-10 minutes  
**Difficulty:** Beginner-friendly

**IMPORTANT:** Follow `Assets/_Project/FIX_INPUT_SYSTEM.md` to create Input Actions asset in Unity Editor FIRST!

---

**Start testing! 🎮**
