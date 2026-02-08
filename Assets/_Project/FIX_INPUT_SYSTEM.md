# Fix Input System - Unity Editor Setup

The PlayerInputActions.inputactions file was removed because it was manually created incorrectly. Unity must generate this file properly.

Follow these steps to create the Input Actions asset in Unity Editor.

---

## Step 1: Create Input Actions Asset

### In Unity Editor:

1. **Right-click** in Project window (Assets/Scripts/Player/ folder)
2. **Select:** Create > Input Actions
3. **Name it:** `PlayerInputActions`
4. **Press Enter**

Unity will create a new `.inputactions` file and generate the C# class automatically.

---

## Step 2: Configure Input Actions

### Double-click `PlayerInputActions.inputactions` to open the Input Actions Editor

### A. Create Action Map

1. **Click** the "+" button next to "Action Maps"
2. **Name it:** `Player`
3. **Expand** the Player action map

### B. Add Move Action

1. **Click** the "+" button under the Player action map
2. **Type:** `Move`
3. **Action Type:** Value
4. **Control Type:** Vector 2
5. **Click** Add

### C. Add Jump Action

1. **Click** the "+" button under the Player action map
2. **Type:** `Jump`
3. **Action Type:** Button
4. **Control Type:** Button
5. **Click** Add

---

## Step 3: Bind Keys to Actions

### A. Bind WASD to Move Action

1. **Expand** the Move action (click the arrow)
2. **Click** the "+" button under "Bindings"
3. **Select:** 2D Vector Composite
4. **Expand** the Move > 2D Vector Composite

Now bind the 4 directions:

5. **Up binding:**
   - Click the "+" next to Up
   - Select: Keyboard > W Key

6. **Down binding:**
   - Click the "+" next to Down
   - Select: Keyboard > S Key

7. **Left binding:**
   - Click the "+" next to Left
   - Select: Keyboard > A Key

8. **Right binding:**
   - Click the "+" next to Right
   - Select: Keyboard > D Key

### B. Bind Spacebar to Jump Action

1. **Expand** the Jump action (click the arrow)
2. **Click** the "+" button under "Bindings"
3. **Select:** Keyboard > Space Key
4. **Add Press Interaction:**
   - Click the "+" next to Space Key
   - Select: Interaction > Press
   - This ensures jump only triggers on key press

---

## Step 4: Generate C# Class

1. **Click** the "Save Asset" button in the Input Actions Editor (top right)
2. **Click** "Generate C# Class" button
3. Unity will generate `PlayerInputActions.cs` automatically

**Note:** The generated class will be in the same folder as the `.inputactions` file.

---

## Step 5: Assign Input Actions to PlayerInput Component

1. **Select** the Player GameObject in Hierarchy
2. **Find** the Player Input component in Inspector
3. **Locate:** Input Action Asset field
4. **Drag** `PlayerInputActions.inputactions` from Project window to this field
5. **Unity** will automatically link the asset

---

## Step 6: Verify Setup

### In Player GameObject Inspector:

**PlayerInput Component:**
- Input Action Asset: PlayerInputActions (assigned)

**PlayerMovement Component:**
- Move Speed: 5.0
- Move Smooth Time: 0.1

**PlayerJump Component:**
- Jump Force: 7.0
- Ground Check Distance: 0.1
- Ground Layer: Ground

**PlayerController Component:**
- (Auto-finds components)

### In Unity Console:

- ✅ No errors about PlayerInputActions
- ✅ All scripts compiled successfully

---

## Step 7: Test Controls

1. **Click** Play button
2. **Move** with A/D keys
3. **Jump** with Spacebar

If it works, the Input System is properly configured!

---

## Troubleshooting

### "PlayerInputActions could not be found"

**Cause:** C# class not generated

**Fix:**
1. Open `PlayerInputActions.inputactions` editor
2. Click "Generate C# Class"
3. Wait for Unity to compile
4. Check that `PlayerInputActions.cs` exists

### "Input Action Asset not assigned"

**Cause:** Asset not linked in Inspector

**Fix:**
1. Select Player GameObject
2. Find PlayerInput component
3. Drag `PlayerInputActions.inputactions` to Input Action Asset field

### Move doesn't work (only one direction)

**Cause:** Binding not set up correctly

**Fix:**
1. Open Input Actions editor
2. Expand Move action
3. Expand 2D Vector Composite
4. Verify all 4 bindings (W, A, S, D) are set

### Jump doesn't work

**Cause:** Interaction not added or key not bound

**Fix:**
1. Open Input Actions editor
2. Expand Jump action
3. Verify Space key is bound
4. Verify Press Interaction is added

### Console still shows errors

**Cause:** PlayerInput.cs still has old references

**Fix:**
1. The file has been updated to accept InputActionAsset
2. Remove Player GameObject from scene
3. Re-add Player GameObject with all components
4. Assign Input Action Asset properly

---

## What Changed in PlayerInput.cs

### Before (Broken):
```csharp
private PlayerInputActions _inputActions;

private void Awake()
{
    _inputActions = new PlayerInputActions();
}
```

### After (Fixed):
```csharp
[SerializeField] private InputActionAsset _inputActionAsset;

private InputAction _moveAction;
private InputAction _jumpAction;
private InputActionMap _playerActionMap;

private void Awake()
{
    // Find actions from the assigned asset
    _playerActionMap = _inputActionAsset.FindActionMap("Player", true);
    _moveAction = _inputActionAsset.FindAction("Player/Move", true);
    _jumpAction = _inputActionAsset.FindAction("Player/Jump", true);
}
```

Now the asset is assigned in Inspector, not instantiated in code.

---

## Complete Setup Summary

After following all steps:

1. ✅ Input Actions asset created in Unity Editor
2. ✅ Player action map created
3. ✅ Move action (Vector2) with WASD bindings
4. ✅ Jump action (Button) with Space binding
5. ✅ C# class generated automatically
6. ✅ Asset assigned to PlayerInput component
7. ✅ All scripts compiled without errors
8. ✅ Player movement works in Play mode

---

## Next Steps

After Input System is fixed:

1. **Test** player movement with A/D + Space
2. **Adjust** move speed and jump force as needed
3. **Create** Player prefab from working GameObject
4. **Continue** with next feature: Camera Follow

---

**Need Help?**

- See: `Assets/Scripts/Player/README.md` for troubleshooting
- See: `Assets/_Project/SCENE_SETUP_PLAYER_MOVEMENT.md` for full setup
- Check Unity Console for specific error messages

---

**Status:** ✅ Ready for Unity Editor setup
**Time:** 5-10 minutes to configure
**Result:** Working player movement
