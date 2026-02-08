```markdown
# Setup Checklist - GrowUnity Sandbox
Complete checklist to bootstrap the Unity project foundation for Phase 1 (Singleplayer Sandbox).
**Status:** 🟡 IN PROGRESS
**Target Date:** Week 2 (End of Phase 0)
**Estimated Time:** 4-6 hours
---
## Section 1: Unity Project Creation
### 1.1 Create Unity Project
- [ ] Open Unity Hub
- [ ] Click "New Project"
- [ ] Select "2D (URP)" template
- [ ] **Project Name:** `GrowUnitySandbox`
- [ ] **Location:** Select appropriate directory
- [ ] **Unity Version:** 2022.3 LTS or newer (recommended)
- [ ] Click "Create" and wait for Unity to initialize
### 1.2 Verify Project Opens
- [ ] Unity Hub shows the project
- [ ] Click "Open" to launch Unity Editor
- [ ] Editor opens without errors
- [ ] No console errors on startup
- [ ] Scene view displays correctly
- [ ] Inspector panel works
---
## Section 2: Project Structure
### 2.1 Create _Project Folder
- [ ] Navigate to `Assets/` in Project window
- [ ] Right-click > Create > Folder
- [ ] Name folder: `_Project`
- [ ] Verify folder created at `Assets/_Project/`
### 2.2 Create Documentation Files (in _Project/)
- [ ] Create `AGENT.md` in `Assets/_Project/`
- [ ] Create `PROJECT_BLUEPRINT.md` in `Assets/_Project/`
- [ ] Create `SETUP_CHECKLIST.md` in `Assets/_Project/` (this file)
- [ ] Create `README.md` in `Assets/_Project/`
### 2.3 Create Core Scripts Folder
- [ ] Create `Scripts/` folder in `Assets/`
- [ ] Create `Scripts/Core/` folder
### 2.4 Create Game Scripts Folders
- [ ] Create `Scripts/Player/` folder
- [ ] Create `Scripts/World/` folder
- [ ] Create `Scripts/Blocks/` folder
- [ ] Create `Scripts/UI/` folder
- [ ] Create `Scripts/Camera/` folder
### 2.5 Create Future Systems Folders (for Phase 2+)
- [ ] Create `Scripts/Network/` folder
- [ ] Create `Scripts/Chat/` folder
- [ ] Create `Scripts/Authentication/` folder
### 2.6 Create Assets Folders
- [ ] Create `Prefabs/` folder in `Assets/`
- [ ] Create `Prefabs/Player/` folder
- [ ] Create `Prefabs/Blocks/` folder
- [ ] Create `Prefabs/UI/` folder
- [ ] Create `Scenes/` folder in `Assets/` (may already exist)
- [ ] Create `Sprites/` folder in `Assets/`
- [ ] Create `Sprites/Player/` folder
- [ ] Create `Sprites/Blocks/` folder
- [ ] Create `Sprites/UI/` folder
- [ ] Create `Materials/` folder in `Assets/`
- [ ] Create `Resources/` folder in `Assets/`
- [ ] Create `Resources/Configs/` folder
- [ ] Create `ScriptableObjects/` folder in `Assets/`
- [ ] Create `ScriptableObjects/BlockTypes/` folder
- [ ] Create `ScriptableObjects/WorldConfigs/` folder
### 2.7 Verify Folder Structure
- [ ] All folders created successfully
- [ ] Folder names follow PascalCase
- [ ] No accidental duplicate folders
- [ ] Hierarchy is correct (3-4 levels max)
---
## Section 3: Unity Package Verification
### 3.1 Verify Core Packages
Open **Window > Package Manager** and verify:
- [ ] **Universal RP** - Version 17.3.0 or newer installed ✅
- [ ] **2D Tilemap** - Version 1.0.0 or newer installed ✅
- [ ] **2D Tilemap Extras** - Version 6.0.1 or newer installed ✅
- [ ] **2D Sprite** - Version 1.0.0 or newer installed ✅
- [ ] **Input System** - Version 1.18.0 or newer installed ✅
- [ ] **Test Framework** - Version 1.6.0 or newer installed ✅
- [ ] **TextMeshPro** - Version 3.0+ installed ✅
### 3.2 Package Configuration
- [ ] Set Input System to "Both" (old and new) for Phase 1
  - **Edit > Project Settings > Player > Other Settings > Active Input Handling**
  - Select "Both"
### 3.3 Mirror Networking (Phase 2 - SKIP for Phase 0)
- [ ] **SKIP THIS FOR NOW** - Mirror will be installed in Phase 2
---
## Section 4: Project Settings Configuration
### 4.1 Editor Settings
- [ ] **Edit > Preferences > General**
  - [ ] **Editor Language:** English (recommended)
  - [ ] **Auto Refresh:** On
  - [ ] **Enter Play Mode Options:** Enabled (for faster testing)
  - [ ] **Compress Assets On Import:** On
### 4.2 Project Settings - Editor
- [ ] **Edit > Project Settings > Editor**
  - [ ] **Version Control:** Mode: Visible Meta Files
  - [ ] **Asset Serialization:** Mode: Force Text
  - [ ] **Default Behavior Mode:** 2D
### 4.3 Project Settings - Physics 2D
- [ ] **Edit > Project Settings > Physics 2D**
  - [ ] **Gravity Y:** -9.81 (default, won't affect top-down)
  - [ ] **Default Solver Velocity Iterations:** 8
  - [ ] **Default Solver Position Iterations:** 3
  - [ ] **Queries Hit Triggers:** Check
  - [ ] **Queries Start In Colliders:** Check
### 4.4 Project Settings - Time
- [ ] **Edit > Project Settings > Time**
  - [ ] **Fixed Timestep:** 0.02 (50 physics updates/second)
  - [ ] **Maximum Allowed Timestep:** 0.1
### 4.5 Project Settings - Quality
- [ ] **Edit > Project Settings > Quality**
  - [ ] **Default Quality Level:** Fastest (for MVP performance)
  - [ ] **VSync Count:** Don't Sync (target 60+ FPS)
### 4.6 Project Settings - Tags and Layers
- [ ] **Edit > Project Settings > Tags and Layers**
**Add Tags:**
- [ ] Add Tag: `Player`
- [ ] Add Tag: `Block`
**Add Layers:**
- [ ] Layer 6: `Player`
- [ ] Layer 7: `Blocks`
- [ ] Layer 8: `UI`
### 4.7 Project Settings - Player
- [ ] **Edit > Project Settings > Player**
**Resolution and Presentation:**
- [ ] **Fullscreen Mode:** Windowed
- [ ] **Default Screen Width:** 1920
- [ ] **Default Screen Height:** 1080
- [ ] **Mac Retina Support:** Disabled (for performance)
**Other Settings:**
- [ ] **Scripting Backend:** IL2CPP
- [ ] **API Compatibility Level:** .NET Standard 2.1
- [ ] **Active Input Handling:** Both (Phase 1-5)
### 4.8 Graphics Settings
- [ ] **Edit > Project Settings > Graphics**
  - [ ] **Scriptable Render Pipeline Settings:** URP Asset exists
  - [ ] Verify 2D Renderer is configured
---
## Section 5: Initial Scene Setup
### 5.1 Rename SampleScene
- [ ] Open `Assets/Scenes/SampleScene.unity`
- [ ] **File > Save As...**
- [ ] Navigate to `Assets/Scenes/`
- [ ] Name: `MainScene.unity`
- [ ] Click "Save"
- [ ] Delete `SampleScene.unity` (optional)
### 5.2 Configure Main Camera
- [ ] Select Main Camera in Hierarchy
- [ ] **Inspector > Camera**
  - [ ] **Position:** (0, 0, -10)
  - [ ] **Rotation:** (0, 0, 0)
  - [ ] **Scale:** (1, 1, 1)
  - [ ] **Projection:** Orthographic
  - [ ] **Size:** 10
  - [ ] **Near Clip Plane:** 0.3
  - [ ] **Far Clip Plane:** 1000
  - [ ] **Background Color:** Dark Gray (50, 50, 50, 255)
### 5.3 Configure Directional Light
- [ ] Select Directional Light in Hierarchy
- [ ] **Inspector > Light**
  - [ ] **Type:** 2D (or Directional)
  - [ ] **Color:** White (255, 255, 255, 255)
  - [ ] **Intensity:** 1.0
### 5.4 Create World GameObject
- [ ] Right-click in Hierarchy > Create Empty
- [ ] Name: `World`
- [ ] **Position:** (0, 0, 0)
- [ ] **Rotation:** (0, 0, 0)
- [ ] **Scale:** (1, 1, 1)
### 5.5 Create Canvas for UI
- [ ] Right-click in Hierarchy > UI > Canvas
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