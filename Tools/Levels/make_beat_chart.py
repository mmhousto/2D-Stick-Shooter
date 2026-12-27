#!/usr/bin/env python3
"""Draws the beat chart of all story levels (docs/beat-chart.svg) and writes the numbers of docs/PACING.md.

The enemies are counted on the maps, and the areas are the numbered list at the top of each level file. So after changing
a level, run this from the project folder:

    python3 Tools/Levels/make_beat_chart.py

Only NEW, what a level shows for the first time, is written down here.
"""
import re
from html import escape
from pathlib import Path

LEVELS = Path("Assets/Editor/Levels")
CHART, DOCUMENT = Path("docs/beat-chart.svg"), Path("docs/PACING.md")
ENEMIES = "EFU@&123x"
START, BREAK, SECRET, EXIT, FIGHT, SIDE, LOCKDOWN = "start", "break", "secret", "exit", "fight", "side room", "lockdown"

ORDER = [("Lab", "The Lab"), ("Quarantine", "Quarantine Wing"), ("Streets", "City Streets"), ("Subway", "Subway"), ("CureFacility", "Cure Facility"),
         ("Harbor", "Flooded Harbor"), ("Maglev", "Maglev"), ("ExclusionZone", "Exclusion Zone"), ("Blockade", "The Blockade"), ("GovernmentLab", "Government Lab")]

# Areas whose floors have another name in the level file, or more than one. The number is that of the list.
FLOORS = {
    ("Lab", 5): ["Storage", "Generator room"], ("Lab", 11): ["Before the airlock", "Airlock"],
    ("Quarantine", 6): ["Triage", "Waiting Room"],
    ("Streets", 3): ["Main Street", "Main Street", "Main Street"], ("Streets", 10): ["The Avenue", "The Avenue", "The Avenue"],
    ("Subway", 18): ["The Lab's own station"], ("CureFacility", 1): ["Arrival"],
}

# (level, number in its list): what is new there
NEW = {
    ("Lab", 2): "Jumping", ("Lab", 4): "Fast", ("Lab", 5): "Barrels, nest", ("Lab", 6): "Dupe", ("Lab", 10): "Lockdown",
    ("Quarantine", 2): "Shotblaster", ("Quarantine", 4): "Armor, sleepers", ("Quarantine", 5): "Glass", ("Quarantine", 6): "Gas",
    ("Streets", 1): "Submachine, dumpster", ("Streets", 2): "Cars, fuel", ("Streets", 3): "Shielded",
    ("Subway", 1): "Sniper", ("Subway", 5): "Trains", ("Subway", 8): "Darkness", ("Subway", 15): "Steam pipes",
    ("CureFacility", 1): "Assault", ("CureFacility", 2): "Blast, lasers", ("CureFacility", 3): "Turrets", ("CureFacility", 7): "Plates",
    ("CureFacility", 9): "Fast + armor", ("CureFacility", 13): "Dupe + armor", ("CureFacility", 16): "Shield + armor", ("CureFacility", 18): "Boss",
    ("Harbor", 2): "Water", ("Harbor", 3): "Hidden ways", ("Harbor", 4): "2nd Shotblaster", ("Harbor", 5): "Torn cable", ("Harbor", 6): "Crane",
    ("Harbor", 9): "2nd Submachine", ("Harbor", 12): "Relic",
    ("Maglev", 2): "2nd Sniper", ("Maglev", 3): "Side doors", ("Maglev", 7): "Coupling", ("Maglev", 9): "Wind",
    ("ExclusionZone", 2): "Storms, mines", ("ExclusionZone", 4): "2nd Assault",
    ("Blockade", 2): "Searchlights", ("GovernmentLab", 16): "Final boss",
}


class Beat:
    def __init__(self, level, number, name, text, rows, areas):
        self.number, self.name, self.text = number, name, text
        self.new = NEW.get((level, number))
        letters = "".join(rows[y][x:x + w] for x, y, w, h in areas for y in range(y, y + h))
        count = lambda which: sum(letters.count(letter) for letter in which)
        self.enemies, self.asleep, self.nests = count(ENEMIES), count("z"), count("5") // 4
        self.health, self.ammo, self.turrets = count("H"), count("A"), count("i") // 4
        self.waves = []
        if "Z" in letters: self.kind = LOCKDOWN
        elif "P" in letters: self.kind = START
        elif self.enemies: self.kind = SIDE if "not needed to finish" in text else FIGHT
        elif count("$!*"): self.kind = SECRET
        elif "G" in letters: self.kind = EXIT
        else: self.kind = BREAK


def read(level):
    source = (LEVELS / f"{level}Level.cs").read_text()
    rows = re.findall(r'^\s*"(.*)",?\s*$', re.search(r"string\[\] Map\s*=\s*\{(.*?)\n    \};", source, re.S)[1], re.M)
    # A floor without a comment belongs to the one above it
    floors, last = [], None
    for picture, x, y, w, h, comment in re.findall(r'Floor\("(\w+)", (\d+), (\d+), (\d+), (\d+)[^)]*\),?[ \t]*(?://(.*))?', source):
        if comment: last = comment.strip()
        if picture != "FloorGangway": floors.append((last, (int(x), int(y), int(w), int(h))))

    beats = []
    for number, line in re.findall(r"^//\s+(\d+)\. (.*)$", source.split("public static class")[0], re.M):
        number = int(number)
        # Two spaces are between the name and the text, only a long name has no room for them
        name, text = re.match(r"(.+?)\s{2,}(.*)", line).groups() if re.search(r"\S\s{2,}\S", line) else re.match(r"(.*?coupling) (.*)", line).groups()
        areas = []
        for wanted in FLOORS.get((level, number), [name]):
            found = next((f for f in floors if f[0].lower().startswith(wanted.lower())), None)
            if found is None: raise SystemExit(f"{level}: no floor for area {number}, {wanted}. Add it to FLOORS.")
            floors.remove(found)
            areas.append(found[1])
        beats.append(Beat(level, number, name, text.strip(), rows, areas))
    if floors: print(f"{level}: not in its list: {', '.join(sorted({f[0] for f in floors}))}")

    waves = [int(n) for n in re.search(r"LockdownWaves = new\[\] \{([^}]*)\}", source)[1].split(",")]
    for beat in beats:
        if beat.kind == LOCKDOWN: beat.waves = waves
    counted, there = sum(b.enemies for b in beats), sum(row.count(letter) for row in rows for letter in ENEMIES)
    if counted != there: print(f"{level}: {there} enemies on the map, {counted} in its areas")
    return beats


# The colors are the first three of a palette that was tested for color blindness
INK, QUIET, LINE, PAPER = "#191919", "#666666", "#dcdcdc", "#ffffff"
COLOR = {FIGHT: "#257de0", LOCKDOWN: "#f47230", SIDE: "#00b894"}
SLOT, LEFT, TOP, ROW, TALL, BAR = 92, 40, 118, 212, 100, 20


def draw(levels):
    width = LEFT * 2 + SLOT * max(len(beats) for _, _, beats in levels)
    height = TOP + ROW * len(levels) + 10
    most = max(n for _, _, beats in levels for b in beats for n in b.waves + [b.enemies])
    out = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {width} {height}" width="{width}" height="{height}" font-family="system-ui, -apple-system, Segoe UI, Helvetica, Arial, sans-serif">',
           f'<rect width="{width}" height="{height}" fill="{PAPER}"/>']

    def text(x, y, words, size=12, color=INK, anchor="middle", weight=400):
        out.append(f'<text x="{x:g}" y="{y:g}" font-size="{size}" fill="{color}" text-anchor="{anchor}" font-weight="{weight}">{escape(str(words))}</text>')

    def bar(x, base, amount, kind):
        tall = amount / most * TALL
        r = min(4, tall)
        out.append(f'<path d="M{x:g} {base}V{base - tall + r:.1f}q0 {-r:g} {r:g} {-r:g}H{x + BAR - r:g}q{r:g} 0 {r:g} {r:g}V{base}Z" fill="{COLOR[kind]}"/>')
        text(x + BAR / 2, base - tall - 5, amount, 12, INK)

    text(LEFT, 36, "ZombSquare: beat chart of the ten story levels", 22, INK, "start", 600)
    text(LEFT, 60, "Enemies in each area, for one player, in the order of the way through. One scale for all levels. Words above a bar: new in the game. The boss itself is not counted.", 14, QUIET, "start")
    x = LEFT
    for kind, words in ((FIGHT, "On the way"), (SIDE, "Not needed to finish"), (LOCKDOWN, "Lockdown or boss, one bar for each wave")):
        out.append(f'<rect x="{x}" y="78" width="12" height="12" rx="3" fill="{COLOR[kind]}"/>')
        text(x + 18, 89, words, 13, INK, "start")
        x += 40 + len(words) * 7
    out.append(f'<circle cx="{x + 5}" cy="84" r="4" fill="{QUIET}"/>')
    text(x + 18, 89, "No enemies: start, break, secret or exit", 13, INK, "start")

    for row, (_, title, beats) in enumerate(levels):
        base = TOP + ROW * row + 58 + TALL
        text(LEFT, base - TALL - 36, f"{row + 1}  {title}", 16, INK, "start", 600)
        out.append(f'<path d="M{LEFT} {base + .5}H{LEFT + SLOT * len(beats)}" stroke="{LINE}"/>')
        for i, beat in enumerate(beats):
            middle = LEFT + SLOT * (i + .5)
            amounts = beat.waves or ([beat.enemies] if beat.enemies else [])
            start = middle - (len(amounts) * (BAR + 2) - 2) / 2
            # The boss is worth more than those who come with it, but is only one
            for n, amount in enumerate(amounts): bar(start + n * (BAR + 2), base, amount, beat.kind)
            top = base - max(amounts, default=0) / most * TALL - (20 if amounts else 14)
            if not amounts:
                out.append(f'<circle cx="{middle:g}" cy="{base}" r="4" fill="{QUIET}" stroke="{PAPER}" stroke-width="2"/>')
                text(middle, base - 12, beat.kind, 11, QUIET)
                top -= 14
            if beat.new:
                lines = wrap(beat.new, 13)
                for n, line in enumerate(lines): text(middle, top - 13 * (len(lines) - 1 - n), line, 12, INK, weight=600)
            for n, line in enumerate(wrap(beat.name, 14)): text(middle, base + 17 + 13 * n, line, 11.5, QUIET)
    out.append("</svg>")
    CHART.write_text("\n".join(out) + "\n")


def wrap(words, length):
    lines = [""]
    for word in words.split():
        if lines[-1] and len(lines[-1]) + 1 + len(word) > length: lines.append(word)
        else: lines[-1] = (lines[-1] + " " + word).strip()
    return lines


def longest_way(beats):
    """The most enemies somebody has to get past between two breaks"""
    most = since = 0
    for beat in beats:
        if beat.kind in (START, BREAK): since = 0
        elif beat.kind == FIGHT: since += beat.enemies
        most = max(most, since)
    return most


def tables(levels):
    out = ["| # | Level | Areas | Enemies on the way | In side rooms | Waves | All | Breaks | Longest way without one |", "|---|---|---|---|---|---|---|---|---|"]
    for i, (_, title, beats) in enumerate(levels):
        way, side = (sum(b.enemies for b in beats if b.kind == kind) for kind in (FIGHT, SIDE))
        waves = next(b.waves for b in beats if b.waves)
        out.append(f"| {i + 1} | {title} | {len(beats)} | {way} | {side} | {' + '.join(map(str, waves))} | {way + side + sum(waves)} | {sum(b.kind == BREAK for b in beats)} | {longest_way(beats)} enemies |")
    out.append("")
    for i, (_, title, beats) in enumerate(levels):
        out += [f"### {i + 1}. {title}", "", "| # | Area | Beat | Enemies | New | Health, ammo | What it is for |", "|---|---|---|---|---|---|---|"]
        for b in beats:
            enemies = " + ".join(map(str, b.waves)) if b.waves else str(b.enemies or "-")
            extra = [f"{n} {word}{'s' if n > 1 and word != 'asleep' else ''}" for n, word in ((b.asleep, "asleep"), (b.nests, "nest"), (b.turrets, "turret")) if n]
            supplies = f"{b.health or '-'}, {b.ammo or '-'}" if b.health or b.ammo else "-"
            kind = ("**boss**" if "oss" in (b.new or "") else "**lockdown**") if b.kind == LOCKDOWN else b.kind
            out.append(f"| {b.number} | {b.name} | {kind} | {', '.join([enemies] + extra)} | {b.new or ''} | {supplies} | {b.text[:1].upper() + b.text[1:].rstrip(':')} |")
        out.append("")
    return "\n".join(out)


if __name__ == "__main__":
    levels = [(level, title, read(level)) for level, title in ORDER]
    draw(levels)
    begin, end = "<!-- numbers: written by Tools/Levels/make_beat_chart.py -->", "<!-- end of numbers -->"
    before, rest = DOCUMENT.read_text().split(begin)
    DOCUMENT.write_text(f"{before}{begin}\n\n{tables(levels)}\n{end}{rest.split(end)[1]}")
    print(f"{CHART} and {DOCUMENT} written")
