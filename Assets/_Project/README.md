```markdown
# GrowUnity Sandbox
A Growtopia-inspired multiplayer 2D sandbox game where players join persistent worlds, move around together, place and break blocks, chat, and collaboratively build shared creations.
---
## Project Overview
**Type:** Multiplayer 2D Sandbox World-Building Game  
**Inspiration:** Growtopia, Minecraft, Terraria  
**Engine:** Unity 2022.3 LTS (Universal Render Pipeline - 2D)  
**Language:** C#  
**Platforms:** Windows, macOS (Phase 1-5), iOS, Android (Phase 6+)  
---
## Current Status
**Phase:** 0 - Foundation Setup (In Progress)  
**Milestone:** Milestone 1 - Project Bootstrapped  
**Next Phase:** 1 - Singleplayer Sandbox  
### Progress
- [x] Project folder structure created
- [x] Documentation files created
- [x] Unity packages verified
- [ ] MainScene configured
- [ ] Placeholder assets imported
- [ ] Foundation scripts created
- [ ] Project builds successfully
---
## Quick Start
### Prerequisites
- Unity 2022.3 LTS or newer
- Git (optional, for version control)
### Setup (5 minutes)
1. **Clone or download** this project
2. **Open** in Unity Hub
3. **Wait** for Unity to import assets
4. **Run** the scene in Play mode
### Build
1. **File > Build Settings**
2. Select platform (Windows/macOS)
3. Click **Build**
4. Run the executable
---
## Tech Stack
### Core Technologies
- **Engine:** Unity 2022.3 LTS
- **Renderer:** Universal Render Pipeline (URP) 2D
- **Language:** C# (.NET Standard 2.1)
- **Build:** IL2CPP
### Networking (Phase 2+)
- **Framework:** Mirror Networking
- **Transport:** KCP (UDP-based)
- **Architecture:** Authoritative Server
### Backend (Phase 9+)
- **API:** ASP.NET Core
- **Database:** PostgreSQL
- **Hosting:** Railway / Fly.io
### Key Unity Packages
- Universal Render Pipeline (URP) 2D
- 2D Tilemap
- 2D Tilemap Extras
- Input System
- TextMeshPro
- Mirror Networking (Phase 2+)
---
## Project Structure
Assets/
├── _Project/              # Documentation (AGENT.md, etc.)
├── Scripts/               # C# source code
│   ├── Core/             # Foundation utilities
│   ├── Player/           # Player systems
│   ├── World/            # World management
│   ├── Blocks/           # Block placement/breaking
│   ├── UI/               # User interface
│   └── Camera/           # Camera follow system
├── Prefabs/              # Unity prefabs
├── Scenes/               # Game scenes
├── Sprites/              # 2D artwork
├── Materials/            # URP materials
├── Resources/            # Runtime assets
└── ScriptableObjects/    # Data containers
---
## MVP Features (Phase 1-3)
### Phase 1: Singleplayer Sandbox
- Player movement (WASD)
- Block grid (128x128 tiles)
- Block placement/breaking (3 types)
- Camera follow
- World save/load (JSON)
- Basic UI
### Phase 2: Multiplayer Basics
- Mirror Networking
- Networked player movement
- Networked block placement/breaking
- Basic chat system
- Player list UI
### Phase 3: Persistence & Accounts
- Account system (username/password)
- World management (create/join/delete)
- Session management
- Persistent world saves
**Excluded from MVP:** Trading, economy, crafting, pets, cosmetics, events, achievements, voice chat
---
## Development Roadmap
### Phase 0: Foundation (Week 1-2)
Project setup, folder structure, packages, documentation
### Phase 1: Singleplayer Core (Week 3-4)
Player movement, block grid, world save/load, basic UI
### Phase 2: Multiplayer Basics (Week 5-6)
Mirror networking, networked gameplay, chat
### Phase 3: Persistence & Accounts (Week 7-8)
Account system, world management, persistent saves
### Phase 4: Server Authority (Week 9-10)
Server validation, anti-cheat, optimization
### Phase 5: Advanced World Features (Week 11-12)
Permissions, more block types, world templates
### Phase 6: Mobile Support (Week 13-14)
Touch controls, mobile UI, iOS/Android builds
### Phase 7: Polish & Testing (Week 15-16)
Bug fixes, UX improvements, stress testing
### Phase 8: Closed Alpha (Week 17+)
Deployment, feedback, iteration
**See [PROJECT_BLUEPRINT.md](Assets/_Project/PROJECT_BLUEPRINT.md) for complete details.**
---
## World Specifications
- **World Size:** 128x128 tiles (16,384 total)
- **Tile Size:** 32x32 pixels
- **World Units:** 1 tile = 1.0 Unity unit
- **Block Types (MVP):** 3 (dirt, stone, wood)
- **Save Format:** JSON (Phase 1-3), PostgreSQL (Phase 9+)
---
## Architecture
### Client-Server (Phase 2+)
Unity Client <---> Mirror Server (Headless) <---> PostgreSQL (Phase 9+)
### Singleplayer (Phase 1)
Unity Client <---> Local JSON Files
---
## Coding Standards
- **Naming:** PascalCase (classes, folders), camelCase (variables)
- **Structure:** Modular, single responsibility
- **Style:** Clean code, no premature optimization
- **Unity:** Cache references, avoid Find() in Update()
**See [AGENT.md](Assets/_Project/AGENT.md) for complete standards.**
---
## Anti-Feature-Creep Rules
**STRICT MVP SCOPE ONLY:**
- No trading system
- No economy/currency
- No crafting
- No pets
- No cosmetics
- No events
- No voice chat
- No achievements
- No guilds
**GREEN LIGHT:**
- Bug fixes
- Performance optimization
- Core feature completion
- Stability improvements
---
## How to Contribute
This is a solo indie development project. No external contributions planned at this time.
---
## Documentation
- **[AGENT.md](Assets/_Project/AGENT.md)** - AI agent brain (rules & context)
- **[PROJECT_BLUEPRINT.md](Assets/_Project/PROJECT_BLUEPRINT.md)** - Complete project plan
- **[SETUP_CHECKLIST.md](Assets/_Project/SETUP_CHECKLIST.md)** - Bootstrap checklist
- **[README.md](Assets/_Project/README.md)** - This file
---
## Learning Resources
### Unity
- [Unity Documentation](https://docs.unity3d.com/)
- [Unity Learn](https://learn.unity.com/)
- [Unity 2D Samples](https://github.com/Unity-Technologies/2d-extras)
### Mirror Networking (Phase 2+)
- [Mirror Documentation](https://mirror-networking.gitbook.io/)
- [Mirror GitHub](https://github.com/MirrorNetworking/Mirror)
### Free Assets
- [Kenney Assets](https://www.kenney.nl/assets)
- [OpenGameArt](https://opengameart.org/)
- [CraftPix](https://craftpix.net/freebies/)
---
## Support
For questions or issues:
1. Check [AGENT.md](Assets/_Project/AGENT.md) for rules
2. Review [PROJECT_BLUEPRINT.md](Assets/_Project/PROJECT_BLUEPRINT.md) for specs
3. Check Unity Console for errors
4. Review project settings
---
## Progress Tracking
### Milestones
| Milestone | Phase | Status | Date |
|-----------|-------|--------|------|
| 1: Foundation Complete | 0 | In Progress | Week 2 |
| 2: Core Gameplay | 1 | Not Started | Week 4 |
| 3: Multiplayer Basic | 2 | Not Started | Week 6 |
| 4: Authentication & Worlds | 3 | Not Started | Week 8 |
| 5: Server Authority | 4 | Not Started | Week 10 |
| 6: Mobile Support | 6 | Not Started | Week 14 |
| 7: Alpha Ready | 7 | Not Started | Week 16 |
| 8: Closed Alpha | 8 | Not Started | Week 17+ |
---
## Success Criteria
**Technical:**
- 60+ FPS on desktop, 30+ on mobile
- 20 concurrent players per world
- < 100ms network latency
- Zero critical bugs
**Player:**
- 20+ testers in alpha
- 50%+ retention (1 week)
- 4+ / 5 satisfaction rating
- 100+ blocks placed per session
**Personal:**
- Completed in 16 weeks
- Learned new skills
- Built portfolio piece
- Enjoyed process
---
## License
Internal project for development purposes.
---
## Playtest Information
### Alpha Testing (Phase 8)
- **Start Date:** Week 17
- **Testers:** 20-50 players
- **Duration:** 2-4 weeks
- **Feedback:** Collected via GitHub Issues / Discord
---
## Deployment
### Current (Phase 1-2)
- Local headless server
- File-based storage
### Future (Phase 3+)
- Railway / Fly.io hosting
- PostgreSQL database
- CI/CD pipeline
---
## Analytics (Phase 8+)
Tracking:
- Player retention
- Session length
- Block placement rates
- Chat activity
- Performance metrics
---
**Remember:** Small scope, ship product, execute well!
---
*Last Updated: Phase 0 - Foundation Setup*  
*Current Phase: 0 (Foundation)*  
*Next Phase: 1 (Singleplayer Sandbox)*  
*Built with love for indie game development*
---