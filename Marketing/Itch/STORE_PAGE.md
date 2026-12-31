# itch.io page: what to fill in

Describes the game as it is in v0.12. itch.io could not be opened from here, so compare the names of the fields with the form.

## The form

| Field | Fill in |
|---|---|
| Title | ZombSquare |
| Short description | See below |
| Classification | Games |
| Kind of project | HTML, to play it in the browser |
| Release status | In development, until v1.0 |
| Pricing | Your decision. The page works for a free early version and for a paid one |
| Genre | Shooter |
| Cover image | `Cover.png` |
| Gameplay video | Link to the trailer, with `../Steam/TrailerThumbnail.png` as its picture |
| Screenshots | `../Steam/Screenshots`, the first five are the best |
| Community | Comments, players report bugs there |

## Short description

> A comic-book twin-stick shooter: two blasters, aimed separately, against hordes of square zombies. Solo or online co-op.

## Tags

The genre already says *Shooter*. Pick each one from the list that opens while typing, so it is the tag that others use, too.

1. Twin Stick Shooter
2. Top down shooter
3. Zombies
4. Co-op
5. Roguelite
6. Procedural Generation
7. Post-apocalyptic
8. Sci-fi
9. Comics
10. 2D

Leave out *Multiplayer* here, that has its own fields further down. Leave out *Horror* and *Pixel Art*, they do not fit.

## Description

Paste it into the editor after switching it to HTML (the `<>` button).

```html
<h2>Two hands. Two blasters. A lot of squares.</h2>
<p>You wake up in a lab. The doors are locked, the staff is gone, and what is left of them has corners. Grab a blaster for each hand, aim them in two directions at once and shoot your way out.</p>

<h2>Two modes</h2>
<ul>
<li><strong>Story:</strong> ten levels with comic pages in between. A quarantine ward, a dark subway, a train at full speed. Look for notes, relics and secret rooms.</li>
<li><strong>Endless:</strong> rooms that are put together anew each run, in nine looks. Explore, survive the lockdown, spend your scrap in the safe room and choose the next door. With a daily run that is the same for everybody.</li>
</ul>

<h2>What is in it</h2>
<ul>
<li>Solo, or online co-op for up to 4 players with voice chat</li>
<li>Five kinds of blasters, in Endless from common to legendary</li>
<li>Slow motion for when it gets tight</li>
<li>Barrels, cars, gas and trains that do not care who stands there</li>
<li>40 challenges that unlock colors, hats, faces and outfits</li>
<li>No ads, no in-app purchases</li>
</ul>

<h2>Controls</h2>
<table>
<tr><th></th><th>Keyboard and mouse</th><th>Controller</th></tr>
<tr><td>Walk, aims the left blaster</td><td>WASD or arrows</td><td>Left stick</td></tr>
<tr><td>Aim the right blaster</td><td>Mouse</td><td>Right stick</td></tr>
<tr><td>Fire left, right</td><td>Left, right mouse button</td><td>LT, RT</td></tr>
<tr><td>Jump</td><td>Space</td><td>A</td></tr>
<tr><td>Interact</td><td>F</td><td>X</td></tr>
<tr><td>Stand still to aim</td><td>Shift</td><td>LB</td></tr>
<tr><td>Slow motion on, off</td><td>Ctrl</td><td>RB</td></tr>
<tr><td>Change left, right weapon</td><td>Q, E</td><td>D-pad left, right</td></tr>
<tr><td>Talk</td><td>V</td><td>Press the right stick</td></tr>
<tr><td>Leaderboard, mute and block</td><td>Tab</td><td>View</td></tr>
<tr><td>Pause</td><td>Esc</td><td>Start</td></tr>
</table>
<p>Every key and button can be changed in the options.</p>

<h2>Good to know</h2>
<ul>
<li><strong>In the browser, change the key for slow motion first.</strong> Ctrl together with W closes the tab in most browsers. Options, Controls, Slow motion.</li>
<li>Your progress is saved in this browser. Clearing its data deletes it.</li>
<li>Co-op needs the same version of the game for everybody. The browser asks for your microphone for voice chat, you can say no.</li>
<li>Contains cartoon violence, some blood and flashing lights. There are options for fewer flashes and no screen shake, and others for larger text, signs under special enemies and tapping instead of holding.</li>
<li>The game is still in development. Tell me in the comments what breaks and what is fun.</li>
</ul>
```

Later, when the Steam page is public, add a link to it at the top. Links are allowed here.

## The build

| Setting | Fill in |
|---|---|
| Upload | A ZIP of the Web build with `index.html` at its top, ticked as "This file will be played in the browser" |
| Size of the window | 1280 x 720. The project has 960 x 600 as its size for the Web, set it to the same in the Player settings |
| Fullscreen button | On |
| Click to launch | On, so sound and keys work from the start |
| Mobile friendly | Off, there are no touch controls |
| SharedArrayBuffer support | Off, the build uses no threads |

Players say the limits are 500 MB for the ZIP, 200 MB for one file and 1,000 files. Look at the [itch.io page about HTML5 games](https://itch.io/docs/creators/html5) for the current ones.

## Details

| Field | Fill in |
|---|---|
| Made with | Unity |
| Average session | About half an hour |
| Languages | English |
| Inputs | Keyboard, Mouse, Xbox controller |
| Multiplayer | Online, 1 to 4 players |
| Accessibility | Configurable controls. "Color-blind friendly" only after the test in [the Steam document](../Steam/STORE_PAGE.md#accessibility) |
| Generative AI | **Yes**, for graphics, text and code. Sound only if a Pixabay page of a file says so |

If there is a box for words about the AI: use the same statement as on Steam.

## Before it goes public

- [ ] Change the default key of slow motion for the Web build, then take that line out of the description
- [ ] Play the uploaded build once as a draft: start, sound, saving, co-op with a second computer, voice chat
- [ ] Look at the page as a guest, in a private window
