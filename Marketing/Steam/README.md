# Steam store graphics

The words for the store page, the tags and the answers for the survey are in [STORE_PAGE.md](STORE_PAGE.md).

Not a part of the game: this folder is outside of `Assets`, so nothing here gets into a build.

| File | Size | For |
|---|---|---|
| `LibraryCapsule.png` | 600 x 900 | Library, the upright picture |
| `LibraryHeader.png` | 920 x 430 | Library, the wide picture |
| `LibraryHero.png` | 3840 x 1240 | Library, the banner of the game page. No words, that is a rule of Steam |
| `LibraryLogo.png` | 1280 x 560, transparent | Lies over the banner. Steamworks asks for the place, bottom left keeps the player free |
| `StoreHeader.png` | 920 x 430 | Store, the top of the page and most lists. The same picture as `LibraryHeader.png` |
| `StoreSmall.png` | 462 x 174 | Store, search results and lists. Steam shows it down to 120 x 45, so it is mostly the name |
| `StoreMain.png` | 1232 x 706 | Store, the big carousel on the front page |
| `StoreVertical.png` | 748 x 896 | Store, sales pages |
| `AppIcon.jpg` | 184 x 184 | Community: the small picture of the game in lists |
| `ShortcutIcon.ico` | 16 to 256 | The shortcut on the desktop. The sizes up to 32 are drawn simpler |
| `ShortcutIcon.png` | 512 x 512, transparent | The same, if Steamworks should make the .ico |
| `MacIcon.icns` | up to 1024 | The shortcut on a Mac, only with a Mac build |
| `TrailerEnd.png` | 1920 x 1080 | Behind the logo at the end of the trailer |
| `TrailerEndVertical.png` | 1080 x 1920 | The same for the upright trailer |
| `TrailerThumbnail.png` | 1920 x 1080, 1.1 MB | The trailer before it plays, for YouTube, Steam and itch.io |
| `Description/` | 616 wide, GIF | Moving pictures for the description, [where each one goes](STORE_PAGE.md#about-this-game) |
| `Screenshots/` | 1920 x 1080 | Store page, in this order. Frames of the recordings, not edited. 10 and 11 are a comic and a menu: keep them last |

Capsules may show art and the name of the game, no prices, quotes or awards.

The cover for itch.io, 630 x 500, is [Marketing/Itch/Cover.png](../Itch/Cover.png). The same script draws it. The words for that page are in [STORE_PAGE.md](../Itch/STORE_PAGE.md) next to it.

## Make them again

```bash
node Tools/Steam/graphics.js
```

The icons, also the one of the game itself (`Assets/Sprites/Icon`), come from `python3 Tools/Steam/icon.py`.

The pictures use the drawings in `Tools/Art`, so a new look of an enemy or of the logo gets in by itself.

## The trailer

56.6 seconds, 1920 x 1080, 60 frames a second. The video is too big for the repository, it is made from the recordings:

```bash
python3 Tools/Steam/trailer.py <folder with the recordings> ZombSquare-Trailer.mp4
```

The folder holds the recordings under short names, `038.mp4` to `047.mp4` (`Movie_038` to `Movie_047`). All cuts are in the list `CUTS`, counted in beats of the music. The picture is a little brighter than the game.

The upright one for YouTube Shorts, TikTok and Instagram Reels is 1080 x 1920 and as long. Its cuts are in `VERTICAL_CUTS`, closer to the player and almost without the HUD:

```bash
python3 Tools/Steam/trailer.py <folder with the recordings> ZombSquare-Trailer-Vertical.mp4 --vertical
```

The moving pictures of the description come from the same folder:

```bash
python3 Tools/Steam/gifs.py <folder with the recordings>
```

Still to record:

- [ ] Coop, with at least two players on the screen (the places in `CUTS` and `VERTICAL_CUTS` are ready)
- [ ] The boss of the Cure Facility and the final boss
- [ ] Harbor, Maglev, Exclusion Zone, Blockade and Government Lab
- [ ] Endless with rare or legendary weapons

Record with the hints seen once before, they cover the fight the first time.
