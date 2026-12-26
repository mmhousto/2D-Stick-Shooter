// Renders the drawings in Tools/Art/<level> to the sprites in Assets/Sprites/<level>, at their drawn size.
// Needs Node and Playwright. Run it from the project folder: node Tools/Art/render.js
const fs = require('fs');
const path = require('path');
const { chromium } = require('playwright');

(async () => {
  const browser = await chromium.launch();
  const page = await browser.newPage({ deviceScaleFactor: 1 });
  for (const level of fs.readdirSync(__dirname, { withFileTypes: true }).filter(entry => entry.isDirectory())) {
    const source = path.join(__dirname, level.name);
    // Effects are loaded by name while the game runs, see Smoke.cs
    const target = path.join(__dirname, level.name === 'Effects' ? '../../Assets/Resources' : '../../Assets/Sprites', level.name);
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
