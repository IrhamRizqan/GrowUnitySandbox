 GrowUnity Sandbox - Project Blueprint
Complete technical and project blueprint for multiplayer 2D sandbox game inspired by Growtopia.
 Table of Contents
1. [Project Vision](#1-project-vision)
2. [Technical Architecture](#2-technical-architecture)
3. [Unity Project Structure](#3-unity-project-structure)
4. [Core Game Systems](#4-core-game-systems)
5. [Development Phases](#5-development-phases)
6. [Milestones Roadmap](#6-milestones-roadmap)
7. [World Specifications](#7-world-specifications)
8. [Performance Targets](#8-performance-targets)
9. [Deployment Strategy](#9-deployment-strategy)
---
 1. Project Vision
 Game Title (Working)
**GrowUnity Sandbox**
 Vision Statement
A minimal multiplayer 2D sandbox game where players join persistent worlds, move around together in real-time, place and break blocks, chat, and collaboratively build shared creations. The MVP focuses on the core fantasy of cooperative building in a shared pixel-art world.
 Success Criteria
- 10-20 concurrent players per world
- Stable block placement/breaking with server authority
- Persistent world saves
- Real-time chat functionality
- Playable on PC and mobile platforms
- 60+ FPS performance target
 Inspiration
- **Primary:** Growtopia (multiplayer block-building sandbox)
- **Secondary:** Minecraft (voxel-based world building)
- **Tertiary:** Terraria (2D sandbox exploration)
 Differentiators
- Simpler, more accessible than Growtopia
- Focus on core building mechanics
- Clean, modern tech stack (Unity 2022+, Mirror)
- Cross-platform support from start
---
 2. Technical Architecture
 Overall Architecture
┌─────────────────┐         ┌─────────────────┐
│   Unity Client  │◄───────►│  Mirror Server  │
│  (URP 2D Game)  │ TCP/UDP │   (Headless)    │
│  - Windows      │         │  - Headless     │
│  - macOS        │         │  - Linux        │
│  - iOS (Phase 6)│         │  - Docker       │
│  - Android (P6) │         └─────────────────┘
└─────────────────┘                  │
                                    ▼
                              ┌─────────────────┐
                              │   PostgreSQL    │
                              │  (Phase 9+)    │
                              └─────────────────┘
### Client-Side Architecture
Unity Client
├── Presentation Layer
│   ├── UGUI (Canvas, Panels, Buttons)
│   ├── 2D Rendering (URP, Sprites, Tilemap)
│   └── Camera System (Follow, Bounds)
│
├── Game Logic Layer
│   ├── Player Systems (Movement, Input)
│   ├── World Systems (BlockGrid, WorldManager)
│   ├── Block Systems (Placement, Breaking)
│   └── Chat System (Phase 2+)
│
├── Networking Layer (Phase 2+)
│   ├── Mirror NetworkManager (Client)
│   ├── NetworkTransforms (Player sync)
│   ├── RPCs (Client→Server commands)
│   └── SyncVars (Server→Client sync)
│
└── Input Layer
    ├── Old Input System (WASD for PC)
    └── New Input System (Touch for mobile)
### Server-Side Architecture (Phase 2+)
Mirror Server (Headless)
├── Network Layer
│   ├── NetworkManager (Server)
│   ├── Connection Manager
│   └── Message Handling
│
├── Game Logic Layer
│   ├── Player Manager (Spawn, Despawn)
│   ├── World Manager (BlockGrid)
│   ├── Chat Manager (Broadcasting)
│   └── Validation System (Anti-cheat)
│
├── Persistence Layer (Phase 3+)
│   ├── World Save/Load System
│   ├── Account Storage (Phase 3)
│   └── Session Management
│
└── Rate Limiting
    ├── Block Placement Rate
    ├── Chat Message Rate
    └── Connection Rate
### Data Flow Examples
#### Block Placement Flow (Phase 1)
Player Click → PlaceBlock() → Update Grid → Re-render World
#### Block Placement Flow (Phase 2+)
Player Click → CommandPlaceBlock() → Server Validate → Update Grid → 
ClientRpcUpdateBlock() → All Clients Update
#### Chat Message Flow (Phase 2+)
Player Type → CommandSendChat() → Server Validate → Broadcast → 
ClientRpcReceiveChat() → All Clients Display
### Technology Stack
#### Core Technologies
- **Engine:** Unity 2022.3 LTS or newer
- **Renderer:** Universal Render Pipeline (URP) 2D
- **Language:** C# (.NET Standard 2.1)
- **Build Targets:** Windows, macOS, iOS, Android
#### Networking (Phase 2+)
- **Framework:** Mirror Networking (MIT License)
- **Transport:** KCP (UDP-based, reliable)
- **Architecture:** Authoritative server
- **Send Rate:** 20 Hz (50ms intervals)
#### Backend (Phase 9+)
- **API:** ASP.NET Core 8.0+
- **ORM:** Entity Framework Core
- **Database:** PostgreSQL 15+
- **Caching:** Redis (optional)
#### Hosting
- **Development:** Local headless builds
- **Staging:** Railway / Fly.io
- **Production:** AWS / Azure / Railway
- **CDN:** CloudFlare (optional)
---
## 3. Unity Project Structure
### Complete Folder Architecture
Assets/
├── _Project/                          # Project documentation
│   ├── AGENT.md                       # AI agent brain
│   ├── PROJECT_BLUEPRINT.md           # This file
│   ├── SETUP_CHECKLIST.md             # Bootstrap checklist
│   └── README.md                      # Repository overview
│
├── Scripts/                           # All C# scripts
│   ├── Core/                          # Foundation utilities
│   │   ├── Singleton.cs               # Singleton pattern base
│   │   ├── Extensions.cs              # Utility extension methods
│   │   └── GameConstants.cs           # Game-wide constants
│   │
│   ├── Player/                        # Player systems (Phase 1)
│   │   ├── PlayerController.cs        # Player movement logic
│   │   ├── PlayerInput.cs             # Input handling (WASD)
│   │   └── PlayerAnimations.cs        # Animation controller
│   │
│   ├── World/                         # World systems (Phase 1)
│   │   ├── WorldManager.cs            # World coordination
│   │   ├── BlockGrid.cs               # 128x128 grid data
│   │   ├── WorldSaveSystem.cs         # Save/load functionality
│   │   └── WorldRenderer.cs           # Render block visuals
│   │
│   ├── Blocks/                        # Block systems (Phase 1)
│   │   ├── Block.cs                   # Block data structure
│   │   ├── BlockPlacer.cs             # Place block logic
│   │   ├── BlockBreaker.cs            # Break block logic
│   │   └── BlockDatabase.cs           # Block type registry
│   │
│   ├── Network/                       # Network systems (Phase 2)
│   │   ├── NetworkManager.cs          # Mirror network manager
│   │   ├── PlayerNetworkManager.cs    # Player spawning/sync
│   │   ├── WorldNetworkManager.cs     # World state sync
│   │   ├── ChatNetworkManager.cs      # Chat message broadcasting
│   │   └── BlockNetworkManager.cs     # Block change broadcasting
│   │
│   ├── Chat/                          # Chat systems (Phase 2)
│   │   ├── ChatSystem.cs              # Chat management
│   │   ├── ChatMessage.cs             # Message data structure
│   │   └── ChatUI.cs                  # Chat interface
│   │
│   ├── Authentication/                # Auth systems (Phase 3)
│   │   ├── LoginSystem.cs             # Login logic
│   │   ├── AccountManager.cs          # Account data management
│   │   ├── SessionManager.cs          # Session tracking
│   │   └── AccountStorage.cs          # File-based storage (MVP)
│   │
│   ├── UI/                            # UI systems (Phase 1)
│   │   ├── MainMenu.cs                # Main menu controller
│   │   ├── InGameHUD.cs               # In-game interface
│   │   ├── BlockSelector.cs           # Block selection UI
│   │   ├── LoginPanel.cs              # Login interface (Phase 3)
│   │   ├── WorldSelectPanel.cs        # World list (Phase 3)
│   │   └── UIManager.cs               # UI state management
│   │
│   └── Camera/                        # Camera systems (Phase 1)
│       ├── CameraController.cs        # Follow player
│       └── CameraBounds.cs            # Clamp to world bounds
│
├── Prefabs/                           # Unity prefabs
│   ├── Player/
│   │   └── PlayerPrefab.prefab        # Player game object
│   │
│   ├── Blocks/
│   │   ├── DirtBlock.prefab           # Dirt block (brown)
│   │   ├── StoneBlock.prefab          # Stone block (gray)
│   │   └── WoodBlock.prefab           # Wood block (tan)
│   │
│   └── UI/
│       ├── BlockSelectorUI.prefab     # Block selection interface
│       ├── InGameHUD.prefab           # HUD prefab
│       ├── LoginPanel.prefab          # Login UI (Phase 3)
│       └── WorldSelectPanel.prefab    # World list UI (Phase 3)
│
├── Scenes/                            # Unity scenes
│   ├── MainScene.unity                # Main game scene (Phase 1)
│   ├── MainMenuScene.unity            # Main menu (Phase 3)
│   └── (More scenes Phase 3+)
│
├── Sprites/                           # 2D artwork
│   ├── Player/
│   │   ├── PlayerSprite.png           # 32x32 character
│   │   ├── PlayerIdle.png             # Idle animation
│   │   ├── PlayerRun.png              # Run animation
│   │   └── README.md                  # Asset guidelines
│   │
│   ├── Blocks/
│   │   ├── Dirt.png                   # 32x32 dirt block
│   │   ├── Stone.png                  # 32x32 stone block
│   │   ├── Wood.png                   # 32x32 wood block
│   │   └── README.md                  # Asset specifications
│   │
│   └── UI/
│       ├── ButtonNormal.png
│       ├── ButtonHover.png
│       ├── ButtonPressed.png
│       ├── PanelBackground.png
│       ├── SelectorBackground.png
│       └── README.md                  # UI asset notes
│
├── Materials/                         # URP materials
│   ├── PixelArtMaterial.mat           # Point filtering material
│   ├── DirtBlockMaterial.mat          # Dirt block material
│   ├── StoneBlockMaterial.mat         # Stone block material
│   └── WoodBlockMaterial.mat          # Wood block material
│
├── Resources/                         # Runtime-loadable assets
│   └── Configs/
│       ├── GameConfig.asset           # ScriptableObject settings
│       ├── PlayerConfig.asset         # Player settings
│       └── WorldConfig.asset         # World settings
│
└── ScriptableObjects/                 # Data containers
    ├── BlockTypes/
    │   ├── DirtBlockType.asset        # Dirt block config
    │   ├── StoneBlockType.asset       # Stone block config
    │   └── WoodBlockType.asset        # Wood block config
    │
    └── WorldConfigs/
        ├── DefaultWorldConfig.asset   # World settings
        └── LargeWorldConfig.asset     # Larger worlds (Phase 4+)
### Folder Purpose Reference
| Folder | Purpose | Phase | Scripts Count (Target) |
|--------|---------|-------|------------------------|
| `_Project` | Documentation | ✅ Setup | 0 |
| `Scripts/Core` | Foundation utilities | ✅ Setup | 3 |
| `Scripts/Player` | Player movement & input | 1 | 3 |
| `Scripts/World` | World grid & saving | 1 | 4 |
| `Scripts/Blocks` | Block placement/breaking | 1 | 4 |
| `Scripts/UI` | All UI systems | 1 | 3 |
| `Scripts/Camera` | Camera follow system | 1 | 2 |
| `Scripts/Network` | Mirror networking | 2 | 5 |
| `Scripts/Chat` | Chat system | 2 | 3 |
| `Scripts/Authentication` | Account & sessions | 3 | 4 |
| `Prefabs` | Instantiated objects | 1 | 3 |
| `Scenes` | Game scenes | ✅ Setup | 2 |
| `Sprites` | 2D artwork | ✅ Setup | 12+ |
| `Materials` | URP materials | ✅ Setup | 4 |
| `Resources/Configs` | Runtime config | ✅ Setup | 3 |
| `ScriptableObjects` | Data containers | 1 | 5 |
---
## 4. Core Game Systems
### System Overview
#### 4.1 Core/Utility Systems
**Singleton.cs**
- Generic singleton pattern base class
- Thread-safe instance access
- Auto-cleanup on application quit
**Extensions.cs**
- Vector2/Vector3 extensions (grid conversion, distance)
- List extensions (shuffle, random element)
- Layer mask extensions
- GameObject extensions
**GameConstants.cs**
- World dimensions (128x128)
- Tile specifications (32x32, 1.0 world unit)
- Player settings (speed, spawn position)
- Camera settings (size, smoothing)
- Network settings (Phase 2+)
#### 4.2 Player Systems
**PlayerController.cs**
- WASD movement handling
- Velocity-based movement
- Collision detection
- Facing direction tracking
- Jump logic (optional for side-scrolling variant)
**PlayerInput.cs**
- Old Input System integration (Input.GetAxis)
- New Input System integration (InputAction)
- Touch input support (Phase 6+)
- Input state caching
**PlayerAnimations.cs**
- Sprite animation management
- State machine (idle, run, jump)
- Animation event handling
#### 4.3 World Systems
**WorldManager.cs**
- Coordinate world logic
- Initialize block grid
- Manage world state
- Broadcast world updates (Phase 2+)
**BlockGrid.cs**
- 2D array for block storage (128x128)
- Block type tracking
- Empty/solid state tracking
- Coordinate conversion methods
- Block existence checks
**WorldSaveSystem.cs**
- Serialize world to JSON
- Deserialize world from JSON
- File I/O operations
- Error handling and validation
- Auto-save scheduling
**WorldRenderer.cs**
- Render visible blocks
- Optimize rendering (culling)
- Handle block updates
- Manage visual state
#### 4.4 Block Systems
**Block.cs**
- Block data structure
- Block type reference
- Position coordinates
- Solid/empty state
- Metadata (optional)
**BlockPlacer.cs**
- Place block at grid position
- Validate placement rules
- Check for existing blocks
- Update block grid
- Trigger visual updates
**BlockBreaker.cs**
- Remove block from grid
- Validate breaking rules
- Check block existence
- Update block grid
- Trigger visual updates
**BlockDatabase.cs**
- Registry of block types
- Block type lookup by ID
- Block properties retrieval
- Block type validation
#### 4.5 Network Systems (Phase 2+)
**NetworkManager.cs**
- Mirror NetworkManager wrapper
- Connection management
- Player spawning logic
- Network configuration
**PlayerNetworkManager.cs**
- Network player spawning
- Player synchronization
- NetworkTransform configuration
- Player state sync
**WorldNetworkManager.cs**
- World state synchronization
- Block update broadcasting
- Initial world state sync
- Delta updates (Phase 4+)
**ChatNetworkManager.cs**
- Chat message broadcasting
- Message validation
- Rate limiting
- Message history management
**BlockNetworkManager.cs**
- Block placement RPCs
- Block breaking RPCs
- Validation on server
- Client update broadcasting
#### 4.6 Chat Systems (Phase 2+)
**ChatSystem.cs**
- Message queue management
- Message formatting
- Command parsing (/help, /who)
- Message history
**ChatMessage.cs**
- Message data structure
- Player name
- Message text
- Timestamp
- Message type (normal, system, command)
**ChatUI.cs**
- Chat display UI
- Message input field
- Scroll management
- Auto-scroll to new messages
#### 4.7 Authentication Systems (Phase 3+)
**LoginSystem.cs**
- Username validation
- Password hashing (simple for MVP)
- Login logic
- Registration logic
**AccountManager.cs**
- Account data structure
- Account validation
- Account lookup
- Account creation
**SessionManager.cs**
- Session tracking
- Session expiration
- Player-to-session mapping
- Session cleanup
**AccountStorage.cs**
- File-based account storage
- JSON serialization
- File I/O operations
- Error handling
#### 4.8 UI Systems
**MainMenu.cs**
- Main menu navigation
- Scene transitions
- Play button logic (Phase 3+)
**InGameHUD.cs**
- In-game UI management
- Player position display
- Selected block display
- Player list (Phase 2+)
**BlockSelector.cs**
- Block selection UI
- Button click handling
- Selected block tracking
- Visual feedback
**LoginPanel.cs** (Phase 3+)
- Login form UI
- Input validation
- Login button logic
- Registration toggle
**WorldSelectPanel.cs** (Phase 3+)
- World list display
- World creation UI
- World join logic
- World delete logic
**UIManager.cs**
- UI state management
- Panel visibility control
- UI event coordination
- Scene UI setup/teardown
#### 4.9 Camera Systems
**CameraController.cs**
- Follow target logic
- Smooth movement (Lerp)
- Target tracking
- Offset management
**CameraBounds.cs**
- World bounds clamping
- Prevent camera from leaving world
- Smooth edge approach
- Aspect ratio consideration
---
## 5. Development Phases
### Phase 0: Foundation (Week 1-2) ✅ SETUP
**Goal:** Set up project structure and tooling
**Tasks:**
- Create Unity 2D URP project
- Install required packages (URP, Tilemap, Input System, etc.)
- Set up folder architecture
- Define naming conventions
- Create placeholder assets
- Configure project settings
- Set up Git repository
**Deliverables:**
- Working Unity project
- Complete folder structure
- All packages installed
- Placeholder sprites (32x32)
- Pixel art material configured
- Project settings documented
**Definition of Done:**
- Unity project opens without errors
- MainScene runs successfully
- All folders created per naming conventions
- Packages verified working
- Builds to Windows without errors
---
### Phase 1: Singleplayer Core (Week 3-4) ⬜
**Goal:** Implement core single-player sandbox mechanics
**Tasks:**
1. **Player Movement**
   - Implement WASD movement (old Input System)
   - Add Rigidbody2D physics
   - Add collision detection
   - Implement facing direction
2. **Block Grid System**
   - Create 128x128 block grid (2D array)
   - Implement block type tracking
   - Implement coordinate conversion (world ↔ grid)
3. **Block Placement/Breaking**
   - Implement block placement (mouse click)
   - Implement block breaking (right-click)
   - Add 3 block types (dirt, stone, wood)
   - Implement validation (within bounds, not occupied)
4. **Camera System**
   - Implement camera follow player
   - Implement camera bounds clamping
   - Add smooth movement
5. **World Save/Load**
   - Implement JSON serialization
   - Implement save to file
   - Implement load from file
   - Add auto-save (every 60 seconds)
6. **Basic UI**
   - Block selector UI (3 buttons)
   - Player position display
   - Selected block indicator
**Deliverables:**
- Working player movement
- Functional block grid
- Block placement/breaking
- Camera follow system
- World save/load
- Basic UI
**Definition of Done:**
- Player can move around world with WASD
- Can place 3 different block types
- Can break placed blocks
- Camera follows player smoothly
- World saves and loads correctly
- UI displays player position and selected block
- Tested in standalone build
**Tech Specs:**
- Move speed: 5.0 units/sec
- Grid size: 128x128
- Block types: 3 (dirt, stone, wood)
- Camera size: 10 (covers ~20x20 blocks)
- Save format: JSON
---
### Phase 2: Multiplayer Basics (Week 5-6)
**Goal:** Add Mirror Networking and basic multiplayer features
**Tasks:**
1. **Mirror Integration**
   - Install Mirror Networking package
   - Configure NetworkManager
   - Set up KCP transport
   - Create headless server build target
2. **Networked Player**
   - Add NetworkIdentity to player
   - Implement NetworkTransform
   - Add client-side prediction
   - Add interpolation for smooth movement
3. **Player Spawning**
   - Implement player spawning on connect
   - Implement player despawn on disconnect
   - Add player prefab registration
4. **Networked Blocks**
   - Move block logic to server
   - Implement RPC for place block
   - Implement RPC for break block
   - Add server-side validation
   - Broadcast block updates to all clients
5. **Chat System**
   - Implement chat message structure
   - Add chat input UI
   - Implement chat RPC (client→server)
   - Implement chat broadcast (server→all clients)
   - Add chat display UI
6. **Player List UI**
   - Display connected players
   - Update on connect/disconnect
   - Show player names
**Deliverables:**
- Working multiplayer
- Networked player movement
- Networked block placement/breaking
- Basic chat system
- Player list UI
**Definition of Done:**
- Multiple players can connect to server
- Players see each other move smoothly
- Block changes sync across all clients
- Chat messages appear for all players
- Player list shows connected players
- Tested with 3+ players locally
- Headless server works
**Tech Specs:**
- Network send rate: 20 Hz
- Max players: 20
- Port: 7777
- Transport: KCP
- Chat rate limit: 1 message/sec
---
### Phase 3: Persistence & Accounts (Week 7-8)
**Goal:** Add account system and world management
**Tasks:**
1. **Account System**
   - Create account data structure
   - Implement username validation
   - Implement password hashing (simple SHA256 for MVP)
   - Create file-based account storage
   - Add account lookup/creation
2. **Login System**
   - Create login UI
   - Implement login logic
   - Implement registration logic
   - Add validation feedback
   - Handle login errors
3. **Session Management**
   - Track active sessions
   - Map players to accounts
   - Handle session expiration
   - Clean up stale sessions
4. **World Management**
   - Implement world creation
   - Implement world listing
   - Implement world deletion
   - Add world name input UI
   - Add world list UI
5. **World Persistence**
   - Auto-save worlds on disconnect
   - Save world per-player data (who placed what)
   - Load world on join
   - Implement world backup
6. **Menu System**
   - Create main menu scene
   - Implement scene transitions
   - Add login panel
   - Add world select panel
   - Add play/join logic
**Deliverables:**
- Working account system
- Login/register functionality
- World management UI
- Persistent world saves
- Main menu system
**Definition of Done:**
- Can create account with username/password
- Can login with existing account
- Can create new world
- Can join existing world
- Can delete owned worlds
- World saves persist after server restart
- Tested with multiple accounts
- Menu navigation works
**Tech Specs:**
- Password hash: SHA256
- Account storage: JSON file
- World storage: JSON file
- Max worlds per account: 10 (MVP)
- Session timeout: 30 min
---
### Phase 4: Server Authority & Optimization (Week 9-10)
**Goal:** Move all logic to server, add anti-cheat, optimize
**Tasks:**
1. **Server Authority**
   - Move all game logic to server
   - Remove client-side game logic
   - Implement client-side prediction for movement
   - Implement reconciliation
2. **Anti-Cheat**
   - Add server-side validation for all actions
   - Implement movement validation
   - Implement block placement validation
   - Add speed hack detection
   - Add rate limiting
3. **Rate Limiting**
   - Block placement rate limit (5 blocks/sec)
   - Block breaking rate limit (5 blocks/sec)
   - Chat rate limit (1 message/sec)
   - Connection rate limit (1 attempt/sec)
4. **Optimization**
   - Implement block update batching
   - Use delta updates instead of full sync
   - Optimize network traffic
   - Implement spatial partitioning (optional)
   - Add object pooling for UI elements
5. **Bug Fixes**
   - Fix sync issues
   - Fix lag compensation
   - Fix desync problems
   - Fix edge cases
**Deliverables:**
- Full server authority
- Anti-cheat measures
- Rate limiting
- Performance optimizations
- Bug fixes
**Definition of Done:**
- All game logic runs on server
- Cannot place blocks when not authorized
- Movement is validated by server
- Rate limits prevent spam
- Network traffic optimized
- No critical sync bugs
- Performance acceptable with 20 players
**Tech Specs:**
- Block placement rate: 5/sec
- Chat rate: 1/sec
- Validation tick rate: 20 Hz
- Prediction window: 100ms
---
### Phase 5: Advanced World Features (Week 11-12)
**Goal:** Add world ownership, permissions, more block types
**Tasks:**
1. **World Ownership**
   - Track world creator
   - Add owner permissions
   - Add co-owner system (optional)
   - Implement world locking
2. **Permissions System**
   - Define permission levels (owner, guest)
   - Implement permission checks
   - Add ban system (optional)
   - Add kick system (optional)
3. **More Block Types**
   - Add 5-10 additional block types
   - Implement block properties (solid, transparent, background)
   - Add block variants (color variations)
   - Create block icons
4. **World Templates**
   - Create empty world template
   - Create starter world template
   - Add world type selection
   - Implement template loading
5. **World Statistics**
   - Track blocks placed
   - Track players visited
   - Track play time
   - Display statistics
**Deliverables:**
- World ownership system
- Permissions system
- More block types (5-10)
- World templates
- World statistics
**Definition of Done:**
- World has owner
- Owner can set permissions
- More block types available
- Can create world from template
- Statistics tracked and displayed
- Permissions enforced
**Tech Specs:**
- Max block types: 10
- Permission levels: 2 (owner, guest)
- World templates: 2-3
- Template format: JSON
---
### Phase 6: Mobile Support (Week 13-14)
**Goal:** Add touch controls, optimize for mobile
**Tasks:**
1. **Touch Controls**
   - Add virtual joystick for movement
   - Add touch-to-place blocks
   - Add touch-to-break blocks
   - Add block selection UI for touch
   - Implement swipe gestures (optional)
2. **Mobile UI**
   - Redesign UI for small screens
   - Add on-screen buttons
   - Adjust font sizes
   - Optimize touch targets
   - Add landscape orientation lock
3. **Mobile Optimization**
   - Reduce draw calls
   - Optimize textures
   - Implement LOD (Level of Detail)
   - Adjust quality settings
   - Optimize battery usage
4. **Platform-Specific**
   - Configure iOS build settings
   - Configure Android build settings
   - Add platform-specific code (if needed)
   - Test on real devices
5. **Performance Testing**
   - Test on iPhone (mid-range)
   - Test on Android (mid-range)
   - Profile performance
   - Optimize bottlenecks
   - Adjust quality presets
**Deliverables:**
- Touch controls
- Mobile-optimized UI
- iOS build working
- Android build working
- Performance optimized
**Definition of Done:**
- Can play full game with touch only
- UI works on small screens
- Performance acceptable on mid-range mobile
- Build and deploy to iOS
- Build and deploy to Android
- Tested on real devices
**Tech Specs:**
- Target iOS: 13.0+
- Target Android: API 33+
- Target FPS: 30-60 FPS
- Draw calls: < 100
- Memory: < 500MB
---
### Phase 7: Polish & Testing (Week 15-16)
**Goal:** Fix bugs, improve UX, stress test
**Tasks:**
1. **Bug Fixes**
   - Fix all critical bugs
   - Fix sync issues
   - Fix edge cases
   - Fix UI glitches
   - Fix performance issues
2. **UX Improvements**
   - Improve UI responsiveness
   - Add visual feedback
   - Improve animations
   - Add sound effects (optional)
   - Improve tutorial/hints
3. **Polish**
   - Add particle effects (optional)
   - Add screen shake (optional)
   - Add sound effects (simple)
   - Improve visuals
   - Add transitions
4. **Stress Testing**
   - Test with 20 players
   - Test world capacity
   - Test network stability
   - Test under lag
   - Test memory usage
5. **Documentation**
   - Update README
   - Add player guide
   - Update AGENT.md
   - Document API (if needed)
   - Create changelog
**Deliverables:**
- Bug-fixed game
- Improved UX
- Polish elements
- Stress test results
- Updated documentation
**Definition of Done:**
- No critical bugs
- UX improved
- Tested with 20+ players
- Performance acceptable
- Documentation updated
- Ready for alpha testing
**Tech Specs:**
- Max players tested: 20
- Target FPS: 60+ (desktop), 30+ (mobile)
- Memory: < 500MB
- Network: Stable with 100ms ping
---
### Phase 8: Closed Alpha (Week 17+)
**Goal:** Deploy, collect feedback, iterate
**Tasks:**
1. **Deployment**
   - Deploy server to hosting
   - Prepare test builds
   - Set up analytics (optional)
   - Create feedback system
   - Prepare crash reporting
2. **Alpha Testing**
   - Recruit testers
   - Distribute builds
   - Collect feedback
   - Monitor server
   - Track bugs
3. **Iteration**
   - Prioritize feedback
   - Fix critical issues
   - Implement requested features
   - Balance gameplay
   - Adjust performance
4. **Analytics**
   - Track player retention
   - Track session length
   - Track block placement rates
   - Track chat activity
   - Analyze feedback
**Deliverables:**
- Deployed game
- Alpha testers engaged
- Feedback collected
- Issues prioritized
- Analytics data
**Definition of Done:**
- Server deployed and stable
- Testers playing game
- Feedback coming in
- Critical issues being fixed
- Analytics tracking working
**Tech Specs:**
- Hosting: Railway / Fly.io
- Analytics: Unity Analytics (optional)
- Testers: 20-50
- Alpha duration: 2-4 weeks
---
### Phase 9+: Post-MVP Features (Future)
**Goal:** Add advanced features, scale up
**Potential Features:**
- PostgreSQL database integration
- ASP.NET Core backend API
- Trading system
- Economy/currency
- Crafting system
- Inventory management
- Events system
- Pets system
- Cosmetics system
- Achievements
- Leaderboards
- Guilds/clans
- Voice chat
- More block types (50+)
- Biomes
- Procedural generation
- NPCs
- Quests
- Monetization (optional)
---
## 6. Milestones Roadmap
### Milestone 1: Foundation Complete (End of Phase 0)
**Date:** Week 2
**Goal:** Project setup and structure
**Deliverables:**
- ✅ Unity 2D URP project created
- ✅ Required packages installed
- ✅ Folder structure created
- ✅ Naming conventions defined
- ✅ Placeholder assets created
- ✅ Project settings configured
- ✅ AGENT.md created
- ✅ PROJECT_BLUEPRINT.md created
- ✅ README.md created
**Definition of Done:**
- Unity project opens without errors
- MainScene runs successfully
- All folders created per conventions
- All packages verified working
- Builds to Windows without errors
**Success Metrics:**
- Setup time: < 1 week
- No console errors
- Builds successfully
---
### Milestone 2: Core Gameplay (End of Phase 1)
**Date:** Week 4
**Goal:** Single-player sandbox
**Deliverables:**
- ✅ Player movement (WASD)
- ✅ Block grid (128x128)
- ✅ Block placement/breaking
- ✅ Camera follow
- ✅ World save/load (JSON)
- ✅ Basic UI (block selector, info)
**Definition of Done:**
- Player moves with WASD
- Can place 3 block types
- Can break blocks
- Camera follows smoothly
- World saves and loads
- UI displays position and selected block
**Success Metrics:**
- Movement smooth (no stutter)
- Placement instant (no lag)
- Save/load < 1 second
- 60+ FPS on desktop
- No critical bugs
---
### Milestone 3: Multiplayer Basic (End of Phase 2)
**Date:** Week 6
**Goal:** Basic multiplayer
**Deliverables:**
- ✅ Mirror Networking integrated
- ✅ Networked player movement
- ✅ Networked block placement/breaking
- ✅ Basic chat system
- ✅ Player list UI
- ✅ Headless server
**Definition of Done:**
- Multiple players connect
- See each other move
- Block changes sync
- Chat messages broadcast
- Player list shows players
- Headless server works
**Success Metrics:**
- Tested with 3+ players
- Sync smooth (no rubber-banding)
- Chat messages instant
- < 100ms perceived lag
- Stable with 20 players
---
### Milestone 4: Authentication & Worlds (End of Phase 3)
**Date:** Week 8
**Goal:** Accounts and world management
**Deliverables:**
- ✅ Account system (username/password)
- ✅ Login/register UI
- ✅ World management (create/join/delete)
- ✅ Persistent world saves
- ✅ Main menu system
**Definition of Done:**
- Can create account
- Can login
- Can create world
- Can join world
- World persists
- Menu navigation works
**Success Metrics:**
- Account creation < 1 second
- Login < 1 second
- World create < 2 seconds
- World load < 2 seconds
- Tested with 10+ accounts
---
### Milestone 5: Server Authority (End of Phase 4)
**Date:** Week 10
**Goal:** Full server authority and optimization
**Deliverables:**
- ✅ All logic on server
- ✅ Client-side prediction
- ✅ Anti-cheat measures
- ✅ Rate limiting
- ✅ Performance optimizations
**Definition of Done:**
- Server validates all actions
- Cannot place unauthorized blocks
- Movement validated
- Rate limits enforced
- Network optimized
**Success Metrics:**
- Network traffic reduced 50%
- No sync issues
- Rate limits effective
- 20 players stable
- < 50ms sync lag
---
### Milestone 6: Mobile Support (End of Phase 6)
**Date:** Week 14
**Goal:** iOS and Android support
**Deliverables:**
- ✅ Touch controls
- ✅ Mobile UI
- ✅ iOS build
- ✅ Android build
- ✅ Mobile optimization
**Definition of Done:**
- Play with touch only
- UI works on mobile
- iOS builds deploy
- Android builds deploy
- Performance acceptable
**Success Metrics:**
- Build size < 100MB
- 30+ FPS on mobile
- Touch responsive
- No crashes
- Tested on real devices
---
### Milestone 7: Alpha Ready (End of Phase 7)
**Date:** Week 16
**Goal:** Polished and tested
**Deliverables:**
- ✅ All bugs fixed
- ✅ UX improved
- ✅ Polish elements
- ✅ Stress tested
- ✅ Documentation updated
**Definition of Done:**
- No critical bugs
- UX improved
- Tested with 20+ players
- Performance acceptable
- Documentation complete
**Success Metrics:**
- Zero critical bugs
- < 10 minor bugs
- 60+ FPS (desktop)
- 30+ FPS (mobile)
- Positive tester feedback
---
### Milestone 8: Closed Alpha (End of Phase 8)
**Date:** Week 17+
**Goal:** Deploy and test with real players
**Deliverables:**
- ✅ Server deployed
- ✅ Test builds distributed
- ✅ Feedback collected
- ✅ Analytics tracking
- ✅ Issues prioritized
**Definition of Done:**
- Server stable
- Testers engaged
- Feedback coming
- Issues tracked
- Analytics working
**Success Metrics:**
- Server uptime > 95%
- 20-50 testers
- 100+ feedback items
- Retention > 50% after 1 week
- Critical issues < 5
---
## 7. World Specifications
### World Dimensions
**Default World Size:**
- Width: 128 tiles
- Height: 128 tiles
- Total tiles: 16,384
**World Coordinate System:**
- Origin: Bottom-left (0, 0)
- X axis: 0 to 127 (horizontal)
- Y axis: 0 to 127 (vertical)
- Z axis: Not used (2D top-down)
### Tile Specifications
**Pixel Dimensions:**
- Size: 32x32 pixels
- Format: PNG
- Color depth: 32-bit RGBA
**World Unit Size:**
- One tile = 1.0 Unity world unit
- Player size: 0.8 units (slightly smaller than tile)
- Camera size: 10 units (covers ~20x20 tiles)
**Pixels Per Unit (PPU):**
- Import setting: 32
- Matches tile pixel size
### Block Types (MVP)
**Phase 1 Block Types:**
1. **Dirt**
   - ID: 0
   - Color: Brown (RGB: 139, 69, 19)
   - Properties: Solid
   - Description: Basic ground block
2. **Stone**
   - ID: 1
   - Color: Gray (RGB: 128, 128, 128)
   - Properties: Solid
   - Description: Basic wall block
3. **Wood**
   - ID: 2
   - Color: Tan (RGB: 210, 180, 140)
   - Properties: Solid
   - Description: Building block
**Phase 5+ Block Types:**
4. **Grass** - Green, solid
5. **Water** - Blue, transparent, no collision
6. **Sand** - Yellow, solid
7. **Ice** - Light blue, slippery
8. **Lava** - Red, dangerous
9. **Gold** - Yellow, shiny
10. **Diamond** - Light blue, precious
### World Data Structure
**Block Grid (C#):**
```csharp
// 2D array of block IDs
Block[,] _blockGrid = new Block[128, 128];
// Block structure
public class Block
{
    public int blockType;  // 0 = empty, 1 = dirt, etc.
    public bool isSolid;
    public Vector2Int position;
}
World Save Format (JSON):
{
  worldName: MyWorld,
  width: 128,
  height: 128,
  blocks: [
    {x: 0, y: 0, type: 1},
    {x: 1, y: 0, type: 1},
    ...
  ],
  createdDate: 2025-01-15T10:30:00Z,
  lastModified: 2025-01-15T11:45:00Z
}
World Rendering
Rendering Strategy:
- Only render visible tiles (camera frustum culling)
- Use sprite batch rendering for performance
- Render order: Background → Blocks → Player → UI
Camera View:
- Size: 10 units
- Viewport: ~20x20 tiles
- Tiles visible: ~400 tiles per frame
- Total tiles: 16,384
Optimization:
- Skip empty tiles
- Batch same block types
- Use object pooling for UI
- Update only changed tiles
World Persistence
Save Location:
- Windows: %AppData%/GrowUnitySandbox/Worlds/
- macOS: ~/Library/Application Support/GrowUnitySandbox/Worlds/
- Linux: ~/.config/GrowUnitySandbox/Worlds/
Save Frequency:
- Auto-save: Every 60 seconds
- On disconnect: Immediate save
- Manual save: Available
File Format:
- Phase 1-3: JSON
- Phase 4+: GZip-compressed JSON
- Phase 9+: PostgreSQL database
---
8. Performance Targets
Frame Rate Targets
Desktop (Windows/macOS):
- Target FPS: 60+
- Minimum FPS: 30
- Monitor refresh: 60-144 Hz
Mobile (iOS/Android):
- Target FPS: 60 (high-end), 30 (mid-range)
- Minimum FPS: 24
- Adaptive: Adjust quality based on performance
Memory Targets
Total Memory:
- Desktop target: < 500MB
- Mobile target: < 300MB
- Maximum: 1GB
Memory Breakdown:
- Engine: 100-150MB
- Assets (sprites): 50-100MB
- World data: 50-100MB
- UI: 20-50MB
- Network buffers: 10-20MB
- Overhead: 50-100MB
Network Targets
Network Performance:
- Bandwidth: < 1 KB/s per player
- Latency: < 100ms (perceived)
- Send rate: 20 Hz (50ms)
- Packet loss: < 5%
Player Scaling:
- 5 players: 5 KB/s total
- 10 players: 10 KB/s total
- 20 players: 20 KB/s total
Rendering Targets
Draw Calls:
- Target: < 100 draw calls
- Current: ~50-75 (estimated)
- Batching enabled: Yes
Triangles:
- Target: < 10,000 triangles
- Current: ~2,000-3,000 (estimated)
Texture Memory:
- All sprites: < 50MB
- Atlased: < 20MB
- Mipmaps: Disabled (pixel art)
CPU Performance
Fixed Update (Physics):
- Target: 50 Hz (20ms)
- Current: ~5ms (estimated)
Update (Game Logic):
- Target: < 5ms
- Current: ~2-3ms (estimated)
Total CPU Time:
- Target: < 16ms (60 FPS)
- Current: ~8-10ms (estimated)
Load Times
Scene Load:
- Target: < 2 seconds
- Current: ~0.5-1 second (estimated)
World Load:
- Target: < 2 seconds
- Current: ~0.5-1 second (estimated)
Startup:
- Target: < 5 seconds
- Current: ~2-3 seconds (estimated)
Optimization Strategy
Phase 1-3:
- Basic optimization only
- Focus on clean code
- Profile as needed
Phase 4:
- Network optimization
- Delta updates
- Batch block changes
Phase 5-6:
- Spatial partitioning
- Object pooling
- LOD system
Phase 7:
- Full optimization pass
- Profiling and tuning
- Quality presets
---
9. Deployment Strategy
Development Environment
Local Development:
- Unity Editor for client
- Local headless server
- File-based storage
- No database
Testing:
- Multiple local clients
- Local network testing
- Automated tests (optional)
Staging Environment (Phase 3+)
Hosting Options:
- Railway (recommended)
- Fly.io
- AWS Lightsail
- DigitalOcean Droplet
Deployment:
- Headless server build
- File-based storage
- Remote access via SSH
- Logs: CloudWatch / Papertrail
Database: (Phase 9+)
- PostgreSQL on Railway
- Managed backup
- Automatic failover
Production Environment (Phase 9+)
Hosting Options:
- Railway / Fly.io (MVP)
- AWS (scale up)
- Azure (enterprise)
Architecture:
- Load balancer
- Multiple game servers
- Shared database
- CDN for assets
- Analytics (Unity Analytics / Mixpanel)
Scaling Strategy:
- Start: 1 server (20 players)
- Scale: Add servers per 20 players
- Auto-scaling: Based on player count
- Geographic: Regional servers
Deployment Process
Development → Staging:
1. Build headless server
2. Upload to Railway/Fly.io
3. Configure environment variables
4. Test remote connection
5. Monitor logs
Staging → Production:
1. Full QA testing
2. Performance testing
3. Security review
4. Blue-green deployment
5. Rollback plan
CI/CD (Phase 9+):
- GitHub Actions
- Automatic builds
- Automated tests
- Deployment on merge
Monitoring & Analytics
Metrics to Track:
- Server uptime
- Player count
- Network traffic
- Error rates
- Performance metrics
Tools:
- Unity Analytics
- New Relic / Datadog
- Sentry (error tracking)
- CloudWatch (logs)
Backup Strategy
World Backups:
- Every 5 minutes (automatic)
- Keep last 24 hours (hourly)
- Keep last 7 days (daily)
- Keep last 4 weeks (weekly)
Account Backups:
- Every hour
- Keep last 30 days
- Off-site storage
Database Backups (Phase 9+):
- Real-time replication
- Daily snapshots
- Off-site storage
- Automated testing
---
10. Risk Assessment
Technical Risks
Mirror Networking Issues:
- Risk: Sync problems, desync
- Mitigation: Thorough testing, phase-based rollout
- Severity: High
Performance Scaling:
- Risk: 20+ players laggy
- Mitigation: Early optimization, stress testing
- Severity: Medium
Mobile Performance:
- Risk: Mobile performance poor
- Mitigation: Early mobile testing, optimization
- Severity: High
File Storage (MVP):
- Risk: File-based storage unreliable
- Mitigation: Robust error handling, migrate to DB Phase 9
- Severity: Medium
Scope Risks
Feature Creep:
- Risk: Adding too many features
- Mitigation: Strict AGENT.md rules, milestone discipline
- Severity: High
Mobile Scope:
- Risk: Mobile adds too much complexity
- Mitigation: Start with PC, mobile as stretch
- Severity: Medium
Timeline:
- Risk: Missing 16-week target
- Mitigation: Conservative estimates, cut scope if needed
- Severity: Medium
Business Risks
Market Saturation:
- Risk: Too many sandbox games
- Mitigation: Focus on execution and polish
- Severity: Low (indie project)
Monetization (Phase 9+):
- Risk: No clear monetization
- Mitigation: Free-to-play with cosmetics
- Severity: Medium
Community:
- Risk: Hard to build community
- Mitigation: Engage early, gather feedback
- Severity: Medium
---
11. Success Metrics
Technical Success
Performance:
- 60+ FPS on desktop ✅
- 30+ FPS on mobile ✅
- < 100ms network latency ✅
- 20 concurrent players stable ✅
Quality:
- Zero critical bugs ✅
- < 10 minor bugs ✅
- 95%+ uptime ✅
- < 5% crash rate ✅
Features:
- All MVP features working ✅
- Multiplayer stable ✅
- Save/load reliable ✅
- Accounts working ✅
Player Success
Engagement:
- 20+ testers in alpha ✅
- 50%+ retention (1 week) ✅
- 10+ minutes avg session ✅
- 100+ blocks placed/ session ✅
Satisfaction:
- 4+ / 5 rating ✅
- 80%+ positive feedback ✅
- < 20% reported bugs ✅
Personal Success
Development:
- Completed in 16 weeks ✅
- Learned new skills ✅
- Built portfolio piece ✅
- Enjoyed process ✅
Future:
- Clear path forward ✅
- Scalable architecture ✅
- Monetization options ✅
- Community interest ✅
---
12. Conclusion
This blueprint provides a complete roadmap for building GrowUnity Sandbox from zero to closed alpha. The key principles are:
1. Small Scope - MVP only, feature creep blocked
2. Phase-Based - 8 clear phases with milestones
3. Practical - Realistic timelines and targets
4. Solo-Developer Friendly - Manageable workload
5. Scalable - Architecture grows with project
Remember:
- Ship > Perfect
- Core mechanics > Features
- Execution > Ideas
- Feedback > Guessing
Success is shipping a playable, fun game.
---
Last Updated: Phase 0 - Foundation Setup
Current Phase: 1 (Singleplayer Sandbox)
Next Phase: 2 (Multiplayer Basics)
---