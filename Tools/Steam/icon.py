#!/usr/bin/env python3
"""Draws the icon of the game: python3 Tools/Steam/icon.py

Needs Node, Playwright and Pillow. It is the ZombSquare with a larger face, because an icon is small.
The smallest sizes have a drawing of their own, without the things that would only be dirt there.
"""
import io
import os
import subprocess

from PIL import Image

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../..')
STEAM = os.path.join(ROOT, 'Marketing/Steam')
LINE = '#0e1218'

EYES = ('<path d="M19 27Q13 45 27 53L56 60 26 24Z"/><path d="M109 24L72 60 101 53Q115 44 111 27Z"/>',
        '<circle cx="35" cy="49" r="{0}"/><circle cx="93" cy="49" r="{0}"/>')
MOUTH = 'M15 74Q38 85 64 84T113 72Q106 100 84 109 58 116 38 103 21 92 15 74Z'


def face(small):
    """The square with its face, 128 wide, up to the edge."""
    outline, line = (8, 4) if small else (6, 5)
    svg = f'<rect width="128" height="128" fill="{LINE}"/><rect x="{outline}" y="{outline}" width="{128 - 2 * outline}" height="{128 - 2 * outline}" fill="#d0261c"/>'
    if not small:
        svg += '''<path d="M12 62V12H70" fill="none" stroke="#f2594a" stroke-width="6"/><path d="M116 60V116H64" fill="none" stroke="#8e1411" stroke-width="7"/>
        <path d="M70 15l18 9M75 13l-4 9M82 16l-4 9M89 20l-4 9" fill="none" stroke="#0e1218" stroke-width="3.5" stroke-linecap="round"/>'''
    svg += f'<g fill="#ffd23f" stroke="{LINE}" stroke-width="{line}" stroke-linejoin="round">{EYES[0]}</g><g fill="{LINE}">{EYES[1].format(6 if small else 5.5)}</g>'
    svg += f'<path d="{MOUTH}" fill="#220606"/>'
    if small:
        teeth = ['M26 78l11 16 12-13Z', 'M52 83l12 15 12-15Z', 'M80 81l13 13 10-18Z']
    else:
        svg += '<path d="M43 103Q55 91 65 99 76 90 87 102 66 116 43 103Z" fill="#c14a4a"/>'
        teeth = ['M25 78l8 15 9-10Z', 'M43 82l8 15 9-14Z', 'M61 84l8 14 9-15Z', 'M79 83l8 14 9-17Z', 'M97 79l5 12 8-17Z']
    svg += ''.join(f'<path d="{t}" fill="#f3ecd8" stroke="{LINE}" stroke-width="{0 if small else 3}" stroke-linejoin="round"/>' for t in teeth)
    return svg + f'<path d="{MOUTH}" fill="none" stroke="{LINE}" stroke-width="{line + 1}" stroke-linejoin="round"/>'


def render(kind, size):
    """'full' reaches the edge. 'sticker' has the light border of the logo and is transparent around it. 'small' is the simple one."""
    if kind == 'full':
        inside = face(False)
    elif kind == 'small':
        inside = face(True)
    else:
        inside = ('<defs><clipPath id="c"><rect width="128" height="128" rx="7"/></clipPath></defs><rect width="128" height="128" rx="18" fill="#f3ecd8"/>'
                  f'<g transform="translate(7.5 7.5) scale(.8828)" clip-path="url(#c)">{face(False)}</g>')
    svg = f'<style>*{{margin:0}}</style><svg xmlns="http://www.w3.org/2000/svg" width="{size}" height="{size}" viewBox="0 0 128 128" style="display:block">{inside}</svg>'
    script = '''const { chromium } = require('playwright');
    (async () => { const b = await chromium.launch(); const p = await b.newPage({ viewport: { width: %d, height: %d } });
    await p.setContent(require('fs').readFileSync(0, 'utf8')); process.stdout.write(await p.screenshot({ omitBackground: true })); await b.close(); })()''' % (size, size)
    return Image.open(io.BytesIO(subprocess.run(['node', '-e', script], input=svg.encode(), capture_output=True, check=True).stdout)).convert('RGBA')


if __name__ == '__main__':
    render('full', 184).convert('RGB').save(os.path.join(STEAM, 'AppIcon.jpg'), quality=95, subsampling=0)
    large = render('sticker', 1024)
    large.resize((512, 512), Image.LANCZOS).save(os.path.join(STEAM, 'ShortcutIcon.png'))
    large.save(os.path.join(STEAM, 'MacIcon.icns'))
    sizes = [large.resize((s, s), Image.LANCZOS) for s in (256, 128, 64, 48)] + [render('small', s) for s in (32, 24, 16)]
    sizes[0].save(os.path.join(STEAM, 'ShortcutIcon.ico'), sizes=[i.size for i in sizes], append_images=sizes[1:])
    os.makedirs(os.path.join(ROOT, 'Assets/Sprites/Icon'), exist_ok=True)
    large.save(os.path.join(ROOT, 'Assets/Sprites/Icon/AppIcon.png'))
