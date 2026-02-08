```markdown
# Setup Checklist - GrowUnity Sandbox
Complete checklist to bootstrap the Unity project foundation for Phase 1 (Singleplayer Sandbox).
**Status:** 🟡 IN PROGRESS
**Target Date:** Week 2 (End of Phase 0)
**Estimated Time:** 4-6 hours
---
## Section 1: Unity Project Creation
### 1.1 Create Unity Project
- [x] Open Unity Hub
- [x] Click "New Project"
- [x] Select "2D (URP)" template
- [x] **Project Name:** `GrowUnitySandbox`
- [x] **Location:** Select appropriate directory
- [x] **Unity Version:** 2022.3 LTS or newer (recommended)
- [x] Click "Create" and wait for Unity to initialize
### 1.2 Verify Project Opens
- [x] Unity Hub shows the project
- [x] Click "Open" to launch Unity Editor
- [x] Editor opens without errors
- [x] No console errors on startup
- [x] Scene view displays correctly
- [x] Inspector panel works
---
## Section 2: Project Structure
### 2.1 Create _Project Folder
- [x] Navigate to `Assets/` in Project window
- [x] Right-click > Create > Folder
- [x] Name folder: `_Project`
- [x] Verify folder created at `Assets/_Project/`
### 2.2 Create Documentation Files (in _Project/)
- [x] Create `AGENT.md` in `Assets/_Project/`
- [x] Create `PROJECT_BLUEPRINT.md` in `Assets/_Project/`
- [x] Create `SETUP_CHECKLIST.md` in `Assets/_Project/` (this file)
- [x] Create `README.md` in `Assets/_Project/`
### 2.3 Create Core Scripts Folder
- [x] Create `Scripts/` folder in `Assets/`
- [x] Create `Scripts/Core/` folder
### 2.4 Create Game Scripts Folders
- [x] Create `Scripts/Player/` folder
- [x] Create `Scripts/World/` folder
- [x] Create `Scripts/Blocks/` folder
- [x] Create `Scripts/UI/` folder
- [x] Create `Scripts/Camera/` folder
### 2.5 Create Future Systems Folders (for Phase 2+)
- [x] Create `Scripts/Network/` folder
- [x] Create `Scripts/Chat/` folder
- [x] Create `Scripts/Authentication/` folder
### 2.6 Create Assets Folders
- [x] Create `Prefabs/` folder in `Assets/`
- [x] Create `Prefabs/Player/` folder
- [x] Create `Prefabs/Blocks/` folder
- [x] Create `Prefabs/UI/` folder
- [x] Create `Scenes/` folder in `Assets/` (may already exist)
- [x] Create `Sprites/` folder in `Assets/`
- [x] Create `Sprites/Player/` folder
- [x] Create `Sprites/Blocks/` folder
- [x] Create `Sprites/UI/` folder
- [x] Create `Materials/` folder in `Assets/`
- [x] Create `Resources/` folder in `Assets/`
- [x] Create `Resources/Configs/` folder
- [x] Create `ScriptableObjects/` folder in `Assets/`
- [x] Create `ScriptableObjects/BlockTypes/` folder
- [x] Create `ScriptableObjects/WorldConfigs/` folder
### 2.7 Verify Folder Structure
- [x] All folders created successfully
- [x] Folder names follow PascalCase
- [x] No accidental duplicate folders
- [x] Hierarchy is correct (3-4 levels max)
---
## Section 3: Unity Package Verification
### 3.1 Verify Core Packages
Open **Window > Package Manager** and verify:
- [x] **Universal RP** - Version 17.3.0 or newer installed ✅
- [x] **2D Tilemap** - Version 1.0.0 or newer installed ✅
- [x] **2D Tilemap Extras** - Version 6.0.1 or newer installed ✅
- [x] **2D Sprite** - Version 1.0.0 or newer installed ✅
- [x] **Input System** - Version 1.18.0 or newer installed ✅
- [x] **Test Framework** - Version 1.6.0 or newer installed ✅
- [x] **TextMeshPro** - Version 3.0+ installed ✅
### 3.2 Package Configuration
- [x] Set Input System to "Both" (old and new) for Phase 1
  - **Edit > Project Settings > Player > Other Settings > Active Input Handling**
  - Select "Both"
### 3.3 Mirror Networking (Phase 2 - SKIP for Phase 0)
- [ ] **SKIP THIS FOR NOW** - Mirror will be installed in Phase 2
---
## Section 4: Project Settings Configuration
### 4.1 Editor Settings
- [x] **Edit > Preferences > General**
  - [x] **Editor Language:** English (recommended)
  - [x] **Auto Refresh:** On
  - [x] **Enter Play Mode Options:** Enabled (for faster testing)
  - [x] **Compress Assets On Import:** On
### 4.2 Project Settings - Editor
- [x] **Edit > Project Settings > Editor**
  - [x] **Version Control:** Mode: Visible Meta Files
  - [x] **Asset Serialization:** Mode: Force Text
  - [x] **Default Behavior Mode:** 2D
### 4.3 Project Settings - Physics 2D
- [x] **Edit > Project Settings > Physics 2D**
  - [x] **Gravity Y:** -9.81 (default, won't affect top-down)
  - [x] **Default Solver Velocity Iterations:** 8
  - [x] **Default Solver Position Iterations:** 3
  - [x] **Queries Hit Triggers:** Check
  - [x] **Queries Start In Colliders:** Check
### 4.4 Project Settings - Time
- [x] **Edit > Project Settings > Time**
  - [x] **Fixed Timestep:** 0.02 (50 physics updates/second)
  - [x] **Maximum Allowed Timestep:** 0.1
### 4.5 Project Settings - Quality
- [x] **Edit > Project Settings > Quality**
  - [x] **Default Quality Level:** Fastest (for MVP performance)
  - [x] **VSync Count:** Don't Sync (target 60+ FPS)
### 4.6 Project Settings - Tags and Layers
- [x] **Edit > Project Settings > Tags and Layers**
**Add Tags:**
- [ ] Add Tag: `Player`
- [ ] Add Tag: `Block`
**Add Layers:**
- [ ] Layer 6: `Player`
- [ ] Layer 7: `Blocks`
- [ ] Layer 8: `UI`
### 4.7 Project Settings - Player
- [x] **Edit > Project Settings > Player**
**Resolution and Presentation:**
- [x] **Fullscreen Mode:** Windowed
- [x] **Default Screen Width:** 1920
- [x] **Default Screen Height:** 1080
- [ ] **Mac Retina Support:** Disabled (for performance)
**Other Settings:**
- [x] **Scripting Backend:** IL2CPP
- [x] **API Compatibility Level:** .NET Standard 2.1
- [x] **Active Input Handling:** Both (Phase 1-5)
### 4.8 Graphics Settings
- [x] **Edit > Project Settings > Graphics**
  - [x] **Scriptable Render Pipeline Settings:** URP Asset exists
  - [x] Verify 2D Renderer is configured
---
## Section 5: Initial Scene Setup
### 5.1 Rename SampleScene
- [x] Open `Assets/Scenes/SampleScene.unity`
- [x] **File > Save As...**
- [x] Navigate to `Assets/Scenes/`
- [x] Name: `MainScene.unity`
- [x] Click "Save"
- [x] Delete `SampleScene.unity` (optional)
### 5.2 Configure Main Camera
- [x] Select Main Camera in Hierarchy
- [x] **Inspector > Camera**
  - [x] **Position:** (0, 0, -10)
  - [x] **Rotation:** (0, 0, 0)
  - [x] **Scale:** (1, 1, 1)
  - [x] **Projection:** Orthographic
  - [x] **Size:** 10
  - [x] **Near Clip Plane:** 0.3
  - [x] **Far Clip Plane:** 1000
  - [x] **Background Color:** Dark Gray (50, 50, 50, 255)
### 5.3 Configure Directional Light
- [x] Select Directional Light in Hierarchy
- [x] **Inspector > Light**
  - [x] **Type:** 2D (or Directional)
  - [x] **Color:** White (255, 255, 255, 255)
  - [x] **Intensity:** 1.0
### 5.4 Create World GameObject
- [x] Right-click in Hierarchy > Create Empty
- [x] Name: `World`
- [x] **Position:** (0, 0, 0)
- [x] **Rotation:** (0, 0, 0)
- [x] **Scale:** (1, 1, 1)
### 5.5 Create Canvas for UI
- [] Right-click in Hierarchy > UI > Canvas
- [ ] **Inspector > Canvas**
  - [ ] **Render Mode:** Screen Space - Overlay
  - [ ] **Canvas Scaler:**
    - [ ] **UI Scale Mode:** Scale With Screen Size
    - [ ] **Reference Resolution:** (1920, 1080)
    - [ ] **Screen Match Mode:** Match Width or Height
    - [ ] **Match:** 0.5
- [ ] Verify EventSystem was created automatically
### 5.6 Create InGameHUD Panel
- [ ] Right-click on Canvas > UI > Panel
- [ ] Name: `InGameHUD`
- [ ] **Inspector > Rect Transform**
  - [ ] **Anchor Presets:** Stretch-stretch (all sides)
  - [ ] **Left/Right/Top/Bottom:** 0
  - [ ] **Position:** (0, 0)
  - [ ] **Size:** (1920, 1080)
  - [ ] **Pivot:** (0.5, 0.5)
- [ ] **Inspector > Canvas Renderer:** Default
- [ ] **Inspector > Image (Component):**
  - [ ] **Color:** Clear (0, 0, 0, 0) - transparent
### 5.7 Save Scene
- [ ] **File > Save** (or Ctrl+S / Cmd+S)
- [ ] Verify scene saved to `Assets/Scenes/MainScene.unity`
---
## Section 6: Placeholder Assets Creation
### 6.1 Create Placeholder Sprite for Player
- [ ] Open any image editor (Paint, GIMP, etc.)
- [ ] Create 32x32 pixel image
- [ ] Fill with solid color (blue: RGB 65, 105, 225)
- [ ] Save as `PlayerSprite.png`
- [ ] Import into `Assets/Sprites/Player/`
- [ ] Select sprite in Unity
- [ ] **Inspector > Import Settings:**
  - [ ] **Texture Type:** Sprite (2D and UI)
  - [ ] **Sprite Mode:** Single
  - [ ] **Pixels Per Unit:** 32
  - [ ] **Filter Mode:** Point (no filter)
  - [ ] **Compression:** None
  - [ ] **Max Size:** 512
  - [ ] **Format:** RGBA 32 Bit
  - [ ] **Generate Mip Maps:** Off
- [ ] Click "Apply"
### 6.2 Create Placeholder Sprite for Dirt Block
- [ ] Create 32x32 pixel image
- [ ] Fill with solid color (brown: RGB 139, 69, 19)
- [ ] Save as `Dirt.png`
- [ ] Import into `Assets/Sprites/Blocks/`
- [ ] Configure import settings (same as above)
### 6.3 Create Placeholder Sprite for Stone Block
- [ ] Create 32x32 pixel image
- [ ] Fill with solid color (gray: RGB 128, 128, 128)
- [ ] Save as `Stone.png`
- [ ] Import into `Assets/Sprites/Blocks/`
- [ ] Configure import settings (same as above)
### 6.4 Create Placeholder Sprite for Wood Block
- [ ] Create 32x32 pixel image
- [ ] Fill with solid color (tan: RGB 210, 180, 140)
- [ ] Save as `Wood.png`
- [ ] Import into `Assets/Sprites/Blocks/`
- [ ] Configure import settings (same as above)
### 6.5 Create README Files for Sprites
- [ ] Create `Assets/Sprites/Player/README.md` with asset guidelines
- [ ] Create `Assets/Sprites/Blocks/README.md` with asset specifications
- [ ] Create `Assets/Sprites/UI/README.md` with UI asset notes
---
## Section 7: Material Creation
### 7.1 Create Pixel Art Material
- [ ] Right-click in `Assets/Materials/` > Create > Material
- [ ] Name: `PixelArtMaterial`
- [ ] **Inspector:**
  - [ ] **Shader:** Universal Render Pipeline/2D/Sprite-Lit-Default
  - [ ] **Surface Type:** Transparent
  - [ ] **Blending Mode:** Normal
  - [ ] **Main Color:** White (255, 255, 255, 255)
- [ ] Apply material to all placeholder sprites
- [ ] Verify sprites look sharp (no blur)
---
## Section 8: Build Settings
### 8.1 Configure Build Settings
- [ ] **File > Build Settings...**
- [ ] **Scenes In Build:**
  - [ ] Add `Assets/Scenes/MainScene.unity`
  - [ ] Remove any other scenes
- [ ] **Platform:** PC, Mac & Linux Standalone
- [ ] **Target Platform:**
  - Windows: Windows
  - macOS: macOS
  - (Phase 6+) Add iOS, Android
- [ ] Click "Switch Platform" if needed
### 8.2 Test Build
- [ ] Click "Build" or "Build And Run"
- [ ] Choose build location
- [ ] Wait for build to complete
- [ ] Verify build runs without errors
- [ ] Test build opens correctly
- [ ] Close build
---
## Section 9: Utility Scripts (Foundation Only)
### 9.1 Create Singleton.cs
- [ ] Create script at `Assets/Scripts/Core/Singleton.cs`
- [ ] Copy Singleton pattern code (from PROJECT_BLUEPRINT)
- [ ] Verify script compiles without errors
- [ ] Verify script follows naming conventions
### 9.2 Create Extensions.cs
- [ ] Create script at `Assets/Scripts/Core/Extensions.cs`
- [ ] Copy utility extension methods code
- [ ] Verify script compiles without errors
- [ ] Verify script follows naming conventions
### 9.3 Create GameConstants.cs
- [ ] Create script at `Assets/Scripts/Core/GameConstants.cs`
- [ ] Define game-wide constants:
  ```csharp
  public const int GRID_WIDTH = 128;
  public const int GRID_HEIGHT = 128;
  public const int TILE_PIXEL_SIZE = 32;
  public const float TILE_WORLD_SIZE = 1.0f;
  public const int PIXELS_PER_UNIT = 32;
  public const float PLAYER_MOVE_SPEED = 5.0f;
  public const float CAMERA_SIZE = 10.0f;
  public const float CAMERA_SMOOTH_SPEED = 5.0f;
- [ ] Verify script compiles without errors
- [ ] Verify script follows naming conventions
---
Section 10: Documentation Verification
10.1 Verify AGENT.md
- [ ] AGENT.md exists in Assets/_Project/
- [ ] Contains project vision
- [ ] Contains tech stack
- [ ] Contains MVP scope
- [ ] Contains coding standards
- [ ] Contains folder structure rules
- [ ] Contains anti-feature-creep rules
- [ ] Contains AI agent instructions
10.2 Verify PROJECT_BLUEPRINT.md
- [ ] PROJECT_BLUEPRINT.md exists in Assets/_Project/
- [ ] Contains complete project plan
- [ ] Contains technical architecture
- [ ] Contains development phases
- [ ] Contains milestones roadmap
- [ ] Contains world specifications
- [ ] Contains deployment strategy
10.3 Verify README.md
- [ ] README.md exists in Assets/_Project/
- [ ] Contains project overview
- [ ] Contains current phase status
- [ ] Contains quick setup instructions
- [ ] Contains tech stack summary
10.4 Verify SETUP_CHECKLIST.md
- [ ] SETUP_CHECKLIST.md exists in Assets/_Project/
- [ ] All checkboxes are present
- [ ] Instructions are clear
- [ ] Can be used to bootstrap new project
---
Section 11: Final Verification
11.1 Console Check
- [ ] Open Unity Console window
- [ ] Click "Clear" to clear old messages
- [ ] Play scene (Ctrl+P / Cmd+P)
- [ ] Verify no new errors appear
- [ ] Stop scene (Ctrl+P / Cmd+P)
- [ ] Verify no errors in Console
11.2 Play Mode Test
- [ ] Enter Play mode
- [ ] Wait 5 seconds
- [ ] Exit Play mode
- [ ] Verify no crashes or errors
11.3 Build Test
- [ ] File > Build Settings...
- [ ] Click "Build"
- [ ] Choose build location
- [ ] Wait for build completion
- [ ] Verify build successful
- [ ] Run build executable
- [ ] Verify build opens without errors
- [ ] Close build
11.4 Project Clean
- [ ] Assets > Reimport All (if needed)
- [ ] Edit > Preferences > General > Clear Cache
- [ ] Close Unity
- [ ] Reopen Unity project
- [ ] Verify project opens correctly
- [ ] Verify no errors
---
Section 12: Naming Conventions Check
12.1 Folder Names
- [ ] All folders use PascalCase
- [ ] No spaces in folder names
- [ ] No underscores in folder names
- [ ] Descriptive folder names
12.2 File Names
- [ ] All scripts match class names exactly
- [ ] All sprites have proper extensions (.png)
- [ ] All materials have proper extensions (.mat)
- [ ] All scenes have proper extensions (.unity)
12.3 Class Names
- [ ] All classes use PascalCase
- [ ] No abbreviations
- [ ] Descriptive but concise
- [ ] Proper suffixes (Controller, Manager, System)
---
Section 13: Ready for Phase 1 Development
13.1 Prerequisites Checklist
- [ ] All folders created and named correctly
- [ ] All packages verified working
- [ ] MainScene configured and tested
- [ ] Naming conventions documented
- [ ] Placeholder assets imported
- [ ] Foundation scripts created
- [ ] Documentation complete
- [ ] Project builds successfully
13.2 Phase 1 Setup Complete
- [ ] All checkboxes in Sections 1-12 checked
- [ ] Project opens without errors
- [ ] Console is clean (no errors)
- [ ] Build successful
- [ ] Ready to start Phase 1 development
---
Summary
Total Checkboxes: 100+
Estimated Time: 4-6 hours
Status: 🟡 IN PROGRESS
Once all checkboxes are completed, the project is fully bootstrapped and ready for Phase 1 (Singleplayer Sandbox) development.
---
Next Steps
After completing this checklist:
1. Start Phase 1 Development
   - Implement PlayerController.cs (WASD movement)
   - Implement BlockGrid.cs (128x128 data structure)
   - Implement WorldRenderer.cs (visualize blocks)
   - Implement BlockPlacer.cs & BlockBreaker.cs
   - Implement CameraFollow.cs
   - Implement basic UI (InGameHUD.cs, BlockSelector.cs)
   - Implement WorldSaveSystem.cs (JSON save/load)
2. Reference Documentation
   - Keep AGENT.md open for rules
   - Reference PROJECT_BLUEPRINT.md for specs
   - Update SETUP_CHECKLIST.md as you complete tasks
3. Track Progress
   - Mark Phase 1 tasks as complete
   - Test frequently in Play mode
   - Build standalone to verify
   - Update documentation with learnings
---
Remember: This checklist is for bootstrapping the project only. No gameplay code should be written during this phase. Focus on setup, configuration, and foundation only.
Good luck with your indie game project! 🎮
---
Last Updated: Phase 0 - Foundation Setup
Current Status: In Progress
Next Milestone: Milestone 1 - Foundation Complete
---