#!/usr/bin/env python3
"""Cuts the gameplay trailer: python3 Tools/Steam/trailer.py <folder with the recordings> <output.mp4>

Needs ffmpeg, Node and Playwright. The folder holds 038.mp4 to 047.mp4 (the recordings Movie_038 to Movie_047).
Every length is in beats of the music, so every cut is on the beat. To add a part (coop, a boss), add its
recording to the folder and its lines to CUTS.
"""
import os
import subprocess
import sys
import tempfile
from concurrent.futures import ThreadPoolExecutor

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../..')
MUSIC = os.path.join(ROOT, 'Assets/Audio/Music/robot-laser-carnage-113855.mp3')
BEAT = 60 / 140   # robot-laser-carnage has 140 beats a minute
FPS = 60
# The recordings are quiet. They are dark, too: this is a little brighter than the game, a video on a store page is small
GAIN = 21
GAMMA = 1.22


def clip(name, start, beats, x=None):
    """A piece of a recording, the whole screen. With x (0 to 1) only the middle around it, closer and without the HUD."""
    return dict(name=name, start=start, beats=beats, zoom=1 if x is None else 1.46, x=x or .5, y=.5 if x is None else .509)


def right(name, start, beats):
    """The top right of the screen, for a moment with a hint: the hint and the objective stay outside."""
    return dict(name=name, start=start, beats=beats, zoom=1.53, x=1, y=.36)


def card(text, beats=4):
    return dict(card=text, beats=beats)


CUTS = [
    # It starts with an explosion: most people decide in the first seconds
    clip('047', 16.25, 4),
    clip('044', 38.0, 4),
    clip('045', 19.15, 4),
    clip('041', 55.4, 4),
    card('ONE IN EACH HAND|TWO BLASTERS'),
    clip('041', 57.2, 4, .38),
    clip('044', 51.6, 4),
    clip('045', 37.95, 4, .6),
    right('046', 11.9, 4),
    card('FIGHT THROUGH|TEN STORY LEVELS'),
    clip('043', 19.3, 4),
    clip('043', 56.3, 4, .47),
    clip('044', 41.6, 4, .55),
    right('045', 34.6, 4),
    clip('046', 25.9, 4, .36),
    clip('046', 31.0, 4),
    clip('047', 38.3, 4),
    clip('047', 49.2, 4, .5),
    # Coop goes here once there is a recording of it:
    # card('BRING YOUR FRIENDS|ONLINE COOP'),
    card('SURVIVE THE|ENDLESS LOCKDOWN'),
    clip('041', 2.8, 4),
    clip('041', 47.6, 6),
    clip('041', 68.2, 6, .5),
    card('MAKE IT YOURS|DRESS UP'),
    clip('038', 10.0, 1), clip('038', 18.45, 1), clip('038', 19.4, 1), clip('038', 32.75, 1),
    clip('038', 34.1, 1), clip('038', 37.4, 1), clip('038', 40.4, 1), clip('038', 42.1, 1),
    clip('047', 51.9, 2, .5), clip('044', 45.9, 2, .55), clip('041', 65.4, 2, .42),
    clip('047', 41.0, 2), clip('046', 14.6, 2, .55), clip('044', 65.4, 2, .55),
    right('045', 32.9, 2), clip('045', 20.6, 2),
    dict(logo=True, beats=12),
]


def run(*arguments):
    subprocess.run(['ffmpeg', '-v', 'error', '-y', *map(str, arguments)], check=True)


def main(footage, output):
    with tempfile.TemporaryDirectory() as folder:
        cards = [cut['card'] for cut in CUTS if 'card' in cut]
        subprocess.run(['node', os.path.join(ROOT, 'Tools/Steam/cards.js'), folder, *cards], check=True)
        jobs, beats = [], 0
        for i, cut in enumerate(CUTS):
            # Counted from the start, so that rounding to whole pictures never adds up
            first, last = round(beats * BEAT * FPS), round((beats + cut['beats']) * BEAT * FPS)
            beats += cut['beats']
            jobs.append((i, cut, last - first))

        # The text comes in big and lands
        pop = "scale=w='trunc({0}*(1+0.6*pow(max(0,1-n/8),2))/2)*2':h=-2:eval=frame"

        def part(job):
            i, cut, frames = job
            length = frames / FPS
            target = os.path.join(folder, f'part{i:02}.mkv')
            silence = ['-f', 'lavfi', '-i', 'anullsrc=r=48000:cl=stereo']
            if 'name' in cut:
                w, h = 1920 / cut['zoom'], 1080 / cut['zoom']
                x, y = min(max(cut['x'] * 1920 - w / 2, 0), 1920 - w), min(max(cut['y'] * 1080 - h / 2, 0), 1080 - h)
                inputs = ['-ss', cut['start'], '-t', length + .5, '-i', os.path.join(footage, cut['name'] + '.mp4')]
                # The menus and the comic are bright enough
                gamma = 1 if cut['name'] == '038' or (cut['name'] == '043' and cut['start'] < 22) else GAMMA
                graph = (f'[0:v]fps={FPS},crop={w:.0f}:{h:.0f}:{x:.0f}:{y:.0f},scale=1920:1080:flags=lanczos,eq=gamma={gamma},setsar=1[v];'
                         f'[0:a]volume={GAIN}dB,aresample=48000,aformat=channel_layouts=stereo,afade=t=in:d=0.01,afade=t=out:st={length - .03}:d=0.03,apad[a]')
            elif 'card' in cut:
                number = cards.index(cut['card'])
                inputs = ['-loop', 1, '-framerate', FPS, '-i', f'{folder}/background.png', '-loop', 1, '-framerate', FPS, '-i', f'{folder}/{number}.png', *silence]
                graph = f"[1:v]{pop.format(1920)}[t];[0:v][t]overlay=(W-w)/2:(H-h)/2,setsar=1[v];[2:a]anull[a]"
            else:
                store = os.path.join(ROOT, 'Marketing/Steam')
                inputs = ['-loop', 1, '-framerate', FPS, '-i', f'{store}/TrailerEnd.png', '-loop', 1, '-framerate', FPS, '-i', f'{store}/LibraryLogo.png', *silence]
                graph = (f"[1:v]{pop.format(1120)}[t];"
                         f"[0:v][t]overlay=560-w/2:470-h/2,fade=t=out:st={length - .8}:d=0.8,setsar=1[v];[2:a]anull[a]")
            run(*inputs, '-filter_complex', graph, '-map', '[v]', '-map', '[a]', '-frames:v', frames, '-t', length,
                '-r', FPS, '-c:v', 'libx264', '-preset', 'ultrafast', '-crf', 8, '-pix_fmt', 'yuv420p', '-c:a', 'pcm_s16le', target)
            return target

        with ThreadPoolExecutor(3) as pool:
            parts = list(pool.map(part, jobs))
        with open(f'{folder}/list.txt', 'w') as file:
            file.writelines(f"file '{name}'\n" for name in parts)
        total = round(beats * BEAT * FPS) / FPS
        # The first beat of the music is 0.02 seconds in
        run('-f', 'concat', '-safe', 0, '-i', f'{folder}/list.txt', '-ss', .02, '-i', MUSIC, '-filter_complex',
            f'[1:a]aresample=48000,atrim=0:{total},afade=t=out:st={total - 2.5}:d=2.5,volume=0.8[m];'
            '[0:a]alimiter=limit=0.7:level=false[g];[m][g]amix=inputs=2:normalize=0,loudnorm=I=-14:TP=-1.5:LRA=11,aresample=48000[a]',
            '-map', '0:v', '-map', '[a]', '-t', total, '-c:v', 'libx264', '-preset', 'medium', '-crf', 17, '-maxrate', '20M', '-bufsize', '40M',
            '-pix_fmt', 'yuv420p', '-c:a', 'aac', '-b:a', '256k', '-movflags', '+faststart', '-map_metadata', -1, output)
        print(f'{output}: {total:.1f} seconds, {len(CUTS)} cuts')


if __name__ == '__main__':
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    main(*sys.argv[1:])
