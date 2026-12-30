# Avatars and achievements

Every player dresses their own character under **CUSTOMIZE** in the main menu. Achievements unlock more to wear.

It is only for the looks. Nothing a player wears changes how they move, shoot or are hit: the hitbox is the same circle for everybody.

## Rules

- All 54 colors are free, and so are about a third of the other parts. The rest comes from achievements, never from money.
- Players can be red and green like the enemies. They stay easy to tell apart: players are round with a white ring, enemies are square.
- Three colors: the first for body and hands, the second for the pattern, the third for hoodie, cape and hero suit.
- The base game costs $9.99, without ads and without in-app purchases.
- Each of the 40 achievements unlocks at least one part.

## Free from the start

| Slot | Parts |
| --- | --- |
| Pattern | Plain, Stripes, Spots, Half |
| Eyes | Focused, Calm, Happy, Wink, Tired |
| Mouth | Smile, Smirk, Grin, Flat, Laugh |
| Face | Round glasses, Shades |
| Hat | Cap, Beanie, Party hat, Headphones |
| Outfit | Hoodie, Sailor |
| Gear | Backpack |

## Achievements

| Name | What to do | Unlocks |
| --- | --- | --- |
| Breakout | Finish the Lab | Lab coat (outfit) |
| Discharged | Finish Quarantine | Scrubs (outfit) |
| Eleven Blocks | Finish the Streets | Police (outfit) |
| Mind the Gap | Finish the Subway | Hard hat (hat) |
| One Vial | Finish the Cure Facility | Hazmat (outfit) |
| High Tide | Finish the Harbor | Eye patch (face), Pirate (hat) |
| End of the Line | Finish the Maglev | Ski goggles (face) |
| Ashes to Ashes | Finish the Exclusion Zone | Gas mask (face) |
| Friendly Fire | Finish the Blockade | Cyclops (eyes), Army helmet (hat) |
| Is it over? | Finish the Government Lab | Crown (hat), Hero (outfit) |
| ZombCube | Find the relic in the Harbor | Hexes (pattern) |
| Squares on a Train | Find the relic on the Maglev | Cape (gear) |
| 80 Percent | Find the relic in the Exclusion Zone | Robot visor (face) |
| Level 157 | Find the relic in the Blockade | Circuit (pattern) |
| There Was Cake | Find the relic in the Government Lab | Hearts (eyes) |
| Shotty Snipes | Hold a Shotblaster and a Sniper Blaster | Cowboy (hat) |
| Pacifist | Beat the Subway lockdown without anybody shooting | Scared (eyes) |
| Heavy Lifting | Beat the Harbor lockdown without anybody shooting | Traffic cone (hat) |
| Silence! | Mute yourself in the lobby | Moustache (face) |
| No Bean Left Behind | Beat the whole story in one go, without anyone going down | Halo (hat) |
| Not a Scratch | Finish a story level without losing health | Astronaut (outfit) |
| Secret Keeper | Find everything there is in a story level | Night vision (face) |
| Bookworm | Read all notes and terminals on every story level | Top hat (hat) |
| 99 Pace | Finish a story level in under 5 minutes | Bolt (pattern) |
| House Special | Let traps kill 50 zombies in one story level | Chef hat (hat) |
| Better Together | Finish a story level in a team | Tongue (mouth) |
| Square Destroyer I | Eliminate 100 ZombSquares | Combat vest (outfit) |
| Square Destroyer II | Eliminate 1,000 ZombSquares | Tanks (gear) |
| Square Destroyer III | Eliminate 10,000 ZombSquares | Zomb plush (hat) |
| Boss Buster | Beat bosses: 10 | Fangs (mouth), Tuxedo (outfit) |
| Big Boom | Kill 5 zombies with one explosion | Gritted (mouth) |
| Full Arsenal | Carry every blaster at once | Camo (pattern) |
| Too Hot to Handle | Overheat both hands at the same time | Firefighter (outfit) |
| Legendary | Get a legendary weapon in Endless | Starry (eyes) |
| Bunny Hop | Jump: 500 | Propeller (hat) |
| Bullet Time | Spend seconds in slow motion: 300 | Suspicious (eyes) |
| It Happens | Go down for the first time | Worried (mouth), Bandage (face) |
| Just Looking Around | Clear 5 areas in one run of Endless | Viking (hat) |
| Frequent Flyer | Clear 20 areas in one run of Endless | Wings (gear) |
| Daily Dose | Clear 5 areas in a daily run | Shocked (mouth) |

Good to know:

- **Pacifist** and **Heavy Lifting**: nobody in the team may fire from the moment the lockdown starts until its doors open. Trains kill whatever stands on the tracks. In the Harbor the two cranes and the current in the pools do it, and the current also comes by itself.
- **No Bean Left Behind**: from the Lab to the Government Lab without going back to the main menu, and nobody goes down once, also no teammate. Trying the Lab again is a new start.
- **Not a Scratch** is about your own health. Damage that armor takes does not count.
- **Secret Keeper**: every note, terminal, hidden research data and relic of the level. What a teammate finds counts for all.
- **Bookworm**: a level counts as soon as everything in it was read, in one go through the level. The ten levels can be done in any order and on different days. What a teammate reads counts for all.
- **Square Destroyer**: every kind of enemy counts, in the story and in Endless.
- **House Special**: kills that belong to nobody count, like those of trains, cranes, gas and current. See "Traps" in the results.
- In coop, clients hear about their kills at the end of a level or a run. Who leaves before that does not get them.
- While testing Endless with the settings for it in the editor, nothing counts.

## Reactions

For a moment the face changes, on every machine: when a player is hit, below a quarter of health, with a new level, and when a boss falls. Who is down stays on the floor in darker colors until they get up again.

## How it works

| File | What it does |
| --- | --- |
| `Weapons/AvatarParts.cs` | Every part and what unlocks it. **Only add new ones at the end**, the numbers are saved |
| `Weapons/AvatarLook.cs` | What somebody wears, as ten numbers |
| `Weapons/AvatarLayers.cs` | Which pictures lie on top of each other, and the reactions |
| `Weapons/AchievementList.cs` | All achievements. **Never change an id**, it is saved and will be the name on Steam |
| `Achievements.cs` | The game tells it what happens |
| `AchievementPopup.cs` | The message on the right side of the screen, and saving |
| `PlayerAvatar.cs` | Draws a player in the level. `PlayerManager` adds it, so the prefab stays as it is |
| `Menus/CustomizeMenu.cs` | The menu |
| `Menus/MenuHero.cs` | Your own character in the picture of the main menu |

The pictures are in `Resources/Avatar`, drawn in `Tools/Art/Avatar`. Names that end in `Tint` are white and get a color in the game.

**A new hat**: draw `HatName.svg` (512 x 512, the ball is in the middle with a radius of 122), render it, and add it at the end of the hats in `AvatarParts.cs`. `AvatarTests` says when a picture is missing.

## Security

- Over the network goes one number per player. Each machine checks every part of it, and what does not exist becomes the standard part. No pictures and no texts are ever sent.
- Looks and achievements are files on the machine of the player and are checked when they are read. Somebody can edit them and wear a crown they did not earn. That harms nobody, so the server does not check it. Leaderboards must never rely on these files.

## Later

- **Steam** (v0.13): the same 40 achievements with the same ids, sent to Steam as soon as they are done here, and once for those that were done before.
- **Supporter Pack** (an idea, after the release): a small DLC for about $3.99 with a few extra looks and the soundtrack, for those who want to give more. Never anything that helps in the game, and never a part that others could earn.
