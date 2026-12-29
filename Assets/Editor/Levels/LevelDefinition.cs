using System.Collections.Generic;
using System.Linq;

// Everything that makes one story level different from the next. LevelBuilder turns it into a scene.
public class LevelDefinition
{
    public string Name;
    public string ScenePath;
    public LevelLayout Layout;

    public string Intro;
    public string FirstObjective;
    public string AfterButton;
    public string AfterKeycard;
    public string AfterKeycardDoor;
    public string AfterPower;
    public string DuringLockdown;
    public string AfterLockdown;
    public string AfterPlates;
    public string AfterCure;
    // Shown when somebody uses it. Empty: they take it.
    public string CureMessage;
    // Shown by every coupling
    public string AfterCoupling;

    // Texts for the story terminals (T) and hints (?), in the order the letters appear on the map:
    // top row first, then left to right
    public Log[] Logs = new Log[0];
    public string[] Hints = new string[0];

    // What lies at every w: the name of an asset in Assets/Weapons
    public string NewWeapon;

    // What lies at every !, in the order the letters appear on the map
    public string[] HiddenWeapons = new string[0];

    // The texts of the relics (*), in the same order
    public string[] Relics = new string[0];

    // Lockdown enemies per wave, for one player. With a boss (m) one wave comes with each of its phases.
    public int[] LockdownWaves = new int[0];

    // The boss comes back in the last level, with more phases. The one in the game has the same number of them.
    public bool HasFinalBoss;
    public int BossPhases => HasFinalBoss ? 5 : 3;

    // What the floor of each room looks like. The gaps between rooms get a threshold by themselves.
    public Floor[] Floors = new Floor[0];

    // Other pictures for the same objects in one part of the map, barriers that are benches in a waiting room
    public Swap[] Swaps = new Swap[0];

    // Rooms where only flashlights help until their fuse box (u) is used. Each is one of the floors, by a tile in it.
    public LevelLayout.Cell[] DarkRooms = new LevelLayout.Cell[0];

    // Pitch black until a player steps in. Every secret has to lie in one.
    public LevelLayout.Rect[] SecretRooms = new LevelLayout.Rect[0];

    // Only to look at, players walk over it
    // In mirrored rooms of Endless
    public bool DumpstersRollLeft;
    public Decoration[] Decorations = new Decoration[0];

    // Where the wind blows, on a train without a roof for example. What stops a bullet gives shelter from it.
    public Wind[] Winds = new Wind[0];

    // Where the ash storms blow, and what has a roof in there. The way to one is never longer than the warning, in steps.
    public LevelLayout.Rect[] StormAreas = new LevelLayout.Rect[0];
    public LevelLayout.Rect[] Shelters = new LevelLayout.Rect[0];
    public const int StormWay = 20;
    // As big as the picture of one
    public const int ShelterWidth = 9, ShelterHeight = 6;

    // One for every lamp (0). The guns in the room of a lamp only see what the lights show them.
    public Searchlight[] Searchlights = new Searchlight[0];

    // What rushes by outside, for a level that drives. Null when it stands still.
    public string Landscape;

    // Objects that do not stand exactly on their tile
    public Placement[] Placements = new Placement[0];

    public class Floor
    {
        public readonly string Picture;
        public readonly LevelLayout.Rect Area;
        // Thin walls divide it, it goes on below them
        public readonly bool HasWalls;

        public Floor(string picture, int x, int y, int width, int height, bool hasWalls = false)
        {
            HasWalls = hasWalls;
            Picture = picture;
            Area = new LevelLayout.Rect(x, y, width, height);
        }
    }

    public class Swap
    {
        public readonly string From, To;
        public readonly LevelLayout.Rect Area;

        public Swap(string from, string to, int x, int y, int width, int height)
        {
            From = from;
            To = to;
            Area = new LevelLayout.Rect(x, y, width, height);
        }
    }

    // The middle of the picture in tiles, where 1.5 is the edge between tile 1 and tile 2
    public class Decoration
    {
        public readonly string Picture;
        public readonly float X, Y;
        public readonly bool Upright;

        public Decoration(string picture, float x, float y, bool upright = false)
        {
            Picture = picture;
            X = x;
            Y = y;
            Upright = upright;
        }
    }

    // In tiles per second. Right and up are positive, like in Unity.
    public class Wind
    {
        // Players walk 5 tiles per second
        public const float Strongest = 3.5f;

        public readonly LevelLayout.Rect Area;
        public readonly float Right, Up;

        public Wind(int x, int y, int width, int height, float right, float up)
        {
            Area = new LevelLayout.Rect(x, y, width, height);
            Right = right;
            Up = up;
        }
    }

    // From one place to the next, and from the last one back to the first
    public class Searchlight
    {
        // Half as wide as what it shows, in tiles. The one in the game uses the same number.
        public const int Radius = 3;

        public readonly LevelLayout.Cell Lamp;
        public readonly LevelLayout.Cell[] Way;

        public Searchlight(int lampX, int lampY, params int[] way)
        {
            Lamp = new LevelLayout.Cell(lampX, lampY);
            Way = Enumerable.Range(0, way.Length / 2).Select(i => new LevelLayout.Cell(way[2 * i], way[2 * i + 1])).ToArray();
        }

        // In tiles, from the closest point of its way
        public float DistanceTo(LevelLayout.Cell cell)
        {
            return Enumerable.Range(0, Way.Length).Min(i =>
            {
                LevelLayout.Cell a = Way[i], b = Way[(i + 1) % Way.Length];
                float x = b.X - a.X, y = b.Y - a.Y, length = x * x + y * y;
                float part = length == 0f ? 0f : System.Math.Max(0f, System.Math.Min(1f, ((cell.X - a.X) * x + (cell.Y - a.Y) * y) / length));
                float right = a.X + part * x - cell.X, down = a.Y + part * y - cell.Y;
                return (float)System.Math.Sqrt(right * right + down * down);
            });
        }
    }

    public bool IsInStorm(LevelLayout.Cell cell) => StormAreas.Any(a => a.Contains(cell)) && !Shelters.Any(s => s.Contains(cell));

    public List<LevelLayout.Rect> Storm() => LevelLayout.Cover(Cells().Where(IsInStorm).ToList());

    // Where a storm would get somebody who does the right thing at once. Closed doors stay closed.
    public List<LevelLayout.Cell> TooFarFromShelter()
    {
        const string doors = "BDLQRW#,+g ";
        HashSet<LevelLayout.Cell> closed = new HashSet<LevelLayout.Cell>(LockdownEntrance());
        bool CanWalk(LevelLayout.Cell c) => doors.IndexOf(Layout.At(c)) < 0 && !closed.Contains(c);
        HashSet<LevelLayout.Cell> safe = new HashSet<LevelLayout.Cell>();
        List<LevelLayout.Cell> edge = Cells().Where(c => CanWalk(c) && !IsInStorm(c)).ToList();
        safe.UnionWith(edge);
        for (int step = 0; step < StormWay; step++)
            edge = edge.SelectMany(c => new[] { new LevelLayout.Cell(c.X + 1, c.Y), new LevelLayout.Cell(c.X - 1, c.Y), new LevelLayout.Cell(c.X, c.Y + 1), new LevelLayout.Cell(c.X, c.Y - 1) })
                .Where(c => CanWalk(c) && safe.Add(c)).ToList();
        return Cells().Where(c => IsInStorm(c) && CanWalk(c) && !safe.Contains(c)).ToList();
    }

    // Nobody takes over the turrets of the army. Also for the rooms of Endless that look like these levels.
    private static readonly string[] OF_THE_ARMY = { "Blockade", "GovernmentLab" };
    public bool KeepsItsTurrets => OF_THE_ARMY.Contains(Name);

    public string PictureAt(LevelLayout.Cell cell, string picture)
    {
        return Swaps.FirstOrDefault(s => s.From == picture && s.Area.Contains(cell))?.To ?? picture;
    }

    // Moves what stands on one tile, or on a block of tiles, by part of a tile. Right and up are positive, like in Unity.
    // Things that cover several tiles go by their first one, the leftmost or top one.
    public class Placement
    {
        public readonly LevelLayout.Rect Area;
        public readonly float Right, Up;
        public readonly bool Turned;

        public Placement(int x, int y, float right, float up, int width = 1, int height = 1, bool turned = false)
        {
            Area = new LevelLayout.Rect(x, y, width, height);
            Right = right;
            Up = up;
            Turned = turned;
        }
    }

    public Placement PlacementOf(LevelLayout.Cell cell)
    {
        return Placements.FirstOrDefault(p => p.Area.Contains(cell)) ?? new Placement(cell.X, cell.Y, 0f, 0f);
    }

    // The open tiles between rooms: doorways, doors and everything that blocks one
    public List<LevelLayout.Cell> Thresholds()
    {
        return Cells().Where(c => IsOpen(c) && Layout.At(c) != LevelLayout.SideDoor && Layout.At(c) != LevelLayout.Coupling && !Floors.Any(f => f.Area.Contains(c))).ToList();
    }

    // The room something is in, null between rooms
    public Floor FloorAt(LevelLayout.Cell cell) => Floors.FirstOrDefault(f => f.Area.Contains(cell));

    // The room the lockdown is in, null without one
    public Floor LockdownRoom()
    {
        return Floors.FirstOrDefault(f => Layout.Find(LevelLayout.LockdownTerminal).Any(f.Area.Contains));
    }

    // The way into that room. A door shuts there when the lockdown starts.
    public List<LevelLayout.Cell> LockdownEntrance()
    {
        Floor room = LockdownRoom();
        if (room == null) return new List<LevelLayout.Cell>();
        return Thresholds().Where(c => Layout.At(c) != LevelLayout.LockdownDoor
            && (room.Area.Contains(new LevelLayout.Cell(c.X + 1, c.Y)) || room.Area.Contains(new LevelLayout.Cell(c.X - 1, c.Y))
            || room.Area.Contains(new LevelLayout.Cell(c.X, c.Y + 1)) || room.Area.Contains(new LevelLayout.Cell(c.X, c.Y - 1)))).ToList();
    }

    private IEnumerable<LevelLayout.Cell> Cells()
    {
        for (int y = 0; y < Layout.Height; y++)
            for (int x = 0; x < Layout.Width; x++)
                yield return new LevelLayout.Cell(x, y);
    }

    private bool IsOpen(LevelLayout.Cell cell)
    {
        return Layout.At(cell) != LevelLayout.Wall && Layout.At(cell) != LevelLayout.Nothing;
    }

    // Something the staff left behind, on a computer or on a clipboard
    public class Log
    {
        public readonly string Text;
        public readonly bool OnPaper;

        private Log(string text, bool onPaper)
        {
            Text = text;
            OnPaper = onPaper;
        }

        public static Log Screen(string text) => new Log(text, false);
        public static Log Note(string text) => new Log(text, true);
    }

    // The player is exactly one tile wide and gets caught in a gap of the same size, so a gap is either wide enough
    // to walk through or closed. Anything smaller than half a tile counts as closed.
    private const float ClosedGap = 0.5f, WalkableGap = 1.4f;

    // Where something solid takes up its place, in tiles. Wall is for what cannot be moved.
    private class Block
    {
        public LevelLayout.Cell Cell;
        public float Left, Right, Top, Bottom;
        public bool Wall;

        public float DistanceTo(float x, float y)
        {
            float right = System.Math.Max(0f, System.Math.Max(Left - x, x - Right));
            float down = System.Math.Max(0f, System.Math.Max(Top - y, y - Bottom));
            return (float)System.Math.Sqrt(right * right + down * down);
        }
    }

    private List<Block> Blocks()
    {
        List<Block> blocks = new List<Block>();
        // These are put down piece by piece, everything else as one
        foreach ((string letters, int length) in new[] { ("C", 1), ("r", 1), ("X", 1), ("O", 1), ("l", 1), ("e", 1), ("p", 1), ("n", 1), ("y", 1), ("6", 1), ("0", 1),
            ("s", 2), (LevelLayout.BedParts, 2), (LevelLayout.DeskParts, 2) })
            foreach (List<LevelLayout.Cell> piece in Layout.Pieces(letters, length)) Add(piece);
        foreach (char letter in "NMYIJcqiW=DLQRa4579")
            foreach (List<LevelLayout.Cell> group in Layout.Groups(letter)) Add(group);
        // Nobody walks into deep water either
        foreach (LevelLayout.Cell wall in Layout.FindAny("#,")) Add(new List<LevelLayout.Cell> { wall });
        return blocks;

        void Add(List<LevelLayout.Cell> cells)
        {
            Placement placement = PlacementOf(cells[0]);
            // A lamp post is thinner than its tile
            float half = Layout.At(cells[0]) == LevelLayout.StreetLamp ? 0.3f : 0.5f;
            blocks.Add(new Block
            {
                Cell = cells[0],
                Left = cells.Min(c => c.X) - half + placement.Right,
                Right = cells.Max(c => c.X) + half + placement.Right,
                Top = cells.Min(c => c.Y) - half - placement.Up,
                Bottom = cells.Max(c => c.Y) + half - placement.Up,
                Wall = Layout.At(cells[0]) == LevelLayout.Wall || Layout.At(cells[0]) == LevelLayout.DeepWater
            });
        }
    }

    // Gaps a player would have to squeeze or jump through
    public List<string> Squeezes()
    {
        List<string> found = new List<string>();
        List<Block> blocks = Blocks();
        foreach (Block a in blocks.Where(b => !b.Wall))
        {
            List<Block> near = blocks.Where(b => b != a && b.Left < a.Right + 2f && b.Right > a.Left - 2f && b.Top < a.Bottom + 2f && b.Bottom > a.Top - 2f).ToList();
            foreach (Block b in near)
            {
                float right = System.Math.Max(0f, System.Math.Max(b.Left - a.Right, a.Left - b.Right));
                float down = System.Math.Max(0f, System.Math.Max(b.Top - a.Bottom, a.Top - b.Bottom));
                float gap = (float)System.Math.Sqrt(right * right + down * down);
                if (gap <= ClosedGap || gap >= WalkableGap) continue;

                // Only a gap if nothing else already stands in it
                if (Between(a.Left, a.Right, b.Left, b.Right).Any(x => Between(a.Top, a.Bottom, b.Top, b.Bottom).Any(y =>
                    IsOpen(new LevelLayout.Cell((int)System.Math.Floor(x + 0.5f), (int)System.Math.Floor(y + 0.5f)))
                    && near.All(c => c == b || c.DistanceTo(x, y) > gap / 2f - 0.03f))))
                    found.Add($"The player gets stuck next to the '{Layout.At(a.Cell)}' at {a.Cell}, the gap to the '{Layout.At(b.Cell)}' at {b.Cell} is {gap:0.0} tiles wide");
            }
        }
        return found;
    }

    // Halfway between two things that are apart, or a few places along the side they share
    private static float[] Between(float startA, float endA, float startB, float endB)
    {
        if (startB >= endA) return new[] { (endA + startB) / 2f };
        if (startA >= endB) return new[] { (endB + startA) / 2f };
        float start = System.Math.Max(startA, startB), length = System.Math.Min(endA, endB) - start;
        return new[] { start + length * 0.1f, start + length * 0.5f, start + length * 0.9f };
    }

    public List<string> Validate()
    {
        List<string> problems = Layout.Validate();
        CheckTexts(LevelLayout.StoryTerminal, Logs.Length);
        CheckTexts(LevelLayout.Hint, Hints.Length);
        CheckTexts(LevelLayout.HiddenWeapon, HiddenWeapons.Length);
        CheckTexts(LevelLayout.Relic, Relics.Length);
        if (Layout.Find(LevelLayout.WeaponPickup).Count > 0 != !string.IsNullOrEmpty(NewWeapon))
            problems.Add("'w' and NewWeapon only work together");
        if (Layout.Find(LevelLayout.WeaponPickup).Count > 2)
            problems.Add("Nobody can carry more than two of a weapon (w)");
        if (Layout.Find(LevelLayout.LockdownTerminal).Count > 0 && LockdownWaves.Length == 0)
            problems.Add("The lockdown has no waves");
        if (Layout.Find(LevelLayout.LockdownTerminal).Count > 0)
        {
            // One door has to cover all of it
            List<LevelLayout.Cell> entrance = LockdownEntrance();
            int length = entrance.Count == 0 ? 0 : entrance.Max(c => c.X) - entrance.Min(c => c.X) + entrance.Max(c => c.Y) - entrance.Min(c => c.Y) + 1;
            if (length == 0 || length != entrance.Count) problems.Add("The lockdown room needs exactly one way in, next to the lockdown door");
        }

        foreach (LevelLayout.Cell cell in Cells())
        {
            int floors = Floors.Count(f => f.Area.Contains(cell));
            if (floors > 1) problems.Add($"Two floors overlap at {cell}");
            if (floors > 0 && !IsOpen(cell) && !FloorAt(cell).HasWalls) problems.Add($"A floor covers the wall at {cell}");
        }
        // A doorway has a room on both sides, anything else is a hole in a floor
        bool HasFloor(int x, int y) => Floors.Any(f => f.Area.Contains(new LevelLayout.Cell(x, y)));
        foreach (LevelLayout.Cell cell in Thresholds())
            if (!(HasFloor(cell.X - 1, cell.Y) && HasFloor(cell.X + 1, cell.Y)) && !(HasFloor(cell.X, cell.Y - 1) && HasFloor(cell.X, cell.Y + 1)))
                problems.Add($"There is no floor at {cell}");

        foreach (LevelLayout.Cell valve in Layout.Find(LevelLayout.GasValve))
            if (FloorAt(valve) == null) problems.Add($"The gas valve at {valve} needs a room to fill");
        foreach (LevelLayout.Cell turret in Layout.Find(LevelLayout.Turret))
        {
            Floor room = FloorAt(turret);
            int terminals = KeepsItsTurrets ? 0 : 1;
            if (room == null || Layout.Find(LevelLayout.TurretTerminal).Count(room.Area.Contains) != terminals)
                problems.Add($"The turret at {turret} needs a room with {(terminals == 0 ? "no terminal" : "exactly one terminal")} (j)");
        }
        foreach (LevelLayout.Cell terminal in Layout.Find(LevelLayout.TurretTerminal))
            if (FloorAt(terminal) == null || !Layout.Find(LevelLayout.Turret).Any(FloorAt(terminal).Area.Contains))
                problems.Add($"The turret terminal at {terminal} has no turret in its room");
        foreach (LevelLayout.Cell lamp in Layout.Find(LevelLayout.SearchLamp))
            if (Searchlights.Count(s => s.Lamp.Equals(lamp)) != 1) problems.Add($"The lamp at {lamp} needs exactly one searchlight");
        foreach (Searchlight light in Searchlights)
        {
            Floor room = FloorAt(light.Lamp);
            if (Layout.At(light.Lamp) != LevelLayout.SearchLamp || room == null || light.Way.Length < 2)
            {
                problems.Add($"The searchlight at {light.Lamp} needs a lamp (0) and a way");
                continue;
            }
            if (!Layout.Find(LevelLayout.Turret).Any(room.Area.Contains)) problems.Add($"The searchlight at {light.Lamp} has nobody to shoot at what it shows");
            // Its circle never runs up a wall, and nobody steps through a door right into it
            LevelLayout.Rect inside = new LevelLayout.Rect(room.Area.X + Searchlight.Radius, room.Area.Y + Searchlight.Radius, room.Area.Width - 2 * Searchlight.Radius, room.Area.Height - 2 * Searchlight.Radius);
            foreach (LevelLayout.Cell place in light.Way.Where(p => !inside.Contains(p))) problems.Add($"The searchlight at {light.Lamp} shines out of its room at {place}");
            foreach (LevelLayout.Cell door in Cells().Where(c => IsOpen(c) && FloorAt(c) == null).Where(c => light.DistanceTo(c) < Searchlight.Radius + 2f).Take(1))
                problems.Add($"The searchlight at {light.Lamp} shines right behind the door at {door}");
            if (Layout.FindAny(LevelLayout.PlayerSpawn.ToString() + LevelLayout.TurretTerminal).Any(c => light.DistanceTo(c) <= Searchlight.Radius)) problems.Add($"The searchlight at {light.Lamp} shines on a terminal, or where the players start");
        }
        // Its zombies would come on top of the waves
        foreach (LevelLayout.Cell nest in Layout.Find(LevelLayout.Nest))
            if (LockdownRoom()?.Area.Contains(nest) == true) problems.Add($"The nest at {nest} is in the room of the lockdown");
        foreach (LevelLayout.Cell boss in Layout.Find(LevelLayout.Boss))
        {
            if (LockdownRoom()?.Area.Contains(boss) != true) problems.Add("The boss (m) has to be in the room of the lockdown");
            if (LockdownWaves.Length != BossPhases) problems.Add($"A boss needs {BossPhases} waves, one for each phase");
        }
        foreach (LevelLayout.Rect room in SecretRooms)
        {
            List<LevelLayout.Cell> inside = Cells().Where(room.Contains).ToList();
            if (inside.Count != room.Width * room.Height || inside.Any(c => !IsOpen(c) || FloorAt(c) == null || FloorAt(c) != FloorAt(inside[0])))
                problems.Add($"The secret room at ({room.X}, {room.Y}) must be all floor, of one room");
            if (!inside.Any(c => LevelLayout.Secrets.IndexOf(Layout.At(c)) >= 0)) problems.Add($"There is no secret in the secret room at ({room.X}, {room.Y})");
            // Nobody should be hurt by something nobody can see
            if (inside.Any(c => (LevelLayout.Enemies + LevelLayout.Sleeper + LevelLayout.Barrel + LevelLayout.PlayerSpawn + LevelLayout.Nest + LevelLayout.Mine).IndexOf(Layout.At(c)) >= 0))
                problems.Add($"Something dangerous hides in the secret room at ({room.X}, {room.Y})");
        }
        foreach (LevelLayout.Cell secret in Layout.FindAny(LevelLayout.Secrets))
            if (!SecretRooms.Any(r => r.Contains(secret))) problems.Add($"The '{Layout.At(secret)}' at {secret} is not in a secret room, everybody sees it");
        List<Floor> dark = DarkRooms.Select(FloorAt).ToList();
        if (dark.Contains(null) || dark.Distinct().Count() != dark.Count) problems.Add("Every dark room needs a floor of its own");
        foreach (Floor room in dark.Where(f => f != null))
            if (Layout.Find(LevelLayout.FuseBox).Count(room.Area.Contains) != 1) problems.Add($"The dark room at ({room.Area.X}, {room.Area.Y}) needs exactly one fuse box");
        if (Layout.Find(LevelLayout.FuseBox).Count != dark.Count) problems.Add("Every fuse box (u) needs a dark room");
        foreach (List<LevelLayout.Cell> door in Layout.Groups(LevelLayout.SideDoor))
        {
            // The inside of it
            Floor car = Floors.FirstOrDefault(f => door.All(c => f.Area.Contains(new LevelLayout.Cell(c.X, c.Y - 1)) || f.Area.Contains(new LevelLayout.Cell(c.X, c.Y + 1))));
            if (car == null || !Layout.LeversOf(door).All(car.Area.Contains)) problems.Add($"The side door at {door[0]} and its lever must be in the same room");
        }
        foreach (LevelLayout.Cell coupling in Layout.Find(LevelLayout.Coupling))
        {
            bool Crosses(LevelLayout.Rect area) => area.X < coupling.X && area.X + area.Width > coupling.X;
            if (Floors.Any(f => Crosses(f.Area)) || Layout.Rooms.Any(r => Crosses(r.Area))) problems.Add($"A room is on both sides of the coupling at {coupling}");
        }
        foreach (Wind wind in Winds)
            if (System.Math.Abs(wind.Right) > Wind.Strongest || System.Math.Abs(wind.Up) > Wind.Strongest) problems.Add($"Nobody can walk against the wind at ({wind.Area.X}, {wind.Area.Y})");
        if (StormAreas.Length > 0)
        {
            foreach (LevelLayout.Cell cell in TooFarFromShelter().Take(3)) problems.Add($"There is no shelter from the storm close to {cell}");
            foreach (LevelLayout.Cell spawn in Layout.Find(LevelLayout.PlayerSpawn).Where(IsInStorm)) problems.Add($"The players start in the storm, at {spawn}");
        }
        foreach (LevelLayout.Rect shelter in Shelters)
        {
            if (!Cells().Where(shelter.Contains).All(c => IsOpen(c) && StormAreas.Any(a => a.Contains(c)))) problems.Add($"The shelter at ({shelter.X}, {shelter.Y}) must be all floor, where the storm blows");
            if (shelter.Width != ShelterWidth || shelter.Height != ShelterHeight) problems.Add($"The shelter at ({shelter.X}, {shelter.Y}) must be {ShelterWidth}x{ShelterHeight}");
            if (Layout.Find(LevelLayout.Mine).Any(shelter.Contains)) problems.Add($"There is a mine in the shelter at ({shelter.X}, {shelter.Y})");
        }
        foreach (Swap swap in Swaps)
            if (Cells().Where(swap.Area.Contains).All(c => Layout.At(c) == LevelLayout.Floor || !IsOpen(c)))
                problems.Add($"There is nothing to swap for {swap.To}");
        foreach (Decoration decoration in Decorations)
            if (!HasFloor((int)System.Math.Floor(decoration.X), (int)System.Math.Floor(decoration.Y)))
                problems.Add($"{decoration.Picture} is not in a room at ({decoration.X}, {decoration.Y})");

        foreach (Placement placement in Placements)
        {
            if (System.Math.Abs(placement.Right) >= 1f || System.Math.Abs(placement.Up) >= 1f)
                problems.Add($"Move the letter on the map instead of placing ({placement.Area.X}, {placement.Area.Y}) a whole tile away");
            if (Cells().Where(placement.Area.Contains).All(c => Layout.At(c) == LevelLayout.Floor || !IsOpen(c)))
                problems.Add($"There is nothing to place at ({placement.Area.X}, {placement.Area.Y})");
        }
        problems.AddRange(Squeezes());
        return problems;

        void CheckTexts(char letter, int texts)
        {
            int count = Layout.Find(letter).Count;
            if (count != texts) problems.Add($"{count} '{letter}' on the map, but {texts} texts for them");
        }
    }
}
