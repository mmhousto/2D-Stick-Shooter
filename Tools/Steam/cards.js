// Draws the text cards of the trailer: node Tools/Steam/cards.js <folder> "TEN|STORY LEVELS" ...
// One picture for the text of each card (0.png, 1.png, ...) and one background for all of them. trailer.py runs this.
const fs = require('fs');
const path = require('path');
const { pathToFileURL } = require('url');
const { chromium } = require('playwright');

(async () => {
  const [folder, ...cards] = process.argv.slice(2);
  const font = pathToFileURL(path.join(__dirname, '../../Assets/Fonts/Daydream.ttf')).href;
  const browser = await chromium.launch({ args: ['--allow-file-access-from-files'] });
  const page = await browser.newPage({ viewport: { width: 1920, height: 1080 } });
  const file = path.join(folder, 'card.html');
  const shot = async (html, name) => {
    fs.writeFileSync(file, `<style>@font-face{font-family:Daydream;src:url(${font})}body{margin:0;overflow:hidden}</style>${html}`);
    await page.goto(pathToFileURL(file).href);
    await page.evaluate(() => document.fonts.ready);
    // A long line gets smaller, there is room for its outline on both sides
    await page.evaluate(() => document.querySelectorAll('.line').forEach(line => {
      const size = parseFloat(getComputedStyle(line).fontSize), fit = Math.min(1, 1640 / line.offsetWidth);
      line.style.fontSize = size * fit + 'px';
    }));
    await page.screenshot({ path: path.join(folder, name), omitBackground: true });
  };
  let rays = '';
  for (let i = 0; i < 24; i++) {
    const a = (i * 15 + 4) * Math.PI / 180, b = a + Math.PI / 24, r = 1300;
    rays += `<path d="M960 540L${960 + Math.cos(a) * r} ${540 + Math.sin(a) * r} ${960 + Math.cos(b) * r} ${540 + Math.sin(b) * r}Z"/>`;
  }
  await shot(`<svg width="1920" height="1080" style="display:block"><defs><radialGradient id="g" gradientUnits="userSpaceOnUse" cx="960" cy="540" r="1100"><stop offset="0" stop-color="#d8452a"/><stop offset="1" stop-color="#4a0f1c"/></radialGradient>
    <pattern id="d" width="24" height="24" patternUnits="userSpaceOnUse"><circle cx="6" cy="6" r="4"/><circle cx="18" cy="18" r="4"/></pattern></defs>
    <rect width="1920" height="1080" fill="#3a0d18"/><g fill="url(#g)">${rays}</g><rect width="1920" height="1080" fill="url(#d)" opacity=".25"/></svg>`, 'background.png');
  for (const [i, card] of cards.entries()) {
    const [small, big] = card.split('|');
    // The outline is drawn behind the letters, or it would eat into them
    const line = (text, size, color) => `<div class="line" style="font-size:${size}px;color:${color};-webkit-text-stroke:.22em #0e1218;paint-order:stroke fill">${text}</div>`;
    await shot(`<div style="width:1920px;height:1080px;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:40px;font-family:Daydream;white-space:nowrap;transform:rotate(-3deg)">${line(small, 84, '#ffd23f')}${line(big, 132, '#f3ecd8')}</div>`, i + '.png');
  }
  await browser.close();
})();
