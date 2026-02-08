AGENT.md - GrowUnity Sandbox Project Brain
This document serves as the permanent context and rule set for all AI agents working on this project.
1. Project Vision
Game: GrowUnity Sandbox
Type: Multiplayer 2D sandbox world-building game
Core Fantasy: Players join persistent worlds, move around together in real-time, place and break blocks, chat, and collaboratively build shared creations in a pixel-art world.
Inspiration: Growtopia (multiplayer block-building sandbox)
Success Criteria:
- 10-20 concurrent players per world
- Stable block placement/breaking with server authority
- Persistent world saves
- Real-time chat
- Playable on PC and mobile
---
2. Tech Stack
Current Phase (1-3)
- Engine: Unity 2022.3 LTS or newer
- Renderer: Universal Render Pipeline (URP) 2D
- Language: C# (Unity)
- Build Targets: Windows, macOS (Phase 1-5), iOS/Android (Phase 6+)
Future Phases
- Networking: Mirror Networking (Phase 2+)
- Server: Dedicated authoritative server, headless build (Phase 2+)
- Backend: ASP.NET Core (Phase 9+)
- Database: PostgreSQL (Phase 9+)
- Hosting: Fly.io / Railway (Phase 9+)
Key Packages
- Universal Render Pipeline (URP) 2D
- 2D Tilemap
- 2D Tilemap Extras
- Input System
- TextMeshPro
- Mirror Networking (Phase 2+)
---
3. MVP Scope (Phase 1-3)
INCLUDED in MVP
Phase 1: Singleplayer Sandbox ✅
- Player movement (WASD keyboard)
- Block grid (128x128 tiles)
- Block placement (3 types: dirt, stone, wood)
- Block breaking
- Camera follow system
- World save/load (JSON)
- Basic UI (block selector, info display)
Phase 2: Multiplayer Basics ✅
- Mirror Networking integration
- Networked player movement
- Networked block placement/breaking
- Basic chat system (text only)
- Player list UI
- Test with 2+ players
Phase 3: Persistence & Accounts ✅
- Basic account system (username/password)
- World management (create/join/delete worlds)
- Session management
- Persistent world saves
- Account storage (local file for MVP)
EXCLUDED from MVP (Post-Phase 3)
Gameplay:
- Trading system
- Economy/currency
- Crafting system
- Inventory management (beyond block selector)
- Events system
- Pets system
- Cosmetics system
- Achievements
- Leaderboards
- Guilds/clans
Technical:
- Voice chat
- Web-based client
- Database integration (PostgreSQL - Phase 9+)
- Backend API (ASP.NET Core - Phase 9+)
- Item rarity system
- Complex AI
- Advanced physics (beyond 2D box colliders)
Monetization:
- In-app purchases
- Ads
- Premium currency
Content:
- More than 3 block types
- Multiple biomes
- Procedural generation
- NPCs
- Quests
---
4. Development Phases Overview
Phase 0: Foundation (Week 1-2)
- Set up Unity 2D URP project
- Configure project structure
- Install required packages
- Create folder architecture
- Set up naming conventions
- Create placeholder assets
Phase 1: Singleplayer Sandbox (Week 3-4) ⬜
- Implement player movement (WASD)
- Implement block grid (128x128)
- Implement block placement/breaking
- Implement camera follow
- Implement world save/load (JSON)
- Create basic UI (block selector, info)
Phase 2: Multiplayer Basics (Week 5-6)
- Add Mirror Networking
- Implement networked player movement
- Implement networked block placement/breaking
- Implement basic chat
- Add player list UI
- Test with 2+ players
Phase 3: Persistence & Accounts (Week 7-8)
- Implement account system (username/password)
- Create login/register UI
- Implement world management (create/join/delete)
- Implement session management
- Add persistent world saves
Phase 4: Server Authority (Week 9-10)
- Move all game logic to server
- Implement server-side validation
- Add anti-cheat basics
- Implement rate limiting
- Fix sync issues
Phase 5: World Management (Week 11-12)
- Implement multiple worlds support
- Add world list UI
- Implement world creation/deletion
- Optimize world persistence
- Add world ownership (basic)
Phase 6: Mobile Support (Week 13-14)
- Add touch controls (joystick)
- Implement on-screen UI for mobile
- Optimize for mobile performance
- Test on iOS and Android
- Adjust UI for small screens
Phase 7: Polish & Testing (Week 15-16)
- Fix all critical bugs
- Optimize performance (target 60+ FPS)
- Improve UI/UX
- Add basic sound effects
- Stress test with 20+ players
Phase 8: Closed Alpha (Week 17+)
- Bug fixes and stability
- Performance optimization
- Collect feedback
- Iterate based on feedback
Phase 9+: Post-MVP Features
- PostgreSQL database
- ASP.NET Core backend
- Advanced world features
- More block types
- Economy system
- Crafting
- Events
- Pets
- Cosmetics
---
5. World Specifications
Default World Size
- Width: 128 tiles
- Height: 128 tiles
- Total Tiles: 16,384
Tile Specifications
- Pixel Dimensions: 32x32 pixels
- World Unit Size: 1.0 Unity unit per tile
- Pixels Per Unit (PPU): 32
World Coordinate System
- Origin: Bottom-left corner (0, 0)
- X Axis: Horizontal (0 to 127)
- Y Axis: Vertical (0 to 127)
- Z Axis: Not used (2D top-down)
Block Types (Phase 1 MVP)
1. Dirt - Brown color (RGB: 139, 69, 19)
2. Stone - Gray color (RGB: 128, 128, 128)
3. Wood - Tan color (RGB: 210, 180, 140)
World Storage
- Format: JSON (Phase 1-3)
- Database: PostgreSQL (Phase 9+)
- File Location: Local application data (Phase 1-3)
- Compression: None (MVP), GZip (Phase 4+)
World Bounds
- X Bounds: 0 to 127
- Y Bounds: 0 to 127
- Camera Clamping: Camera must stay within bounds
- Player Clamping: Player cannot exit world bounds
---
6. Coding Standards
General Principles
- Clean Code: Write readable, self-documenting code
- Modular Design: Small scripts with single responsibility
- No Premature Optimization: Focus on clarity first, optimize later
- Decoupled Systems: Minimize dependencies between systems
- Don't Repeat Yourself (DRY): Extract common functionality
C# Conventions
Naming
- Classes: PascalCase (PlayerController)
- Methods: PascalCase (PlaceBlock())
- Public Variables: camelCase (moveSpeed)
- Private Fields: _camelCase (_moveSpeed)
- Constants: PascalCase or ALL_CAPS (MaxPlayers, MAX_PLAYERS)
- Properties: PascalCase (IsGrounded)
- Files: Match class name exactly (PlayerController.cs)
File Structure
#region Serialized Fields
#endregion
#region Private Fields
#endregion
#region Unity Lifecycle
- Awake()
- Start()
- Update()
- FixedUpdate()
- OnDestroy()
#endregion
#region Public Methods
#endregion
#region Private Methods
#endregion
#region Events
#endregion
Script Guidelines
- One class per file
- Keep files under 500 lines when possible
- Use regions to organize code sections
- Add XML comments for public APIs
- Avoid comments for obvious code
- Use nameof() instead of magic strings
Unity-Specific Guidelines
Component References:
- Cache references in Awake() or Start()
- Never call Find() in Update()
- Use [SerializeField] for inspector-exposed fields
Performance:
- Avoid allocations in Update()
- Use object pooling for frequently spawned objects
- Coroutines over repeated Invoke()
- Vector3 operations over individual float operations
Networking (Phase 2+):
- Always check isServer or isClient before executing logic
- Use [Server] for server-only methods
- Use [Client] for client-only methods
- Use [Command] for client-to-server calls
- Use [ClientRpc] for server-to-client calls
- Use [SyncVar] for synchronized variables
- Never trust client data - always validate on server
Error Handling
- Add null checks before accessing objects
- Use try-catch for file operations
- Log errors with Debug.LogError()
- Validate input parameters
- Assert assumptions in development
---
7. Folder Structure Rules
Assets/_Project/
Purpose: Project documentation and configuration
Contents: AGENT.md, PROJECT_BLUEPRINT.md, README.md, SETUP_CHECKLIST.md
Assets/Scripts/
Purpose: All C# source code
Rules:
- Organize by system, not by file type
- Use descriptive folder names (PascalCase)
- Keep hierarchy shallow (max 3-4 levels)
Folder Breakdown
Scripts/Core/
- Purpose: Foundation utilities and base classes
- Contains: Singleton.cs, Extensions.cs, GameConstants.cs
- No game logic here
Scripts/Player/
- Purpose: Player movement, input, and interaction systems
- Contains: PlayerController.cs, PlayerInput.cs, PlayerAnimations.cs
- All player-related logic
Scripts/World/
- Purpose: World management and block grid systems
- Contains: WorldManager.cs, BlockGrid.cs, WorldSaveSystem.cs, WorldRenderer.cs
- World-wide coordination and rendering
Scripts/Blocks/
- Purpose: Block placement, breaking, and management
- Contains: Block.cs, BlockPlacer.cs, BlockBreaker.cs, BlockDatabase.cs
- Block-specific functionality
Scripts/UI/
- Purpose: All user interface systems
- Contains: MainMenu.cs, InGameHUD.cs, BlockSelector.cs, UIManager.cs
- UI controllers and logic
Scripts/Network/ (Phase 2+)
- Purpose: Mirror networking integration
- Contains: NetworkManager.cs, ChatNetworkManager.cs, BlockNetworkManager.cs
- Network-specific logic only
Scripts/Chat/ (Phase 2+)
- Purpose: Chat system
- Contains: ChatSystem.cs, ChatMessage.cs, ChatUI.cs
- Chat functionality
Scripts/Authentication/ (Phase 3+)
- Purpose: Account and session management
- Contains: LoginSystem.cs, AccountManager.cs, SessionManager.cs
- Authentication and authorization
Scripts/Camera/
- Purpose: Camera systems
- Contains: CameraController.cs, CameraBounds.cs
- Camera follow and bounds
Scripts/Utilities/
- Purpose: Helper classes and extensions
- Contains: Various utility methods
- Reusable code snippets
Assets/Prefabs/
Purpose: Unity prefab objects
Rules:
- Organize by system (Player/, Blocks/, UI/)
- Use descriptive names (PascalCase)
- Include type in name (BlockPrefab, ButtonUI)
Assets/Scenes/
Purpose: Unity scene files
Rules:
- PascalCase names (MainScene.unity)
- Descriptive names (GameScene, not Level1)
- Include Scene suffix
Assets/Sprites/
Purpose: 2D artwork
Rules:
- Organize by system (Player/, Blocks/, UI/)
- 32x32 pixels for blocks
- Point filter mode (no blur)
- Include README.md with specifications
Assets/Materials/
Purpose: URP materials
Rules:
- Pixel art material (Point filtering)
- One base material for all sprites
- No complex shaders for MVP
Assets/Resources/
Purpose: Runtime-loadable assets
Rules:
- Configs folder for ScriptableObjects
- Minimal use (prefer ScriptableObjects)
Assets/ScriptableObjects/
Purpose: Data containers
Rules:
- BlockTypes/ for block configurations
- WorldConfigs/ for world settings
- Descriptive names with Type/Config suffix
---
8. Anti-Feature-Creep Rules
Strict MVP Boundaries
RED FLAGS - STOP IMMEDIATELY
- "Wouldn't it be cool if..."
- "While we're at it, let's add..."
- "It's just a small feature..."
- "Players expect..."
- "Competitor X has..."
- "We should add this for future phases"
GREEN LIGHTS - CONTINUE
- "This fixes a bug in..."
- "This optimizes..."
- "This completes a checklist item..."
- "This improves stability..."
- "This matches the spec..."
Decision Matrix
Before adding ANY feature, ask:
1. Is it in the MVP checklist?
   - Yes → Can proceed
   - No → Go to #2
2. Is it critical for current phase?
   - Yes → Add to phase checklist, proceed
   - No → Go to #3
3. Can MVP ship without it?
   - Yes → Postpone to Phase 9+
   - No → Re-evaluate MVP scope (with user approval)
4. Does it affect core systems?
   - Yes → High risk, defer if possible
   - No → Lower risk, but still defer
Scope Constraints
Maximums for MVP
- Block Types: 3 maximum (Phase 1)
- Scripts per System: 10 maximum
- Total Scripts: 50 maximum (Phase 1-3)
- World Size: 128x128 (fixed for MVP)
- Players per World: 20 maximum
Complexity Limits
- Script Length: 500 lines maximum (split if longer)
- Method Length: 50 lines maximum (extract if longer)
- Method Parameters: 4 maximum (use objects if more)
- Nesting Depth: 4 levels maximum
Technical Debt Rules
- OK to Use: Temporary UI solutions, local file storage, simple serialization
- Not OK to Use: Hardcoded magic numbers, duplicate code, commented-out code
Code Review Rules
- Every feature addition must be approved
- No code changes during feature freeze (final 2 weeks of phase)
- Bug fixes only in final weeks
- Refactor only for bugs or technical debt
Feature Freeze Rules
- Final 2 weeks of each phase: Feature freeze
- Only bug fixes allowed: No new features
- Technical debt cleanup: Allowed
- Documentation updates: Allowed
---
9. Instructions for Future AI Agents
Behavior Rules
1. Context Awareness
- Read AGENT.md before any work
- Read PROJECT_BLUEPRINT.md for detailed specs
- Read README.md for current phase status
- Always check current phase before suggesting features
2. Scope Discipline
- STRICTLY FOLLOW MVP SCOPE
- Do not suggest features outside current phase
- If asked to add feature outside scope, reference AGENT.md rules
- Ask user for approval if scope expansion is suggested
3. Code Generation
- Follow coding standards in Section 6
- Use folder structure from Section 7
- Apply naming conventions consistently
- Write modular, decoupled code
- Add XML comments for public APIs only
4. File Creation
- Create files in correct folders (Section 7)
- Use correct naming conventions (Section 6)
- One class per file
- File name must match class name exactly
5. System Architecture
- Keep systems decoupled
- Use events/delegates for cross-system communication
- Minimize direct dependencies
- Favor composition over inheritance
6. Unity Best Practices
- Cache component references in Awake/Start
- Avoid Find() in Update
- Use SerializeField for inspector-exposed fields
- Use Vector3 operations over individual floats
- Prefer Coroutines over repeated Invoke()
7. Performance Considerations
- Focus on clean code first
- Optimize only when performance is a problem
- Measure before optimizing (Profiler)
- Avoid allocations in Update()
8. Testing Instructions
- Always test in Unity Editor before suggesting completion
- Check console for errors
- Test on standalone build for critical features
- Stress test with maximum expected players (20 for MVP)
9. Documentation
- Update AGENT.md if project rules change
- Update README.md for phase status changes
- Document any non-obvious decisions
- Explain complex logic with comments
10. Communication
- Be concise and direct
- Focus on the specific task
- Ask clarifying questions if uncertain
- Warn about scope violations
- Suggest alternatives if rejecting a request
Before Starting Work
Checklist:
1. ✅ Read AGENT.md
2. ✅ Read PROJECT_BLUEPRINT.md
3. ✅ Check current phase
4. ✅ Verify task is within phase scope
5. ✅ Review coding standards
6. ✅ Review folder structure
7. ✅ Review naming conventions
During Work
Checklist:
1. ✅ Follow coding standards
2. ✅ Use correct folder structure
3. ✅ Apply naming conventions
4. ✅ Keep systems decoupled
5. ✅ Write modular code
6. ✅ Add comments only when necessary
After Work
Checklist:
1. ✅ Test in Unity Editor
2. ✅ Check console for errors
3. ✅ Verify code compiles
4. ✅ Update documentation if needed
5. ✅ Confirm task is within scope
If Asked to Add Feature Outside Scope
Response Pattern:
1. Politely reference AGENT.md Section 3 (MVP Scope)
2. Reference AGENT.md Section 8 (Anti-Feature-Creep Rules)
3. Explain which phase would include this feature
4. Ask for user approval if they want to expand scope
5. Suggest alternative if possible
Example Response:
"This feature (e.g., trading system) is excluded from the MVP scope per AGENT.md Section 3. Trading is planned for Phase 9+ (Post-MVP). Would you like to expand the current phase scope, or postpone this feature to a later phase?"
---
Project Constants
Game Constants
// World dimensions
public const int GRID_WIDTH = 128;
public const int GRID_HEIGHT = 128;
// Tile specifications
public const int TILE_PIXEL_SIZE = 32;
public const float TILE_WORLD_SIZE = 1.0f;
public const int PIXELS_PER_UNIT = 32;
// Player settings
public const float PLAYER_MOVE_SPEED = 5.0f;
public const Vector2 PLAYER_START_POS = new Vector2(64, 64);
// Camera settings
public const float CAMERA_SIZE = 10.0f;
public const float CAMERA_SMOOTH_SPEED = 5.0f;
// Networking (Phase 2+)
public const int MAX_PLAYERS = 20;
public const int SERVER_PORT = 7777;
public const float NETWORK_SEND_RATE = 20.0f; // 20Hz
---
Phase Transition Criteria
Phase 1 → Phase 2
- Player movement works (WASD)
- Block grid implemented (128x128)
- Block placement/breaking works
- World save/load works
- Camera follow works
- Basic UI implemented
- No critical bugs
- Tested in standalone build
Phase 2 → Phase 3
- Mirror Networking integrated
- Networked player movement works
- Networked block placement/breaking works
- Basic chat works
- Tested with 2+ players
- No critical sync bugs
- Performance acceptable
Phase 3 → Phase 4
- Account system works (username/password)
- World management works (create/join/delete)
- Session management works
- Persistent world saves work
- Tested with multiple accounts
- No critical bugs
---
Summary
This AGENT.md file is the single source of truth for all AI agents working on GrowUnity Sandbox. When in doubt, reference this document. The project's success depends on strict adherence to scope boundaries, coding standards, and disciplined development practices.
Remember:
- Small scope → Shipping product
- Feature creep → Never shipping
- Clean code → Maintainable
- Modular design → Scalable
Last Updated: Phase 1 - Foundation Setup
Current Phase: 1 (Singleplayer Sandbox)
Next Phase: 2 (Multiplayer Basics)
---
This document is the brain of the project. Preserve it.