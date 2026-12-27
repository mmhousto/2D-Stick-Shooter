# Sounds

What the game plays, where each file is from, and what is still missing. Fill in the source whenever a file is added: the store page, the credits and any copyright claim need it.

## Music

Which piece plays when, and how loud, is set in `Assets/Resources/Music.asset`. The pieces blend into each other.

| When | File in `Assets/Audio/Music` | Volume | Artist on Pixabay |
|---|---|---|---|
| Main menu | `robot-laser-carnage-113855` | 0.6 | [DSTechnician](https://pixabay.com/users/dstechnician-26430546/) |
| Lockdowns and Endless | the same | 0.4 | |
| Story levels | [`2090 (loop)`](https://pixabay.com/music/beats-2090-cyberpunk-warrior-action-adventure-loop-104bpm-122325/) | 0.6 | producedg in the file name, Giazalea on the page |
| Boss, level 5 | `halodrome-120606` | 0.35 | DSTechnician |
| Final boss, level 10 | [`cyberpunk-futuristic-cyberpunk-industrial-music-474697`](https://pixabay.com/music/rock-cyberpunk-futuristic-cyberpunk-industrial-music-474697/) | 0.4 | HitsLab |
| Ending | [`sad-ambient-piano-the-last-tears-117405`](https://pixabay.com/music/ambient-sad-ambient-piano-the-last-tears-117405/) | 1 | Ashot_Danielyan |

## Still missing

**1** first, then **2**. **3** is nice to have. Picked by name and description from the search results, nobody has listened to them. All from [freesound_community](https://pixabay.com/users/46691455), except the music.

| | For | Until then | Listen to |
|---|---|---|---|
| 1 | Train passing (level 4) | only its horn | [Passing train on the tokyo metro](https://pixabay.com/sound-effects/city-passing-train-on-the-tokyo-metro-102035/) (macdaddyno1) |
| 1 | Health station | `upgrade`, lower | [Health Pickup](https://pixabay.com/sound-effects/film-special-effects-health-pickup-6860/) (KeshaFilm) |
| 1 | Ammo, weapon, keycard | `pickup`, the same as switching weapons, at three pitches | [Pick-Up SFX](https://pixabay.com/sound-effects/film-special-effects-pick-up-sfx-38516/)<br>Item Pick Up: [search](https://pixabay.com/sound-effects/search/item%20pick%20up/) |
| 1 | Player goes down | `hurt`, lower | body falling to ground: [search](https://pixabay.com/sound-effects/search/body%20fall/) |
| 1 | Pistol is cool again | nothing | [search](https://pixabay.com/sound-effects/search/power%20up%20beep/) |
| 2 | Upgrade panel, upgrade taken | `upgrade`, a notification; nothing when one is taken | Level Up (the one of 1 s): [search](https://pixabay.com/sound-effects/search/level%20up/)<br>[Power Charge](https://pixabay.com/sound-effects/film-special-effects-power-charge-6798/) |
| 2 | Slow motion on and off | nothing | [time stop](https://pixabay.com/sound-effects/film-special-effects-time-stop-80521/) (terminallynerdy) |
| 2 | Landing after a jump | nothing | [Jumping onto a hard floor](https://pixabay.com/sound-effects/film-special-effects-jumping-onto-a-hard-floor-with-shoes-and-some-walking-sounds-32345/) (wibwob), cut out the landing |
| 2 | Buttons and switches | `beep` and `spark` | Light Switch: [search](https://pixabay.com/sound-effects/search/light%20switch/) |
| 2 | Red circles of the final boss, before they explode | nothing | [search](https://pixabay.com/sound-effects/search/falling%20bomb%20whistle/) |
| 3 | Footsteps, also on metal | nothing, only in water | [Metal Steps](https://pixabay.com/sound-effects/film-special-effects-metal-steps-75081/) |
| 3 | Choosing in a menu | `menu-choose`, the same as moving, but lower | [Game UI sounds](https://pixabay.com/sound-effects/film-special-effects-game-ui-sounds-14857/) (Bertsz) |
| 3 | Results and Game Over, one short piece of music each | the music of the level goes on | [victory sting](https://pixabay.com/music/search/victory%20sting/), [game over dark](https://pixabay.com/music/search/game%20over%20dark/) |

Put new ones into `Assets/Audio/SFX` and keep their names.

## Effects

`Assets/Audio/SFX` has the files as they were downloaded, the game does not use them. `Tools/Audio/make_sounds.py` cuts them, makes them equally loud and writes them to `Assets/Resources/Sounds`, where the game finds them by name. To cut one differently, change its line there and run:

```bash
python3 Tools/Audio/make_sounds.py
```

How loud each one is stands in the code where it is played. For the weapons it is in `Assets/Weapons`.

All are from freesound_community, an account of uploads from Freesound. The last column is who made it there.

| Name in the game | Source | Made by |
|---|---|---|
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
| `door` | [Space Ship Door Open](https://pixabay.com/sound-effects/film-special-effects-space-ship-door-open-47688/) | MicktheMicGuy |
| `dumpster` | [metal_clangs](https://pixabay.com/sound-effects/city-metal-clangs-48510/) | decembered |
| `empty` | [Empty Gun Shot](https://pixabay.com/sound-effects/film-special-effects-empty-gun-shot-6209/) | KlawyKogut |
| `fire` | [Fire](https://pixabay.com/sound-effects/film-special-effects-fire-25697/) | RytmenPinnen |
| `glass` | [Glass Shatter 7](https://pixabay.com/sound-effects/film-special-effects-glass-shatter-7-95202/) | Greg_Surr |
| `growl-1` | [Zombie Growl 3](https://pixabay.com/sound-effects/horror-zombie-growl-3-6863/) | tonsil5 |
| `growl-2` | [growling zombie](https://pixabay.com/sound-effects/film-special-effects-growling-zombie-104988/) | nigelnix |
| `growl-3` | [Zombie Attack](https://pixabay.com/sound-effects/horror-zombie-attack-6419/) | soykevin |
| `growl-4`, `growl-5`, `growl-6`, `growl-7`, `growl-8` | zombie-packclean-record-70768 (number 70768 on Pixabay) | look on its page |
| `hurt` | [Male Hurt Sound](https://pixabay.com/sound-effects/people-male-hurt-sound-95206/) | HighPixel |
| `joined`, `upgrade` | [Notification](https://pixabay.com/sound-effects/film-special-effects-notification-6175/) | finn.appleton |
| `jump` | [Light woosh](https://pixabay.com/sound-effects/film-special-effects-light-woosh-7119/) | sophiehall3535 |
| `laser-grid` | [Power Buzz SFX loop](https://pixabay.com/sound-effects/technology-power-buzz-sfx-loop-86766/) | unfa |
| `menu-move`, `menu-choose` | [Select menu](https://pixabay.com/sound-effects/film-special-effects-select-menu-47560/) | icyjim |
| `nest` | [Heartbeat V2](https://pixabay.com/sound-effects/people-heartbeat-v2-101758/) | morganpurkis |
| `overheat` | [steam_burst](https://pixabay.com/sound-effects/steam-burst-6822/) | pengo_au |
| `paper` | [Rustling Paper](https://pixabay.com/sound-effects/film-special-effects-rustling-paper-46380/) | HarpyHarpHarp |
| `pillar` | [big stone door suddenly slamming shut](https://pixabay.com/sound-effects/film-special-effects-big-stone-door-suddenly-slamming-shut-45672/) | look on its page |
| `plate`, `clang` | [Metal Clang](https://pixabay.com/sound-effects/film-special-effects-metal-clang-88652/) | jashstudios |
| `power-down` | [Machine powering down](https://pixabay.com/sound-effects/technology-machine-powering-down-84722/) | Moistgoatman |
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
| `switch-weapon`, `pickup` | [Item Equip](https://pixabay.com/sound-effects/film-special-effects-item-equip-6904/) | mrickey13 |
| `train-horn` | [Train Horn (synthesized)](https://pixabay.com/sound-effects/city-train-horn-synthesized-39355/) | look on its page |
| `turret-shot` | [Laser gun](https://pixabay.com/sound-effects/film-special-effects-laser-gun-72558/) | Navadaux |
| `wade-1`, `wade-2`, `wade-3`, `wade-4` | [Wet Steps on Liquid and Dirt](https://pixabay.com/sound-effects/film-special-effects-wet-steps-on-liquid-and-dirt-59506/) | look on its page |
| `water` | [Water_Lapping_River](https://pixabay.com/sound-effects/nature-water-lapping-river-32299/) | look on its page |
| `wind` | [Wind Loop](https://pixabay.com/sound-effects/nature-wind-loop-37236/) | Aelstraz |
| `zap` | [Electrical Shock (Zap)](https://pixabay.com/sound-effects/electrical-shock-zap-106412/) | BigKahuna360 |
| `zombie-dies` | zombie-death-2-95167 (number 95167 on Pixabay) | look on its page |

Not cut, in `Assets/Audio`:

| File | Plays | Source | Artist |
|---|---|---|---|
| `laser-104024.mp3` | Shots of the pistol | [laser](https://pixabay.com/sound-effects/film-special-effects-laser-104024/) | freesound_community |
| `bullet-hit.mp3`, `bullet-hit-zombie.mp3` (1.9 s) | A bullet hits a wall, or a zombie | Not known, the names were changed. Replace them if it is still not known before v1.0: [bullet ricochet](https://pixabay.com/sound-effects/bullet-ricochet-108110/), [Bullet Hit Metal](https://pixabay.com/sound-effects/film-special-effects-bullet-hit-metal-84818/), or VisceralBulletImpacts for zombies | Not known |
| `explosion.wav`, `blast-beep.wav` | Explosions; BlastSquare and mines | Made for this game | - |

## Rules

- Short sounds as mono WAV or OGG, music as stereo OGG or MP3. Loops must not click where they start again.
- Keep the number Pixabay puts in the file name, it leads back to the page.
- Anything that can hurt (beep, charge, beams, shock wave, storm, train) gets a sound of its own that nothing else uses. It is a warning.
- Look at the licence and at any Content ID note on the page of a track before using it, and keep a copy of the licence certificate.
- Steam asks about content made with AI that players see or hear, art and sounds alike. Write down which files that is true for.
- New sources need `SoundVolume.Follow`, so the options change them too.
- This repository is public. The licence of Pixabay does not allow passing files on as they are, only as a part of something. Make it private, or keep the downloads somewhere else, before v1.0.
