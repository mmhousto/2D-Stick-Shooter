// Renders the drawings in Tools/Art/<level> to the sprites in Assets/Sprites/<level>, at their drawn size.
// Needs Node and Playwright. Run it from the project folder: node Tools/Art/render.js
// Only some folders: node Tools/Art/render.js Comics Lab
const fs = require('fs');
const path = require('path');
const { chromium } = require('playwright');

(async () => {
  const browser = await chromium.launch();
  // Comics fill the screen, they stay sharp on one that is larger than 1080p
  const pages = { 1: await browser.newPage({ deviceScaleFactor: 1 }), 1.5: await browser.newPage({ deviceScaleFactor: 1.5 }) };
  const wanted = process.argv.slice(2);
  for (const level of fs.readdirSync(__dirname, { withFileTypes: true }).filter(entry => entry.isDirectory())) {
    if (wanted.length > 0 && !wanted.includes(level.name)) continue;
    const page = pages[level.name === 'Comics' ? 1.5 : 1];
    const source = path.join(__dirname, level.name);
    // These are loaded by name while the game runs, see Smoke.cs, ComicPage.cs, MenuUI.cs and AvatarArt.cs
    const target = path.join(__dirname, ['Effects', 'Comics', 'Hud', 'Avatar'].includes(level.name) ? '../../Assets/Resources' : '../../Assets/Sprites', level.name);
    fs.mkdirSync(target, { recursive: true });
    for (const file of fs.readdirSync(source).filter(name => name.endsWith('.svg'))) {
      const svg = fs.readFileSync(path.join(source, file), 'utf8');
      const [, width, height] = svg.match(/width="(\d+)" height="(\d+)"/).map(Number);
      await page.setViewportSize({ width, height });
      await page.setContent(`<style>body{margin:0}svg{display:block}</style>${svg}`);
      await page.screenshot({ path: path.join(target, file.replace('.svg', '.png')), omitBackground: true });
    }
  }
  await browser.close();
})();
