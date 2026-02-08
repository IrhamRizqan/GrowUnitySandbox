# Player Movement Setup Guide

This folder contains scripts for player movement and input handling.

---

## Files

### PlayerInput.cs
Handles Unity Input System integration and broadcasts input events.

### PlayerInputActions.inputactions
Unity Input Actions asset defining:
- Move: WASD keys (horizontal/vertical)
- Jump: Spacebar

### PlayerMovement.cs
Handles horizontal movement with smooth acceleration.

### PlayerJump.cs
Handles jumping mechanics with ground detection.

### PlayerController.cs
Coordinates between input, movement, and jump systems.

---

## Scene Setup Instructions

### 1. Create Player GameObject

1. In Hierarchy, right-click > Create Empty
2. Name it `Player`
3. Set Position: (0, 0, 0)

### 2. Add Components to Player

**Rigidbody2D:**
- Add Component > Physics 2D > Rigidbody 2D
- Settings:
  - Body Type: Dynamic
  - Gravity Scale: 1.0
  - Mass: 1.0
  - Linear Drag: 0.0
  - Angular Drag: 0.05
  - Collision Detection: Discrete

**BoxCollider2D:**
- Add Component > Physics 2D > Box Collider 2D
- Settings:
  - Size: (0.8, 0.8)
  - Offset: (0, 0)
  - Is Trigger: unchecked

**PlayerInput:**
- Add Component > Scripts > Player Input
- (No settings needed)

**PlayerMovement:**
- Add Component > Scripts > Player Movement
- Settings:
  - Move Speed: 5.0
  - Move Smooth Time: 0.1

**PlayerJump:**
- Add Component > Scripts > Player Jump
- Settings:
  - Jump Force: 7.0
  - Ground Check Distance: 0.1
  - Ground Layer: Default (or create "Ground" layer)

**PlayerController:**
- Add Component > Scripts > Player Controller
- (No settings needed - auto-finds components)

### 3. Create Ground GameObject (for jumping test)

1. In Hierarchy, right-click > 2D Object > Sprite > Square
2. Name it `Ground`
3. Set Position: (0, -2, 0)
4. Set Scale: (10, 1, 1)
5. Add BoxCollider2D
6. Add Component > Tag Manager > Set Tag to "Ground" (optional)

### 4. Test Controls

**Move:**
- A / D - Move left/right
- W / S - Up/down (vertical input, works but not used yet)

**Jump:**
- Spacebar - Jump (only when grounded)

---

## How It Works

### Input Flow:
```
Keyboard Input → PlayerInputActions → PlayerInput → Events
                                                            ↓
                                                    PlayerController
                                                            ↓
                                        ┌───────────────┴───────────────┐
                                        ↓                               ↓
                                PlayerMovement                  PlayerJump
                                        ↓                               ↓
                                Apply Velocity               Apply Jump Force
                                        ↓                               ↓
                                    Rigidbody2D ←───────────────────┘
                                        ↓
                                    Player Moves
```

### Single Responsibility:

- **PlayerInput:** Only handles input detection and event broadcasting
- **PlayerMovement:** Only handles horizontal velocity
- **PlayerJump:** Only handles jump force and ground detection
- **PlayerController:** Only coordinates between systems

---

## Troubleshooting

### Player doesn't move:
1. Check PlayerController is enabled
2. Check PlayerInput is enabled
3. Check Console for errors
4. Verify Input Actions are properly configured

### Player doesn't jump:
1. Check PlayerJump component settings
2. Check Ground Layer is set correctly
3. Check Ground Check Distance value
4. Verify ground has Collider2D

### Player falls through ground:
1. Increase Ground Check Distance in PlayerJump
2. Check Collider2D size and position
3. Increase Rigidbody2D Mass

### Movement is too fast/slow:
1. Adjust Move Speed in PlayerMovement component
2. Adjust Move Smooth Time for different feel

### Jump is too high/low:
1. Adjust Jump Force in PlayerJump component
2. Adjust Gravity Scale in Rigidbody2D

---

## Next Steps

After player movement is working:

1. Create Player prefab from Player GameObject
2. Add player sprite (32x32 pixel art)
3. Implement Camera Follow system
4. Add player animations (idle, run, jump)

---

**For more information, see:**
- `Assets/_Project/AGENT.md` - Project rules and coding standards
- `Assets/_Project/PROJECT_BLUEPRINT.md` - Full project plan
