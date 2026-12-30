# Endless: areas instead of waves

The design for v0.11. Steps 1, 2 and 3 of the [steps](#steps) are built, step 4 with all nine looks, and step 5 without the final numbers. What to look at in a playtest is in [PLAYTEST.md](PLAYTEST.md). Numbers are a first guess, to change in playtests.

**To play it:** run `ZombSquare > Build Endless Rooms` in Unity once, and again after each change to the maps in `LabRooms.cs`, `QuarantineRooms.cs` or `StreetsRooms.cs`.

**The rule above all others: the game never stops for a player who is not in a menu of their own.** No frozen time, no waiting for a choice, no timer that has to run out.

## One area

An area takes 3 to 5 minutes. The score is the number of areas cleared.

| Part | What happens | How long |
|---|---|---|
| 1. Explore | 3 to 5 rooms with zombies, props to break and maybe a hidden room | 90 to 150 s |
| 2. Lockdown | The team starts it at the terminal when it wants to. Doors shut, waves come | 60 to 90 s |
| 3. Cleared | Everybody who is down comes back. Scrap for all | At once |
| 4. Safe room | A chest, the shop, no zombies. The door to the next area is open from the start | As long as each player likes |

**Why nobody waits:** the safe room stays open behind the team until the next lockdown starts. Who is ready goes ahead and explores, who still shops comes later. The lockdown pulls everybody in, like in the story, also those who are away from the keyboard.

Five areas are a sector. It has the look and the dangers of one story level, and its fifth area ends with a boss instead of a lockdown. Then comes another look. So there is always a goal close by: this lockdown, this boss, the next look.

## Rooms

**Rooms are made by hand, what is in them is not.** Rooms made up from nothing look empty and have the gaps players get stuck in. We had to fix those by hand in all levels.

- A room is a text map like those of the levels, with places marked as "a prop", "zombies", "a danger", "a chest" or "a hidden way". A run decides what goes there.
- Every room can also be mirrored. Eight rooms for one look, mirrored, with other contents and in another order, are enough for many runs.
- An editor button (`ZombSquare > Build Endless Rooms`) turns the maps into prefabs with walls, shadows and floors. While playing they are only put next to each other. The builder of the levels works only in the editor, and can stay there.
- The level tests check each room: it can be crossed, no gap is too narrow, each door fits each other door.
- Only two areas exist at the same time. The old one goes when the lockdown shuts the door, so a long run does not get slower.

What each look brings: the Lab barrels and nests, the Quarantine gas and sleepers, the Streets cars and fuel, the Subway trains and darkness, the Cure Facility turrets and lasers, the Harbor water and cables, the Exclusion Zone mines and storms, the Blockade searchlights. The Maglev is one long line, so it gets no look here. The Government Lab has nothing new, but everything at once: it is the rare look for teams that come far.

## Scaling

- The mix of enemies stays as it is in `EndlessRun`: types join one after the other, and kinds like Horde or Stampede. It fills the rooms and the lockdown.
- Not more than 40 zombies at once. After that an area gets harder by tougher ones, more armor and shields, and more dangers.
- Health grows by 10% with each area, on top of the one before, without a limit. Today it stops at 4 times as much, and somebody with good upgrades would never lose.
- Upgrades get a limit each (fire rate 6 times, for example), so the zombies win in the end. A good run should be about 30 to 45 minutes.
- From sector 2 on an area can have a twist, said at the door: dark, storm, twice the nests, only fast ones. A harder one pays more.

## Points and scrap

Two things to spend, and each buys something different:

| | From | Buys | Lost when the run ends |
|---|---|---|---|
| **Points** | Each level up, one for everybody | Upgrades for good | Yes |
| **Scrap** | Zombies, props, clearing an area | What gets used up, and weapons | Yes |

- **XP:** the next level costs almost twice as much as the last one today. Level 9 to 10 needs 17,000 XP, about 1,000 zombies or more. Endless gets a line of its own, for about one point in each area.
- **A level up heals everybody and brings back who is down today.** Without the menu that would happen in the middle of a fight, for no reason that players see. In Endless a level up heals everybody who is still standing by 10% of their health, and only a cleared lockdown brings people back. Health stations do not either. Ammo boxes and health stations work once for each player.
- **Scrap is for everybody.** When one player picks it up, each gets the full amount, in a purse of their own. Nobody races for it.
- Scrap flies to players who are close. About 60% comes from zombies, 25% from clearing an area and 15% from props. Props are a bonus, not a chore: whoever breaks every crate should not be far ahead.

## Shop

One screen, no steps in between. The world goes on behind it.

| Part | What is in it | Price |
|---|---|---|
| Supplies, always there | Ammo for all weapons 30, health 40, armor 50 | Scrap, a bit more in each sector |
| Weapon, one per safe room | A weapon with its tier | Scrap, 100 to 600 |
| Blaster, always there | The next tier of the Blaster | Scrap |
| Upgrades | 4 random ones | 1 point each |
| New upgrades | Other ones instead of the 4 | Scrap, each time more |

- Random upgrades instead of the whole list, or everybody buys the same ones in each run.
- Unused points and scrap stay. The HUD shows that there is a point to spend.
- **Armor** is the blue part of the health bar, up to 100. It takes the damage first and does not come back by itself. Health stations do not fill it.
- **The Blaster can always be made better.** It is the only one that needs no ammo. Without this, somebody without scrap and ammo has lost and still has to play on.

## Weapon tiers

| Tier | Damage | Ammo it holds | More |
|---|---|---|---|
| Common | 85% | 90% | |
| Uncommon | 100% | 100% | As in the story |
| Rare | 115% | 110% | |
| Epic | 135% | 120% | |
| Legendary | 160% | 130% | Something no other one does |

Damage only, not fire rate: that is an upgrade already, and both together get out of hand.

A better number is nice, but a new way to play is what people tell each other about. So each legendary one has something special:

| Weapon | Idea |
|---|---|
| Blaster | Cools down with each kill |
| Shotblaster | Shoots fire, what it hits goes on burning |
| Submachine | Every tenth shot hits three in a row |
| Sniper | A kill gives the shot back |
| Assault | The last shot of ten explodes, without hurting players |

- **Each hand has its own weapon with its own tier.** Two of a kind still share their ammo.
- **A third one of a kind** replaces the worse one, if it is better. The other one becomes scrap. No inventory, no comparing in a fight.
- **Two of the same tier** can be made into one of the next tier in the shop. So also the tenth common Shotblaster is worth something.
- **Loot is for each player.** The chest opens for all, and each gets a weapon of their own. Nobody can take something away.
- Chests get better with the sectors. After four chests without a rare one or better, the next is one.

**Colors:** the usual ones are green, blue, purple and orange. Here green means health, blue means reading, purple means secret and orange means weapons. So a weapon on the floor stays orange, and its tier is shown by 1 to 5 stars and its name. The tier colors are only used inside of menus.

## Hidden rooms

- In about 6 of 10 areas, behind furniture or a cracked wall. In it is one of: a chest with a tier more, a lot of ammo, health for the team, or a relic.
- **Never something a team needs.** Each area has an ammo box in the open, and the shop always has ammo and health. Bad luck must not end a run.
- **They can be found without shooting at every wall:** scratches on the floor, a flickering light, and a low hum close by.

## Why play again

1. **Different runs:** looks, rooms, contents, twists, weapons and upgrades come out differently.
2. **Two doors:** after some areas there is a choice, with what is behind each written on it: "Subway, dark, chest" or "Harbor, scrap x2". The first door that opens counts, so nobody has to vote.
3. **Challenges in the lockdown:** "No one goes down" or "In 60 seconds" for a second chest. Nothing is lost when it fails.
4. **Daily run:** the same areas, chests and shops for everybody on one day.
5. **Records:** most areas, fastest sector, best daily run.
6. **Start later:** who has cleared a sector can start behind it, with scrap and points to spend. These runs have their own records.
7. **Stop and go on:** a solo run can be saved in a safe room. 40 minutes are long on a Steam Deck.

Nothing makes a player stronger for the next run. That would make records worthless, and mixed teams unfair.

## What can go wrong

| Risk | What we do |
|---|---|
| A player shops for minutes | The others go ahead, the lockdown brings them in |
| A teammate starts the lockdown too early | A message as soon as somebody uses the terminal, and 5 seconds until the doors shut. Who shops gets the screen closed, nothing is lost |
| Who is ahead alone gets hurt | Zombies in the rooms already scale with the team. To watch in playtests |
| Good players are bored in the first areas | Start later, see above |
| A run never ends | Tougher zombies without a limit, upgrades with one |
| Rooms look the same after some hours | A new look each sector, twists, mirrored rooms. New rooms are only text maps |
| Slow while an area is built | It is built piece by piece behind a shut door, during the lockdown before |

For the code:

- **Coop:** the server sends the number of the run and of the area, and everybody builds the same rooms from it. The door opens once all machines are done, that is known long before anybody gets there.
- **Props are the biggest change.** Things that break are network objects, and those cannot be inside of a room prefab. In Endless they need what buttons and doors already do: every machine has them in the same place, and the server says which one is broken.
- **Separate dice** for rooms, zombies, chests and shops. With one for all, a player who opens a chest first would change the whole rest of a daily run.
- **The server decides about scrap, points, prices and chests.** Clients only ask to buy. Ammo and weapons are kept by each machine today, so anybody could give themselves everything. That is fine among friends, but not for records.
- **The story stays as it is**, with its upgrade menu.

## Steps

Each one can be played:

1. **Areas** (built, to playtest): one look (the Lab) with 8 rooms, explore, lockdown, safe room, next area, and all of it in coop. Level ups give points, with a simple shop for them. This shows whether the idea is fun, before there is much of it.
2. **Scrap** (built, to playtest): drops, props, supplies, armor, new upgrades for scrap.
3. **Weapons** (built, to playtest): tiers, chests, hidden rooms, and weapons and the better Blaster in the shop.
4. **Variety**, in two parts:
   - Bosses, twists, challenges (built, to playtest).
   - More looks: the Quarantine, the Streets, the Subway, the Cure Facility, the Harbor, the Exclusion Zone, the Blockade and the rare Government Lab are built, and the two doors (to playtest).
5. **Daily run, records, start later, stop and go on**, then the numbers.

## What step 1 has

- **Areas:** 3 to 5 rooms, then the lockdown in the east, then the safe room. The first area is shorter. Dead ends have the better things in them.
- **Rooms:** 8 to explore, 2 for the lockdown and a safe room, each also mirrored. A run leaves out about a third of the crates and barrels.
- **Lockdown:** 5 seconds from the terminal until the door shuts, then 3 waves, 4 in every fifth area. Its new type is met in the first room, with a tip.
- **Loot:** an ammo box in the open in each area, a second one from area 2 on, and a health station. Weapons come from chests, see step 3.
- **Points:** one from each level up, about one in each area. The terminal in the safe room sells 4 random upgrades.

| Upgrade | Limit |
|---|---|
| Fire rate | 6 |
| Movement speed | 4 |
| Max health | 15 |
| Slow motion | 8 |
| Heat capacity | 5 |
| Cooling | 5 |
| Ammo reserve | 6 |

## What step 2 has

- **Scrap** falls from zombies and crates, and flies to a player who is close. Everybody gets all of it.
- **Nobody has to pick up every piece.** What still lies around comes to the team when the door of the lockdown shuts, and when the area is cleared.
- **An area brings** about 100 at the start, 200 in area 5 and 250 in area 10, also in a team. With more players each zombie is worth less.
- **The shop** is the terminal in the safe room: supplies for scrap on the left, upgrades for points on the right.

| Supply | Price | What it does |
|---|---|---|
| Ammo | 30 | One box for all weapons |
| Health | 40 | Heals the player to full |
| Armor | 50 | 50 more, up to 100. Takes the damage first, shown in blue over the health. At 100 it covers the whole bar |
| Other upgrades | 20, then 40, 60... | New ones on the right. Starts at 20 again in the next area |

All prices go up by a fifth of these every five areas.

**Music:** calm while exploring and in the safe room, the fight only from the lockdown terminal until the area is cleared. The fight fades out over 8 seconds, and the calm comes in below it.

**Mantrap:** the safe room has two doors on each side, with four tiles between them. They open by themselves for who comes close, and never both at once, so nobody can shoot out of the safe room.

- Walking through takes about 3 seconds. A team that stays together goes through together.
- Players from both sides take turns. Whoever stands around in the middle does not lock out the others.
- Zombies can follow into the middle, but not into the safe room. So the middle is no safe place to shoot from either.
- The server decides which door is open (`Mantrap.cs`).

## What step 3 has

**Chests** are orange. One player opens it, and everybody gets a weapon of their own, also who is down. It goes straight into a hand if it is better than what is there.

| Chest | Where |
|---|---|
| For the lockdown | In the safe room behind it, not in the one where the run starts |
| Hidden | In some hidden rooms, one tier better |

**Everybody starts with two common Blasters.** They are a bit weaker than those of the story, the shop makes them better.

- Two of each weapon fit. The worst of three becomes scrap: 15, 25, 40, 60 or 100, by its tier.
- After four chests without a rare one or better, the next is one. Chests get better every five areas.
- The boxes of the weapons in the HUD show the tier with stars.

**In the shop**, below the rest:

| Ware | Price by the tier it gets |
|---|---|
| Weapon of this safe room, once for each player | 100, 160, 260, 400, 600 |
| Next tier of the Blaster, for both hands | Uncommon 90, rare 180, epic 320, legendary 500 |
| Two of the same tier into one of the next | 30, 60, 100, 150 from uncommon to legendary |

**What legendary ones do** is as in the table [above](#weapon-tiers). The fire of the Shotblaster burns for 3 seconds and does not push zombies back.

**Hidden rooms** are in about 6 of 10 areas, in four of the rooms: behind the shelves of the Storage, behind the desks of the Office, and behind a cracked wall with a barrel next to it in the Main Hall and the Barracks. Scratches on the floor, a flickering light and a hum give them away. Inside is a better chest, three ammo boxes, a health station or a relic.

**A relic** gives everybody a point for an upgrade.

**The server** throws the dice for chests, keeps its own list of what everybody owns, and takes the scrap for what is bought. It also checks that a player owns the weapon before something burns or explodes.

## What step 4 has

**Every fifth area ends with a boss** instead of the lockdown, in an arena of its own with six pillars.

| Area | Boss | Health alone |
|---|---|---|
| 5, 15, 25... | The first one, 3 phases | About 6,000 in area 5 |
| 10, 20, 30... | The final one, 5 phases | About 20,000 in area 10 |

- One smaller wave comes with each phase. Once the boss is down no more come, but those that are there have to go, too.
- It breaks the pillars it runs into. Two ammo boxes lie in the arena.
- It pays 3 times the scrap for the area, and the chest is one tier better.
- Its body stays until the next lockdown.

**Twists** come from area 6 on, in about 6 of 10 areas, never with a boss and never the same twice in a row. The name is shown when the way there opens. Zombies and the cleared area bring half as much scrap again.

| Twist | What is different |
|---|---|
| Blackout | The rooms before the lockdown are dark. Zombies only notice who comes close, or shoots |
| Fast ones only | Only FastSquares, later also those with armor |
| Crowded | Half as many zombies again |
| Short fuses | Only BlastSquares and DupeSquares |
| Armored | Everything wears plates |

An area where a type is new only gets a twist that lets it in.

**Challenges** come from area 2 on, in about half of the lockdowns, never with a boss. The message at the terminal says it, and the panel in the top left shows it. Who does it gets a second chest in the safe room. Nothing is lost when it fails.

| Challenge | Who gets it |
|---|---|
| Over within a time, by the number of zombies | Everybody |
| Nobody goes down | Teams |
| Never below half health | Those who play alone |

The server watches all of them, and decides whether there is a second chest.

**Looks:** each sector has one, and its safe rooms, lockdowns and arena, too. Areas 1 to 5 are the Lab, after that the team chooses. A message says it when the way there opens.

**Two doors:** the safe room behind a boss has two ways on. Next to each is a console that says where it leads. The first one somebody uses counts for the whole team, the other door stays shut for good.

| On the door | What it means |
|---|---|
| The look | Where the next five areas are. Never the Lab, never where the team already is, and never the same behind both |
| A twist | For the first area behind it. One of the doors always has one, the other in about 1 of 3 runs (`twistBehindOther`) |
| An extra | Also for that first area: a chest with a tier more, scrap x2 for clearing it (`scrapBehindDoor`), or more ammo and health. The harder door never has the last one |

- Walking up to a door does not choose it, so nobody does it by accident. It takes Interact at the console.
- The server decides which one was first, and only takes one from the safe room the team is in. Everybody gets the choice as one bit, and builds the same rooms from it.
- The next area is only built after the choice, that takes a moment. The door opens once all machines are done.
- Its rooms are the Junction, the Transfer Hall, the Bus Terminal, the Interchange, the Lift Lobby, the Ferry Terminal, the Gatehouse, the Border Crossing and the Handover. Their mirrored version is upside down, or the doors would be in the west.
- The same number of a run gives the same doors. What is behind them depends on what was chosen.

| In the Quarantine | What it does |
|---|---|
| Sleepers in beds and on trays | Wake up from shots within 6 tiles, from explosions within 10, and from who walks right up to them. A run leaves out 4 of 10. With a twist they are of a type that fits |
| Glass | Zombies and players see each other through it. One shot breaks all of it |
| Gas, in the Triage and the Operating Theatre | Hurts everybody in it until somebody closes the valve close to the way in. Nobody has to go there, but something may lie in it |

Its rooms: Patient Ward, Triage, Waiting Room, Pharmacy, Operating Theatre, Records, Intake and Morgue. Lockdowns in the Isolation Hall and the Ambulance Bay, the boss in the Atrium. Four have a hidden room: the Waiting Room, the Pharmacy, the Records and the Morgue.

| In the Streets | What it does |
|---|---|
| Cars | Burn once they are shot enough. The alarm draws the zombies there, after 3 seconds the car explodes. The wreck stays as cover |
| Fuel | Explosions light it, and the fire sets off crates, barrels and cars it reaches. There is always a car close enough |
| Dumpster, in the Back Alley | Rolls over every zombie in its way, once. In the mirrored room it rolls to the left |

Its rooms: Main Street, Gas Station, Supermarket, Parking Garage, Back Alley, City Park, Police Station and Roadblock. Lockdowns in the City Square and the Army Camp, the boss at the Crossroads, the safe room is the Market Hall. Four have a hidden room: the Supermarket, the Parking Garage, the Back Alley and the Police Station.

| In the Subway | What it does |
|---|---|
| Trains | Kill everybody on their track, zombies and players. The edges turn red and the horn sounds 3 seconds before. One comes every 15 seconds on each track |
| Steam pipes | One shot fills the way across with steam for 14 seconds. It hurts zombies a lot and players a little, and works once |
| Dark rooms, the Maintenance and the Old Line | Zombies only notice who comes close, or shoots. The fuse box switches the lamps on, then they all come. It also works in a blackout |

Its rooms: Green Line, Crossing, Ticket Hall, Maintenance, Steam Tunnel, Signal Room, Night Shelter (with sleepers) and Old Line. Lockdowns in the Grand Station between two tracks and in the Pump Station, the boss at the Turntable, the safe room is the Break Room. Five have a hidden room: the Ticket Hall, the Maintenance, the Signal Room, the Night Shelter and the Old Line.

No door is close to a track, and an arena should have none: a train would kill the boss at once.

| In the Cure Facility | What it does |
|---|---|
| Turrets | Shoot at players they can see within 13 tiles, in the Security Hall, the Guard Post and the Containment. The terminal in the room turns them against the zombies. No door is within 5 tiles of one |
| Lasers, in the Decontamination and the Guard Post | Nobody gets through until the emitter behind them is shot, which works through them. Behind them is only something extra |
| From the looks before it | Sleepers, glass and gas in the Test Wards, a dark Cold Storage with a fuse box, steam pipes, crates on rails |

Its rooms: Decontamination, Security Hall, Archive, Cold Storage, Test Wards, Loading Hall, Main Laboratory and Guard Post. Lockdowns in the Containment and the Loading Bay, the boss in Subject Zero, the safe room is the Vault. Four have a hidden room: the Archive, the Cold Storage, the Loading Hall and the Guard Post.

The pressure plates of the story are not used, somebody alone would need a crate on rails for each of them.

| In the Harbor | What it does |
|---|---|
| Shallow water | Slows everybody down, zombies too. Also in the arena, there it slows the boss |
| Torn cables, in the Quay, the Pump House and both lockdowns | Now and then their pool is under current, sparks warn before. A shot at the cable sets it off right away. No such pool is within 3 tiles of a door |
| Cranes, in the Container Yard and the Freight Dock | The console drops a container on the marked area. It kills nearly every zombie below and hurts players a lot, then it is lifted again |
| Deep water, in the Canal, the Long Pier and the Container Quay | Nobody gets through, but shots fly over it. In the Canal a crane drops a bridge to a place with extra loot |

Its rooms: Slipway, Quay, Fish Market, Pump House, Canal, Container Yard, Harbor Office and Long Pier. Lockdowns in the Freight Dock and the Container Quay, the boss in the Drowned Dock, the safe room is the Customs House. Four have a hidden room: the Fish Market, the Pump House, the Harbor Office and the Long Pier.

| In the Exclusion Zone | What it does |
|---|---|
| Mines, in the Minefield, the Dunes, the Blockade Field and Ground Zero | Explode when somebody steps on them, players, zombies and the boss, or when they are shot. No mine is within 4 tiles of a door, and there is always a way around them |
| Ash storms, in the Highway, the Minefield, the Dunes and the Blockade Field | A siren warns 4.5 seconds before. It blows for 9 seconds, hurts players and hides what is far away. Zombies do not mind it |
| Shelters | The storm does not reach anybody under their roof. Every place is at most 20 steps away from one. Rooms with a roof and doorways are safe, too |

All rooms without a roof have the storm at the same time. It does not come while everybody is inside: once somebody goes out, the first one takes 10 seconds.

Its rooms: Train Wreck, Highway, Motel, Minefield, Radar Station, Field Hospital, Dunes and Evacuation Center. Lockdowns in the Blockade Field, with a storm, and the Bunker, without one. The boss is in Ground Zero, the safe room is the Command Post. Four have a hidden room: the Motel, the Radar Station, the Field Hospital and the Dunes.

| In the Blockade | What it does |
|---|---|
| Searchlights, in No Man's Land, the Vehicle Park, the Kill Zone and the Yard | Wander over the room, always the same way. When one finds a player it follows them, a bit slower than they walk, until they are out of it |
| Guns | Only see what the lights show, zombies too, but go for players first. They fire 6 shots in a row and keep aiming. Nobody can take them over |
| From the looks before it | Mines, lasers in front of extra loot, containers, trucks that burn and explode |

No light shines right behind a door, or where the waves of a lockdown come in.

Its rooms: Culvert, No Man's Land, Watchpost, Trench, Vehicle Park, Ammunition Depot, Kill Zone and Motor Pool. Lockdowns in the Yard and in Position 7, the boss at the Gate, the safe room is the Clean Room. Four have a hidden room: the Watchpost, the Trench, the Ammunition Depot and the Kill Zone.

**The Government Lab is rare.** From the third boss on (area 15) the harder one of the two doors leads there in 1 of 4 choices. Like each harder door it always has a twist, and it is the only one that pays with a better chest and more scrap. The other door leads somewhere else, so nobody has to go. Never twice in a row. The numbers are `FirstRareChoice` and `RARE` in `AreaPlanner.cs`.

| Room | What is in it |
|---|---|
| Great Hall | Turrets without a terminal, two pools with torn cables |
| Press Office | Mines, extra loot behind lasers, hidden room |
| Cold Store | Dark, sleepers, mines, hidden room |
| Flooded Pumps | Water, a cable, steam, hidden room |
| Test Ward | Gas, glass, sleepers, mines |
| Research Floor | A turret, steam |
| Production Hall | Searchlights, guns, mines, water, hidden room |
| Dark Canteen | Dark, steam, water, hidden room |
| Security Core, a lockdown | Turrets, steam, mines |
| Dispatch, a lockdown | Two pools with cables, mines |
| Last Chamber, the boss | Mines, water |

The safe room is the Last Stop.

Cars are not network objects here, like the crates and barrels: the server counts what is left of them, see `RoomProp`.

**Another look** is a file like `QuarantineRooms.cs`, one line in `EndlessLooks.cs`, and its name and tip under **Looks** in `EndlessRules.asset`. The level tests check that it has everything: 8 rooms, 2 lockdowns, an arena, a safe room, and one with two ways on.

**Until the rooms are built again** only the looks built before are there, one after the other and without a choice. Runs with the same number come out differently from area 5 on.

## What step 5 has

**ENDLESS** in the main menu, alone or as the host of a room, opens a menu (`EndlessMenu.cs`): how to begin on the left, the records on the right.

| Part | How it works |
|---|---|
| Go on | Only alone, when a run is saved |
| Start in | Area 1, 6, 11 and so on, behind each boss that was beaten. In coop the records of the host count. The first look is any but the Lab and the rare one, another one each time |
| New run | From the chosen area. Later starts get 200 scrap and one point for each area left out |
| Daily run | The number of the run comes from the date in UTC (`DailyRun`), so everybody has the same rooms, chests, doors and shops. It can be tried as often as wanted, the best one of the day counts |

**Records** are kept for alone and for a team: most areas, fastest five areas, daily run of today, best daily run, and one for each later start. A team is a run in which there ever was more than one player. The five areas are timed in real time without the pauses, from the first step into the first one until the boss is beaten. Everybody has their own records on their own machine. Runs with **Same Run** or a test look do not count.

**Stop and go on:** only alone. In the safe room behind a lockdown the button in the pause menu says SAVE AND QUIT, anywhere else a line says why not. Closing the window there saves too.

- There is one saved run. It stays until the player walks into the next area after going on, from then on it can be lost.
- A new run does not touch it, saving another one takes its place.
- The next rooms are not saved, they come out of the number of the run. The room behind the player stays shut after going on, and chests that were opened stay open.
- Another version of the game with other rooms goes on with those, not with the old ones.

**The files** are `endless-records.json` and `endless-run.json` in the folder Unity gives the game (`SaveFiles.cs`), in a browser they are where the settings are. Broken or changed files cannot crash the game: numbers are checked when they are read, and a run that makes no sense is not there. But the owner of a machine can write better records into them, and a wrong clock gives another daily run. Before there are boards for everybody on Steam, the results and the day have to come from a server.

Where to change things:

| What | Where |
|---|---|
| Zombies, waves, health, when a type joins | `Assets/Endless/EndlessRules.asset` |
| Bosses, twists, challenges | **Bosses**, and **Waves** in `Assets/Endless/EndlessRules.asset` |
| Rooms | `LabRooms.cs`, `QuarantineRooms.cs`, `StreetsRooms.cs`, `SubwayRooms.cs`, `CureFacilityRooms.cs`, `HarborRooms.cs`, `ExclusionZoneRooms.cs`, `BlockadeRooms.cs` and `GovernmentLabRooms.cs` in `Assets/Editor/Levels`, the letters are explained in `EndlessRoomMap.cs` |
| How many rooms, what lies in them | `AreaPlanner.cs` |
| Scrap and prices | **Scrap** in `Assets/Endless/EndlessRules.asset` |
| Damage and ammo of the tiers | `WeaponTier.cs` |
| How good chests are | `WeaponLoot.cs` |
| What a legendary weapon does | **Special** in `Assets/Weapons` |
| Scrap for later starts | **Per Skipped Area** under **Scrap** in `Assets/Endless/EndlessRules.asset` |
| What a saved run holds | `EndlessSave.cs`, change `Newest` when old ones do not fit anymore |
| Limits of the upgrades | `EndlessUpgrades.cs` |
| XP for a level | `RunProgress.XpNeeded` |

Each run has a number, it is in the console. **Same Run** in the rules plays that one again.

**To test a look:** `ZombSquare > Endless Test Settings` starts the runs in it, with the zombies of area 1. The first safe room is still the one of the Lab. It only works in the editor and is forgotten when it closes. In coop the host sets it, everybody else gets it from there.
