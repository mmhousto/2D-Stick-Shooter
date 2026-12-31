// Draws the keys and buttons that stand in the game's texts, all on one picture, and writes the TextMesh Pro asset that says where
// each one is. The names have to be the ones in Assets/Scripts/Weapons/GlyphNames.cs, a test compares them.
// Needs Node and Playwright. Run it from the project folder: node Tools/Art/glyphs.js
const fs = require('fs');
const path = require('path');
const { chromium } = require('playwright');

const CELL = 100, SIZE = 96, SHEET = 1024;
// How large next to the letters: 1 is as high as the font. The middle is at half of the height of a capital letter.
const SCALE = 1.8, BEARING_Y = 0.75;
const INK = '#0e1218';
const FOLDER = path.join(__dirname, '../../Assets/TextMesh Pro');
const PICTURE = 'c1b7e60d5a8d4f0c9f3e2a7b4d6c8e01', ASSET = 'd2c8f71e6b9e401da04f3b8c5e7d9f12';

const text = (label, x, y, size, fill = INK) => `<text x="${x}" y="${y}" font-family="Inter,Arial,sans-serif" font-weight="800" font-size="${size}" text-anchor="middle" dominant-baseline="central" fill="${fill}">${label}</text>`;
const line = (d, color = INK, width = 9, fill = 'none') => `<path d="${d}" fill="${fill}" stroke="${color}" stroke-width="${width}" stroke-linejoin="round" stroke-linecap="round"/>`;

// A key with its lower edge in the shade
const key = (inside, width = SIZE) => ({ width, svg: `<rect x="5" y="5" width="${width - 10}" height="86" rx="14" fill="#8d99a5" stroke="${INK}" stroke-width="8"/>
  <rect x="12" y="10" width="${width - 24}" height="68" rx="10" fill="#f4f7fa"/>${inside}` });
const letter = label => key(text(label, 48, 46, 56));
const word = (label, width, size = 34) => key(text(label, width / 2, 46, size), width);
const arrow = d => key(line(d, INK, 10));

const mouse = part => ({ width: SIZE, svg: `<rect x="18" y="5" width="60" height="86" rx="30" fill="#f4f7fa" stroke="${INK}" stroke-width="8"/>
  ${part === 'left' ? `<path d="M22 42V35A26 26 0 0 1 48 9V42Z" fill="#ff4436"/>` : part === 'right' ? `<path d="M74 42V35A26 26 0 0 0 48 9V42Z" fill="#ff4436"/>` : ''}
  ${line('M20 44H76M48 8V44', INK, 6)}<rect x="41" y="17" width="14" height="24" rx="7" fill="${part === 'middle' ? '#ff4436' : '#f4f7fa'}" stroke="${INK}" stroke-width="5"/>` });

const disc = (inside, color = '#2b333c') => ({ width: SIZE, svg: `<circle cx="48" cy="48" r="42" fill="${color}" stroke="${INK}" stroke-width="8"/>
  <circle cx="48" cy="48" r="36" fill="none" stroke="#fff" stroke-opacity=".28" stroke-width="4"/>${inside}` });
const face = (label, color) => disc(text(label, 48, 49, 54, '#fff'), color);
const shoulder = label => ({ width: SIZE, svg: `<path d="M5 34Q5 17 24 17H72Q91 17 91 34V69Q91 79 81 79H15Q5 79 5 69Z" fill="#e8edf2" stroke="${INK}" stroke-width="8"/>${text(label, 48, 49, 38)}` });
const trigger = label => ({ width: SIZE, svg: `<path d="M12 40Q12 6 48 6Q84 6 84 40V80Q84 90 74 90H22Q12 90 12 80Z" fill="#e8edf2" stroke="${INK}" stroke-width="8"/>${text(label, 48, 53, 38)}` });
const stick = (label, pressed) => disc(`<circle cx="48" cy="48" r="27" fill="#e8edf2" stroke="${INK}" stroke-width="5"/>${text(label, 48, 49, pressed ? 28 : 34)}`
  + (pressed ? line('M36 4L48 14L60 4', '#ff4436', 7) : ''));
const plus = 'M35 7H61V35H89V61H61V89H35V61H7V35H35Z';
const dpad = d => ({ width: SIZE, svg: `<path d="${plus}" fill="#66727e" stroke="${INK}" stroke-width="8" stroke-linejoin="round"/><path d="${d}" fill="#ff4436" stroke="${INK}" stroke-width="4" stroke-linejoin="round"/>` });

const glyphs = {};
for (const c of 'ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789') glyphs['key-' + c.toLowerCase()] = letter(c);
Object.assign(glyphs, {
  'key-space': key(line('M46 42V58H150V42', INK, 9), 196),
  'key-shift': word('Shift', 146), 'key-ctrl': word('Ctrl', 120), 'key-alt': word('Alt', SIZE), 'key-tab': word('Tab', SIZE),
  'key-esc': word('Esc', SIZE), 'key-enter': word('Enter', 146), 'key-back': word('Back', 130), 'key-caps': word('Caps', 130),
  'key-up': arrow('M48 64V26M31 43L48 26L65 43'), 'key-down': arrow('M48 26V64M31 47L48 64L65 47'),
  'key-left': arrow('M68 45H28M45 28L28 45L45 62'), 'key-right': arrow('M28 45H68M51 28L68 45L51 62'),
  'mouse-left': mouse('left'), 'mouse-right': mouse('right'), 'mouse-middle': mouse('middle'),
  'xbox-a': face('A', '#3c9a3a'), 'xbox-b': face('B', '#d23a30'), 'xbox-x': face('X', '#2b6fc9'), 'xbox-y': face('Y', '#d99a12'),
  'xbox-lb': shoulder('LB'), 'xbox-rb': shoulder('RB'), 'xbox-lt': trigger('LT'), 'xbox-rt': trigger('RT'),
  'xbox-ls': stick('LS', true), 'xbox-rs': stick('RS', true),
  'xbox-view': disc(`<rect x="27" y="29" width="28" height="22" fill="#2b333c" stroke="#fff" stroke-width="6"/><rect x="41" y="43" width="28" height="22" fill="#2b333c" stroke="#fff" stroke-width="6"/>`),
  'xbox-menu': disc(line('M29 34H67M29 48H67M29 62H67', '#fff', 7)),
  'ps-cross': disc(line('M33 33L63 63M63 33L33 63', '#8fb6ff')), 'ps-circle': disc('<circle cx="48" cy="48" r="19" fill="none" stroke="#ff6b62" stroke-width="8"/>'),
  'ps-square': disc(line('M32 32H64V64H32Z', '#f39ad6', 8)), 'ps-triangle': disc(line('M48 27L68 61H28Z', '#4fd9a8', 8)),
  'ps-l1': shoulder('L1'), 'ps-r1': shoulder('R1'), 'ps-l2': trigger('L2'), 'ps-r2': trigger('R2'),
  'ps-l3': stick('L3', true), 'ps-r3': stick('R3', true),
  // The small buttons next to the touchpad: three lines like rays, and three lines on top of each other
  'ps-create': disc(`<rect x="35" y="44" width="26" height="36" rx="13" fill="#e8edf2"/>${line('M48 34V20M33 37L25 25M63 37L71 25', '#fff', 6)}`),
  'ps-options': disc(`<rect x="35" y="44" width="26" height="36" rx="13" fill="#e8edf2"/>${line('M32 18H64M32 26H64M32 34H64', '#fff', 5)}`),
  'stick-left': stick('L'), 'stick-right': stick('R'),
  'dpad-up': dpad('M48 14L60 32H36Z'), 'dpad-down': dpad('M48 82L60 64H36Z'), 'dpad-left': dpad('M14 48L32 36V60Z'), 'dpad-right': dpad('M82 48L64 36V60Z')
});

// As TextMesh Pro writes it into the asset
const hash = name => [...name].reduce((sum, c) => (((sum << 5) + sum) ^ c.charCodeAt(0)) | 0, 0);

(async () => {
  let x = 0, y = 0, drawing = '', characters = '', table = '';
  Object.entries(glyphs).forEach(([name, glyph], i) => {
    if (x + glyph.width > SHEET) { x = 0; y += CELL; }
    if (y + SIZE > SHEET) throw new Error('The sheet is full');
    drawing += `<g transform="translate(${x} ${y})">${glyph.svg}</g>\n`;
    characters += `  - m_ElementType: 2\n    m_Unicode: ${0xE000 + i}\n    m_GlyphIndex: ${i}\n    m_Scale: ${SCALE}\n    m_Name: ${name}\n    m_HashCode: ${hash(name)}\n`;
    table += `  - m_Index: ${i}\n    m_Metrics:\n      m_Width: ${glyph.width}\n      m_Height: ${SIZE}\n      m_HorizontalBearingX: 4\n      m_HorizontalBearingY: ${SIZE * BEARING_Y}\n      m_HorizontalAdvance: ${glyph.width + 8}\n`
      + `    m_GlyphRect:\n      m_X: ${x}\n      m_Y: ${SHEET - y - SIZE}\n      m_Width: ${glyph.width}\n      m_Height: ${SIZE}\n    m_Scale: 1\n    m_AtlasIndex: 0\n    sprite: {fileID: 0}\n`;
    x += glyph.width + 4;
  });

  const browser = await chromium.launch();
  const page = await browser.newPage({ viewport: { width: SHEET, height: SHEET }, deviceScaleFactor: 1 });
  await page.setContent(`<style>body{margin:0}svg{display:block}</style><svg width="${SHEET}" height="${SHEET}">${drawing}</svg>`);
  await page.screenshot({ path: path.join(FOLDER, 'Sprites/Buttons.png'), omitBackground: true });
  await browser.close();

  // The same as the asset that comes with TextMesh Pro, with other pictures
  const like = fs.readFileSync(path.join(FOLDER, 'Resources/Sprite Assets/EmojiOne.asset'), 'utf8').replace(/\r\n/g, '\n');
  const start = like.slice(0, like.indexOf('  m_SpriteCharacterTable:\n')).replaceAll('dffef66376be4fa480fb02b19edbe903', PICTURE)
    .replace('m_Name: EmojiOne', 'm_Name: Buttons').replace(/ {2}hashCode: .*/, `  hashCode: ${hash('Buttons')}`);
  fs.writeFileSync(path.join(FOLDER, 'Resources/Sprite Assets/Buttons.asset'),
    `${start}  m_SpriteCharacterTable:\n${characters}  m_SpriteGlyphTable:\n${table}  spriteInfoList: []\n  fallbackSpriteAssets: []\n`);

  const pictureMeta = fs.readFileSync(path.join(FOLDER, '../Resources/Hud/Check.png.meta'), 'utf8').replace(/guid: \w+/, `guid: ${PICTURE}`)
    .replace(/enableMipMap: \d/, 'enableMipMap: 1').replace(/spriteMode: \d/, 'spriteMode: 0').replace(/textureType: \d+/, 'textureType: 0');
  fs.writeFileSync(path.join(FOLDER, 'Sprites/Buttons.png.meta'), pictureMeta);
  fs.writeFileSync(path.join(FOLDER, 'Resources/Sprite Assets/Buttons.asset.meta'),
    `fileFormatVersion: 2\nguid: ${ASSET}\nNativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 11400000\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`);
  console.log(`${Object.keys(glyphs).length} buttons, hash check ${hash('1f60b') === 57188339 && hash('263a') === 1748406}`);
})();
