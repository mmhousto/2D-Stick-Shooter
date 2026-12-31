# Steam store page: what to fill in

Everything here describes the game as it is in v0.12. What is still missing is marked **later**: Steam compares the page and the survey with the build, so tick it only when it works.

**Sure:** what the game does (from the code) and Valve's definitions (read on their pages, listed at the end).
**To check:** hardware numbers, the likely age ratings, and the exact wording of the forms, which only open after signing in.

## Basic info

| Field | Fill in |
|---|---|
| Name | ZombSquare. It cannot be changed freely after the review |
| Developer, publisher | Your studio name, spelled as on the page of ZombCube |
| Type | Game |
| Franchise | The same as ZombCube, if you set one up |
| Price | $9.99, no ads, no in-app purchases |
| Early Access | No |
| Website, support contact | Yours. Not written here, this repository is public |
| Account of another company needed | No. The game signs in to Unity by itself, without a name or password |
| Extra DRM, anti-cheat | None |
| Privacy policy | Add a link, see [Online services](#online-services) |

## Short description

Plain text, no dates, no line breaks. 267 characters.

> A comic-book twin-stick shooter with a blaster in each hand. Aim both on their own, slow down time and blast hordes of square zombies. Break out of the Lab in a 10-level story or survive Endless, where every run is put together anew. Solo or online co-op for up to 4.

## About this game

Paste it into the description editor. No links and no other games in here, that is a rule of Steam: so nothing about ZombCube.

```text
[h2]Two hands. Two blasters. A lot of squares.[/h2]
You wake up in a lab. The doors are locked, the staff is gone, and what is left of them has corners. Grab a blaster for each hand, aim them in two directions at once and shoot your way out.

[h2]Story: carry the cure through a dead city[/h2]
Ten levels, each with its own idea. Fight in a quarantine ward, on a dark subway platform between two tracks, on a train at full speed and under searchlights that shoot whatever they see. Comic pages tell the story. Notes, relics and secret rooms tell the rest of it.

[h2]Endless: how far can you get?[/h2]
[list]
[*]Areas are put together anew each run, in nine different looks
[*]Explore at your own speed, then hold out in the lockdown
[*]Spend your scrap in the safe room, then choose one of two doors
[*]Find blasters from common to legendary
[*]Face a boss at the end of every fifth area
[*]Play the daily run: the same rooms for everybody, new each day
[/list]

[h2]Alone or with friends[/h2]
Play everything solo, or online with up to four players. Voice chat with push to talk is built in, and you can mute or block anybody, also in the middle of a level.

[h2]Use the room[/h2]
Barrels, cars and fuel explode. Gas fills a room. Trains run over whoever stands on the tracks, square or not. Slow down time when it gets tight.

[h2]Look good while doing it[/h2]
40 challenges unlock 54 colors, hats, faces, outfits and more. They change how you look, never how strong you are, and none of them costs money.

[h2]Play it your way[/h2]
Change every key and button. Turn on larger text, signs under special enemies, fewer flashes, or tapping instead of holding. Turn the screen shake down or off. Solo games can run slower.
```

Moving pictures for it are in `Description/`, 616 pixels wide. The only word in them is a SUBWAY sign on a wall, so they fit every language. Together they are about 13 MB, Steam allows 5 MB for each and 15 MB for all. In the editor, upload them and put each one right under its headline:

| Headline | Picture |
|---|---|
| Two hands. Two blasters. A lot of squares. | `1-TwoBlasters.gif` |
| Story | `2-Story.gif`, the first five levels |
| Endless | `3-Endless.gif` |
| Alone or with friends | None yet, needs a recording of co-op. There are 2 MB left for it |
| Use the room | `4-UseTheRoom.gif` |
| Look good while doing it | `5-Customize.gif` |

## Genres

**Action** first, then **Indie**. Not Adventure, RPG or Strategy.

## Tags

At least 5, the first 20 count. The first five should describe the game alone, some filters only look at the first 15. All of these exist on Steam.

1. Top-Down Shooter
2. Twin Stick Shooter
3. Zombies
4. Online Co-Op
5. Action Roguelike
6. Shoot 'Em Up
7. Comic Book
8. Bullet Time
9. Post-apocalyptic
10. Sci-fi
11. Procedural Generation
12. Character Customization
13. Cartoony
14. Top-Down
15. Dark Humor
16. PvE
17. 2D
18. Action
19. Singleplayer
20. Indie

Left out on purpose: *Hand-drawn* (does not fit the AI answer below), *Gore* (there is none), *Horror* (the places are dark, the game is not scary), *Local Co-Op* and *PvP* (not in the game).

## Features

| Feature | Tick it? | Why |
|---|---|---|
| Single-player | Yes | Both modes |
| Online Co-op | Yes | Up to 4 players |
| Cross-Platform Multiplayer | **Later** | When two platforms on sale, or Steam and itch.io, were tested together with the same version |
| Online PvP, LAN, shared or split screen | No | Not in the game |
| Remote Play Together | No | Needs players on one screen |
| Steam Achievements | **Later** | The 40 are in the game, not yet on Steam (v0.13) |
| Steam Leaderboards | **Later** | Records stay on the machine (v0.13) |
| Steam Cloud | **Later** | Not built (v0.13) |
| Stats, Trading Cards, Workshop | No | Not built |
| Captions available | No | Sounds have no captions |
| In-App Purchases | No | |

## Languages

| Language | Interface | Full audio | Subtitles |
|---|---|---|---|
| English | Yes | No | No |

Nobody speaks in the game, all story is written, so there is nothing to subtitle. The store page itself can be translated without translating the game, but then say clearly that the game is in English.

## Controller support

| Question | Answer now |
|---|---|
| Xbox controllers | **Partial** |
| PlayStation controllers | Leave it out until one was tested. The game shows the PlayStation buttons since v0.12 |

Playing, the menus, the shop and the options work with a controller, and all its buttons can be changed. Two things are missing for **Full**:

- [ ] Typing a player name, session name or code opens the keyboard on the screen by itself
- [x] The pictures of the buttons fit the controller in use, Xbox or PlayStation. They can also be chosen in the options
- [ ] One run from the start of the game to quitting it without touching mouse or keyboard

The keyboard and the pictures are also asked for in the Steam Deck review, the review by Valve starts after the release.

**Default controls**

| | Keyboard and mouse | Controller |
|---|---|---|
| Walk, aims the left blaster | WASD or arrows | Left stick |
| Aim the right blaster | Mouse | Right stick |
| Fire left, right | Left, right mouse button | LT, RT |
| Jump | Space | A |
| Interact | F | X |
| Stand still to aim | Shift | LB |
| Slow motion on, off | Ctrl | RB |
| Change left, right weapon, hold for the wheel | Q, E | D-pad left, right |
| Talk | V | Press the right stick |
| Leaderboard, mute and block | Tab | View |
| Pause | Esc | Start |

## System requirements

The system versions are what Unity 6.7 needs. **CPU, memory, graphics and storage are estimates: nobody has measured the game yet.** Before publishing, play Government Lab and a late Endless lockdown with four players on the weakest computer you can find, and look at the size of the finished build.

### Windows

| | Minimum | Recommended |
|---|---|---|
| 64-bit | Required | Required |
| OS | Windows 10 version 21H1 | Windows 11 |
| Processor | Dual core, 2.5 GHz, with SSE2 | Quad core, 3 GHz |
| Memory | 4 GB RAM | 8 GB RAM |
| Graphics | DirectX 11, 1 GB (Intel UHD 620 class) | DirectX 12, 2 GB (GTX 1050 class) |
| DirectX | Version 11 | Version 12 |
| Network | Broadband, only for co-op | Broadband, only for co-op |
| Storage | 1 GB | 1 GB |
| Additional notes | On weak graphics lower Sharpness in the options | 1920 x 1080, 60 FPS |

### macOS and Linux

Only tick a platform when a build of it was played. Windows alone is enough to start, SteamOS plays Windows games through Proton (test it on a Steam Deck). For later:

| | macOS | Linux |
|---|---|---|
| OS | macOS 12 Monterey | Ubuntu 22.04 |
| Processor | Apple silicon (Intel still works, Unity is dropping it) | 64-bit with SSE2 |
| Graphics | Metal | OpenGL 3.2 or Vulkan |

## Accessibility

Under Basic Info, in the Accessibility Feature Wizard.

| Feature | Tick it? | Why |
|---|---|---|
| Custom Volume Controls | **Yes** | Music, effects and voice chat each go down to 0. Weapons, footsteps and zombies have their own |
| Camera Comfort | **Yes** | Screen shake can be set to light or off, and the short pauses at hard hits can be turned off. No camera bob, no motion blur |
| Playable without Quick Time Events | **Yes** | There are none, and nothing has to be mashed |
| Color Alternatives | **After a test** | Turn on Enemy markings and play one level with the screen in gray. Barrels, health, doors and weapon tiers must still be clear |
| Adjustable Text Size | **Later** | Works for objectives, messages, notes, prompts and comics up to 150%. The menus do not grow yet, and players expect that |
| Adjustable Difficulty | **Later** | Game speed (solo) and aim assist help, but there is no difficulty setting |
| Stereo Sound | No | Sounds get quieter with distance, but do not come from the left or right |
| Surround Sound, Captions, Subtitle Options | No | |
| Narrated Game Menus, Playable without Vision | No | |
| Contrast Controls | No | |
| Save Anytime | No | Story keeps the finished levels, Endless saves solo in a safe room |
| Keyboard Only, Mouse Only, Touch Only | No | Walking and aiming need both |
| Playable at Your Own Pace | No | It is an action game |
| Chat Text-to-speech, Speech-to-text | No | There is only voice chat |

Easy to win before v1.0: **Stereo Sound** (move each sound to its side), **Adjustable Text Size** (let the menus grow) and **Adjustable Difficulty**.

## Content survey

### 1. General content (gives the age ratings)

| Topic | Answer | In the game |
|---|---|---|
| Violence | Yes, all the time, cartoon | Shooting, fire and explosions against square zombies seen from above |
| Against humans | No fight against people | Zombies were people. Players can go down. Notes tell of deaths and of tests on people |
| Blood | Yes, some | Stains on floors, and hit squares splash |
| Gore, torture shown | No | |
| Fear | Mild | Dark rooms, a hospital, a lab, sudden zombies |
| Sex, nudity | No | |
| Strong language | No | None found in a search of the texts |
| Alcohol, tobacco, drugs | No | The cure is a story item |
| Real gambling, or simulated | No | |
| Paid random items | No | Chests are opened in the game only, nothing costs real money |
| Players can talk to each other | **Yes** | Voice chat, not moderated. Each player can be muted or blocked, in the lobby and during a level. The host can remove players, voice can be turned off |
| Players see what others write | **Yes** | Player names and session names |
| Strangers can meet | **Yes** | Open sessions are in a list |
| Shares the location, sells anything, shows ads | No | |
| Flashing lights | Yes | Explosions and alarms, "Reduce flashes" makes them softer |

My guess for the result is about ESRB Teen and PEGI 12, with a note that users interact. The form decides, not this guess.

### 2. Mature content

No sexual content, nothing for adults only. If the form asks for *frequent violence or gore*: there is no gore, but there is violence all the time, so yes is the safe answer. It hides the game from people who filter that out. Text for the box:

> Constant cartoon violence: players shoot, burn and blow up square zombies seen from above. Hit zombies splash and some floors have blood stains. No dismemberment. Written notes mention deaths and experiments on people. Explosions and alarms flash, an option makes them softer.

### 3. Generative AI

**Pre-generated: yes. Live-generated: no.** Valve asks about what players see, hear and read, not about tools for the code. The drawings, comics and many texts were made with AI, so this has to be said. The text is confirmed by the developer:

> Artwork, comic pages, store graphics and written text were created with the help of generative AI tools, directed, selected and edited by the developer. The game does not generate any content with AI while it is running.

Music and sounds are from Pixabay, which also hosts AI-made audio. Look at the page of each file in `docs/SOUNDS.md` for that mark. If one has it, add "some music and sound effects" to the text.

## Online services

For the privacy policy. The game has no form, no e-mail address and no payments.

| Service | What it does | What goes there |
|---|---|---|
| Unity Authentication | Gives each player a number | A random number for the machine, the IP address |
| Unity Sessions and Relay | Finds a session and connects the players. They do not see each other's address | Player name, session name, game data |
| Vivox | Voice chat, joined by itself when entering a session unless turned off in the options | Voice while talking, and who blocked whom |
| Unity hardware statistics | On in the project settings (`submitAnalytics`) | Facts about the computer |

Unity's and Vivox's own terms say how long they keep it, link to those.

## Legal line

> © YEAR STUDIO. All rights reserved. ZombSquare is a trademark of STUDIO. Made with Unity.

Leave the trademark sentence out if you do not claim it.

## Before the page goes public

- [ ] Fill in studio, support contact, website, legal line
- [x] AI text confirmed
- [ ] Decide on the violence answer
- [ ] Measure the hardware numbers and the size of the build
- [ ] Upload the pictures and the trailer, see [README](README.md)
- [ ] Look at the page in the store beta mode. Publishing makes every uploaded picture public

## Sources

- [Written description](https://partner.steamgames.com/doc/store/page/description), [Tags](https://partner.steamgames.com/doc/store/tags), [Accessibility](https://partner.steamgames.com/doc/accessibility_features), [Content survey](https://partner.steamgames.com/doc/gettingstarted/contentsurvey), [Steam Deck review](https://partner.steamgames.com/doc/steamhardware/compat)
- [System requirements of Unity 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements)
