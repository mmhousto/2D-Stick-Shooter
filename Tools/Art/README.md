# Art

One SVG drawing per object, in a folder per level, one for the weapons and one for the UI. They are the source of the sprites in `Assets/Sprites`.

- **Size**: 128 pixels per tile. A desk covers 2x1 tiles, so it is 256x128.
- **Style**: flat colors and thick dark outlines (`#0e1218`, 5 to 7 pixels), like the faces of the enemies.
- **Color**: red explodes, green heals, blue is something to read, yellow is power or the keycard, purple is a secret.
- **Used**: things players use have a second picture for afterwards, `PowerSwitchOff` and `PowerSwitchOn` for example.
- **Door** is white and gray, the level builder gives each door its color.
- **Floors, Wall and Threshold** repeat, so their edges have to line up. Floors are dark on purpose: enemies have to stand out.
- **RoomEdge** is the dark line around each room, stretched to its size.
- **Characters** are in `Avatar`, one drawing for each layer, all with the ball in the middle. They go to `Assets/Resources/Avatar`. What ends in `Tint` is white and gets its color in the game. The hero of `Hud/MainMenuScreen` is not in that picture: the game puts the own character there, and `Hud/MainMenuGuns` on top of it.
- **A level with its own look** has a folder with the name of the level, like `Quarantine`. The level builder takes a picture from there when it has one, and from `Lab` otherwise. `Swaps` in the level definition change a picture in one room only, like the barriers that are benches in the waiting room. New walls also need their own `Wall.asset`.
- **Streets**: `Generator` is the charging pump there, `Pillar` a hologram of a tree and `MedicalCabinet` a locker. Cars are drawn driving to the right.
- **Subway**: `Bed` is a bench there, `Barrier` a ticket gate, `Generator` a water pump, `MedicalCabinet` a signal cabinet and `StreetLamp` a platform light. Trains are drawn driving to the right, `SteamPipe` hangs on the wall above it. `TrackEdge` is white, the game colors it.
- **CureFacility**: `Bed` is a hospital bed as in Quarantine, `Generator` a tank and `Dumpster` a crate on rails. `TurretBarrel` points to the right and turns around the middle of its picture. `PillarBroken` is what the boss leaves of a pillar.
- **Harbor**: `BrokenWall` covers a hidden passage, the dark gaps between its bricks are what gives it away. Water repeats like a floor, `WaterEdge` runs along the top of its tile and is turned for the other sides. `DropZone` and `CraneContainer` are 6x3 tiles. `Exit` is the train, 3x6 tiles.
- **Maglev**: `Landscape` is what rushes by outside. It repeats on all sides, so whatever leaves it on the right has to come back in on the left. `WallRail` is the edge of the flat car, its rail runs sideways. `SideDoorEdge` is white, the game colors it. The `Pod` pictures are the cages here.
- **ExclusionZone**: `Shelter` is 9x6 tiles, like every shelter on the map. `Ash` is what blows by in a storm, white, the game colors it. `Footprint` is what the boss left behind, `Mine` turns into `MineHole`. `Exit` is the wall with the lights of the blockade, 3x8 tiles.
- **Blockade**: `SearchLamp`, its `SearchBeam` and its `SearchSpot`, which is 6 tiles wide because a light sees 3 tiles far. Both are white, the game colors them. `SearchBeam` has its pivot at the left edge and is stretched. `GunWreck` is the gun the boss went through. `Exit` is the gate of the laboratory, 3x8 tiles.
- **Enemies**: true squares with sharp corners, one picture each, face included, 128x128 for one tile. `DupeSquare`, `DupedSquare` and `SmallSquare` (on top of the ShieldedSquare) are 176x176 to leave room for their glow. `ArmorPlate` goes over the top and bottom of every enemy with armor, so keep faces in the middle. `BlastSquareLit` is what `BlastSquare` flashes with, so both have to line up. The game shows `DupedSquare` and `SmallSquare` smaller, so their lines are thicker. `Shot` is white, whoever fires it gives it a color. The boss is 384x384, three tiles.
- **Hud**: frames of the bars, their icons, and the backgrounds of the objective, messages, prompt, options and shop. Also the upgrade menu of the story (`UpgradePanel`, `UpgradeCard`, and an `Upgrade...` icon for each `UpgradeKind`), Game Over and Results (panel, emblem, and the picture behind them). They end up in `Assets/Resources/Hud`, loaded by name (`MenuUI.Dress`). `Button` is gray, whoever uses it gives it its color. `WeaponPanel` is the box for one hand. `MainMenuScreen` is the picture of the main menu, its left third stays dark for the buttons. `Logo` has no background, so it also works for the pictures the Steam page needs: render `Logo.svg` as large as wanted. Panels are stretched, but not their borders: a drawing that changes its corners needs new borders in its `.meta`. The bars are white and get their color in the prefab.
- **Effects**: the puffs of steam and explosions. They end up in `Assets/Resources/Effects` instead, because the game loads them by name. Light gray, the game gives them a color. One tile is 200 pixels here, and the light comes from the top left.
- **Comics**: the story before each level and after the last one, a picture for each panel: `Lab1` is the first panel of the page for the Lab. People are round, whoever is infected is square. The slanted frames fit together, so keep the size and the frame of a picture. They end up in `Assets/Resources/Comics`, 1.5 times as large, because they fill the screen. Text and its place are not in the drawing but in `StoryLevels.cs`, and the shapes of the pages are in `ComicPage.cs`.
- **ScreenFrame** and **NoteFrame** are stretched around the text of a log. Keep the details in their corners.

## Weapons

`Weapons` has one sheet per weapon: 4 idle pictures, then 6 for firing (the third of those is the flash). Every part is drawn once at the top of the file and placed in all ten pictures, so change it there.

- 344x128 pixels per picture, 256 pixels per tile: guns are shown at half size, so their outlines are not thinner than those of other objects.
- `<weapon>_Icon` in the sprite sheet is the first picture cut out exactly, for the weapon wheel and pickups. Adjust it in the Sprite Editor when the size of a gun changes.
- The muzzle is always at the same height, where bullets leave. Keep it there when you change a gun.
- Each weapon has its own color, for the body, the energy cells and the flash.

## Changing a drawing

To change one, edit the SVG in any vector program and render it again (needs Node and Playwright):

```bash
node Tools/Art/render.js
```

With the name of a folder it only renders that one: `node Tools/Art/render.js Comics`

Or export a PNG of the same size over the one in `Assets/Sprites`. Keep the `.meta` file, it holds the size and the borders.

The keys and buttons in the game's texts are drawn by a script of their own. It writes the picture and the TextMesh Pro asset (`Assets/TextMesh Pro/Resources/Sprite Assets/Buttons.asset`). A new one also needs its name in `GlyphNames.cs`, a test compares both:

```bash
node Tools/Art/glyphs.js
```
