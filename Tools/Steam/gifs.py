#!/usr/bin/env python3
"""Cuts the moving pictures for the store description: python3 Tools/Steam/gifs.py <folder with the recordings>

Needs ffmpeg. The folder is the one trailer.py takes. The pictures go to Marketing/Steam/Description.
Steam wants each below 5 MB, all together below 15 MB. No text of the HUD is in them, so they fit every language.
"""
import os
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor

TARGET = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Marketing/Steam/Description')
WIDTH = 616         # As wide as the description on the store page
FPS = 12.5          # The time of a picture in a GIF is in whole hundredths of a second
GAMMA = 1.3         # The recordings are dark, and these are small
LIMIT, LIMIT_ALL = 5_000_000, 15_000_000


def cut(name, start, length, zoom=1.5, x=.5, y=.505):
    """A piece of a recording. x and y are the middle of what is shown, the standard leaves out the HUD."""
    size = 1 / zoom
    return dict(name=name, start=start, length=length, area=(x - size / 2, y - size / 2, size, size))


def look(start, length=.72, area=(.215, .175, .735, .53)):
    """The things to wear and the player in the customize menu, without its words."""
    return dict(name='038', start=start, length=length, area=area)


GIFS = {
    '1-TwoBlasters': [cut('044', 51.3, 4.2)],
    '2-Story': [cut('043', 56.3, 1.2), cut('044', 41.6, 1.2, x=.55), cut('045', 38.0, 1.2, x=.6),
                cut('046', 26.0, 1.2, x=.38), cut('047', 38.4, 1.2)],
    '3-Endless': [cut('041', 55.2, 2.6, 1.6, y=.51), cut('041', 68.5, 2, 1.6, y=.51)],
    '4-UseTheRoom': [cut('041', 47.3, 2.2, 2.8, .82, .685), cut('045', 19.8, 2.2, 1.85, .44, .45)],
    '5-Customize': [look(10, area=(.215, .226, .69, .4976))] + [look(s) for s in (18.45, 19.4, 32.75, 34.1, 37.4, 40.4, 42.1)],
}


def make(footage, name, cuts):
    inputs, parts = [], []
    x, y, w, h = cuts[0]['area']
    height = round(WIDTH * (h * 1080) / (w * 1920) / 2) * 2
    for i, c in enumerate(cuts):
        inputs += ['-ss', str(c['start']), '-t', str(c['length']), '-i', os.path.join(footage, c['name'] + '.mp4')]
        x, y, w, h = c['area']
        gamma = GAMMA if c['name'] != '038' else 1
        parts.append(f"[{i}:v]fps={FPS},crop=iw*{w}:ih*{h}:iw*{x}:ih*{y},scale={WIDTH}:{height}:flags=lanczos,setsar=1,eq=gamma={gamma}[p{i}]")
    joined = ''.join(f'[p{i}]' for i in range(len(cuts))) + f'concat=n={len(cuts)}[all]'
    # The pattern of the bayer dither stands still, so what does not move costs nothing
    colors = '[all]split[a][b];[a]palettegen=max_colors=128[c];[b][c]paletteuse=dither=bayer:bayer_scale=4:diff_mode=rectangle'
    target = os.path.join(TARGET, name + '.gif')
    subprocess.run(['ffmpeg', '-v', 'error', '-y', *inputs, '-filter_complex', ';'.join([*parts, joined, colors]), '-loop', '0', target], check=True)
    return target, os.path.getsize(target)


if __name__ == '__main__':
    os.makedirs(TARGET, exist_ok=True)
    with ThreadPoolExecutor(3) as pool:
        made = list(pool.map(lambda item: make(sys.argv[1], *item), GIFS.items()))
    for path, size in made:
        print(f'{os.path.basename(path)}: {size / 1e6:.2f} MB' + (' TOO BIG' if size > LIMIT else ''))
    total = sum(size for _, size in made)
    print(f'All: {total / 1e6:.2f} MB' + (' TOO BIG' if total > LIMIT_ALL else ''))
