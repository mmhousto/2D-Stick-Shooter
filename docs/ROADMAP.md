# ZombSquare Roadmap to v1.0 (Steam)

ZombSquare is the 2D top-down take on [ZombCube](https://store.steampowered.com/app/3035180/ZombCube/): the same zombie cubes, now squares, in a story campaign plus Endless mode, solo or online co-op.

The first prototype is **v0.1**, kept on the `v0.1` branch. Each milestone below ends in a playable build.

## The game at v1.0

| | Story | Endless |
|---|---|---|
| Goal | Break out of the Lab, find the cure, and bring it to the government | Survive as long as possible |
| Place | 10 hand-made levels | One open, empty arena. No crates, no doors, nowhere to hide |
| Enemies | A set number per room, plus lockdowns and the boss | Waves that never stop, with new types over time |
| Ends | At the level exit, or when everyone is down | Only when everyone is down |
| Progress | Unlocks the next level, saves the best time | Highest wave, leaderboard |

Both modes work solo and in online co-op for up to 4 players. Everything is built for both from the start: a level has to be finishable alone, and gets more enemies per extra player.

**v1.0 is done when** all 10 levels and Endless can be finished solo and with 4 players, progress is saved, the game runs at 60 FPS on Steam Deck, and no known bug loses progress or stops a run.

## Rules for every level

1. **Everything has a reason.** Each object teaches something, blocks the way, gives cover, helps in a fight, or hides a reward. If it does none of these, it goes.
2. **Teach, test, twist.** Show a new object where it is safe, then use it under pressure, then combine it.
3. **Only what reaches the ceiling blocks light**: walls, doors and pillars. What is lower but too high to jump over has a short shadow (`LowShadow.cs`) that takes away all of the players' light and ends after one to three tiles: machines, cabinets, cars, containers, lamps and turrets. What players can jump over has none, and neither do steam pipes, nests, and the crates and barrels that break. Glass lets light through. Doors are bright and striped, so they never look like a wall. Every opening is at least 3 tiles wide. The player is one tile wide, so things stand against each other or leave 2 tiles free, never 1.
4. **Color means something.** Red explodes, green heals, blue is a story terminal, yellow is power or the keycard, purple is a secret, orange is weapons and ammo. Enemies: green is fast, glowing red splits in two.
5. **No dead ends.** The level tests play through each map by its rules and fail when something cannot be reached, a door can be walked around, or crates and barrels can be ignored.
6. **One secret or more per level**, always hinted at by something visible. The secret itself is not: its room (`SecretRooms` in the level file) is pitch black until a player steps in, then what is in there glows. The room stays dark, only flashlights help.

After a change that every level needs, `ZombSquare > Build All Story Levels` rebuilds all of their scenes.

To add a level: copy `Assets/Editor/Levels/LabLevel.cs`, draw the map, add it to `LevelTests` and `StoryLevels`, and give it a menu item in `LevelBuilder`.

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

- [x] Lab graybox, 11 areas on 93x53 tiles (was 50x20), built by `ZombSquare > Build Lab Level`, including the changes made by hand
- [x] Every object has a purpose, see the list at the top of `LabLevel.cs`
- [x] Shadow casters made from the map, for walls and doors
- [x] Art for every object in the Lab, drawn in `Tools/Art/Lab`. Players and enemies still have their first look
- [x] Lockdown: the door shuts behind the team until the last wave is dead
- [x] The default Blaster redrawn, and art and animations for four more weapons, see v0.5
- [ ] Still open when the `v0.2` branch was cut: playtest the Lab solo and with 4 players, then tune enemy counts and the lockdown
- [x] Story mode starts in the Lab; objectives and intro text
- [x] Lab art pass: walls and floors, props (desks, terminals, broken containment pods), lights on everything useful, and a red alarm light during the lockdown
- [x] Story beats: a page of a comic (`Tools/Art/Comics`) before each level (skippable, not shown on a restart) and an ending on the results screen. Texts in `StoryLevels.cs`
- [x] Encounter-based spawning: each room has a set number of enemies, more in co-op
- [x] Level-complete results screen (time, kills and deaths per player, then notes, terminals and hidden research data), then Level 2 or home. The host goes on for everyone
- [x] Game Over screen with stats, Go Home and Restart (host reloads the level for everyone). Everybody gets back the XP, weapons, ammo and upgrades they came into the level with
- [x] Options in the main menu and the pause menu: controls for keyboard and controller, audio, quality, accessibility
- [x] FastSquare and DupeSquare, the first two new enemies (created by `ZombSquare > Build Enemy Prefabs`)

## v0.3: Enemy roster and Story level 3

Squares based on ZombCube's enemy prefabs. ZombCube enemies die in one hit and explode on contact; ZombSquare enemies have health, so each type gets a top-down twist.

| Enemy | ZombCube source | ZombSquare behaviour |
|---|---|---|
| ZombSquare | ZombCube: speed 10, 20 contact damage | The current enemy: 100 HP, chases the nearest living player |
| FastSquare | FastCube: speed 16 (1.6×), faster acceleration | Same body, 1.6× speed, less health |
| DupeSquare | DupeCube: splits into 2 DupedCubes (5 damage) | Splits into 2 small, fast DupedSquares when killed |
| ArmorSquare | ZombCube plus an Armor attachment | Done. Plates on the top and bottom with a blue bar of their own (100) soak every hit and come off before the body (100) takes damage. 0.9× speed |
| ShieldedSquare | ZombCube plus a ShieldCube child | Done. A normal enemy with a small ZombSquare (50) on top. Shots at the big one do nothing until the small one is gone, and from below it hides behind the big one: go around. Explosions and gas take the small one first |
| BlastSquare | New in ZombSquare | Done. Within 6 tiles of a player its fuse is lit for good: it charges, flashes and beeps faster and faster, leaps at the player, stays where it lands and blows up, 2.4 seconds after it started. Shot down it blows up at once, also among its own |
| FastArmorSquare, DupeArmorSquare, ShieldedArmorSquare | The same three with an Armor attachment | Done. Any enemy can wear plates: add `Armor` to its prefab and set the armor in its data. They come off after 100 damage and slow it by a tenth. The halves of a DupeArmorSquare have none, and the small one on a ShieldedArmorSquare has to go before the plates |
| BossSquare | BossCube: 500 + 500 HP per player, projectile every 3 s | Boss of level 5, and again as the final boss of level 10: health scales with players, ranged attack, phases |

- [x] Enemy data (health, speed, damage, XP, armor, shield) in `Assets/Enemies`, change the numbers there
- [x] Enemy health scales with player count in co-op: 20% more for each extra player, also in Story. Together with 50% more enemies that is 4 times as much for 4 players
- [x] Enemies heal by the damage they do to players, armor included, up to the health they started with. A boss does it with every attack, but never goes back a phase. Explosions, turrets and traps heal nobody
- [x] Endless waves: a wave counter, more and tougher enemies each wave, a short breather between them
- [x] Every Endless run is different (`EndlessRun.cs`), within the rules in `Assets/Endless/EndlessRules.asset`: when types join, how common each is, and which kind of wave comes next (Horde, Swarm, Stampede, Outbreak, Pincer, Siege). Every fifth wave is a big one. Set Same Run there to play one again, its number is in the console
- [ ] Arena layouts and art that change per run, once the levels have all their art
- [x] Endless waves introduce types gradually (Fast in wave 2 or 3, Dupe in 4 or 5, BlastSquare in 6 or 7, Armor in 8 or 9, Shielded from 10 to 12, then the armored Fast, Dupe and Shielded from 13, 15 and 18), each with a tip
- [x] All new behaviour stays server-authoritative, with visuals synced to clients
- [x] BossSquare, together with level 5 in v0.5
- [x] Every enemy drawn in the style of the levels (`Tools/Art/Enemies`)
- [ ] Playtest Endless solo and with 4 players, then tune the numbers
- [x] Story playtested in co-op, both levels. After it: more enemies in the rooms (79 in the Lab, 97 in Quarantine) and lockdowns (from 14 and from 20 for one player, 40 alive at most), 8 instead of 16 shots in a found Shotblaster and no ammo box next to it
- [x] Co-op HUD: every player with health and slow motion below the objective, and how to switch players while spectating
- [x] Fifth upgrade, Ammo Reserve: 20% more ammo for every weapon. The menu shows three at random. Only offered with a weapon that can run out
- [ ] Playtest Story solo

Level 3, the City Streets:

- [x] First playable map with 15 areas on 160x44 tiles (`StreetsLevel.cs`), 133 enemies for one player, lockdown waves of 26, 31 and 36
- [x] Its scene is built, and Quarantine leads into it
- [x] Cars (`c` on a map): shot until they burn, the alarm draws the zombies around them, then they explode. The wreck stays as cover
- [x] Fuel (`f`): any explosion close by lights it. The fire runs along it, hurts everybody in it, burns down crates and sets off barrels and cars
- [x] Dumpsters (`q`): shove one from the left and it rolls out of the way, over every zombie behind it
- [x] ShieldedSquare in the rooms (`&`), and every fourth enemy of the lockdown
- [x] Submachine Blaster at the start, before the first fight
- [x] Its own look: a city of the future in ruins, with armored towers, hover cars, holograms, craters and torn cables (`Tools/Art/Streets`)
- [x] Sounds for a car alarm, fire and a rolling dumpster
- [ ] Playtest solo and with 4 players, tune enemies and ammo together

## v0.4: Campaign structure, interactables and Story level 4

Level 4, the Subway:

- [x] First playable map with 18 areas on 208x44 tiles (`SubwayLevel.cs`), 155 enemies for one player, lockdown waves of 30, 36 and 42
- [x] Its scene is built, and the Streets lead into it
- [x] Trains (`t` on a map, 4 rows from wall to wall): every 15 seconds. The edges of the track turn red 3 seconds before, then it kills everything on the track
- [x] Dark rooms with a fuse box (`u`): only the flashlights on both guns, zombies notice who is closer than 4.5 tiles or shoots, and lose who gets 8 tiles away. The fuse box turns the lights on for good, and everybody in there comes
- [x] Steam pipes (`p`, on a wall): one shot fills the way across for 14 seconds, works once
- [x] The lockdown is held on the platform between two tracks, everything has to come over them
- [x] Sniper Blaster at the start, before the first fight
- [x] Its own look: enamel tiles, platforms, benches, magnetic rails, the trains, the Lab's own station (`Tools/Art/Subway`)
- [x] Sounds for a train, steam and a fuse box
- [ ] Playtest solo and with 4 players: time to cross a track, how dark the dark is, enemies and ammo

The rest of v0.4:

- [x] Story level list, and loading the next level for all players
- [ ] Chapter select
- [ ] Save progress (levels unlocked, best times); Steam Cloud in v0.13
- [x] First set, used in the Lab: explosive barrels, cracked walls, power switches, health stations, story terminals, lockdown terminal, hidden research data
- [ ] The rest, one new idea per level:

| Object | What it does | Introduced in |
|---|---|---|
| Low crate, breakable crate | Jump over it, shoot through it | 1 Lab |
| Barrel, cracked wall | Clears crowds, opens walls | 1 Lab |
| Power switch, lockdown | Splits the way, forces a fight | 1 Lab |
| Glass window | See and get seen, breaks when shot and lets enemies in | 2 Quarantine |
| Gas valve | Fills a room, hurts everyone in it until closed | 2 Quarantine |
| Sleeping zombies in beds | Wake up from gunfire close by | 2 Quarantine |
| Car | Shoot it: burns, then explodes. Its alarm draws the horde | 3 Streets |
| Fuel trail | An explosion close by lights a wall of fire | 3 Streets |
| Dumpster | Shove it once: rolls over zombies, opens a gap, stays as cover | 3 Streets |
| Fuse box, dark rooms | Lights on: you see them, they see you. Lights off: they lose you | 4 Subway |
| Train on a timer | Kills everything on the tracks, also you | 4 Subway |
| Nest | Zombies keep coming out of it while somebody is near, at most 4 at a time (more for a team). Shoot it to pieces, or let something explode next to it. Three or four in every level, `5` on a map | 1 Lab |
| Steam pipe | Shoot it to block a tunnel for a while | 4 Subway |
| Turret terminal | Turns a hostile turret to your side | 5 Cure Facility |
| Laser grid | Stops players, not bullets. Off by destroying its emitters | 5 Cure Facility |
| Pressure plates | Two at once in co-op, a pushable crate does it alone | 5 Cure Facility |
| Shallow and deep water | Slows everybody. Deep water stops people, not shots | 6 Flooded Harbor |
| Torn cable | Puts its pool under current, now and then or when shot | 6 Flooded Harbor |
| Crane | Drops a container: a bridge in deep water, a weapon on land | 6 Flooded Harbor |
| Hidden passage | A way through a broken wall, behind something to jump over | 6 Flooded Harbor |
| Side door | A lever opens it for 5 seconds, everything in the car is pulled out | 7 Maglev |
| Coupling | Shot from the front, everything behind it stays behind | 7 Maglev |
| Wind | Pushes everybody back, shelter behind what stops a bullet | 7 Maglev |
| Ash storm | Hurts every player without a roof and hides what is far away. Zombies do not mind | 8 Exclusion Zone |
| Shelter | A roof. Its white lights get brighter before a storm | 8 Exclusion Zone |
| Mine | Clicks, then explodes below whoever steps on it, also zombies. Can be shot or jumped over | 8 Exclusion Zone |
| Searchlight | Goes its way over a field, and follows a player it finds. The guns shoot at everything it shows, also zombies | 9 The Blockade |

- [ ] Pickups: health packs, temporary power-ups (ZombCube has HandlePowerups and HealthPack to port)

## v0.5: Story level 5, the first boss

Level 5, the Cure Facility:

- [x] First playable map with 19 areas on 211x46 tiles (`CureFacilityLevel.cs`), 157 enemies for one player. Waves of 8, 14 and 18 come with the three phases of the boss
- [x] Its scene is built, and the Subway leads into it
- [x] Turrets (`i` on a map, 2x2): light up for 0.6 seconds, then fire three shots where they aimed. Their terminal (`j`), one per room, turns them against the zombies
- [x] Laser grids (`g`): stop and hurt players, bullets go through. Off once every emitter (`e`) close to it is shot
- [x] Pressure plates (`o`) and their door (`a`): opens once both are down, with two players, or one and a crate on rails (`q`)
- [x] BossSquare (`m`): 6000 health and 75% of that more for each extra player. Fans, rings and spirals of shots, and a charge along a red path. Breaks the pillars of the arena
- [x] The boss only looks dead: a complete fight, a body that stays, and no kill for it on the results screen. No more enemies come then, but those that are there fight on
- [x] The cure (`k`), and an exit that only opens for a team that has it
- [x] Assault Blaster at the start, before the first fight
- [x] Its own look (`Tools/Art/CureFacility`)
- [x] Sounds for turrets, lasers, plates and the boss, and music for the fight
- [ ] Playtest solo and with 4 players: health of the boss, its attacks, turrets, ammo

Part one of the story, out of the outbreak (part two follows in v0.6 to v0.10):

| # | Level | Story | Plays like | New enemy |
|---|---|---|---|---|
| 1 | The Lab | The experiment went wrong. Break out | Learning, then a hub with two wings | Fast, Dupe |
| 2 | Quarantine Wing | The hospital locked its patients in | Tight rooms, being quiet pays off | Armor |
| 3 | City Streets | It has spread. Get across town | Wide open, big hordes, things that explode | Shielded |
| 4 | Subway | The only way under the blockade | Dark, trains, holding a platform | Mixed squads |
| 5 | Cure Facility | Get the cure from its first test subject | Everything learned so far, then the boss | BossSquare |

Each level uses the same builder as the Lab: map, rooms, objectives, exit. [PACING.md](PACING.md) has a beat chart of all ten.

Level 2, the Quarantine Wing:

- [x] First playable map with 14 areas (`QuarantineLevel.cs`, `ZombSquare > Build Quarantine Level`), made from what the Lab has
- [x] The Lab leads into it, see `StoryLevels.cs`
- [x] ArmorSquare in the rooms, and every fourth enemy of the lockdown
- [x] Glass windows (`=` on a map), gas valves (`v`, fills the room it is in) and zombies asleep in the beds (`z`)
- [x] Sounds for breaking glass, leaking gas and a zombie waking up
- [x] Its own look: hospital floors, walls, beds, benches, curtains, an ambulance in the bay (`Tools/Art/Quarantine`)
- [ ] Playtest solo and with 4 players, tune enemies and ammo together

### Weapons

One new weapon per level. Level 2 introduces the Shotblaster, that is decided; the order after it is a suggestion. The art and the idle and fire animations are done (`Tools/Art/Weapons`, `Assets/Animations`), the numbers are a first proposal to playtest. "Shot after" is when the flash shows in the fire animation, so the bullet has to leave then.

| Weapon | Found in | Role | Damage | Seconds between shots | Shot after | Muzzle x |
|---|---|---|---|---|---|---|
| Blaster | 1 Lab, from the start | Good at everything, best at nothing | 25 | 0.35 | 0.1 s | 0.48 |
| Shotblaster | 2 Quarantine | Tight rooms and armor. Weak from afar | 6 x 20, spread | 0.9 | 0.05 s | 0.85 |
| Submachine Blaster (SMB) | 3 Streets | Hordes. Little damage per hit, not precise | 12 | 0.12 | at once | 0.62 |
| Sniper Blaster | 4 Subway | Long tunnels, goes through a row of enemies. Charges first | 150 | 1.3 | 0.2 s | 1.35 |
| Assault Blaster (AB) | 5 Cure Facility | Strong and precise at any range | 25 | 0.22 | 0.03 s | 1.0 |

- [x] Art, idle and fire animation for all five
- [x] Weapon data in `Assets/Weapons`, change the numbers there
- [x] Both hands share what the player carries. A weapon can go in either hand, but has to be put away in one before the other can take it. Both hands can hold the same only with two of it. In co-op everybody gets what is found.
- [x] Ammo for everything but the Blaster, shared by two of a kind. Empty weapons switch back to the Blaster. A gauge for each hand in the bottom right.
- [x] Ammo box (`Assets/Prefabs/Ammo Pickup.prefab`, `A` on a map), from level 2 on. Picked up by walking over it, fills every weapon the team carries. Stays while everyone who touches it is full.
- [x] Tap Q or E (left or right on the d-pad) for the next weapon of that hand, hold it for the weapon wheel. Interact moved to F.
- [x] Shots start in front of a wall or an enemy that the barrel reaches into
- [x] Shotblaster pickup (`Assets/Prefabs/Weapon Pickup.prefab`). Two lie in GameScene to try it, with two ammo boxes. The level builder leaves them out. On a map it is `w`.
- [x] Shotblaster in level 2, in a safe room before the first fight. A second one, for both hands, comes later.
- [x] Sniper shots go through a row, up to five enemies (`Pierces` in its asset)
- [x] Keep weapons, ammo, XP and upgrades when the next level loads (`RunProgress`). A new run starts from nothing, and everybody starts a level with full health.
- [x] The Blaster overheats instead of running out: 16 shots in a row, then 2.6 seconds without it. Each hand has its own heat, and cools down after 0.6 seconds without a shot. The bar of its gauge shows it, and the weapon turns red (`heatPerShot` in its asset, `WeaponHeat`)
- [x] Two upgrades for it: Blaster Capacity (25% more shots until it overheats) and Blaster Cooling (25% faster). Seven upgrades now, the menu still shows three at random
- [ ] Playtest the heat, above all in the Lab and the first waves of Endless, where there is nothing else to fire
- [x] Sounds per weapon, and one for overheating

## v0.6 to v0.10: the way to the government lab

The boss of level 5 only looks dead. The team has the cure and has to bring it to a government lab, five more levels away. The whole story, with the cards for each level and the ending that leads to ZombCube, is in [STORY.md](STORY.md).

The story is decided. How the levels play, their objects and their weapons are suggestions until each one is started:

| Version | # | Level | Plays like | New object |
|---|---|---|---|---|
| v0.6 | 6 | Flooded Harbor | Narrow walkways over water, long sight lines | Crane that drops a container where it is called. Water slows everybody and carries current from a torn cable |
| v0.7 | 7 | Maglev | One long line of train cars, no way around anything | Couplings: shoot one to leave a full car behind. Doors that open to the outside pull everything out |
| v0.8 | 8 | Exclusion Zone | Open and poisoned, from shelter to shelter | Ash storms on a timer, mines that do not care who steps on them |
| v0.9 | 9 | The Blockade | Getting past machines that nobody can turn off | Searchlights: what they see gets shot, zombies too |
| v0.10 | 10 | Government Lab | Everything learned so far, then the final battle | None. Everything comes back |

- [ ] v0.6: Flooded Harbor
  - [x] First playable map with 17 areas on 217x46 tiles (`HarborLevel.cs`), 165 enemies for one player. Waves of 34, 42 and 50
  - [x] Its scene is built, and the Cure Facility leads into it
  - [x] Shallow water (`~`) slows players and zombies to 55%. Deep water (`,`) keeps them out, shots fly over
  - [x] Torn cable (`n`): warns for 1.3 seconds, then its whole pool is under current. Goes off by itself while somebody is near, and at once when shot
  - [x] Cranes (`y`): a container on dry land (`%`) crushes everything below it and is lifted again, in deep water (`+`) it stays as a bridge
  - [x] Hidden passages (`h`) behind shelves and crates. Three of them: the second Shotblaster, the second Submachine Blaster, and a relic
  - [x] Relics (`*`): references to other games, counted on the results screen. The first one is a ZombCube arcade cabinet
  - [x] Its own look (`Tools/Art/Harbor`)
  - [x] Sounds for water, cable, crane and hidden passages
  - [ ] Playtest solo and with 4 players: speed in water, damage of the current, the canal, the three hidden rooms
- [ ] v0.7: Maglev
  - [x] First playable map with 15 cars on 466x14 tiles (`MaglevLevel.cs`), 185 enemies for one player. Waves of 38, 46 and 54
  - [x] Its scene is built, and the Harbor leads into it
  - [x] Side doors (`9`, opened with the lever `8`): red stripes for a second, then five seconds of pull. Zombies at the edge are gone, plates and all. Players hang in a net, lose 6 health every 0.4 seconds and can always walk away
  - [x] Couplings (`6`): only work for who is in front of them. A shutter closes, stragglers are brought along, the cars behind fall back with everybody in them (no kills, no XP), then the coupling door ahead (`7`) opens. The level tests make sure that nothing needed stays behind
  - [x] Wind on the flat car (`Winds` in its level file), with containers for shelter
  - [x] The land outside rushes by, slows down during the lockdown and stops when the brakes hold (`Landscape`). Slower with Reduce Flashes on
  - [x] A second Sniper Blaster behind the shelves of the baggage car, a relic in the cage car
  - [x] Its own look (`Tools/Art/Maglev`)
  - [x] Sounds for side doors, couplings and wind
  - [ ] Playtest solo and with 4 players: how hard the doors pull, how full the sleeping car is, whether the wind annoys
- [ ] v0.8: Exclusion Zone
  - [x] First playable map with 17 areas on 262x59 tiles (`ExclusionZoneLevel.cs`), 220 enemies for one player. Waves of 42, 50 and 58
  - [x] Its scene is built, and the Maglev leads into it
  - [x] Ash storms (`StormAreas` and `Shelters` in the level file): every 34 seconds, 4.5 seconds of warning, 9 seconds of storm. Who stays outside the whole time loses about 40 health. The level tests make sure that a roof is never further away than the warning lasts
  - [x] Mines (`:`): 72 of them, always with a way around
  - [x] The second Assault Blaster behind a shelf of the gas station, a relic at the radar station, research data in three hidden rooms
  - [x] Its own look (`Tools/Art/ExclusionZone`)
  - [x] Sounds for the storm
  - [ ] Playtest solo and with 4 players: time between storms, how well mines are seen, the lockdown between four shelters
- [ ] v0.9: The Blockade
  - [x] First playable map with 17 areas on 284x60 tiles (`BlockadeLevel.cs`), 244 enemies for one player. Waves of 46, 54 and 62
  - [x] Its scene is built, and the Exclusion Zone leads into it
  - [x] Searchlights (`0`, their ways are in `Searchlights` in the level file): 11 circles of light that go the same way around until they find a player. Then they follow, slower than a player runs. The guns of that field only see what they show, and shoot at zombies, too
  - [x] Nobody can take over the guns here and in the Government Lab. They fire fast and aim well
  - [x] The level tests make sure that no light shines right behind a door, on a terminal or on the start
  - [x] A relic and research data in three hidden rooms
  - [x] Its own look (`Tools/Art/Blockade`)
  - [x] Sounds for searchlights
  - [ ] Playtest solo and with 4 players: speed and size of the lights, damage of the guns to players and zombies, how strong the guns of the yard are in the lockdown
- [ ] v0.10: Government Lab, the final battle and the ending
  - [x] First playable map with 18 areas on 281x61 tiles (`GovernmentLabLevel.cs`), 255 enemies for one player. Everything from the levels before comes back once: turrets, steam, a barrel for the wall, darkness, a flooded room, sleepers and gas, lasers, searchlights, mines
  - [x] Its scene is built, and the Blockade leads into it
  - [x] The final BossSquare (`isFinal` on `FinalBossSquare.prefab`, `FINAL_FIGHT` in `BossSquare.cs`): five phases, and the first is the last one of level 5. New attacks: a leap with a shock wave, turning beams, explosions out of the floor. Every one is shown before it hurts, and can be jumped over, walked out of or waited out behind a pillar
  - [x] New pillars come up in phases 3 and 5
  - [x] With each phase, more zombies: waves of 10, 12, 14, 16 and 18
  - [x] Three notes that give the government away, a relic and research data in three hidden rooms
  - [x] Its own look (`Tools/Art/GovernmentLab`)
  - [x] Sounds for the leap, the beams and the end of the boss, and music for the fight
  - [ ] Playtest solo and with 4 players: how long the final battle takes (4 to 5 minutes in the simulation), the leap and the beams, and whether health and ammo last
- [x] A sign of the boss in each of levels 6 to 9. Done for 6: a wall broken from the outside, 7: a dent in the roof of the train, 8: tracks in the ash, and 9: a gun that was bent
- [x] Final BossSquare: more phases than in level 5, starts where that fight ended
- [x] The ending (`StoryEnding.cs`): two pages of a comic after the last results screen, then the credits and the outline of a ZombCube. Everybody goes through it at their own speed, also when the host leaves
- [x] New weapons end with level 5. Levels 6 to 9 hide a second one of the earlier weapons, one for each hand, so every pair is complete before the final battle. Done: Shotblaster and Submachine Blaster in level 6, Sniper Blaster in level 7, Assault Blaster in level 8

## v0.11: Endless and daily runs

From waves to areas: rooms put together anew in every run, a lockdown in each area, and a shop that never stops the game for the others. The design and the reasons are in [ENDLESS.md](ENDLESS.md).

- [x] Step 1, areas: rooms from text maps (`LabRooms.cs`, `ZombSquare > Build Endless Rooms`), explore, lockdown, safe room, also in coop. One look (the Lab). Level ups give points instead of a menu. Still to do in Unity: build the rooms once, and playtest
- [x] Step 2, scrap: from zombies, crates and cleared areas. Ammo, health, armor and other upgrades in the shop. Calm music outside of lockdowns
- [x] After the first playtest: mantraps at the safe room, armor in the health bar, drawn HUD and panels, Orbitron as the font of the HUD (`Assets/Resources/Hud/HudFont.asset`), volumes for weapons, footsteps and zombies, options that scroll. Still to do in Unity: build the rooms again
- [x] Step 3, weapons: five tiers, chests, hidden rooms, weapons and the better Blaster in the shop, legendary weapons with something of their own. Still to do: playtest
- [x] Step 4a, variety: a boss every fifth area, twists, challenges for a second chest. Still to do in Unity: build the rooms again for the arena, and playtest
- [x] Step 4b, the Quarantine look for areas 6 to 10: sleepers, glass, gas, an arena and a safe room of its own. Still to do in Unity: build the rooms again, and playtest
- [x] Step 4c, the Streets look for areas 11 to 15: cars, fuel, a dumpster, an arena and a safe room of its own. Still to do in Unity: build the rooms again, and playtest
- [x] Step 4d: two doors to choose from after each boss. Still to do in Unity: build the rooms again, and playtest
- [x] Step 4e, the Subway look: trains, steam pipes, dark rooms with a fuse box, an arena and a safe room of its own. The doors never lead back to the Lab. Still to do in Unity: build the rooms again
- [x] Step 4f, the Cure Facility look: turrets with a terminal, lasers with emitters, an arena and a safe room of its own. Runs can start in any look for a test (`ZombSquare > Endless Test Settings`). Still to do in Unity: build the rooms again
- [x] Step 4g, the Harbor look: water with torn cables, cranes, a bridge to extra loot, an arena and a safe room of its own. Still to do in Unity: build the rooms again
- [x] Step 4h, the Exclusion Zone look: mines, ash storms with shelters, an arena and a safe room of its own. Still to do in Unity: build the rooms again
- [x] Step 4i, the Blockade look: searchlights and guns with a terminal, an arena and a safe room of its own. The Maglev gets no look. Still to do in Unity: build the rooms again
- [x] Step 4j, the Government Lab as a rare look from the third boss on: everything of the others at once, behind the harder door. Still to do in Unity: build the rooms again
- [x] Step 5: daily runs, records on each machine, start later, stop and go on. Still to do: playtest
- [ ] With Steam: boards for everybody. One result per day and player, and the day and the check of the result come from a server
- [ ] Once all looks are made: playtest solo and in coop with [PLAYTEST.md](PLAYTEST.md), then tune the numbers

## v0.12: Polish and options

- [x] Art: every level and enemy is drawn. Enemies swell for a moment when they are hit (`HitSwell.cs`), and pieces fly at hits, deaths and splits (`Bits.cs`). Muzzle light and recoil, outlines around health bars, a drawn pause menu
- [x] Audio: all music and effects are in, [SOUNDS.md](SOUNDS.md) says when and on what each one plays. New effects are played with `Sounds` and `SoundLoop`
- [x] Comic cutscenes for the story, panel by panel with captions and sounds
- [x] Art for story messages, the upgrade menu, Game Over and Results. The upgrade cards say what they do, with the same words as the shop of Endless (`UpgradeTexts.cs`)
- [x] Juice: screen shake and hit pauses (`Juice.cs`, pauses only alone), damage numbers (`DamageNumbers.cs`, on at first)
- [x] Settings: audio, display (resolution, window mode, V-Sync), control rebinding
- [x] Aim assist and stick dead zones for controllers (`StickRules.cs`)
- [x] Voice chat in coop with push to talk (hold or toggle), auto join or a button in the lobby, and a choice of speaker and microphone (`VoiceChat.cs`). The microphone is off unless the player pushes to talk. Joining later uses the `VivoxManager` of the Multiplayer Widgets by name, so check it when that package changes
- [x] Leaderboard in a level, on Tab or the View button (`Leaderboard.cs`): kills, deaths, mute and block. Muting ends with the room. Blocking works both ways and stays on this machine, up to 100 players
- [x] Pictures of keys and buttons in all texts, for keyboard, Xbox and PlayStation (`Glyphs.cs`). A key without a picture is written
- [x] Accessibility: enemy markings, text size, message time, fewer flashes, tap instead of hold, game speed (solo)
- [x] Screen shake: off, light or full. Hit pauses and damage numbers: off or on
- [ ] Playtest all of it with [PLAYTEST.md](PLAYTEST.md), nothing of it has run in Unity yet

## v0.13: Steam integration

- [ ] Steamworks.NET (ZombCube already uses it) with the new App ID
- [x] 40 achievements in the game, each unlocks something to wear (`Achievements.cs`, [AVATARS.md](AVATARS.md)). One for each level and for each relic of the story
- [ ] The same 40 on Steam, with the same ids
- [ ] Stats and Endless leaderboards
- [ ] Steam Cloud saves
- [ ] Rich presence ("Story: The Lab", "Endless: Area 12")
- [ ] **Decision: co-op networking**
  - **Unity Relay** (current, client-server on Unity Transport, `CoopConnection.cs`): works over the internet and between all platforms, hides addresses, but has usage costs at scale.
  - **Steam lobbies and Steam Networking Sockets transport for NGO**: free relay, friend invites and Join Game from the Steam overlay, but Steam-only.

  A common setup is Steam on Steam builds and Relay elsewhere, behind one session interface.
- [x] Characters to dress: colors, patterns, faces, hats, outfits and gear, under CUSTOMIZE in the main menu
- [x] Monetisation decided: $9.99, no ads, no in-app purchases. What can be worn is earned by playing
- [ ] Decision after the release: a Supporter Pack as a small DLC, looks only (see [AVATARS.md](AVATARS.md))

## v0.14: Beta

- [ ] Playtesting with Steam Playtest, plus a demo for Steam Next Fest if the dates fit
- [ ] Performance pass (pooling everywhere, profiling with many enemies and 4 players)
- [ ] Do not trust clients: the server checks distance before opening doors, and limits damage per hit and shots per second. Today any client can report any damage, which also makes leaderboards easy to cheat
- [x] Our own list of players in the lobby (`LobbyPlayers.cs`): red until ready, green with a check after. The host can start once everybody is ready, and mute buttons work for others and for oneself
- [ ] Replace the rest of the Multiplayer Widgets lobby with our own on Multiplayer Services: the package has no version made for Unity 6.7
- [ ] Netcode hardening: disconnects mid-level, host leaving, slow connections (Multiplayer Tools network simulator)
- [ ] Steam Deck: verify controls, text size and performance; aim for Verified
- [ ] Bug bash and crash reporting

## v1.0: Release on Steam

Steam steps, in order:

1. Steamworks partner account and app (US$100 app credit fee per game)
2. Store page assets:
   - Capsules (header, small, main, vertical) and library art: done, see [Marketing/Steam](../Marketing/Steam/README.md)
   - At least 5 screenshots: 11 are there, coop and levels 6 to 10 are missing
   - Trailer: a first cut is there, coop and bosses are missing
   - Short and long descriptions, tags, system requirements, survey, languages, controller and accessibility: written in `Marketing/Steam/STORE_PAGE.md`. Open: measure the hardware numbers, and what is marked "later" there
3. Content survey and age ratings (IARC questionnaire in Steamworks)
4. "Coming Soon" store page, which must be live at least 2 weeks before release; collect wishlists
5. Builds uploaded with SteamPipe (depots for Windows, plus macOS and Linux if supported), with a beta branch for testing
6. Valve review of the store page and the build (allow several days for each)
7. Set price and launch discount, pick a launch date, press Release

## Known issues and tech debt

- `Button.prefab` has a missing script (an old copy of MyButton). GameScene's button works because the scene adds MyButton on top.
- Interactables sync by position over an RPC, so a joining player would not see doors already opened. That's fine while rooms close to joins once a game starts; revisit if drop-in co-op is wanted.
- `LiberationSans SDF - Fallback.asset` changes whenever Unity runs; consider adding it to `.gitignore` or committing it once.
