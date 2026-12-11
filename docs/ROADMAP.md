# ZombSquare Roadmap to v1.0 (Steam)

ZombSquare is the 2D top-down take on [ZombCube](https://store.steampowered.com/app/3035180/ZombCube/): the same zombie cubes, now squares, in a story campaign plus Endless mode, solo or online co-op.

The current state is **v0.1**. Each milestone below ends in a playable build.

## v0.1: where we are

- Solo and online co-op (Netcode for GameObjects, Unity Relay sessions, up to 4 players)
- Endless mode, plus GameScene as the test area and level template
- Two guns (move-aim left gun, stick- or mouse-aim right gun), jump, stop-to-aim, shared slow-mo
- Team XP and level-ups with 4 upgrades, a 25 second pick timer and a co-op pause
- Death and spectating, respawn on level-up, game over when everyone is down
- Rooms close to joins when a game starts; Go Home leaves the session
- Interactables: button and door, keycard and keycard door, level exit

## v0.2: Lab vertical slice (Story Level 1)

The first level, made complete and polished, as the reference for every later level.

- [x] Lab graybox: containment cell, security office, labs, exit airlock (built by `ZombSquare > Build Lab Level`)
- [x] Story mode starts in the Lab; objectives and intro text
- [ ] Lab art pass: lab tileset, props (desks, terminals, broken containment pods), lighting
- [ ] Story beats: intro (experiment gone wrong, virus outbreak), exit (breaking out)
- [ ] Encounter-based spawning: enemies wake per room or trigger instead of respawning forever
- [ ] Level-complete results screen (time, kills, deaths), then Level 2 or Main Menu
- [ ] Game Over screen with stats, Go Home and Restart (host reloads the level for everyone)
- [x] FastSquare and DupeSquare, the first two new enemies (created by `ZombSquare > Build Enemy Prefabs`)

## v0.3: Enemy roster

Squares based on ZombCube's enemy prefabs. ZombCube enemies die in one hit and explode on contact; ZombSquare enemies have health, so each type gets a top-down twist.

| Enemy | ZombCube source | ZombSquare behaviour |
|---|---|---|
| ZombSquare | ZombCube: speed 10, 20 contact damage | The current enemy: 100 HP, chases the nearest living player |
| FastSquare | FastCube: speed 16 (1.6×), faster acceleration | Same body, 1.6× speed, less health |
| DupeSquare | DupeCube: splits into 2 DupedCubes (5 damage) | Splits into 2 small, fast DupedSquares when killed |
| ArmorSquare | ZombCube plus an Armor attachment | Armor plates soak hits and break off before the body takes damage |
| ShieldedSquare | ZombCube plus a ShieldCube child | Frontal shield blocks bullets; flank it, or break the shield with sustained fire |
| BossSquare | BossCube: 500 + 500 HP per player, projectile every 3 s | Final story boss: health scales with players, ranged attack, phases |

- [ ] Enemy data (health, speed, damage, XP) as ScriptableObjects so balance lives in one place
- [ ] Enemy health scales with player count in co-op
- [ ] Endless waves introduce types gradually (Fast first, then Dupe, Armor, Shielded)
- [ ] All new behaviour stays server-authoritative, with visuals synced to clients

## v0.4: Campaign structure and interactables

- [ ] Level flow: story level list, next-level loading for all players, chapter select
- [ ] Save progress (levels unlocked, best times); Steam Cloud in v0.6
- [ ] More interactables:
  - Terminals that unlock doors or show story logs
  - Pressure plates that need two players (co-op puzzles)
  - Explosive barrels
  - Vents and shortcuts
  - Lockdown alarms that trigger an enemy wave
  - Health stations
- [ ] Pickups: health packs, temporary power-ups (ZombCube has HandlePowerups and HealthPack to port)

## v0.5: Story levels 2 and 3

Suggested route out of the outbreak (titles are placeholders):

1. **The Lab**: break out after the experiment went wrong
2. **Quarantine Wing**: hospital and quarantine zone; the lockdown pushes back
3. **City Streets**: the outbreak has spread; open areas and big hordes
4. **Subway**: dark tunnels, flashlight-only sections
5. **Cure Facility**: find the cure; BossSquare finale

Each level reuses the Lab's template: objectives, encounter spawning, interactables, exit.

## v0.6: Steam integration

- [ ] Steamworks.NET (ZombCube already uses it) with the new App ID
- [ ] Achievements: level completion, no-death runs, Endless wave milestones (ZombCube's "Stayin' Alive" at wave 50 is a good model), enemy-type kills
- [ ] Stats and Endless leaderboards
- [ ] Steam Cloud saves
- [ ] Rich presence ("Story: The Lab", "Endless: Wave 12")
- [ ] **Decision: co-op networking**
  - **Unity Relay** (current): works today, cross-platform, but has usage costs at scale.
  - **Steam lobbies and Steam Networking Sockets transport for NGO**: free relay, friend invites and Join Game from the Steam overlay, but Steam-only.

  A common setup is Steam on Steam builds and Relay elsewhere, behind one session interface.

## v0.7: Polish and options

- [ ] Art: final tilesets, enemy and player sprites and animations, VFX (muzzle flash, hits, deaths, dupe splits)
- [ ] Audio: music per level, SFX for every action, mixer with volume settings
- [ ] Juice: screen shake, hit-stop, damage numbers (optional)
- [ ] Settings: audio, display (resolution, window mode, V-Sync), control rebinding, aim assist on controller
- [ ] Controller glyphs that switch between keyboard, Xbox and PlayStation prompts
- [ ] Accessibility: colourblind-safe enemy markings, text size, screen shake toggle

## v0.8: Content complete

- [ ] Levels 4 and 5 and the boss
- [ ] Endless maps (more arenas)
- [ ] Optional cosmetics (ZombCube has skins and blasters) and a decision on monetisation (ZombCube is free to play with in-app purchases)

## v0.9: Beta

- [ ] Playtesting with Steam Playtest, plus a demo for Steam Next Fest if the dates fit
- [ ] Performance pass (pooling everywhere, profiling with many enemies and 4 players)
- [ ] Netcode hardening: disconnects mid-level, host leaving, slow connections (Multiplayer Tools network simulator)
- [ ] Steam Deck: verify controls, text size and performance; aim for Verified
- [ ] Bug bash and crash reporting

## v1.0: Release on Steam

Steam steps, in order:

1. Steamworks partner account and app (US$100 app credit fee per game)
2. Store page assets:
   - Capsules: header, small, main, vertical and library art
   - At least 5 screenshots
   - Trailer
   - Short and long descriptions, tags and system requirements
3. Content survey and age ratings (IARC questionnaire in Steamworks)
4. "Coming Soon" store page, which must be live at least 2 weeks before release; collect wishlists
5. Builds uploaded with SteamPipe (depots for Windows, plus macOS and Linux if supported), with a beta branch for testing
6. Valve review of the store page and the build (allow several days for each)
7. Set price and launch discount, pick a launch date, press Release

## Known issues and tech debt

- `Button.prefab` has a missing script (an old copy of MyButton). GameScene's button works because the scene adds MyButton on top.
- Story levels respawn enemies forever (shared EnemySpawner); move to encounter spawning in v0.2.
- Interactables sync by position over an RPC, so a joining player would not see doors already opened. That's fine while rooms close to joins once a game starts; revisit if drop-in co-op is wanted.
- `LiberationSans SDF - Fallback.asset` changes whenever Unity runs; consider adding it to `.gitignore` or committing it once.
