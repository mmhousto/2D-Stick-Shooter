# Pacing

How each of the ten story levels goes up and down, from the start to the way out. An area with many enemies is a high beat, one without any is a break.

![Beat chart of the ten story levels](beat-chart.svg)

How to read it:

- The numbers are counted on the maps in `Assets/Editor/Levels`, for one player. More players get more enemies.
- The order is the list at the top of each level file. Areas around a hub can be done in another order.
- A bar says how many, not how hard. Nests keep adding zombies, turrets, sleepers and the boss are not counted, and 40 enemies on a wide field can be easier than 10 in a small room.
- It says nothing about time. Nobody has measured how long the areas take, that is for the playtests.

Changed a level? This draws the chart and writes the tables again. The text here stays as it is:

```bash
python3 Tools/Levels/make_beat_chart.py
```

## What stands out

- **The levels build up well.** There are more enemies on the way in every level but two, where it stays about the same (2 and 6). Without a boss, the last wave of the lockdown is always the highest beat, and the area before every lockdown but the first is a break with health and ammo.
- **The Lab has no break.** Its checkpoint is meant to be the last rest before the lockdown, but has 9 enemies and a nest.
- **Levels 3, 5, 6, 8, 9 and 10 have no break before the last one.** In level 10 that is 219 enemies in a row, only the hidden rooms are empty. The Subway and the Maglev do it better, with a break in the middle.
- **Levels 8, 9 and 10 have the same shape.** 40 to 47 enemies in the second area, about 50 in the seventh, 53 to 58 in the twelfth, and 9 to 14 in all others. Who plays them one after another may feel it.
- **Not much is new after level 8.** Level 9 has the searchlights right at the start, and level 10 only the final boss. That is on purpose in level 10, where everything comes back.
- **The boss levels have the smallest waves**, because the boss does the work. Whether that feels like the peak is for the playtest.

Ideas for it, none of them is done:

| Level | Idea |
|---|---|
| 1 | Clear the checkpoint, or move its enemies to the main hall |
| 3 | Clear the Station office (4 enemies), after the horde and the gas station |
| 5 | Clear the Switch room (6 enemies), it is in the middle |
| 6 | Clear the Breach (3 enemies), so the broken wall gets a quiet moment |
| 8 | Clear the Evacuation center (10 enemies). It is meant as a rest from the storm |
| 9 | Clear Position 7 (11 enemies and a nest), so the bent gun gets a quiet moment. Move them to the Bunker |
| 10 | Clear Security (12 enemies), and move the highest beat out of the seventh area |

## The numbers

"On the way" is what everybody meets, side rooms are not needed to finish. A break has no enemies. The longest way without one counts the enemies on the way between two breaks, without the lockdown.

<!-- numbers: written by Tools/Levels/make_beat_chart.py -->

| # | Level | Areas | Enemies on the way | In side rooms | Waves | All | Breaks | Longest way without one |
|---|---|---|---|---|---|---|---|---|
| 1 | The Lab | 11 | 79 | 0 | 14 + 17 + 20 | 130 | 0 | 79 enemies |
| 2 | Quarantine Wing | 14 | 78 | 19 | 20 + 24 + 28 | 169 | 2 | 67 enemies |
| 3 | City Streets | 15 | 109 | 24 | 26 + 31 + 36 | 226 | 1 | 101 enemies |
| 4 | Subway | 18 | 140 | 15 | 30 + 36 + 42 | 263 | 2 | 70 enemies |
| 5 | Cure Facility | 19 | 148 | 9 | 8 + 14 + 18 | 197 | 1 | 148 enemies |
| 6 | Flooded Harbor | 17 | 146 | 19 | 34 + 42 + 50 | 291 | 1 | 146 enemies |
| 7 | Maglev | 15 | 185 | 0 | 38 + 46 + 54 | 323 | 2 | 97 enemies |
| 8 | Exclusion Zone | 17 | 192 | 28 | 42 + 50 + 58 | 370 | 1 | 192 enemies |
| 9 | The Blockade | 17 | 211 | 33 | 46 + 54 + 62 | 406 | 1 | 211 enemies |
| 10 | Government Lab | 17 | 219 | 36 | 10 + 12 + 14 + 16 + 18 | 325 | 1 | 219 enemies |

### 1. The Lab

| # | Area | Beat | Enemies | New | Health, ammo | What it is for |
|---|---|---|---|---|---|---|
| 1 | Containment cell | start | - |  | - | Interact: press the button to open the door |
| 2 | Corridor | fight | 2 | Jumping | - | Jump: toppled crates close it off from wall to wall |
| 3 | Security office | fight | 7 |  | - | Shoot crates: the staff barricaded the only way out. Side crates hide the evidence locker. |
| 4 | Main hall | fight | 15 | Fast | 1, - | First horde, and the hub. The way on needs power from two generators' switches. |
| 5 | Storage, generator | fight | 17, 1 nest | Barrels, nest | - | Explosives: a barrel is the only thing that opens the cracked wall to switch 1 |
| 6 | Specimen lab | fight | 10, 1 nest | Dupe | - | Barrels against a crowd, first DupeSquares |
| 7 | Observation | fight | 9 |  | 1, - | Switch 2, and a cracked wall that hides a lab nobody mentions |
| 8 | Director's office | fight | 3 |  | - | Barricaded from inside, holds the keycard |
| 9 | Checkpoint | fight | 9, 1 nest |  | 1, - | Power door in, keycard door out. Last rest before the lockdown. |
| 10 | Quarantine ward | **lockdown** | 14 + 17 + 20 | Lockdown | 1, - | The lockdown: the door shuts behind the team, survive the waves |
| 11 | Airlock | fight | 7 |  | - | Break the last barricade and get everyone out |

### 2. Quarantine Wing

| # | Area | Beat | Enemies | New | Health, ammo | What it is for |
|---|---|---|---|---|---|---|
| 1 | Intake | start | - |  | - | Quiet start, the wing is locked |
| 2 | Security locker | break | - | Shotblaster | - | The Shotblaster, and the button that opens the wing. No enemies until then. |
| 3 | West corridor | fight | 11 |  | - | First targets, with crates and barriers to keep a distance |
| 4 | Ward A | fight | 9, 4 asleep | Armor, sleepers | - | Tight, beds on both sides, some still taken: sneak past, or use the Shotblaster |
| 5 | Ward B | fight | 9, 2 asleep | Glass | -, 1 | Switch 1. From the corridor, or through the glass from ward A. |
| 6 | Triage, waiting room | side room | 19 | Gas | 1, 1 | Not needed to finish: health and ammo, but behind gas and behind glass |
| 7 | East corridor | fight | 12, 1 nest |  | - | Behind the staff's barricade |
| 8 | Pharmacy | fight | 9, 1 nest |  | -, 1 | Behind glass. The barrel opens the cracked wall to the records |
| 9 | Records | fight | 6 |  | -, 1 | Switch 2 |
| 10 | Operating theatre | fight | 11, 1 nest |  | 1, - | The keycard, in gas until the valve by the door is closed. Another cracked wall with a barrel hides the morgue. |
| 11 | Morgue | secret | - |  | - | The secret: hidden research data, XP for the team |
| 12 | Decontamination | break | - |  | 1, 2 | Power door in, keycard door out. Health and ammo before the lockdown. |
| 13 | Isolation hall | **lockdown** | 20 + 24 + 28 |  | -, 2 | The lockdown, with barrels in every corner |
| 14 | Ambulance bay | fight | 11 |  | - | One last barricade, then out |

### 3. City Streets

| # | Area | Beat | Enemies | New | Health, ammo | What it is for |
|---|---|---|---|---|---|---|
| 1 | Crash site | start | - | Submachine, dumpster | -, 1 | Quiet start: the Submachine Blaster, and a dumpster to shove out of the way |
| 2 | Roadblock | fight | 9 | Cars, fuel | -, 1 | A car, and fuel that runs from it to the crates: one car clears the whole way |
| 3 | Main Street | fight | 35 | Shielded | -, 1 | The horde, wide open, with cars and fuel to use against it. Reaches four buildings. |
| 4 | Supermarket | fight | 11, 1 nest |  | 1, 1 | Switch 1, behind glass, between the aisles |
| 5 | Gas station | fight | 7 |  | - | The barrel by the wall opens the office. More fuel than is good for anybody. |
| 6 | Station office | fight | 4 |  | -, 1 | Switch 2 |
| 7 | Parking garage | side room | 10, 1 nest |  | -, 1 | Not needed to finish: ammo, and a dumpster in front of the alley |
| 8 | Back alley | secret | - |  | -, 1 | The secret: hidden research data |
| 9 | Park | side room | 7, 1 nest |  | 1, 1 | Not needed to finish: health and ammo between the trees |
| 10 | The Avenue | fight | 25, 1 nest |  | -, 2 | Power door in. The biggest crowd, with many shields. |
| 11 | Police station | fight | 10 |  | 1, 1 | The keycard, behind glass |
| 12 | Apartment | side room | 7 |  | 1, 1 | Not needed to finish: health, ammo and a story |
| 13 | Army camp | break | - |  | 1, 2 | Crates in, keycard door out. Health and ammo before the lockdown. |
| 14 | City Square | **lockdown** | 26 + 31 + 36 |  | -, 2 | The lockdown, with cars, barrels and fuel on every side |
| 15 | Subway entrance | fight | 8 |  | -, 1 | One last barricade, then down the stairs |

### 4. Subway

| # | Area | Beat | Enemies | New | Health, ammo | What it is for |
|---|---|---|---|---|---|---|
| 1 | Entrance | start | - | Sniper | -, 1 | Quiet start: the Sniper Blaster, and crates to try it on |
| 2 | Ticket hall | fight | 10, 1 nest |  | -, 1 | The first fight, over the gates. A barrel stands next to a cracked wall. |
| 3 | Hidden room | secret | - |  | -, 1 | The secret: hidden research data |
| 4 | Ticket office | side room | 4 |  | 1, 1 | Not needed to finish: health and ammo behind glass |
| 5 | Green Line | fight | 39 | Trains | 1, 2 | Two platforms and a train in between. Reaches four rooms. |
| 6 | Control room | fight | 6 |  | -, 1 | Switch 1 |
| 7 | Kiosk | side room | 3 |  | 1, 1 | Not needed to finish: health and ammo behind glass |
| 8 | Maintenance | fight | 8 | Darkness | -, 1 | Dark, with a fuse box. The barrel in the back opens the store. |
| 9 | Store | break | - |  | -, 1 | Switch 2 |
| 10 | Pump room | side room | 3 |  | 1, 1 | Not needed to finish: health and ammo |
| 11 | Dark tunnel | fight | 14, 1 nest |  | -, 1 | Power door in. Past the sleeping crowd with flashlights, or lights on and fight |
| 12 | The crossing | fight | 30, 1 nest |  | -, 3 | Two tracks, three platforms |
| 13 | Signal room | fight | 8, 1 nest |  | -, 1 | The keycard, on the far side of the north track |
| 14 | Workshop | side room | 5 |  | 1, 1 | Not needed to finish: health and ammo, on the far side of the south track |
| 15 | Steam tunnel | fight | 18 | Steam pipes | -, 1 | Keycard door in. A long way for the Sniper Blaster, and pipes to stop the rush |
| 16 | Shelter | break | - |  | 1, 2 | Crates in. Health and ammo before the lockdown. |
| 17 | Grand Station | **lockdown** | 30 + 36 + 42 |  | -, 4 | The lockdown: hold the middle, everything has to come over the tracks |
| 18 | Lab station | fight | 7 |  | -, 1 | The last ones, then the line that is on no map |

### 5. Cure Facility

| # | Area | Beat | Enemies | New | Health, ammo | What it is for |
|---|---|---|---|---|---|---|
| 1 | Arrival | start | - | Assault | -, 1 | Quiet start: the Assault Blaster, and crates to try it on |
| 2 | Decontamination | fight | 10 | Blast, lasers | -, 1 | The first fight, and a laser grid whose emitter can be seen through it |
| 3 | Security hall | fight | 18, 4 turrets | Turrets | -, 2 | Four turrets, pillars to hide behind, and their terminal on the far wall. Reaches both wings |
| 4 | Archive | fight | 10 |  | 1, 1 | The north wing: a fight between shelves |
| 5 | Cold storage | fight | 14, 1 nest |  | -, 1 | Dark, with a fuse box. Switch 1 is at the far end |
| 6 | Test wards | fight | 9, 4 asleep |  | 1, 1 | The south wing: sleepers and gas |
| 7 | Loading hall | fight | 12, 1 nest | Plates | -, 1 | Two pressure plates, and a crate on rails for those who are alone |
| 8 | Switch room | fight | 6 |  | 1, 1 | Switch 2 |
| 9 | Main laboratory | fight | 20, 1 nest | Fast + armor | 1, 2 | Power door in. Steam pipes, and a cracked wall with a barrel |
| 10 | Director's office | fight | 7 |  | -, 1 | The keycard |
| 11 | Guard post, west | fight | 9, 2 turrets |  | -, 1 | Keycard door in. Two turrets, and the emitters of the next laser grid |
| 12 | Hidden room | secret | - |  | -, 1 | The secret: hidden research data |
| 13 | Guard post, east | fight | 11, 3 turrets | Dupe + armor | -, 1 | Three turrets, crates to the rest |
| 14 | Stores | side room | 4 |  | 1, 2 | Not needed to finish: health and ammo behind glass |
| 15 | Workshop | side room | 5, 1 nest |  | 1, 1 | Not needed to finish: health and ammo |
| 16 | Containment | fight | 22 | Shield + armor | -, 1 | The biggest crowd of the level, with two pipes to stop it |
| 17 | Last stop | break | - |  | 2, 2 | Health and ammo before the boss |
| 18 | The arena | **boss** | 8 + 14 + 18 | Boss | 2, 8 | Subject Zero. The pillars are cover until it comes through them |
| 19 | The vault | exit | - |  | - | The cure, and the lift out |

### 6. Flooded Harbor

| # | Area | Beat | Enemies | New | Health, ammo | What it is for |
|---|---|---|---|---|---|---|
| 1 | Slipway | start | - |  | -, 1 | Quiet start, crates in the way out |
| 2 | Quay | fight | 18 | Water | - | Shallow water slows everybody, the walkways between it do not |
| 3 | Fish market | side room | 7 | Hidden ways | 1, 1 | Not needed to finish: the first hidden way, behind the shelves in the west |
| 4 | Hidden room | secret | - | 2nd Shotblaster | -, 1 | The other Shotblaster |
| 5 | Pump house | side room | 12 | Torn cable | 1, 1 | Not needed to finish: the first torn cable, with a crowd in its water |
| 6 | Canal | fight | 16, 1 nest | Crane | -, 2 | Deep water. A crane drops a container that becomes the bridge |
| 7 | Container yard | fight | 44, 1 nest |  | 1, 1 | Corners everywhere, and a crane that crushes. Reaches both switches |
| 8 | Harbor office | fight | 9 |  | -, 1 | Switch 1, and a hidden way behind the cabinets |
| 9 | Hidden room | secret | - | 2nd Submachine | -, 1 | The other Submachine Blaster |
| 10 | Fish hall | fight | 15, 1 nest |  | -, 1 | Switch 2, on the far side of the water with the cable |
| 11 | Long pier | fight | 27 |  | -, 1 | Power door in. One long sight line between deep water, and a cracked wall with a barrel |
| 12 | Hidden room | secret | - | Relic | -, 1 | A relic |
| 13 | Customs house | fight | 14, 1 nest |  | 1, 1 | The keycard |
| 14 | Breach | fight | 3 |  | -, 1 | Keycard door in. A wall broken from the outside |
| 15 | Ferry terminal | break | - |  | 2, 2 | Health and ammo before the dock |
| 16 | Freight dock | **lockdown** | 34 + 42 + 50 |  | 2, 8 | The lockdown, between two pools with cables and two cranes |
| 17 | Maglev | exit | - |  | - | The way out |

### 7. Maglev

| # | Area | Beat | Enemies | New | Health, ammo | What it is for |
|---|---|---|---|---|---|---|
| 1 | Guard's van | start | - |  | -, 1 | Quiet start, crates in the way out |
| 2 | Baggage car | fight | 12 | 2nd Sniper | -, 1 | A hidden way behind the shelves, to the other Sniper Blaster |
| 3 | First freight car | fight | 13, 1 nest | Side doors | - | The first side door, with a crowd to try it on |
| 4 | Mail car | fight | 15 |  | 1, 1 | Walled up in the middle, a barrel opens it |
| 5 | Passenger car | fight | 15, 3 asleep |  | -, 1 | Seats to jump over, sleepers in some of them, and the keycard |
| 6 | Dining car | fight | 15, 1 nest |  | 1, - | Keycard door out |
| 7 | Sleeping car | fight | 27, 5 asleep | Coupling | -, 1 | Dark and full. Nobody has to win this one |
| 8 | Behind the first coupling | break | - |  | 1, 1 | Shoot it, and everything so far stays behind. Health and ammo |
| 9 | Flat car | fight | 22 | Wind | 1, 2 | No roof. Containers against the wind, and those that charge have it in their backs |
| 10 | Cage car | fight | 19, 1 nest |  | -, 1 | Power switch 1, and a hidden way behind the crates, to a relic |
| 11 | Power car | fight | 18 |  | -, 1 | Power switch 2 between two steam pipes, power door out |
| 12 | Second freight car | fight | 29, 1 nest |  | -, 1 | Two side doors on two sides |
| 13 | Behind the second coupling | break | - |  | 2, 2 | The sign of what waits in level 10: a dent in the roof. Health and ammo |
| 14 | Control car | **lockdown** | 38 + 46 + 54 |  | 2, 6 | The lockdown, with a side door on each side |
| 15 | Nose | exit | - |  | - | The way out |

### 8. Exclusion Zone

| # | Area | Beat | Enemies | New | Health, ammo | What it is for |
|---|---|---|---|---|---|---|
| 1 | Wreck of the train | start | - |  | -, 1 | Quiet start, crates in the way out |
| 2 | Highway | fight | 40, 1 nest | Storms, mines | 1, 2 | The first storms, with a roof never far away. The first mines at its end |
| 3 | Gas station | side room | 9 |  | 1, 1 | Not needed to finish: a hidden way behind the shelf in the east |
| 4 | Hidden room | secret | - | 2nd Assault | -, 1 | The other Assault Blaster |
| 5 | Motel | side room | 10, 1 nest |  | 1, 1 | Not needed to finish: health, ammo and a nest |
| 6 | Checkpoint | fight | 10 |  | 1, 1 | The way out is blocked, a barrel opens it |
| 7 | Minefield | fight | 45, 1 nest |  | 1, 3 | Mines everywhere, for zombies too. Reaches both switches |
| 8 | Radar station | fight | 10 |  | 1, 1 | Switch 1, and a hidden way behind the shelf |
| 9 | Hidden room | secret | - |  | -, 1 | A relic |
| 10 | Field hospital | fight | 13 |  | 1, 1 | Switch 2 |
| 11 | Evacuation center | fight | 10 |  | 1, 2 | Power door in. Health and ammo, and a rest from the storm |
| 12 | Dunes | fight | 53, 1 nest |  | 2, 3 | Everything at once: storm, mines, and the longest ways between the roofs |
| 13 | Weather station | side room | 9 |  | 1, 1 | Not needed to finish: a hidden way to research data |
| 14 | Command post | fight | 11 |  | 1, 1 | The keycard |
| 15 | Gatehouse | break | - |  | 2, 2 | Keycard door in. Health and ammo before the last field |
| 16 | Blockade field | **lockdown** | 42 + 50 + 58 |  | 2, 4 | The lockdown, with the storm. From shelter to shelter |
| 17 | The lights | exit | - |  | - | The way out |

### 9. The Blockade

| # | Area | Beat | Enemies | New | Health, ammo | What it is for |
|---|---|---|---|---|---|---|
| 1 | Culvert | start | - |  | -, 1 | Quiet start, crates in the way out |
| 2 | No man's land | fight | 43, 2 turrets | Searchlights | 1, 2 | Two guns, two lights, a lot of cover. The terminal is at the far end |
| 3 | Watchpost | side room | 10 |  | 1, 1 | Not needed to finish: a hidden way behind the shelf in the east |
| 4 | Hidden room | secret | - |  | - | A relic |
| 5 | Trench | side room | 11, 1 nest |  | 1, 1 | Not needed to finish: health, ammo and a nest |
| 6 | Bunker | fight | 12 |  | 1, 1 | The way out is blocked, a barrel opens it |
| 7 | Vehicle park | fight | 51, 3 turrets |  | 1, 2 | Three guns, one of them in the middle. Reaches both switches |
| 8 | Barracks | fight | 12 |  | 1, 1 | Switch 1, and a hidden way behind the shelf |
| 9 | Hidden room | secret | - |  | -, 2 | Research data |
| 10 | Ammunition depot | fight | 13 |  | 1, 2 | Switch 2, and more ammo than anywhere else |
| 11 | Position 7 | fight | 11, 1 nest |  | 1, 2 | Power door in. A gun that is quiet, because the boss went through it. Lasers in the way out |
| 12 | Kill zone | fight | 57, 3 turrets |  | 2, 2 | Everything at once: three guns, four lights, mines |
| 13 | Command post | fight | 12 |  | 1, 1 | The keycard, and a hidden way to research data |
| 14 | Motor pool | side room | 12, 1 nest |  | 1, 1 | Not needed to finish: a nest and a lot of cars |
| 15 | Decontamination | break | - |  | 2, 2 | Keycard door in. Health and ammo before the yard |
| 16 | The yard | **lockdown** | 46 + 54 + 62, 2 turrets |  | 2, 8 | The lockdown. Its guns help who takes them first |
| 17 | The gate | exit | - |  | - | The way out |

### 10. Government Lab

| # | Area | Beat | Enemies | New | Health, ammo | What it is for |
|---|---|---|---|---|---|---|
| 1 | The handover | start | - |  | -, 1 | Quiet start: the table, and the hole the boss came through |
| 2 | Great hall | fight | 47, 4 turrets |  | 1, 2 | Four turrets, their terminal is at the far end (level 5) |
| 3 | Press office | side room | 12 |  | 1, 1 | Not needed to finish: a hidden way behind the shelf |
| 4 | Hidden room | secret | - |  | - | A relic |
| 5 | Canteen | side room | 12, 1 nest |  | 1, 1 | Not needed to finish: steam pipes and a nest (level 4) |
| 6 | Security | fight | 12 |  | 1, 1 | The way out is blocked, a barrel opens it (level 1) |
| 7 | Research floor | fight | 53, 1 nest |  | 2, 2 | Pods and generators for cover, a nest. Reaches both switches |
| 8 | Cold store | fight | 12 |  | 1, 1 | Dark, with a fuse box (level 4). Switch 1, and a hidden way behind the shelf |
| 9 | Hidden room | secret | - |  | -, 2 | Research data |
| 10 | Pump room | fight | 14 |  | 1, 1 | Flooded, with a torn cable (level 6). Switch 2 |
| 11 | Test ward | fight | 11, 5 asleep |  | 1, 1 | Power door in. Sleepers and gas (level 2), lasers in the way out (level 5) |
| 12 | Production hall | fight | 58, 3 turrets |  | 2, 2 | Guns, searchlights (level 9) and mines (level 8) |
| 13 | Director's office | fight | 12 |  | 1, 1 | The keycard, and a hidden way to research data |
| 14 | Dispatch | side room | 12, 1 nest |  | 1, 1 | Not needed to finish: a nest, and a letter |
| 15 | Last stop | break | - |  | 2, 2 | Keycard door in. Health and ammo |
| 16 | The final battle | **boss** | 10 + 12 + 14 + 16 + 18 | Final boss | 4, 10 | Subject Zero, five phases. New pillars come up twice |
| 17 | The handover | exit | - |  | - | Put the vial on the table, then leave |

<!-- end of numbers -->
