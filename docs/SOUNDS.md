# Sounds

What the game plays, where each file is from, and what is still missing. Fill in the source whenever a file is added: the store page, the credits and any copyright claim need it.

## Music

Which piece plays when, and how loud, is set in `Assets/Resources/Music.asset`. The pieces blend into each other in 1.5 seconds. After a lockdown or a boss it takes 10: the fight fades out over 8 seconds, and from the fourth on the calm comes in.

| When | File in `Assets/Audio/Music` | Volume | Artist on Pixabay |
|---|---|---|---|
| Main menu | `robot-laser-carnage-113855` | 0.6 | [DSTechnician](https://pixabay.com/users/dstechnician-26430546/) |
| Lockdowns, also in Endless | the same | 0.4 | |
| Story levels, Endless outside of lockdowns | [`2090 (loop)`](https://pixabay.com/music/beats-2090-cyberpunk-warrior-action-adventure-loop-104bpm-122325/) | 0.6 | producedg in the file name, Giazalea on the page |
| Boss, level 5, and area 5, 15... in Endless | `halodrome-120606` | 0.35 | DSTechnician |
| Final boss, level 10, and area 10, 20... in Endless | [`cyberpunk-futuristic-cyberpunk-industrial-music-474697`](https://pixabay.com/music/rock-cyberpunk-futuristic-cyberpunk-industrial-music-474697/) | 0.4 | HitsLab |
| Ending | [`sad-ambient-piano-the-last-tears-117405`](https://pixabay.com/music/ambient-sad-ambient-piano-the-last-tears-117405/) | 1 | Ashot_Danielyan |

## Still missing

Nothing. Put new ones into `Assets/Audio/SFX` and keep their names.

## Effects

`Assets/Audio/SFX` has the files as they were downloaded, the game does not use them. `Tools/Audio/make_sounds.py` cuts them, makes them equally loud and writes them to `Assets/Resources/Sounds`, where the game finds them by name. To cut one differently, change its line there and run:

```bash
python3 Tools/Audio/make_sounds.py
```

How loud each one is stands in the code where it is played. For the weapons it is in `Assets/Weapons`.

All are from freesound_community, an account of uploads from Freesound. The last column is who made it there.

| Name in the game | Source | Made by |
|---|---|---|
| `train-passing` | train-passing-65882 (number 65882 on Pixabay) | look on its page |
| `heal` | heal-up-39285 (number 39285 on Pixabay) | look on its page |
| `pickup` | item-pickup-37089 (number 37089 on Pixabay) | look on its page |
| `new-weapon` | powerup-84510 (number 84510 on Pixabay) | look on its page |
| `keycard` | coin-pickup-98269 (number 98269 on Pixabay) | look on its page |
| `upgrade` | beep-scale-upgrade-68617 (number 68617 on Pixabay) | look on its page |
| `upgrade-taken` | powerup-41954 (number 41954 on Pixabay) | look on its page |
| `objective` | effect_notify-84408 (number 84408 on Pixabay) | look on its page |
| `boss-rain` | r_laser_p-95552 (number 95552 on Pixabay) | look on its page |
| `cooled` | recharge-sound-99815 (number 99815 on Pixabay) | look on its page |
| `land`, `step` | [Jumping onto a hard floor](https://pixabay.com/sound-effects/film-special-effects-jumping-onto-a-hard-floor-with-shoes-and-some-walking-sounds-32345/) | wibwob |
| `step-metal` | [Metal Steps](https://pixabay.com/sound-effects/film-special-effects-metal-steps-75081/) | look on its page |
| `slow-motion` | eerie-slow-motion-effect-31536 (number 31536 on Pixabay) | look on its page |
| `lever` | metal-lever-1-106665 (number 106665 on Pixabay) | look on its page |
| `button` | light-switch-81967 (number 81967 on Pixabay) | look on its page |
| `alarm` | [sci-fi facility alarm loop](https://pixabay.com/sound-effects/film-special-effects-sci-fi-facility-alarm-loop-96113/) | buzzsaw08 |
| `armor-breaks` | [Hard metal impact](https://pixabay.com/sound-effects/film-special-effects-hard-metal-impact-43052/) | ronnyver |
| `armor-hit` | [shield guard](https://pixabay.com/sound-effects/film-special-effects-shield-guard-6963/) | nekoninja |
| `beep` | short-beep-tone-47916 (number 47916 on Pixabay) | look on its page |
| `boss-beams` | [laser beam](https://pixabay.com/sound-effects/laser-beam-76426/) | peepholecircus |
| `boss-beams-charge` | [Sci-Fi Weapon Charging 01](https://pixabay.com/sound-effects/film-special-effects-sci-fi-weapon-charging-01-96645/) | Tim_Verberne |
| `boss-charge` | [Monster Growl](https://pixabay.com/sound-effects/monster-growl-94803/) | Rizzard |
| `boss-falls` | [Beast deep groan](https://pixabay.com/sound-effects/horror-beast-deep-groan-100480/) | vykroft |
| `boss-leap`, `boss-lands` | [whoosh+boom](https://pixabay.com/sound-effects/film-special-effects-whooshboom-92372/) | look on its page |
| `boss-shot` | [laser](https://pixabay.com/sound-effects/film-special-effects-laser-14792/) | kafokafo |
| `boss-wakes` | [Monster Roar Deep](https://pixabay.com/sound-effects/film-special-effects-monster-roar-deep-30199/) | quadraslayer |
| `car-alarm` | [Car Alarm Siren](https://pixabay.com/sound-effects/car-alarm-siren-31113/) | Kinoton |
| `container` | [metal impact, echo](https://pixabay.com/sound-effects/metal-impact-echo-83475/) | look on its page |
| `crane` | [Electric Motor Whir](https://pixabay.com/sound-effects/film-special-effects-electric-motor-whir-77588/) | jasonLON |
| `crate-breaks` | crate-break-1-93926 (number 93926 on Pixabay) | look on its page |
| `blast-beep` | [Bomb Countdown Beeps](https://pixabay.com/sound-effects/film-special-effects-bomb-countdown-beeps-6868/) | snakebarney |
| `bullet-hit-glass` | [080874_Bullet Hit](https://pixabay.com/sound-effects/film-special-effects-080874-bullet-hit-39873/) | look on its page |
| `down` | [body falling to ground](https://pixabay.com/sound-effects/film-special-effects-body-falling-to-ground-100474/) | MelvinJaepel |
| `door` | [Space Ship Door Open](https://pixabay.com/sound-effects/film-special-effects-space-ship-door-open-47688/) | MicktheMicGuy |
| `dumpster` | [metal_clangs](https://pixabay.com/sound-effects/city-metal-clangs-48510/) | decembered |
| `empty` | [Empty Gun Shot](https://pixabay.com/sound-effects/film-special-effects-empty-gun-shot-6209/) | KlawyKogut |
| `explosion` | [Medium Explosion](https://pixabay.com/sound-effects/film-special-effects-medium-explosion-40472/) | JuveriSetila |
| `fire` | [Fire](https://pixabay.com/sound-effects/film-special-effects-fire-25697/) | RytmenPinnen |
| `game-over` | [Soft Cinematic Impact](https://pixabay.com/sound-effects/film-special-effects-soft-cinematic-impact-94781/) | Rizzard |
| `glass` | [Glass Shatter 7](https://pixabay.com/sound-effects/film-special-effects-glass-shatter-7-95202/) | Greg_Surr |
| `growl-1` | [Zombie Growl 3](https://pixabay.com/sound-effects/horror-zombie-growl-3-6863/) | tonsil5 |
| `growl-2` | [growling zombie](https://pixabay.com/sound-effects/film-special-effects-growling-zombie-104988/) | nigelnix |
| `growl-3` | [Zombie Attack](https://pixabay.com/sound-effects/horror-zombie-attack-6419/) | soykevin |
| `growl-4`, `growl-5`, `growl-6`, `growl-7`, `growl-8` | zombie-packclean-record-70768 (number 70768 on Pixabay) | look on its page |
| `hurt` | [Male Hurt Sound](https://pixabay.com/sound-effects/people-male-hurt-sound-95206/) | HighPixel |
| `joined` | [Notification](https://pixabay.com/sound-effects/film-special-effects-notification-6175/) | finn.appleton |
| `jump` | [Light woosh](https://pixabay.com/sound-effects/film-special-effects-light-woosh-7119/) | sophiehall3535 |
| `laser-grid` | [Power Buzz SFX loop](https://pixabay.com/sound-effects/technology-power-buzz-sfx-loop-86766/) | unfa |
| `menu-move`, `menu-choose` | [Select menu](https://pixabay.com/sound-effects/film-special-effects-select-menu-47560/) | icyjim |
| `nest` | [Heartbeat V2](https://pixabay.com/sound-effects/people-heartbeat-v2-101758/) | morganpurkis |
| `overheat` | [steam_burst](https://pixabay.com/sound-effects/steam-burst-6822/) | pengo_au |
| `paper` | [Rustling Paper](https://pixabay.com/sound-effects/film-special-effects-rustling-paper-46380/) | HarpyHarpHarp |
| `pillar` | [big stone door suddenly slamming shut](https://pixabay.com/sound-effects/film-special-effects-big-stone-door-suddenly-slamming-shut-45672/) | look on its page |
| `plate`, `clang` | [Metal Clang](https://pixabay.com/sound-effects/film-special-effects-metal-clang-88652/) | jashstudios |
| `power-down` | [Machine powering down](https://pixabay.com/sound-effects/technology-machine-powering-down-84722/) | Moistgoatman |
| `results` | [Success Fanfare Trumpets](https://pixabay.com/sound-effects/film-special-effects-success-fanfare-trumpets-6185/) | FunWithSound |
| `secret` | [Mystery Jingle](https://pixabay.com/sound-effects/musical-mystery-jingle-46214/) | Breviceps |
| `shot-assault` | [BLASTER 2](https://pixabay.com/sound-effects/film-special-effects-blaster-2-81267/) | tutarap |
| `shot-shotblaster` | [Heavy Mounted Assault Plasma Gun](https://pixabay.com/sound-effects/film-special-effects-heavy-mounted-assault-plasma-gun-37856/) | Kreastricon62 |
| `shot-sniper` | [Sniper Rifle Firing Shot With Echo (1)](https://pixabay.com/sound-effects/film-special-effects-sniper-rifle-firing-shot-with-echo-1-96422/) | look on its page |
| `shot-submachine` | [Zip Laser](https://pixabay.com/sound-effects/film-special-effects-zip-laser-94333/) | look on its page |
| `sleeper-wakes` | [Monster Zombie Scream](https://pixabay.com/sound-effects/horror-monster-zombie-scream-105972/) | lolamadeus |
| `snore` | [snoring1](https://pixabay.com/sound-effects/people-snoring1-67388/) | lucario7631 |
| `spark` | [Electricity Sound](https://pixabay.com/sound-effects/film-special-effects-electricity-sound-6066/) | NachtmahrTV |
| `split`, `nest-dies` | [Slimy](https://pixabay.com/sound-effects/film-special-effects-slimy-77623/) | gilligan_itm |
| `spotted` | [Digital Siren Alarm Loop](https://pixabay.com/sound-effects/film-special-effects-digital-siren-alarm-loop-79993/) | bbrocer |
| `steam` | [steam 2](https://pixabay.com/sound-effects/film-special-effects-steam-2-36231/) | JustineOu |
| `stone-door` | tomb-door-open-stone-scrape-102748 (number 102748 on Pixabay) | look on its page |
| `storm` | [Howling Wind](https://pixabay.com/sound-effects/nature-howling-wind-73982/) | Kodack |
| `storm-siren` | [Siren Loop](https://pixabay.com/sound-effects/musical-siren-loop-107328/) | look on its page |
| `switch-weapon` | [Item Equip](https://pixabay.com/sound-effects/film-special-effects-item-equip-6904/) | mrickey13 |
| `train-horn` | [Train Horn (synthesized)](https://pixabay.com/sound-effects/city-train-horn-synthesized-39355/) | look on its page |
| `turret-shot` | [Laser gun](https://pixabay.com/sound-effects/film-special-effects-laser-gun-72558/) | Navadaux |
| `wade-1`, `wade-2`, `wade-3`, `wade-4` | [Wet Steps on Liquid and Dirt](https://pixabay.com/sound-effects/film-special-effects-wet-steps-on-liquid-and-dirt-59506/) | look on its page |
| `water` | [Water_Lapping_River](https://pixabay.com/sound-effects/nature-water-lapping-river-32299/) | look on its page |
| `wind` | [Wind Loop](https://pixabay.com/sound-effects/nature-wind-loop-37236/) | Aelstraz |
| `zap` | [Electrical Shock (Zap)](https://pixabay.com/sound-effects/electrical-shock-zap-106412/) | BigKahuna360 |
| `zombie-dies` | zombie-death-2-95167 (number 95167 on Pixabay) | look on its page |

`explosion`, `blast-beep` and `bullet-hit-glass` are written to `Assets/Audio`, prefabs and scenes point at them.

Not cut, in `Assets/Audio`:

| File | Plays | Source | Artist |
|---|---|---|---|
| `laser-104024.mp3` | Shots of the pistol | [laser](https://pixabay.com/sound-effects/film-special-effects-laser-104024/) | freesound_community |
| `bullet-hit.mp3` | A bullet hits a wall | [080998_Bullet Hit](https://pixabay.com/sound-effects/film-special-effects-080998-bullet-hit-39870/) (number 39870 on Pixabay) | freesound_community |
| `bullet-hit-zombie.mp3` | A bullet hits a zombie | [080884_Bullet Hit](https://pixabay.com/sound-effects/film-special-effects-080884-bullet-hit-39872/) (number 39872 on Pixabay) | freesound_community |

## When each one plays

Unless it says something else, a sound comes from the object, and gets quieter with distance. "Everywhere" is equally loud wherever you are.

### Weapons and players

| Sound | When | On |
|---|---|---|
| `shot-shotblaster`, `shot-submachine`, `shot-assault`, `shot-sniper` | Each shot of that weapon | The player who fires |
| `laser-104024` (not cut) | Each shot of the Blaster | The player who fires |
| `overheat` | The Blaster gets too hot. Also: a steam pipe bursts | Only for that player. Steam pipe |
| `cooled` | The Blaster can fire again | Only for that player |
| `empty` | The weapon has no ammo left, or something locked is chosen in Customize | Only for that player |
| `switch-weapon` | A hand takes another weapon | The player who switches |
| `jump` | You jump | Only for that player |
| `land` | A player lands after a jump. In water it is `wade` | Any player |
| `step` | A player walks on a floor that is not metal | Any player |
| `step-metal` | A player walks on a metal floor: machine rooms, catwalks, containers, trains | Any player |
| `wade` | A player moves through shallow water | Any player |
| `hurt` | A player is hit. Louder and lower when they go down | Any player |
| `down` | A player goes down: the body falls | Any player |
| `slow-motion` | As long as slow motion is on, also that of a teammate (loop) | Everywhere |
| `joined` | You joined a game, or somebody else joins | Everywhere |

### Things to pick up

| Sound | When | On |
|---|---|---|
| `pickup` | Ammo is taken or bought. Higher and quieter for scrap | Ammo box, scrap and shop in Endless |
| `new-weapon` | A weapon is taken or bought | Weapon on the floor, also the hidden ones, chests and shop in Endless |
| `keycard` | The keycard is taken | Keycard |
| `heal` | Somebody heals | Health station, shop in Endless |
| `secret` | Something hidden is found | Hidden research data, relic (also in Endless), the cure, and an achievement is done. Not when somebody only walks into a secret room |
| `upgrade` | A new level. In the story the upgrades open | Only for that player |
| `upgrade-taken` | An upgrade is chosen, armor bought, or a new look saved | Only for that player |
| `objective` | The objective changes. Not for the first one of a level | Everywhere |

### Things to use

| Sound | When | On |
|---|---|---|
| `button` | It is pressed | Button on the wall |
| `lever` | It is pulled | Power switch, fuse box, side door of the Maglev (before it opens) |
| `spark` | It is pulled, or about to go off | Power switch, fuse box, torn cable (warning) |
| `zap` | The water is under current | Torn cable |
| `beep` | It is used | Computers with a log, turret terminal, crane console, both terminals of Endless and the consoles at its two doors |
| `paper` | It is read | Notes on desks. Also the panels of a comic that have no sound of their own |
| `door` | A door opens. Lower when one shuts | All doors, both doors of a mantrap in Endless, the door behind the team at a lockdown, side doors of the Maglev |
| `stone-door` | The hidden way opens | Hidden passage behind furniture |
| `plate` | Somebody or something steps on it, higher when it comes up again | Pressure plate |
| `power-down` | All its emitters are shot | Laser grid |
| `clang` | It is closed, or shot | Gas valve, coupling of the Maglev |
| `crane` | A container comes down, and goes up again | Crane, where the container is |
| `container` | Something heavy lands | Container of a crane, shutter of a coupling |
| `dumpster` | It is shoved | Dumpster, the crate on rails in the Cure Facility |

### Things that break

| Sound | When | On |
|---|---|---|
| `crate-breaks` | It is destroyed | Breakable crates and everything else that breaks and has no sound of its own |
| `glass` | It breaks | Window |
| `pillar` | It falls | Cracked wall, pillar in a boss fight |
| `armor-breaks` | Its last plate or shield is gone, or it is destroyed | Enemies with armor, shield on top of ShieldedSquare, laser emitter, armor of a player |
| `armor-hit` | It is hit and holds | Enemies with armor, shield on top of ShieldedSquare, armor of a player |
| `explosion` | It explodes | Barrel, car, mine, BlastSquare |

### Dangers

| Sound | When | On |
|---|---|---|
| `alarm` | The first 9 seconds of a lockdown (loop) | Room of the lockdown |
| `steam` | As long as it comes out (loop) | Burst steam pipe, open gas valve (quieter) |
| `laser-grid` | As long as it is on (loop) | Laser grid |
| `fire` | As long as it burns (loop) | Car, fuel on the floor, zombies hit by the legendary Shotblaster |
| `car-alarm` | As long as it burns (loop) | Car |
| `water` | Always (loop) | Water |
| `wind` | Close to it (loop) | Open side doors and the flat car of the Maglev. Quiet at the way into a hidden room of Endless |
| `storm-siren` | Before a storm (loop) | Exclusion Zone, everywhere |
| `storm` | During a storm, quieter under a roof (loop) | Exclusion Zone, everywhere |
| `spotted` | A light finds you | Searchlight, only for that player |
| `turret-shot` | Each shot | Turret |
| `train-horn` | A train is about to come | Track in the Subway |
| `train-passing` | The train passes | Track in the Subway |
| `blast-beep` | Before it explodes, faster and faster | BlastSquare, mine |

### Enemies

| Sound | When | On |
|---|---|---|
| `growl` | Every 4 to 14 seconds, one of eight | All enemies but the boss |
| `zombie-dies` | It dies. Not when a BlastSquare blows up | All enemies but the boss |
| `split` | It dies and becomes two | DupeSquare, with armor too |
| `snore` | Until it wakes up (loop) | Sleeping zombie |
| `sleeper-wakes` | It wakes up | Sleeping zombie |
| `nest` | Until it is destroyed (loop) | Nest |
| `nest-dies` | It is destroyed | Nest |
| `bullet-hit` (not cut) | A bullet hits a wall | The bullet |
| `bullet-hit-zombie` (not cut) | A bullet hits an enemy | The bullet |
| `bullet-hit-glass` | A bullet hits a window, together with `glass` | The bullet |

### The boss, levels 5 and 10

| Sound | When | On |
|---|---|---|
| `boss-wakes` | The fight starts, and each new phase | Everywhere |
| `boss-shot` | Each round of its bullets | BossSquare |
| `boss-charge` | It charges | BossSquare |
| `boss-falls` | It is beaten | Everywhere |
| `boss-leap` | It leaps, only the final boss | BossSquare |
| `boss-lands` | It lands with a shock wave, only the final boss | Where it lands |
| `boss-beams-charge` | The beams are about to come, only the final boss | BossSquare |
| `boss-beams` | As long as they turn (loop), only the final boss | BossSquare |
| `boss-rain` | The red circles show up, only the final boss | Everywhere |

### Menus

| Sound | When | On |
|---|---|---|
| `menu-move` | Another button is selected | All menus |
| `menu-choose` | A button is pressed | All menus |
| `results` | The results show up. The music is quiet meanwhile | Everywhere |
| `game-over` | Game Over shows up. The music is quiet meanwhile | Everywhere |

### Comics

**Volumes in the options:** all of these follow "Sound effects". Three groups also have a volume of their own, see the lists at the top of `Sounds.cs`:

| Volume | Sounds |
| --- | --- |
| Weapons | All shots of players, bullet hits, `empty`, `overheat`, `cooled`, `switch-weapon`, `new-weapon` |
| Footsteps | `step`, `step-metal`, `land`, `wade` |
| Zombies | `growl`, `zombie-dies`, `split`, `snore`, `sleeper-wakes`, `nest`, `nest-dies`, all `boss-` sounds, the beeps of BlastSquare |

The panels of the comics use sounds from above, in `StoryLevels.cs`: `alarm`, `beep`, `boss-lands`, `boss-leap`, `boss-wakes`, `crate-breaks`, `door`, `glass`, `growl`, `pillar`, `secret`, `sleeper-wakes`, `spotted`, `train-horn`, `turret-shot`, `wade`. All others sound like `paper`.

## Rules

- Short sounds as mono WAV or OGG, music as stereo OGG or MP3. Loops must not click where they start again.
- Keep the number Pixabay puts in the file name, it leads back to the page.
- Anything that can hurt (beep, charge, beams, shock wave, storm, train) gets a sound of its own that nothing else uses. It is a warning.
- Look at the licence and at any Content ID note on the page of a track before using it, and keep a copy of the licence certificate.
- Steam asks about content made with AI that players see or hear, art and sounds alike. Write down which files that is true for.
- New sources need `SoundVolume.Follow`, so the options change them too.
- This repository is public. The licence of Pixabay does not allow passing files on as they are, only as a part of something. Make it private, or keep the downloads somewhere else, before v1.0.
