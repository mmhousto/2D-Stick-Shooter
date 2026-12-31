#!/usr/bin/env python3
"""Cuts the downloaded effects in Assets/Audio/SFX into what the game plays, in Assets/Resources/Sounds.

Trims silence, takes single sounds out of files with several, makes all equally loud, and makes loops without a click.
Needs ffmpeg and numpy. Run it from the project folder after changing a line below:

    python3 Tools/Audio/make_sounds.py
"""
import hashlib
import subprocess
import wave
from pathlib import Path

import numpy as np

SOURCE = Path("Assets/Audio/SFX")
TARGET = Path("Assets/Resources/Sounds")
# Prefabs and scenes point at these files, they are not found by name
ON_PREFABS = Path("Assets/Audio")
RATE = 44100
LOUDNESS = 0.15  # of the loudest tenth of a second, as an ear hears it
MOST = 0.3  # very low sounds would need more than there is room for


def cut(source, start, end, **options):
    return dict(source=source, start=start, end=end, **options)


# fade: seconds at the end. speed: faster and higher. drive: adds overtones, so small speakers play very low sounds too.
# heard: louder or quieter than the others. folder: where it goes.
# loop: seconds that are blended over the seam. pad: silence up to this length, for loops with a pause.
SOUNDS = {
    # Weapons and player
    "shot-shotblaster": cut("heavy-mounted", 5.575, 6.25, fade=0.35, drive=2),
    "shot-submachine": cut("zip-laser", 0.035, 0.26, fade=0.12),
    "shot-assault": cut("blaster-2", 0.03, 0.42, fade=0.25),
    "shot-sniper": cut("sniper-rifle", 0.03, 1.9, fade=0.9, drive=3),
    "overheat": cut("steam_burst-6822.", 0.02, 1.1, fade=0.4),
    # The last ticks
    "cooled": cut("recharge-sound", 4.48, 5.08, fade=0.03),
    "empty": cut("empty-gun", 0.03, 0.39, fade=0.05),
    "switch-weapon": cut("item-equip", 0.08, 0.62, fade=0.1),
    "jump": cut("light-woosh", 1.3, 1.8, fade=0.15, rise=0.05),
    "hurt": cut("male-hurt", 0.18, 0.55, fade=0.08),
    "wade-1": cut("wet-steps", 1.1, 1.5, fade=0.15),
    "wade-2": cut("wet-steps", 2.08, 2.48, fade=0.15),
    "wade-3": cut("wet-steps", 3.42, 3.8, fade=0.15),
    "wade-4": cut("wet-steps", 4.32, 4.7, fade=0.15),
    "land": cut("jumping-onto", 35.75, 36.3, fade=0.25),
    "step-1": cut("jumping-onto", 41.66, 41.86, fade=0.08),
    "step-2": cut("jumping-onto", 42.1, 42.3, fade=0.08),
    "step-3": cut("jumping-onto", 50.06, 50.26, fade=0.08),
    "step-4": cut("jumping-onto", 50.46, 50.66, fade=0.08),
    "step-metal-1": cut("metal-steps", 11.7, 11.9, fade=0.08),
    "step-metal-2": cut("metal-steps", 12.54, 12.74, fade=0.08),
    "step-metal-3": cut("metal-steps", 13.32, 13.52, fade=0.08),
    "step-metal-4": cut("metal-steps", 14.12, 14.32, fade=0.08),
    "step-metal-5": cut("metal-steps", 14.92, 15.12, fade=0.08),
    "step-metal-6": cut("metal-steps", 15.7, 15.9, fade=0.08),
    # The pulse before these two has a bell in it
    "slow-motion": cut("slow-motion", 9.43, 12.65, loop=0.02, drive=2),
    "down": cut("body-falling-to-ground", 2.26, 3.06, fade=0.25, rise=0.03, drive=2),
    "bullet-hit-glass": cut("080874_bullet-hit", 0.09, 1.4, fade=0.4, heard=0.08, folder=ON_PREFABS),
    # Things to use
    "button": cut("light-switch", 0.12, 0.4, fade=0.1),
    "lever": cut("metal-lever", 0.2, 0.68, fade=0.08),
    "pickup": cut("item-pickup", 0.04, 0.44, fade=0.05),
    "keycard": cut("coin-pickup", 0.07, 0.6, fade=0.15),
    "new-weapon": cut("powerup-84510", 0.03, 0.53, fade=0.06),
    "heal": cut("heal-up", 0.05, 0.6, fade=0.1),
    "door": cut("space-ship-door", 0.0, 1.15, fade=0.15),
    "alarm": cut("facility-alarm", 0.0, 2.978, loop=0.03),
    "beep": cut("short-beep", 0.06, 0.4, fade=0.1),
    "spark": cut("electricity-sound", 0.18, 1.2, fade=0.1),
    "paper": cut("rustling-paper", 0.2, 0.85, fade=0.1),
    "secret": cut("mystery-jingle", 0.0, 2.9, fade=0.3),
    "crate-breaks": cut("crate-break", 0.0, 0.75, fade=0.3),
    "glass": cut("glass-shatter", 0.06, 1.3, fade=0.4),
    "explosion": cut("medium-explosion", 0.09, 2.1, fade=0.5, heard=0.24, folder=ON_PREFABS),
    # One of the beeps, and short: at the end of the fuse there are 14 in a second
    "blast-beep": cut("bomb-countdown", 0.17, 0.235, fade=0.012, heard=0.65, folder=ON_PREFABS),
    # Enemies
    "growl-1": cut("zombie-growl-3", 0.05, 1.9, fade=0.5),
    "growl-2": cut("growling-zombie", 0.05, 2.6, fade=0.6),
    "growl-3": cut("zombie-attack", 5.35, 6.05, fade=0.15),
    "growl-4": cut("zombie-packclean", 3.72, 4.65, fade=0.12),
    "growl-5": cut("zombie-packclean", 7.32, 8.22, fade=0.12),
    "growl-6": cut("zombie-packclean", 9.32, 10.24, fade=0.12),
    "growl-7": cut("zombie-packclean", 16.04, 16.9, fade=0.12),
    "growl-8": cut("zombie-packclean", 24.62, 25.95, fade=0.15),
    "zombie-dies": cut("zombie-death", 0.0, 0.8, fade=0.15),
    "split": cut("slimy", 12.66, 13.55, fade=0.2),
    "armor-hit": cut("shield-guard", 0.03, 0.5, fade=0.25),
    "armor-breaks": cut("hard-metal", 0.14, 0.95, fade=0.3),
    "nest": cut("heartbeat", 0.0, 0.5, fade=0.1, drive=5, pad=1.25),
    "nest-dies": cut("slimy", 13.76, 15.0, fade=0.4, speed=0.8),
    "snore": cut("snoring", 14.4, 21.9, loop=0.25),
    "sleeper-wakes": cut("zombie-scream", 0.12, 2.6, fade=0.5),
    # Bosses
    "boss-wakes": cut("roar-deep", 1.8, 8.6, fade=1.6, speed=1.9, drive=8, rise=0.2),
    "boss-charge": cut("monster-growl", 0.05, 1.05, fade=0.15, drive=5),
    "boss-falls": cut("beast-deep", 0.12, 2.8, fade=0.7, drive=2),
    "boss-shot": cut("laser-14792", 0.94, 1.45, fade=0.15),
    "boss-leap": cut("whooshboom", 0.3, 0.95, fade=0.04, rise=0.1),
    "boss-lands": cut("whooshboom", 0.94, 2.4, fade=0.7, drive=2),
    "boss-beams-charge": cut("weapon-charging", 6.2, 8.2, fade=0.1, speed=2),
    # As long as the circles are there
    "boss-rain": cut("r_laser_p", 0.24, 1.28, fade=0.04, speed=0.87, drive=3),
    "boss-beams": cut("laser-beam", 1.0, 7.5, loop=0.4),
    "pillar": cut("big-stone-door", 0.0, 0.9, fade=0.25, drive=2),
    # Levels
    "train-horn": cut("train-horn", 0.1, 3.3, fade=0.6),
    # Full after three seconds, that is when the train comes
    "train-passing": cut("train-passing", 2.2, 9.2, fade=2.4),
    "turret-shot": cut("laser-gun", 0.05, 0.42, fade=0.12),
    "storm-siren": cut("siren-loop", 0.0, 11.93, loop=0.05),
    "storm": cut("howling-wind", 1.5, 23.0, loop=2.0),
    "steam": cut("steam-2", 0.3, 11.6, loop=0.8),
    "laser-grid": cut("power-buzz", 0.0, 9.84, loop=0.05),
    "power-down": cut("machine-powering", 0.0, 8.0, fade=1.0, speed=2.5),
    "plate": cut("metal-clang", 0.0, 0.417, fade=0.1, speed=0.7),
    "clang": cut("metal-clang", 0.0, 0.417, fade=0.1),
    "water": cut("water_lapping", 2.0, 26.0, loop=1.5),
    "zap": cut("electrical-shock", 0.02, 1.5, fade=0.2),
    "crane": cut("electric-motor", 0.4, 2.1, fade=0.3, rise=0.1),
    "container": cut("metal-impact-echo", 0.62, 2.9, fade=0.9),
    "wind": cut("wind-loop", 0.0, 4.8, loop=0.05),
    "spotted": cut("digital-siren", 0.0, 0.864, fade=0.05),
    "car-alarm": cut("car-alarm", 1.0, 11.0, loop=0.1),
    "fire": cut("fire-25697", 1.0, 19.5, loop=1.0, drive=2),
    "dumpster": cut("metal_clangs", 170.8, 172.0, fade=0.3),
    "stone-door": cut("tomb-door", 0.2, 2.6, fade=0.6),
    # Menus
    "menu-move": cut("select-menu", 0.03, 0.32, fade=0.08),
    "menu-choose": cut("select-menu", 0.03, 0.32, fade=0.08, speed=0.75),
    "results": cut("success-fanfare", 0.05, 3.88, fade=0.3),
    "game-over": cut("soft-cinematic-impact", 0.03, 5.2, fade=1.5, drive=2),
    "joined": cut("notification", 1.36, 2.5, fade=0.3),
    "upgrade": cut("beep-scale", 0.0, 1.58, fade=0.15),
    "upgrade-taken": cut("powerup-41954", 0.03, 0.53, fade=0.15),
    "objective": cut("effect_notify", 0.15, 1.2, fade=0.3),
}

META = """fileFormatVersion: 2
guid: {guid}
AudioImporter:
  externalObjects: {{}}
  serializedVersion: 8
  defaultSettings:
    serializedVersion: 2
    loadType: 0
    sampleRateSetting: 0
    sampleRateOverride: 44100
    compressionFormat: 1
    quality: 0.8
    conversionMode: 0
    preloadAudioData: 1
  platformSettingOverrides: {{}}
  forceToMono: 0
  normalize: 1
  loadInBackground: 0
  ambisonic: 0
  3D: 1
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"""


def load(name):
    found = [f for f in SOURCE.glob("*.mp3") if name in f.name]
    if len(found) != 1:
        raise SystemExit(f"{name}: {len(found)} files match, it has to be one")
    raw = subprocess.run(["ffmpeg", "-v", "error", "-i", found[0], "-ac", "1", "-ar", str(RATE), "-f", "f32le", "-"],
                         check=True, capture_output=True).stdout
    return np.frombuffer(raw, np.float32).astype(np.float64)


def loudest(x):
    window = min(len(x), RATE // 10)
    power = np.convolve(x * x, np.ones(window) / window, "valid")
    return np.sqrt(power.max())


def as_heard(x):
    """A-weighting: ears hardly notice low sounds"""
    f = np.fft.rfftfreq(len(x), 1 / RATE) ** 2
    weight = 1.2589 * 12194**2 * f**2 / ((f + 20.6**2) * np.sqrt((f + 107.7**2) * (f + 737.9**2)) * (f + 12194**2))
    return np.fft.irfft(np.fft.rfft(x) * weight, len(x))


def without_rumble(x):
    f = np.fft.rfftfreq(len(x), 1 / RATE)
    return np.fft.irfft(np.fft.rfft(x) * (f / 110) ** 4 / (1 + (f / 110) ** 4), len(x))


def make(name, s):
    x = load(s["source"])[int(s["start"] * RATE):int(s["end"] * RATE)]
    if "speed" in s:
        x = np.interp(np.arange(0, len(x) - 1, s["speed"]), np.arange(len(x)), x)
    x = x - x.mean()
    if "drive" in s:
        x = x / np.abs(x).max()
        x = without_rumble(np.tanh((x + 0.35 * x * x) * s["drive"]))
        x = without_rumble(np.tanh(x / np.abs(x).max() * s["drive"]))

    if "loop" in s:
        blend = int(s["loop"] * RATE)
        head, tail = x[:blend].copy(), x[-blend:].copy()
        x = x[:-blend]
        t = np.linspace(0, np.pi / 2, blend)
        x[:blend] = head * np.sin(t) + tail * np.cos(t)
    else:
        rise, fade = int(s.get("rise", 0.002) * RATE), int(s["fade"] * RATE)
        x[:rise] *= np.linspace(0, 1, rise)
        x[-fade:] *= np.linspace(1, 0, fade) ** 1.5

    if "heard" in s: x *= s["heard"] / loudest(as_heard(x))
    else: x *= min(LOUDNESS / loudest(as_heard(x)), MOST / loudest(x))
    # Short peaks are rounded off instead of cut off
    x = np.where(np.abs(x) > 0.7, np.sign(x) * (0.7 + 0.27 * np.tanh((np.abs(x) - 0.7) / 0.27)), x)
    if "pad" in s:
        x = np.concatenate([x, np.zeros(int(s["pad"] * RATE) - len(x))])

    path = s.get("folder", TARGET) / f"{name}.wav"
    with wave.open(str(path), "wb") as f:
        f.setnchannels(1)
        f.setsampwidth(2)
        f.setframerate(RATE)
        f.writeframes((x * 32767).astype("<i2").tobytes())
    meta = path.with_name(path.name + ".meta")
    if not meta.exists():
        meta.write_text(META.format(guid=hashlib.md5(f"zombsquare-sound-{name}".encode()).hexdigest()), newline="\n")
    print(f"{name:20} {len(x) / RATE:6.2f} s  loudest {loudest(x):.2f}  heard {loudest(as_heard(x)):.2f}  peak {np.abs(x).max():.2f}")


if __name__ == "__main__":
    TARGET.mkdir(parents=True, exist_ok=True)
    for name, sound in SOUNDS.items():
        make(name, sound)
