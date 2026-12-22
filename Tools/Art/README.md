# Art

One SVG drawing per object, in a folder per level. They are the source of the sprites in `Assets/Sprites/<level>`.

- **Size**: 128 pixels per tile. A desk covers 2x1 tiles, so it is 256x128.
- **Style**: flat colors and thick dark outlines (`#0e1218`, 5 to 7 pixels), like the faces of the enemies.
- **Color**: red explodes, green heals, blue is something to read, yellow is power or the keycard, purple is a secret.
- **Used**: things players use have a second picture for afterwards, `PowerSwitchOff` and `PowerSwitchOn` for example.
- **Door** is white and gray, the level builder gives each door its color.
- **Floors, Wall and Threshold** repeat, so their edges have to line up. Floors are dark on purpose: enemies have to stand out.
- **RoomEdge** is the dark line around each room, stretched to its size.
- **ScreenFrame** and **NoteFrame** are stretched around the text of a log. Keep the details in their corners.

To change one, edit the SVG in any vector program and render it again (needs Node and Playwright):

```bash
node Tools/Art/render.js
```

Or export a PNG of the same size over the one in `Assets/Sprites`. Keep the `.meta` file, it holds the size and the borders.
