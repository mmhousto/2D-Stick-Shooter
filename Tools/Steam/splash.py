#!/usr/bin/env python3
"""Makes the company logo for the splash screen glow like neon: python3 Tools/Steam/splash.py

Needs Pillow and numpy. Unity shows it after its own logo, see Project Settings, Player, Splash Image.
"""
import os

import numpy as np
from PIL import Image, ImageFilter

FOLDER = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/Sprites/SplashScreen')
WIDTH, ROOM = 2048, 130     # Room for the light around the lines

logo = Image.open(os.path.join(FOLDER, 'Twitter Banner PNG.png')).convert('RGBA')
logo = logo.crop(logo.getchannel('A').getbbox())
inner = WIDTH - 2 * ROOM
# Colors times their alpha, or the see-through pixels darken the edges
pixels = np.asarray(logo, dtype=np.float32) / 255
lines = Image.fromarray((pixels[..., :3] * pixels[..., 3:] * 255).astype(np.uint8)).resize((inner, round(logo.height * inner / logo.width)), Image.LANCZOS)
canvas = Image.new('RGB', (WIDTH, lines.height + 2 * ROOM))
canvas.paste(lines, (ROOM, ROOM))

light = np.asarray(canvas, dtype=np.float32) / 255
for radius, strength in ((6, .55), (18, .55), (48, .6)):
    light = light + strength * np.asarray(canvas.filter(ImageFilter.GaussianBlur(radius)), dtype=np.float32) / 255
# The middle of a neon tube is almost white
core = np.asarray(canvas.filter(ImageFilter.MinFilter(3)), dtype=np.float32).max(axis=2, keepdims=True) / 255
light = np.clip(light + .3 * core, 0, 1)
alpha = light.max(axis=2, keepdims=True)
color = np.where(alpha > 0, light / np.maximum(alpha, 1e-4), 0)
Image.fromarray((np.concatenate([color, alpha], axis=2) * 255).round().astype(np.uint8), 'RGBA').save(os.path.join(FOLDER, 'SplashLogo.png'), optimize=True)
