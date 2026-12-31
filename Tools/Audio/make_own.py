#!/usr/bin/env python3
"""Makes the sounds nobody else has made: calculated from tones and noise, so they belong to this game.

Needs only numpy. Run it from the project folder:

    python3 Tools/Audio/make_own.py
"""
import wave
from pathlib import Path

import numpy as np

RATE = 44100
random = np.random.default_rng(12)


def seconds(length):
    return np.arange(int(length * RATE)) / RATE


def noise(length, low, high):
    """Only what is between these two, softly cut"""
    x = random.standard_normal(int(length * RATE))
    f = np.fft.rfftfreq(len(x), 1 / RATE)
    keep = 1 / (1 + (np.maximum(f, 1) / high) ** 4) * (f**4 / (f**4 + low**4))
    x = np.fft.irfft(np.fft.rfft(x) * keep, len(x))
    return x / np.abs(x).max()


def falling(length, start, end, speed):
    """A tone that drops, like something heavy that lands"""
    t = seconds(length)
    return np.sin(2 * np.pi * np.cumsum(end + (start - end) * np.exp(-t * speed)) / RATE)


def mix(length, *parts):
    """Parts are (when, how loud, sound)"""
    out = np.zeros(int(length * RATE))
    for start, volume, sound in parts:
        at = int(start * RATE)
        sound = sound[:len(out) - at]
        out[at:at + len(sound)] += volume * sound
    return out


def decay(sound, speed, rise=0.002):
    t = np.arange(len(sound)) / RATE
    return sound * np.exp(-t * speed) * np.minimum(1, t / rise)


def horn(note, length):
    """Several saws that are slightly out of tune, the bright part fades first"""
    f = 440 * 2 ** ((note - 69) / 12)
    t = seconds(length)
    out = np.zeros(len(t))
    for detune in (0.996, 1.0, 1.004):
        for k in range(1, 15):
            if f * k > 9000:
                break
            out += np.sin(2 * np.pi * f * detune * k * t + k * detune * 40) / k * np.exp(-t * 0.5 * k)
    out *= np.minimum(1, t / 0.015) * np.minimum(1, (length - t) / (0.45 * length))
    return out / np.abs(out).max()


def with_echo(x, delay, volume, times=3):
    out = x.copy()
    step = int(delay * RATE)
    for i in range(1, times + 1):
        out[step * i:] += x[:-step * i] * volume**i
    return out


def body_falls():
    thump = lambda: decay(falling(0.4, 150, 48, 28), 11)
    cloth = lambda: decay(noise(0.3, 250, 2200), 22, 0.01)
    gear = decay(noise(0.12, 2500, 7000), 55)
    # Knees, then the rest, then what they carried
    return np.tanh(1.8 * mix(0.85, (0, 0.5, thump()), (0, 0.35, cloth()), (0.17, 1, thump()), (0.17, 0.6, cloth()), (0.27, 0.22, gear), (0.36, 0.12, gear)))


def menu_choose():
    click = decay(noise(0.03, 1500, 6000), 200)
    low, high = (decay(np.sign(np.sin(2 * np.pi * f * seconds(0.2))) * 0.4 + np.sin(2 * np.pi * f * seconds(0.2)), 22) for f in (392, 587.3))
    return mix(0.3, (0, 0.4, click), (0, 0.5, low), (0.055, 0.6, high))


def chord(notes, length):
    return np.tanh(3 * sum(horn(n, length) for n in notes) / len(notes))


def drum():
    return np.tanh(2 * decay(falling(0.6, 130, 45, 22), 7)) + 0.25 * decay(noise(0.6, 300, 3000), 25)


def results():
    # D minor that ends in major: they made it
    x = mix(3.6, (0, 0.5, drum()), (0, 0.6, chord([50, 57, 62], 0.3)), (0.24, 0.6, chord([50, 57, 65], 0.3)), (0.48, 0.65, chord([48, 60, 67], 0.42)),
            (0.86, 0.7, drum()), (0.86, 1, chord([38, 50, 57, 62, 66, 69], 2.3)))
    return with_echo(x, 0.19, 0.28)


def game_over():
    # Down step by step, and it stays down
    x = mix(4.6, (0, 0.6, drum()), (0, 0.75, chord([50, 57, 62, 65], 0.95)), (0.75, 0.75, chord([48, 55, 60, 63], 0.95)),
            (1.5, 0.8, chord([46, 53, 58, 62], 1.1)), (2.35, 0.7, drum()), (2.35, 1, chord([33, 45, 52, 57], 2.1)), (2.35, 0.5, falling(1.8, 70, 34, 2) * np.linspace(1, 0, int(1.8 * RATE))))
    return with_echo(x, 0.27, 0.32)


def hits_wall():
    ping = sum(decay(np.sin(2 * np.pi * f * seconds(0.2)), s) for f, s in ((2150, 40), (3370, 55), (5210, 75))) / 3
    return mix(0.25, (0, 1, decay(noise(0.12, 900, 7000), 60, 0.0005)), (0, 0.45, ping), (0, 0.5, decay(falling(0.1, 420, 140, 60), 45)))


def hits_zombie():
    # A dull knock and something wet right after it
    wet = decay(noise(0.16, 350, 1500), 28, 0.006) * (0.6 + 0.4 * np.sin(2 * np.pi * 47 * seconds(0.16)))
    return np.tanh(1.6 * mix(0.25, (0, 1, decay(falling(0.18, 260, 85, 45), 24)), (0, 0.35, decay(noise(0.05, 600, 3000), 90)), (0.018, 0.8, wet)))


def as_heard(x):
    """A-weighting: ears hardly notice low sounds"""
    f = np.fft.rfftfreq(len(x), 1 / RATE) ** 2
    weight = 1.2589 * 12194**2 * f**2 / ((f + 20.6**2) * np.sqrt((f + 107.7**2) * (f + 737.9**2)) * (f + 12194**2))
    return np.fft.irfft(np.fft.rfft(x) * weight, len(x))


def loudest(x):
    window = min(len(x), RATE // 10)
    return np.sqrt(np.convolve(x * x, np.ones(window) / window, "valid").max())


def save(path, x):
    fade = int(0.02 * RATE)
    x[-fade:] *= np.linspace(1, 0, fade)
    # As loud as the ones from make_sounds.py
    x = x * min(0.15 / loudest(as_heard(x)), 0.3 / loudest(x))
    x = np.where(np.abs(x) > 0.7, np.sign(x) * (0.7 + 0.27 * np.tanh((np.abs(x) - 0.7) / 0.27)), x)
    with wave.open(str(path), "wb") as f:
        f.setnchannels(1)
        f.setsampwidth(2)
        f.setframerate(RATE)
        f.writeframes((x * 32767).astype("<i2").tobytes())
    print(f"{path.name:22} {len(x) / RATE:.2f} s  heard {loudest(as_heard(x)):.2f}  peak {np.abs(x).max():.2f}")


if __name__ == "__main__":
    played_by_name = Path("Assets/Resources/Sounds")
    save(played_by_name / "down.wav", body_falls())
    save(played_by_name / "menu-choose.wav", menu_choose())
    save(played_by_name / "results.wav", results())
    save(played_by_name / "game-over.wav", game_over())
    # These two are on the bullet prefab
    save(Path("Assets/Audio/bullet-hit.wav"), hits_wall())
    save(Path("Assets/Audio/bullet-hit-zombie.wav"), hits_zombie())
