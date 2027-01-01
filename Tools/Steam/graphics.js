// Draws the graphics for Steam and itch.io from the drawings in Tools/Art, into Marketing.
// Needs Node and Playwright. Run it from the project folder: node Tools/Steam/graphics.js
// Everything is a drawing with lines, not a picture, so it stays sharp at every size.
const fs = require('fs');
const os = require('os');
const path = require('path');
const { pathToFileURL } = require('url');
const { chromium } = require('playwright');

const root = path.join(__dirname, '../..');
const target = path.join(root, 'Marketing/Steam');
const art = name => pathToFileURL(path.join(root, 'Tools/Art', name + '.svg')).href;
const font = pathToFileURL(path.join(root, 'Assets/Fonts/Daydream.ttf')).href;
const BLUE = '#1cb2f5', LINE = '#0e1218';

// The same city every time the script runs
function random(seed) {
  return () => { seed = (seed * 16807) % 2147483647; return seed / 2147483647; };
}

// The sky, the boss behind the city, the city and the street. s is the size of the boss, 1 is 600 wide.
function world({ width, height, bossX, bossY, s, ground, seed, shade = '' }) {
  const next = random(seed), reach = Math.hypot(width, height) * 1.2, line = 7 * s;
  let svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${width}" height="${height}" style="position:absolute;left:0;top:0">
  <defs><radialGradient id="glow" gradientUnits="userSpaceOnUse" cx="${bossX}" cy="${bossY}" r="${reach * .62}">
    <stop offset="0" stop-color="#ff7a2e"/><stop offset=".45" stop-color="#b52a26"/><stop offset="1" stop-color="#3a0d18"/></radialGradient>
  <radialGradient id="dark" gradientUnits="userSpaceOnUse" cx="${bossX}" cy="${bossY}" r="${reach * .62}">
    <stop offset="0" stop-color="#7a1820"/><stop offset="1" stop-color="#1d0710"/></radialGradient>
  <pattern id="dots" width="${20 * s}" height="${20 * s}" patternUnits="userSpaceOnUse">
    <circle cx="${5 * s}" cy="${5 * s}" r="${3.4 * s}"/><circle cx="${15 * s}" cy="${15 * s}" r="${3.4 * s}"/></pattern></defs>
  <rect width="${width}" height="${height}" fill="url(#dark)"/>`;
  for (let i = 0; i < 28; i++) {
    const a = (i * 360 / 28 + 3) * Math.PI / 180, b = a + Math.PI / 28;
    svg += `<path d="M${bossX} ${bossY}L${bossX + Math.cos(a) * reach} ${bossY + Math.sin(a) * reach} ${bossX + Math.cos(b) * reach} ${bossY + Math.sin(b) * reach}Z" fill="url(#glow)"/>`;
  }
  svg += `<rect width="${width}" height="${height}" fill="url(#dots)" opacity=".28"/>`;
  // The boss of the main menu: only a dark shape and its eyes
  svg += `<g transform="translate(${bossX} ${bossY}) rotate(-3) scale(${s})">
    <rect x="-300" y="-300" width="600" height="${(ground - bossY) / s + 300}" fill="#1d0710" stroke="#0a0408" stroke-width="10" stroke-linejoin="round"/>
    <path d="M-270 120V-268H120" fill="none" stroke="#5a1424" stroke-width="10" stroke-linejoin="round" stroke-linecap="round"/>
    <g stroke="${LINE}" stroke-width="8" stroke-linejoin="round" fill="#ffd23f">
    <path d="M-190-120Q-216-40-150-6L-40 24-168-134Z"/><path d="M190-126L46 22 146-10Q206-46 200-116Z"/></g>
    <circle cx="-128" cy="-26" r="18" fill="${LINE}"/><circle cx="124" cy="-32" r="18" fill="${LINE}"/></g>`;
  // Two rows of houses, the front one has lights. They are lower in front of the boss, its eyes stay free
  for (const row of [{ fill: '#2a0c18', low: 170, high: 330 }, { fill: '#1a0812', low: 70, high: 190, lights: true }]) {
    for (let x = -30 * s; x < width;) {
      const w = (70 + next() * 90) * s, h = (row.low + next() * (row.high - row.low)) * s, y = ground - h;
      svg += `<rect x="${x}" y="${y}" width="${w}" height="${h + line}" fill="${row.fill}" stroke="${LINE}" stroke-width="${line}" stroke-linejoin="round"/>`;
      if (next() < .3) svg += `<path d="M${x + w / 2} ${y}v${-36 * s}" stroke="${LINE}" stroke-width="${line}" stroke-linecap="round"/>`;
      if (row.lights)
        for (let lx = x + 18 * s; lx < x + w - 22 * s; lx += 22 * s)
          for (let ly = y + 18 * s; ly < ground - 30 * s; ly += 26 * s)
            if (next() < .3) svg += `<rect x="${lx}" y="${ly}" width="${10 * s}" height="${13 * s}" fill="${next() < .25 ? '#ff5a3c' : '#ffb45e'}"/>`;
      x += w;
    }
  }
  svg += `<rect y="${ground}" width="${width}" height="${height - ground}" fill="#241820"/>
  <rect y="${ground}" width="${width}" height="${24 * s}" fill="#3a2a35"/><path d="M0 ${ground}H${width}" stroke="${LINE}" stroke-width="${line}"/>`;
  for (let x = 60 * s; x < width; x += 260 * s)
    svg += `<rect x="${x}" y="${ground + (height - ground) * .72}" width="${150 * s}" height="${14 * s}" rx="${7 * s}" fill="#5d5138"/>`;
  return svg + shade + '</svg>';
}

// x and y are the middle, size is the width of the body in pixels
function enemy(name, x, y, size, turn = 0) {
  const [, width, height] = fs.readFileSync(path.join(root, 'Tools/Art/Enemies', name + '.svg'), 'utf8').match(/width="(\d+)" height="(\d+)"/).map(Number);
  const scale = size / 122;
  return `<div style="position:absolute;left:${x - size * .55}px;top:${y + size * .46}px;width:${size * 1.1}px;height:${size * .18}px;border-radius:50%;background:${LINE};opacity:.5"></div>
  <img src="${art('Enemies/' + name)}" style="position:absolute;left:${x - width * scale / 2}px;top:${y - height * scale / 2}px;width:${width * scale}px;transform:rotate(${turn}deg)">`;
}

// The parts of the player are gray and get their color here, the way AvatarLayers.cs does it
function layer(name, x, y, size, color) {
  const file = art('Avatar/' + name);
  return `<div style="position:absolute;left:${x - size / 2}px;top:${y - size / 2}px;width:${size}px;height:${size}px;isolation:isolate;-webkit-mask:url(${file}) 0/100%">
  <img src="${file}" style="position:absolute;width:100%">${color ? `<div style="position:absolute;inset:0;background:${color};mix-blend-mode:multiply"></div>` : ''}</div>`;
}

// The player with both weapons, size is the width of the ball. The places are those of the main menu.
function player(x, y, size) {
  const s = size / 327, square = 658.8 * s;
  return `<div style="position:absolute;left:${x - 200 * s}px;top:${y + 132 * s}px;width:${400 * s}px;height:${66 * s}px;border-radius:50%;background:${LINE};opacity:.55"></div>`
    + layer('Ring', x, y, square) + layer('Body', x, y, square, BLUE)
    + ['Shade', 'Gloss', 'EyesFocused', 'MouthGrin'].map(name => layer(name, x, y, square)).join('')
    + `<img src="${art('Hud/MainMenuGuns')}" style="position:absolute;left:${x - 440 * s}px;top:${y - 170 * s}px;width:${960 * s}px">`
    + layer('Hand', x - 146 * s, y + 20 * s, 90 * s, BLUE) + layer('Hand', x + 147.5 * s, y + 23.5 * s, 90 * s, BLUE);
}

const logo = (x, y, width) => `<img src="${art('Hud/Logo')}" style="position:absolute;left:${x}px;top:${y}px;width:${width}px;filter:drop-shadow(0 ${width / 90}px ${width / 60}px rgba(0,0,0,.6))">`;

// The same picture for the library and the store, Steam asks for it in both places
const header = { width: 920, height: 430, body: () =>
  world({ width: 920, height: 430, bossX: 690, bossY: 128, s: .52, ground: 305, seed: 5,
    shade: '<defs><linearGradient id="side"><stop offset="0" stop-opacity=".6"/><stop offset=".6" stop-opacity="0"/></linearGradient></defs><rect width="920" height="430" fill="url(#side)"/>' })
  + enemy('DupeSquare', 812, 262, 58, 5) + enemy('FastSquare', 566, 264, 58, -7)
  + enemy('ZombSquare', 868, 366, 104, 8) + enemy('FastSquare', 532, 378, 88, -8)
  + player(690, 310, 158) + logo(4, 84, 560) };

const pictures = {
  // Text: only the name of the game
  LibraryCapsule: { width: 600, height: 900, body: () =>
    world({ width: 600, height: 900, bossX: 300, bossY: 215, s: .76, ground: 520, seed: 11,
      shade: '<defs><linearGradient id="low" x2="0" y2="1"><stop offset="0" stop-opacity="0"/><stop offset="1" stop-opacity=".75"/></linearGradient></defs><rect y="560" width="600" height="340" fill="url(#low)"/>' })
    + enemy('FastSquare', 118, 398, 84, -8) + enemy('DupeSquare', 482, 396, 84, 6) + enemy('BlastSquare', 300, 348, 74, 3)
    + enemy('ZombSquare', 60, 560, 158, -9) + enemy('ZombSquare', 545, 566, 158, 8)
    + player(300, 500, 212) + logo(-44, 600, 690) },
  LibraryHeader: header,
  // No words at all: Steam puts LibraryLogo.png on top of it. Small windows cut off the sides, so what counts is in the middle
  LibraryHero: { width: 3840, height: 1240, body: () =>
    world({ width: 3840, height: 1240, bossX: 1920, bossY: 390, s: 1.15, ground: 860, seed: 23 })
    + enemy('FastSquare', 1290, 800, 120, -8) + enemy('ZombSquare', 1440, 790, 112, 5) + enemy('DupeSquare', 2420, 792, 120, 6)
    + enemy('ZombSquare', 2580, 800, 112, -5) + enemy('BlastSquare', 2790, 815, 130, 6) + enemy('FastSquare', 3010, 800, 112, 4)
    + enemy('ZombSquare', 1050, 805, 118, -6) + enemy('DupeSquare', 780, 800, 112, 7) + enemy('ZombSquare', 3500, 806, 118, -4) + enemy('FastSquare', 480, 806, 112, -5)
    + enemy('ZombSquare', 1270, 1010, 235, -9) + enemy('ZombSquare', 2600, 1010, 235, 8) + enemy('BlastSquare', 2930, 1040, 205, -6)
    + enemy('FastSquare', 930, 1050, 205, 7) + enemy('ShieldedSquare', 3290, 1030, 210, 5) + enemy('SmallSquare', 3301, 880, 105, 5) + enemy('ZombSquare', 560, 1060, 220, -7)
    + enemy('FastSquare', 3650, 1050, 205, -8) + enemy('DupeSquare', 190, 1040, 205, 8)
    + player(1920, 900, 400) },
  StoreHeader: header,
  // Shown as small as 120 x 45 in lists: the name fills it, and only the player is next to it
  StoreSmall: { width: 462, height: 174, body: () =>
    world({ width: 462, height: 174, bossX: 392, bossY: 44, s: .24, ground: 126, seed: 5,
      shade: '<defs><linearGradient id="side"><stop offset="0" stop-opacity=".6"/><stop offset=".65" stop-opacity="0"/></linearGradient></defs><rect width="462" height="174" fill="url(#side)"/>' })
    + player(393, 118, 82) + logo(-30, 3, 384) },
  StoreMain: { width: 1232, height: 706, body: () =>
    world({ width: 1232, height: 706, bossX: 880, bossY: 215, s: .78, ground: 480, seed: 5,
      shade: '<defs><linearGradient id="side"><stop offset="0" stop-opacity=".6"/><stop offset=".65" stop-opacity="0"/></linearGradient></defs><rect width="1232" height="706" fill="url(#side)"/>' })
    + enemy('DupeSquare', 1088, 425, 88, 5) + enemy('FastSquare', 706, 428, 84, -7)
    + enemy('ZombSquare', 1158, 598, 160, 8) + enemy('FastSquare', 640, 620, 130, -8) + enemy('BlastSquare', 440, 630, 112, 5) + enemy('ZombSquare', 235, 628, 122, -7)
    + player(876, 505, 240) + logo(-32, 130, 740) },
  StoreVertical: { width: 748, height: 896, body: () =>
    world({ width: 748, height: 896, bossX: 374, bossY: 205, s: .82, ground: 510, seed: 11,
      shade: '<defs><linearGradient id="low" x2="0" y2="1"><stop offset="0" stop-opacity="0"/><stop offset="1" stop-opacity=".75"/></linearGradient></defs><rect y="540" width="748" height="356" fill="url(#low)"/>' })
    + enemy('FastSquare', 160, 388, 92, -8) + enemy('DupeSquare', 590, 386, 92, 6) + enemy('BlastSquare', 374, 338, 78, 3)
    + enemy('ZombSquare', 88, 535, 170, -9) + enemy('ZombSquare', 662, 540, 170, 8)
    + player(374, 480, 214) + logo(-16, 548, 784) },
  // For itch.io, which shows it at half this size in its lists: few enemies and a big name
  '../Itch/Cover': { width: 630, height: 500, body: () =>
    world({ width: 630, height: 500, bossX: 315, bossY: 100, s: .56, ground: 292, seed: 11,
      shade: '<defs><linearGradient id="low" x2="0" y2="1"><stop offset="0" stop-opacity="0"/><stop offset="1" stop-opacity=".75"/></linearGradient></defs><rect y="300" width="630" height="200" fill="url(#low)"/>' })
    + enemy('FastSquare', 92, 158, 70, -8) + enemy('DupeSquare', 546, 156, 70, 6)
    + enemy('ZombSquare', 62, 285, 126, -9) + enemy('ZombSquare', 568, 288, 126, 8)
    + player(315, 206, 150) + logo(35, 252, 560) },
  // The last picture of the trailer. trailer.py puts the logo on the left half
  TrailerEnd: { width: 1920, height: 1080, body: () =>
    world({ width: 1920, height: 1080, bossX: 1400, bossY: 330, s: 1.05, ground: 730, seed: 5,
      shade: '<defs><linearGradient id="side"><stop offset="0" stop-opacity=".6"/><stop offset=".6" stop-opacity="0"/></linearGradient></defs><rect width="1920" height="1080" fill="url(#side)"/>' })
    + enemy('DupeSquare', 1690, 650, 120, 5) + enemy('FastSquare', 1130, 655, 120, -7)
    + enemy('ZombSquare', 1790, 900, 225, 8) + enemy('FastSquare', 1020, 930, 190, -8) + enemy('ZombSquare', 640, 950, 180, 6)
    + player(1400, 770, 340) },
  // The same for the upright trailer. The logo goes above, and apps cover the lowest part with their own buttons
  TrailerEndVertical: { width: 1080, height: 1920, body: () =>
    world({ width: 1080, height: 1920, bossX: 540, bossY: 900, s: 1.3, ground: 1290, seed: 11,
      shade: '<defs><linearGradient id="high" x2="0" y2="1"><stop offset="0" stop-opacity=".6"/><stop offset=".45" stop-opacity="0"/></linearGradient></defs><rect width="1080" height="1920" fill="url(#high)"/>' })
    + enemy('FastSquare', 200, 1190, 140, -8) + enemy('DupeSquare', 880, 1190, 140, 6)
    + enemy('ZombSquare', 140, 1450, 260, -9) + enemy('ZombSquare', 945, 1455, 260, 8) + enemy('BlastSquare', 540, 1700, 190, 4)
    + player(540, 1350, 360) },
  // The picture of the trailer before it plays. Nothing that counts is in the bottom right corner, YouTube puts the length there
  TrailerThumbnail: { width: 1920, height: 1080, body: () =>
    world({ width: 1920, height: 1080, bossX: 1385, bossY: 310, s: 1.15, ground: 720, seed: 5,
      shade: '<defs><linearGradient id="side"><stop offset="0" stop-opacity=".6"/><stop offset=".6" stop-opacity="0"/></linearGradient></defs><rect width="1920" height="1080" fill="url(#side)"/>' })
    + enemy('FastSquare', 1040, 560, 135, -7) + enemy('DupeSquare', 1790, 520, 135, 6)
    + enemy('ZombSquare', 1740, 930, 250, 8) + enemy('BlastSquare', 1020, 950, 185, -6)
    + player(1385, 765, 370) + logo(-30, 130, 1080)
    + `<div style="position:absolute;left:95px;top:735px;padding:24px 36px 30px;transform:rotate(-3deg);background:#ffd23f;border:12px solid ${LINE};border-radius:16px;font:44px Daydream;color:${LINE};white-space:nowrap">GAMEPLAY TRAILER</div>` },
  // Lies over the hero in the library, so nothing is behind it
  LibraryLogo: { width: 1280, height: 560, clear: true, body: () => `<img src="${art('Hud/Logo')}" style="position:absolute;left:0;top:0;width:1280px">` },
};

(async () => {
  fs.mkdirSync(target, { recursive: true });
  // Chromium gives a page from a file the right to color the pictures of other files only with this option
  const browser = await chromium.launch({ args: ['--allow-file-access-from-files'] });
  const page = await browser.newPage({ deviceScaleFactor: 1 });
  const folder = fs.mkdtempSync(path.join(os.tmpdir(), 'steam-'));
  const file = path.join(folder, 'page.html');
  for (const [name, { width, height, clear, body }] of Object.entries(pictures)) {
    fs.writeFileSync(file, `<style>@font-face{font-family:Daydream;src:url(${font})}body{margin:0;overflow:hidden}</style><div style="position:relative;width:${width}px;height:${height}px;overflow:hidden">${body()}</div>`);
    await page.setViewportSize({ width, height });
    await page.goto(pathToFileURL(file).href);
    await page.evaluate(() => document.fonts.ready);
    fs.mkdirSync(path.dirname(path.join(target, name)), { recursive: true });
    await page.screenshot({ path: path.join(target, name + '.png'), omitBackground: !!clear });
  }
  fs.rmSync(folder, { recursive: true });
  await browser.close();
})();
