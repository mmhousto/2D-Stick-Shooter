# Playtest checklist for Endless

To go through once all looks are made. None of the looks after the Lab has been played yet, and neither have the two doors or coop.

Tick what works. Write what does not below its section, with the area, the room, and the number of the run.

| Look | Rooms made | Built in Unity | Played alone | Played in coop |
|---|---|---|---|---|
| Lab | Yes | Yes | | |
| Quarantine | Yes | Yes | | |
| Streets | Yes | | | |
| Subway | Yes | | | |
| Cure Facility | Yes | | | |
| Harbor | Yes | | | |
| Exclusion Zone | Yes | | | |
| Blockade | Yes | | | |
| Government Lab | Yes | | | |

## Before you start

- [ ] Pull, run `ZombSquare > Build Endless Rooms`, and look for red errors in the console
- [ ] Every look has a folder with 26 prefabs in `Assets/Endless/Rooms`
- [ ] No picture is missing (pink or white squares) in one room of each look
- [ ] Push the rooms, and make the builds for coop from the same commit

**The same run again:** the number of a run is in the console. Put it into **Same Run** in `Assets/Endless/EndlessRules.asset`, and choose the same doors. Set it back to 0 afterwards, or everybody gets the same run.

**To go straight to a look:** choose it in `ZombSquare > Endless Test Settings`, then play. The first five areas are in that look, with the zombies of area 1. It only works in the editor. In coop the host plays in the editor and sets it, the others need nothing. Set it back to Lab for the sections about a whole run.

**To see all looks in usual runs:** the doors never lead to the Lab, and never where you already are. Each boss shows two of the others, so it takes more than one run.

## A run alone

- [ ] It starts in the Lab with two common Blasters, and there is no chest in the first safe room
- [ ] The way on is always clear, also without the text in the top left
- [ ] Nobody gets stuck between two things, or behind a door
- [ ] Zombies find their way in every room, and do not stand still at walls
- [ ] The lockdown shuts both doors, and opens the next one once all are dead
- [ ] The chest is in the safe room after it, and opens once
- [ ] The mantrap lets you through, and nobody can shoot out of the safe room
- [ ] The shop is quick to understand, and there is always something worth its price
- [ ] Ammo is short sometimes, but never gone for a whole area
- [ ] Calm music while exploring, fight music in the lockdown, and no hard cut between them
- [ ] A hidden room can be found by its scratches and light
- [ ] No long stutter when an area is built
- [ ] Game Over shows the right numbers, and Restart starts a new run

Write down:

| Run | Reached area | Minutes | What ended it | Too easy or too hard from area |
|---|---|---|---|---|
| | | | | |

A good run should be about 30 to 45 minutes.

## Bosses, twists and challenges

- [ ] The boss in area 5 is hard, but can be beaten the first time
- [ ] The final one in area 10 is harder, and does not take too long
- [ ] It breaks pillars, and the rubble looks right in every arena
- [ ] Blackout: dark is exciting, not annoying
- [ ] Fast ones only, Crowded, Short fuses, Armored: each feels different
- [ ] Challenges can be done, and the second chest is there afterwards

## The two doors

- [ ] After each boss both doors are shut, and each console says what is behind its door
- [ ] The text on the floor can be read from a few steps away, and does not lie below something
- [ ] Interact at a console opens that door, the other one says SHUT and stays shut
- [ ] The door opens within a few seconds
- [ ] Behind it is the look, the twist and the extra that were promised
- [ ] Neither door ever leads to the Lab
- [ ] Both doors are a real choice. If everybody always takes the same kind, change `twistBehindOther` or `scrapBehindDoor` in `EndlessRules.asset`

## Quarantine

- [ ] Sleepers wake up from shots close by, and it is possible to sneak past them
- [ ] Glass breaks with one shot, and zombies come through afterwards
- [ ] Gas hurts, the valve can be reached, and the gas goes away in the whole part
- [ ] Nobody has to go through the gas
- [ ] Lockdowns: Isolation Hall, Ambulance Bay. Boss: Atrium

## Streets

- [ ] Cars burn, sound the alarm and explode, and the wreck stays
- [ ] Fuel catches fire from explosions, and hurts zombies
- [ ] The dumpster in the Back Alley rolls the way it should, also in the mirrored room
- [ ] Rubble, crosswalks and lines lie below players and zombies
- [ ] Lockdowns: City Square, Army Camp. Boss: Crossroads

## Subway

- [ ] The red edges and the horn are enough warning to get off the track
- [ ] A train only shows on its own track, not in the room next to it
- [ ] Trains kill zombies in the lockdown, and that feels good and not like cheating
- [ ] **To decide:** a train kills at once, also in area 14 of a good run. Is that fair, or should it only hurt a lot in Endless?
- [ ] One shot bursts a pipe, and the steam goes all the way across
- [ ] Maintenance and Old Line are dark until somebody uses the fuse box, then the lamps go on
- [ ] The fuse box in the Old Line is on the other side of the track, and can still be found
- [ ] Lockdowns: Grand Station, Pump Station. Boss: Turntable

## Cure Facility

- [ ] Turrets warn before they fire, and there is cover on the way to their terminal
- [ ] After the terminal the turrets shoot at zombies, and no longer at players
- [ ] No turret shoots at somebody who only comes through the door
- [ ] Lasers stop players and zombies, and go off when the emitter behind them is shot
- [ ] It is clear that the emitter has to be shot, and what lies behind is worth it
- [ ] Cold Storage is dark until somebody uses the fuse box
- [ ] Test Wards: gas, glass and sleepers work like in the Quarantine
- [ ] The crates on rails roll the way the arrow shows, also in the mirrored rooms
- [ ] Lockdowns: Containment, Loading Bay. Boss: Subject Zero

## Harbor

- [ ] Shallow water slows players, zombies and the boss
- [ ] The pool of a torn cable sparks before it hurts, and there is time to get out
- [ ] A shot at the cable always sets it off, half a second later, and it kills zombies in the water
- [ ] Zombies in the water keep coming, a bit slower than on land. Also in story Level 6, with a crowd
- [ ] Waiting zombies stand where they should, none in deep water
- [ ] The container of a crane falls inside its marked area, also in rooms far from the start
- [ ] Nobody is stuck in or behind a container that is on the ground
- [ ] Canal: the crane drops the bridge, and both players and zombies can cross it
- [ ] Nobody gets into deep water, also not with a jump. Shots fly over it
- [ ] Lockdowns: Freight Dock, Container Quay. Boss: Drowned Dock, it breaks the pillars there

## Exclusion Zone

- [ ] The siren leaves enough time to get under a roof, from everywhere
- [ ] The storm hurts outside, and not under a roof, in a room with one, or in a hidden room
- [ ] The ash and the haze end where the roof begins, also in rooms far from the start
- [ ] The siren and the wind are heard once, not once for each room
- [ ] No storm comes while everybody is inside
- [ ] Mines are seen in time, also in a storm
- [ ] Zombies and the boss set off mines, and there are still enough zombies left to fight
- [ ] Mines can be jumped over, and shot
- [ ] Explosive barrels can be jumped over, in the story and in Endless. They can still be shot while somebody is above one, and whoever lands on one can walk off it
- [ ] Lockdowns: Blockade Field, Bunker. Boss: Ground Zero

## Blockade

- [ ] The lights stay in their room and never go up a wall, also in rooms far from the start
- [ ] The guns shoot at what is in the light, zombies too, and at nobody outside of it
- [ ] A light that finds you follows you, and lets go when you run straight out of it
- [ ] Staying in the light kills in a few seconds, and running out of it at once does not
- [ ] There is no terminal for the guns, here and in the Government Lab
- [ ] The lamp turns to where its light is
- [ ] The guns do not kill so many zombies that the room is boring
- [ ] The trucks look right next to walls, burn and explode
- [ ] Lockdowns: The Yard, Position 7. Boss: The Gate

## Government Lab

To see it at once, choose it in the test settings. In usual runs a door leads there from area 15 on, in 1 of 4 choices.

- [ ] It is harder than the others, but not unfair: there is time to see what is in a room
- [ ] Cold Store: the mines are seen in the dark
- [ ] Production Hall: there is a way out of the light, also through the water
- [ ] A usual run past area 15: the console says THE GOVERNMENT LAB, a twist, and "A better chest, scrap x2"
- [ ] Behind that door both come: more scrap for the first area, and a better chest after it
- [ ] The other door never leads there
- [ ] Lockdowns: Security Core, Dispatch. Boss: Last Chamber

## Daily run, records, start later, stop and go on

- [ ] The menu of Endless works with mouse, keyboard and controller, and B or Escape closes it
- [ ] The daily run: twice in a row the first rooms and the first chest are the same
- [ ] After area 5 "Start in" is there. The start in area 6 has the scrap and the points, and nobody feels too weak or too strong
- [ ] Game Over and the menu show the same best number, and "New record" is there when it is one
- [ ] Pause during a lockdown: QUIT, and a line that says where a run can be saved
- [ ] Pause in the safe room behind a lockdown: SAVE AND QUIT. Go on: same weapons, ammo, scrap, points, health and armor, the opened chest stays open
- [ ] Go on right after a boss, once before and once after choosing a door
- [ ] Close the game in the safe room without the menu, then go on
- [ ] After walking into the next area the saved run is gone from the menu
- [ ] The Web build: records and a saved run are still there after closing the tab
- [ ] Coop: the host picks daily run and a later start, everybody starts with the same scrap and points and gets records of their own

## Coop

With two machines first, then with four. At least one player should not be the host, and one on another platform.

- [ ] Lobby: a name is red until that player is ready, then green with a check, on every machine
- [ ] Lobby: **Story** and **Endless** only work once everybody is ready, the host too. Somebody who comes in later is not ready
- [ ] Lobby: with your own **Mute** on, nobody hears you while you push to talk
- [ ] Lobby: join, leave, join another one, leave. Each time **Back** is there and leads to the main menu
- [ ] Lobby: the host leaves or removes a player: the others are back at Create and Join after about 3 seconds
- [ ] Everybody sees the same rooms, doors, crates and chests
- [ ] What one player breaks, opens or switches on is the same for all: crates, cars, glass, valves, pipes, fuse boxes, turrets, lasers, cables, cranes, mines, guns with their lights
- [ ] Zombies scale with the team, and nobody waits for the others for long
- [ ] The lockdown brings in who is still shopping or far away, and closes their shop
- [ ] Who is down comes back after the lockdown, and not after a level up
- [ ] Each player can use every ammo box and health station once, also when another one already did
- [ ] Everybody gets their own weapon from a chest, and all of the scrap
- [ ] The mantrap works with players on both sides
- [ ] **Two doors:** a player who is not the host can choose
- [ ] **Two doors:** two players choose at the same moment. Everybody sees the same door open
- [ ] The next area opens for everybody, also for the slowest machine
- [ ] A train kills who is on the track on their own screen, and nobody else
- [ ] Spectating works, and the panel shows the health of everybody
- [ ] A player leaves: the run goes on for the others
- [ ] The host leaves: the others get back to the menu without an error
- [ ] Voice chat works during a run

## Controller, options and speed

- [ ] A whole run with only a controller, with the shop and the two doors
- [ ] LB and RB go through the tabs of the options, and their names are beside the tabs. Not while a new button is being chosen
- [ ] B closes the shop, and only the options when those are open
- [ ] The text of every button is on one line, with space around it
- [ ] Prompts show the right button after switching between keyboard and controller
- [ ] Nobody walks, jumps or shoots while paused
- [ ] The lists of sessions and players in the menu look right, also with more sessions than fit
- [ ] Text size and **Reduce Flashes** also work for trains, consoles and the shop
- [ ] No drop in frames in the biggest lockdown, also with four players
- [ ] The Web build: the same, with one full run

## Characters and achievements

See [AVATARS.md](AVATARS.md) for all of them.

- [ ] CUSTOMIZE is between PLAY and OPTIONS, with mouse, keyboard and controller
- [ ] Every tab: no picture is cut off, no text runs out of its place, and LB and RB switch the tabs
- [ ] ACHIEVEMENTS scrolls with the wheel, by dragging, with its bar and with a controller. Choosing a hat does not jump back to the top
- [ ] Options still scrolls the same way, it shares the code
- [ ] A locked part can be looked at on the character, but not be worn
- [ ] Colors: FIRST, SECOND and THIRD with mouse and controller, and the line under each shows what is chosen
- [ ] A red and a green player in a crowd: still easy to find, for yourself and for teammates
- [ ] SAVE keeps the look after the game is started again. B with changes asks once before it leaves
- [ ] The main menu shows your own character holding both guns, also on a wide and on a narrow window
- [ ] In a level: the hands stay on the weapons in every direction, also while aiming straight up and down
- [ ] Faces: hit, low health, new level, boss beaten
- [ ] Coop: everybody sees the look of everybody, also who joined last. Two players on top of each other do not mix
- [ ] Coop: who is down lies there darker, and is normal again after getting up
- [ ] Shotty Snipes: a Shotblaster in one hand and a Sniper Blaster in the other, both ways around
- [ ] Silence!: mute yourself in the lobby
- [ ] Pacifist: the Subway lockdown with trains only. Write down how long it takes
- [ ] Heavy Lifting: the Harbor lockdown with cranes and current only. Write down how long it takes
- [ ] A relic: its achievement comes once, for everybody in the team
- [ ] No Bean Left Behind: the whole story without anyone going down
- [ ] The message of an achievement hides nothing important, also over the results

## Story, because it uses the same parts

- [ ] Level 2: glass, gas and sleepers
- [ ] Level 3: cars, fuel, dumpsters
- [ ] Level 4: trains, pipes, and both dark rooms with their fuse boxes
- [ ] Level 5: turrets, lasers and the plates
- [ ] Level 6: water, cables, cranes and the bridge
- [ ] Level 6: zombies walk into and out of the water at every side, slower inside, and never slide along it
- [ ] Level 7: the wind slows zombies down, and none are stuck at the top of the screen
- [ ] Level 7: a side door pulls zombies out through itself, the one at the bottom too
- [ ] Zombies of the next room appear just before you walk in, not while you are behind its wall
- [ ] Beds, seats, shelves and tables are as big as they look, also those that stand upright
- [ ] What casts a shadow cannot be jumped over. Behind walls, doors, pillars, cabinets, cars, containers, generators and dumpsters everything is dark, enemies and items too. Pods, lamps and turrets only make the floor dark. No lit corners anywhere. Steam pipes and nests have no shadow. Look at it in the Web build too
- [ ] In a crowd at a door the BlastSquare and the FastSquare get through first, the ShieldedSquare last. A boss walks where it wants (`avoidancePriority` on each prefab, lower goes first)
- [ ] Jumping while walking is as smooth as walking, at 60 FPS and with V-Sync off, and as fast. It was about half as fast at 60 FPS before: is a jump too long now anywhere?
- [ ] Level 7: a jump with the wind goes much farther, a jump against it is not worse than walking
- [ ] Jumping on a zombie does not change its height. Write down which zombie and level if it does
- [ ] Two fast weapons at once: the music and the other sounds go on
- [ ] Level 9 and 10: the lights and the guns, also in the lockdown of the yard
- [ ] Level 8: the storms, their sound and the shelters. The code of the storm changed for Endless

## v0.12: leaderboard, buttons, shake and sounds

- [ ] Tab, or View on a controller, opens the leaderboard and closes it again. B and Esc close it too
- [ ] It opens alone, in coop, and while watching the others after going down. Not over the shop, the options or the pause menu
- [ ] The game goes on behind it. Walking works, shooting, jumping and slow motion do not
- [ ] Kills and deaths are the same for everybody, and the same as in the results
- [ ] With a controller the d-pad goes through the buttons and A presses them, while the stick still walks
- [ ] Mute: only you stop hearing them. Block: neither hears the other. Both are still there in the next level
- [ ] Block, leave, start the game again, meet them again: still blocked. Unblock in the lobby works
- [ ] Muting yourself in a level also stops push to talk
- [ ] Who talks has an icon in the list of players in the top left
- [ ] Buttons in texts change when you take the controller, and back. On a PlayStation controller they are the ones of PlayStation
- [ ] Change a key in the options: all texts show the new one
- [ ] The pictures sit in the middle of the line, at every text size, also on the buttons of the Controls page
- [ ] The screen shakes at explosions, hits, bosses, and the shots of Shotblaster and Sniper. The aim stays where the mouse is
- [ ] Screen shake Off is really off, Light is about half
- [ ] Hit pauses only alone. Nothing stays slow after one, also not after pausing in that moment
- [ ] Damage numbers are on at first, readable in a crowd, and stay off once somebody turns them off
- [ ] An enemy that hurts you heals by as much, with a green number. Also in coop when it hurts somebody else, and never above its full health
- [ ] A boss never heals
- [ ] The clock and the star on the slow motion and XP bars fit between the inner borders
- [ ] Enemies glide without hopping, and swell for a moment when they are hit. Armor plates and markings go with them
- [ ] Dark rooms: the flying pieces do not glow, and neither does the copy of an enemy
- [ ] 60 FPS with a full horde, also in the Web build
- [ ] Listen to the new ones: going down, results, game over, explosions, a bullet on a window, and the beeps of BlastSquare and mines up to the last fast ones

## What was found

| Run | Area and room | What happened | Alone or coop | Fixed |
|---|---|---|---|---|
| | | | | |
