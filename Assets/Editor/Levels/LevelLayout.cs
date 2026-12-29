using System;
using System.Collections.Generic;
using System.Linq;

// A story level as a text map, plus the rules every map has to follow.
// Plain C# on purpose: the pull request checks run these rules without needing Unity.
//
// Column x counts from the left, row y from the top (north).
public class LevelLayout
{
    public const char Wall = '#', Floor = '.', Nothing = ' ';
    public const char PlayerSpawn = 'P', Exit = 'G';
    // Low things to jump over. They only differ in looks.
    public const char LowCrate = 'C', Desk = 'd', Shelf = 's', Bed = 'b', Barrier = 'r';
    public const string LowObstacles = "Cdsbzr";
    // Solid like a wall. Pillars and cabinets also block light like one.
    public const char Pod = 'N', Generator = 'M', Pillar = 'Y', MedicalCabinet = 'I', FuseCabinet = 'J';
    public const char BreakableCrate = 'X', Barrel = 'O', CrackedWall = 'W';
    // Glass breaks when shot. A valve fills its room with gas. A sleeper takes the place of one b and lies in that bed.
    public const char Window = '=', GasValve = 'v', Sleeper = 'z';
    public const char Button = 'B', ButtonDoor = 'D';
    public const char Keycard = 'K', KeycardDoor = 'L';
    public const char PowerSwitch = 'S', PowerDoor = 'Q';
    public const char LockdownTerminal = 'Z', LockdownDoor = 'R', LockdownSpawn = 'V';
    public const char HealthStation = 'H', StoryTerminal = 'T', Hint = '?', Cache = '$';
    public const char WeaponPickup = 'w', AmmoBox = 'A';
    public const char Enemy = 'E', FastEnemy = 'F', DupeEnemy = 'U', ArmorEnemy = '@', ShieldedEnemy = '&';
    // The same three with armor on
    public const char FastArmorEnemy = '1', DupeArmorEnemy = '2', ShieldedArmorEnemy = '3';
    public const char BlastEnemy = 'x';
    // A car burns and explodes when shot, its wreck stays. Explosions light fuel. A dumpster rolls to the right when shoved from the left.
    public const char Car = 'c', Fuel = 'f', Dumpster = 'q', StreetLamp = 'l';

    // A track runs from wall to wall, trains kill everybody on it. A pipe on a wall fills the way across from it with steam once shot.
    // A fuse box switches the lights on in its dark room, see LevelDefinition.DarkRooms.
    public const char Track = 't', SteamPipe = 'p', FuseBox = 'u';
    // Turrets change sides at the terminal of their room. Lasers go off once every emitter closest to them is shot, which works through them.
    // Plates open their door when all are down at once. A dumpster has to be able to roll onto one of them, for those who play alone.
    public const char Turret = 'i', TurretTerminal = 'j', Laser = 'g', Emitter = 'e', Plate = 'o', PlateDoor = 'a';
    // The boss wakes up at the lockdown terminal of its room. The exit only works once somebody took the cure.
    public const char Boss = 'm', Cure = 'k';
    // Shallow water slows everybody down. Nobody gets through deep water, but shots fly over it. A torn cable next to shallow water
    // puts its whole pool under current now and then, or when it is shot.
    public const char ShallowWater = '~', DeepWater = ',', TornCable = 'n';
    // A crane drops a container on the zone closest to it. In deep water it stays as a bridge, on land it only crushes what is below it.
    public const char Crane = 'y', DropZone = '%', Bridge = '+';
    public const char Container = '4';
    // A way through a wall that looks like a damaged wall. Something low has to stand in front of it.
    public const char HiddenPassage = 'h';
    // Weapons and other things for those who look behind the furniture, see LevelDefinition.HiddenWeapons and Relics
    public const char HiddenWeapon = '!', Relic = '*';
    // All of them belong into LevelDefinition.SecretRooms
    public const string Secrets = "$!*";
    // Zombies keep coming out of it until it is destroyed. Never in the way, nobody has to destroy it.
    public const char Nest = '5';
    // Shot from the front, a coupling leaves everything to its left behind and opens the next coupling door to its right.
    // It sits in the wall next to the way through, which shuts. Nothing that is still needed may stay behind.
    public const char Coupling = '6', CouplingDoor = '7';
    // The lever opens the door in the outer wall that is closest to it. It pulls everything in its car towards it.
    public const char SideLever = '8', SideDoor = '9';
    // Goes off below whoever steps on it, or when it is shot
    public const char Mine = ':';
    // The lamp of a searchlight, see LevelDefinition.Searchlights
    public const char SearchLamp = '0';
    public const int DropLength = 6, DropWidth = 3;
    public const int TrackHeight = 4;
    public const int SteamWidth = 3;

    // How far a barrel reaches, in tiles. The barrel in the game uses the same number.
    public const float BlastRadius = 3f;

    // How far a dumpster rolls, in tiles. The dumpster in the game uses the same number.
    public const int DumpsterRoll = 5;

    // Between rooms anything narrower than this is a squeeze
    public const int MinimumOpening = 3;

    private const string Solid = "#XWDLQRONMYIJ=cqlpigea,+ny456790";
    private const string Known = "#. PGCdsbrNMYIJXOWBDKLSQZRVHT?$wAEFU@&=vzcfqltpuijgeoamk123x~,nyh%+4!*56789:0";
    // These do not stop a bullet
    private const string ShotOver = "g,+";
    public const string Enemies = "EFU@&123x";

    public readonly struct Cell : IEquatable<Cell>
    {
        public readonly int X, Y;
        public Cell(int x, int y) { X = x; Y = y; }
        public bool Equals(Cell other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is Cell other && Equals(other);
        public override int GetHashCode() => X * 397 ^ Y;
        public override string ToString() => $"({X}, {Y})";
    }

    public readonly struct Rect
    {
        public readonly int X, Y, Width, Height;
        public Rect(int x, int y, int width, int height) { X = x; Y = y; Width = width; Height = height; }
        public bool Contains(Cell c) => c.X >= X && c.X < X + Width && c.Y >= Y && c.Y < Y + Height;
    }

    // Enemies inside a room wait until a player comes near it
    public class Room
    {
        public readonly string Name;
        public readonly Rect Area;
        public Room(string name, int x, int y, int width, int height)
        {
            Name = name;
            Area = new Rect(x, y, width, height);
        }
    }

    public readonly string[] Map;
    public readonly Room[] Rooms;
    public int Width { get; }
    public int Height => Map.Length;

    public LevelLayout(string[] map, params Room[] rooms)
    {
        Map = map;
        Rooms = rooms;
        Width = map.Length == 0 ? 0 : map.Max(row => row.Length);
    }

    public char At(int x, int y)
    {
        return y < 0 || y >= Map.Length || x < 0 || x >= Map[y].Length ? Nothing : Map[y][x];
    }

    public char At(Cell cell) => At(cell.X, cell.Y);

    // Left to right, top to bottom, so texts can be listed in map order
    public List<Cell> Find(char letter) => FindAny(letter.ToString());

    public List<Cell> FindAny(string letters)
    {
        List<Cell> found = new List<Cell>();
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Map[y].Length; x++)
                if (letters.IndexOf(Map[y][x]) >= 0) found.Add(new Cell(x, y));
        return found;
    }

    // Touching cells with the same letter are one object, a door or a cracked wall for example
    public List<List<Cell>> Groups(char letter) => GroupsOfAny(letter.ToString());

    public List<List<Cell>> GroupsOfAny(string letters)
    {
        List<List<Cell>> groups = new List<List<Cell>>();
        HashSet<Cell> open = new HashSet<Cell>(FindAny(letters));
        foreach (Cell start in FindAny(letters))
        {
            if (!open.Remove(start)) continue;
            List<Cell> group = new List<Cell> { start };
            for (int i = 0; i < group.Count; i++)
                foreach (Cell next in Neighbours(group[i]))
                    if (open.Remove(next)) group.Add(next);
            groups.Add(group);
        }
        return groups;
    }

    // Desks are two tiles long. One of the two can be a log (T), which then lies on it.
    public const string DeskParts = "dT";
    public const string BedParts = "bz";

    // Cuts rows of furniture into pieces of a given length
    public List<List<Cell>> Pieces(string letters, int length)
    {
        List<List<Cell>> pieces = new List<List<Cell>>();
        foreach (List<Cell> group in GroupsOfAny(letters))
            for (int i = 0; i + length <= group.Count; i += length)
                pieces.Add(group.GetRange(i, length));
        return pieces;
    }

    // Covers every wall with as few rectangles as is simple to find. Each one becomes a shadow caster.
    public List<Rect> WallRects() => Cover(Find(Wall));

    public static List<Rect> Cover(List<Cell> cells)
    {
        List<Rect> rects = new List<Rect>();
        HashSet<Cell> open = new HashSet<Cell>(cells);
        foreach (Cell start in cells)
        {
            if (!open.Contains(start)) continue;

            int width = 1;
            while (open.Contains(new Cell(start.X + width, start.Y))) width++;
            int height = 1;
            while (Enumerable.Range(start.X, width).All(x => open.Contains(new Cell(x, start.Y + height)))) height++;

            // A single column reads better as one tall wall than as many short rows
            int tall = 1;
            while (open.Contains(new Cell(start.X, start.Y + tall))) tall++;
            if (tall > width * height)
            {
                width = 1;
                height = tall;
            }

            Rect rect = new Rect(start.X, start.Y, width, height);
            open.RemoveWhere(rect.Contains);
            rects.Add(rect);
        }
        return rects;
    }

    // Everything a team can reach, playing by the rules. Leave letters out to ask "what if this was not usable?"
    public HashSet<Cell> Reachable(string ignore = "")
    {
        HashSet<Cell> opened = new HashSet<Cell>();
        List<Cell> switches = Find(PowerSwitch);
        while (true)
        {
            HashSet<Cell> reached = Flood(opened);
            bool Has(char letter) => !ignore.Contains(letter) && Find(letter).Any(reached.Contains);

            HashSet<Cell> next = new HashSet<Cell>(opened);
            if (Has(Button)) next.UnionWith(Find(ButtonDoor));
            if (Has(Keycard)) next.UnionWith(Find(KeycardDoor));
            if (Has(LockdownTerminal)) next.UnionWith(Find(LockdownDoor));
            if (!ignore.Contains(PowerSwitch) && switches.Count > 0 && switches.All(reached.Contains))
                next.UnionWith(Find(PowerDoor));
            if (!ignore.Contains(Plate) && Find(Plate).Count > 0 && Find(Plate).All(reached.Contains)) next.UnionWith(Find(PlateDoor));
            if (!ignore.Contains(Emitter))
                foreach (List<Cell> laser in Groups(Laser))
                    if (EmittersOf(laser).All(e => CanBeShot(e, reached))) next.UnionWith(laser);
            // Gone once shot, like the crates
            if (!ignore.Contains(Emitter)) next.UnionWith(Find(Emitter).Where(e => CanBeShot(e, reached)));

            // Crates, barrels and glass go once somebody can shoot them
            foreach (char letter in new[] { BreakableCrate, Barrel, Window })
                if (!ignore.Contains(letter)) next.UnionWith(Find(letter).Where(c => Neighbours(c).Any(reached.Contains)));

            if (!ignore.Contains(Coupling))
                foreach (Cell coupling in Find(Coupling))
                    if (CanBeShot(coupling, reached, true)) next.UnionWith(DoorOf(coupling));

            if (!ignore.Contains(Crane))
                foreach (List<Cell> bridge in Groups(Bridge))
                    if (CranesOf(bridge).Any(c => Neighbours(c).Any(reached.Contains))) next.UnionWith(bridge);

            // Only from the left. All of it moves, so nothing is left in the gap.
            if (!ignore.Contains(Dumpster))
                foreach (List<Cell> dumpster in Groups(Dumpster))
                    if (dumpster.Any(c => reached.Contains(new Cell(c.X - 1, c.Y)))) next.UnionWith(dumpster);

            foreach (Cell barrel in Find(Barrel).Where(next.Contains))
                foreach (List<Cell> wall in Groups(CrackedWall))
                    if (wall.Any(c => Distance(c, barrel) <= BlastRadius)) next.UnionWith(wall);

            if (next.Count == opened.Count) return reached;
            opened = next;
        }
    }

    // Those that are closer to it than to any other laser
    public List<Cell> EmittersOf(List<Cell> laser)
    {
        List<List<Cell>> all = Groups(Laser);
        return Find(Emitter).Where(e => Closest(e, all)[0].Equals(laser[0])).ToList();
    }

    private static List<Cell> Closest(Cell cell, List<List<Cell>> groups) => groups.OrderBy(g => g.Min(c => Distance(c, cell))).First();

    // The console for each place a container can fall on
    public List<Cell> CranesOf(List<Cell> zone)
    {
        List<List<Cell>> all = DropZones();
        return Find(Crane).Where(c => Closest(c, all)[0].Equals(zone[0])).ToList();
    }

    public List<List<Cell>> DropZones() => Groups(DropZone).Concat(Groups(Bridge)).ToList();

    // Where its zombies come out: the free tiles next to it
    public List<Cell> NestExits(List<Cell> nest) => nest.SelectMany(Neighbours).Distinct().Where(c => At(c) == Floor).ToList();

    // The one it opens: the next to its right
    public List<Cell> DoorOf(Cell coupling) => Groups(CouplingDoor).Where(d => d[0].X > coupling.X).OrderBy(d => d[0].X).FirstOrDefault() ?? new List<Cell>();

    // The way through next to a coupling, from one wall to the other
    public List<Cell> ShutterOf(Cell coupling)
    {
        List<Cell> shutter = new List<Cell>();
        foreach (int step in new[] { -1, 1 })
            for (Cell c = new Cell(coupling.X, coupling.Y + step); At(c) != Wall && At(c) != Nothing; c = new Cell(c.X, c.Y + step)) shutter.Add(c);
        return shutter;
    }

    // The levers of a door in the side
    public List<Cell> LeversOf(List<Cell> door)
    {
        List<List<Cell>> all = Groups(SideDoor);
        return Find(SideLever).Where(c => Closest(c, all)[0].Equals(door[0])).ToList();
    }

    // Shallow water, with everybody who stands in it. An enemy or a hint does not dry its tile.
    public List<List<Cell>> Pools()
    {
        List<List<Cell>> pools = Groups(ShallowWater);
        foreach (Cell cell in FindAny(Enemies + LockdownSpawn + Hint))
        {
            if (Neighbours(cell).Count(c => At(c) == ShallowWater) < 3) continue;
            // Sometimes the only thing between two parts of it
            List<List<Cell>> touching = pools.Where(p => p.Any(Neighbours(cell).Contains)).ToList();
            foreach (List<Cell> other in touching.Skip(1))
            {
                touching[0].AddRange(other);
                pools.Remove(other);
            }
            touching[0].Add(cell);
        }
        return pools;
    }

    public List<List<Cell>> PoolsNextTo(Cell cable) => Pools().Where(p => p.Any(Neighbours(cable).Contains)).ToList();

    // The way in that a hidden passage leads through, and what stands in front of it
    public bool IsCovered(List<Cell> passage)
    {
        return new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Any(side =>
            passage.All(c => LowObstacles.IndexOf(At(c.X + side.Item1, c.Y + side.Item2)) >= 0));
    }

    // In a straight line from where somebody can stand. Lasers do not stop bullets.
    public bool CanBeShot(Cell target, HashSet<Cell> reached, bool onlyFromTheRight = false)
    {
        foreach ((int x, int y) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Take(onlyFromTheRight ? 1 : 4))
            for (Cell c = new Cell(target.X + x, target.Y + y); ShotOver.IndexOf(At(c)) >= 0 || At(c) != Nothing && Solid.IndexOf(At(c)) < 0; c = new Cell(c.X + x, c.Y + y))
                if (reached.Contains(c)) return true;
        return false;
    }

    // The same map with a wall around every mine
    private LevelLayout WithoutMines()
    {
        List<Cell> mines = Find(Mine);
        return new LevelLayout(Map.Select((row, y) => new string(row.Select((letter, x) =>
            letter == Mine || letter == Floor && mines.Any(m => Math.Abs(m.X - x) <= 1 && Math.Abs(m.Y - y) <= 1) ? Wall : letter).ToArray())).ToArray());
    }

    // Where a dumpster stops, always to the right
    public static List<Cell> AfterRolling(List<Cell> dumpster) => dumpster.Select(c => new Cell(c.X + DumpsterRoll, c.Y)).ToList();

    // What a pipe fills: from its wall across to the next one. Null when it does not hang on a wall like it should.
    public Rect? SteamFrom(Cell pipe)
    {
        List<Cell> walls = Neighbours(pipe).Where(c => At(c) == Wall).ToList();
        if (walls.Count != 1) return null;

        int stepX = pipe.X - walls[0].X, stepY = pipe.Y - walls[0].Y;
        int length = 0;
        while (At(pipe.X + stepX * (length + 1), pipe.Y + stepY * (length + 1)) != Wall)
            if (++length > Width + Height) return null;
        if (length == 0) return null;

        int side = SteamWidth / 2;
        Rect steam = stepX == 0
            ? new Rect(pipe.X - side, stepY > 0 ? pipe.Y + 1 : pipe.Y - length, SteamWidth, length)
            : new Rect(stepX > 0 ? pipe.X + 1 : pipe.X - length, pipe.Y - side, length, SteamWidth);
        return Find(Wall).Any(steam.Contains) ? (Rect?)null : steam;
    }

    // Every problem found, empty when the level is fine
    public List<string> Validate()
    {
        List<string> problems = new List<string>();
        void Check(bool ok, string problem) { if (!ok) problems.Add(problem); }

        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Map[y].Length; x++)
                Check(Known.IndexOf(Map[y][x]) >= 0, $"Unknown letter '{Map[y][x]}' at ({x}, {y})");

        Check(Find(PlayerSpawn).Count == 4, "A level needs 4 player spawns (P), one per co-op player");
        Check(Groups(Exit).Count == 1, "A level needs exactly one exit area (G)");
        Check(Find(LockdownTerminal).Count == 0 || Find(LockdownSpawn).Count > 0, "A lockdown (Z) needs enemy spawns (V)");
        CheckPair(Button, ButtonDoor);
        CheckPair(Keycard, KeycardDoor);
        CheckPair(PowerSwitch, PowerDoor);
        CheckPair(LockdownTerminal, LockdownDoor);
        CheckPair(Plate, PlateDoor);
        CheckPair(Emitter, Laser);
        // The other way round depends on the level, see LevelDefinition.KeepsItsTurrets
        Check(Find(TurretTerminal).Count == 0 || Find(Turret).Count > 0, $"'{TurretTerminal}' needs a '{Turret}'");
        CheckPair(Coupling, CouplingDoor);
        CheckPair(SideLever, SideDoor);
        void CheckPair(char key, char door) => Check(Find(key).Count > 0 == Find(door).Count > 0, $"'{key}' and '{door}' only work together");

        foreach (char single in new[] { Button, ButtonDoor, Keycard, KeycardDoor, PowerDoor, LockdownTerminal, LockdownDoor, PlateDoor, Boss, Cure })
            Check(Groups(single).Count <= 1, $"Only one '{single}' is supported per level");

        // Open floor next to nothing is a hole in the outer wall
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Map[y].Length; x++)
                if (Map[y][x] != Wall && Map[y][x] != Nothing && Map[y][x] != SideDoor)
                    Check(Neighbours(new Cell(x, y)).All(c => At(c) != Nothing), $"The outer wall is open at ({x}, {y})");

        HashSet<Cell> reached = Reachable();
        foreach (char letter in Known.Where(l => Solid.IndexOf(l) < 0 && l != Nothing && l != Floor))
            foreach (Cell cell in Find(letter))
                Check(reached.Contains(cell), $"'{letter}' at {cell} cannot be reached");

        foreach (List<Cell> wall in Groups(CrackedWall))
            Check(Find(Barrel).Any(b => wall.Any(c => Distance(c, b) <= BlastRadius)), $"No barrel can break the cracked wall at {wall[0]}");

        // These have pictures of a fixed size
        CheckShape(Pod, 2, 2);
        CheckShape(Generator, 2, 3);
        CheckShape(Pillar, 2, 2);
        CheckShape(MedicalCabinet, 1, 3);
        CheckShape(FuseCabinet, 1, 3);
        CheckShape(Dumpster, 2, 3);
        foreach (List<Cell> car in Groups(Car))
            Check(car.Count == 8 && (car.All(new Rect(car[0].X, car[0].Y, 4, 2).Contains) || car.All(new Rect(car[0].X, car[0].Y, 2, 4).Contains)),
                $"The car at {car[0]} must be 4x2 or 2x4 tiles");
        foreach (List<Cell> dumpster in Groups(Dumpster))
            Check(dumpster.All(c => Enumerable.Range(1, DumpsterRoll).Select(i => new Cell(c.X + i, c.Y)).All(next => At(next) == Floor || At(next) == Dumpster || At(next) == Plate)),
                $"The dumpster at {dumpster[0]} needs {DumpsterRoll} free tiles to roll to the right");
        foreach (Cell mine in Find(Mine))
        {
            // Not a trap, and nothing that is over before anybody comes
            Check(Find(PlayerSpawn).All(c => Distance(c, mine) > BlastRadius + 1f), $"The mine at {mine} is too close to where the players start");
            Check(FindAny(Enemies + LockdownSpawn).All(c => Distance(c, mine) >= 2f), $"Somebody already stands on the mine at {mine}");
        }
        if (Find(Mine).Count > 0)
            Check(WithoutMines().Reachable().Any(c => At(c) == Exit), "Nobody gets to the exit without stepping on a mine");
        foreach (List<Cell> fuel in Groups(Fuel))
            Check(Find(Barrel).Any(b => fuel.Any(c => Distance(c, b) <= BlastRadius))
                || Groups(Car).Any(car => fuel.Any(c => DistanceToMiddle(c, car) <= BlastRadius)), $"No barrel or car can light the fuel at {fuel[0]}");
        CheckShape(Turret, 2, 2);
        CheckShape(Nest, 2, 2);
        foreach (List<Cell> nest in Groups(Nest))
        {
            Check(Rooms.Count(r => nest.All(r.Area.Contains)) == 1, $"The nest at {nest[0]} must be in exactly one room");
            Check(NestExits(nest).Count(reached.Contains) >= 2, $"The nest at {nest[0]} needs free floor around it that can be reached");
        }
        CheckShape(Plate, 2, 2);
        Check(Groups(Plate).Count != 1, "One plate (o) alone is just a button, use two");
        Check(Find(Plate).Count == 0 || Groups(Dumpster).Any(d => Groups(Plate).Any(p => p.Any(c => DistanceToMiddle(c, AfterRolling(d)) < 0.8))),
            "Nobody alone can hold down all plates (o), a dumpster has to stop on one of them");
        foreach (List<Cell> laser in Groups(Laser))
        {
            Check(laser.All(c => c.X == laser[0].X) || laser.All(c => c.Y == laser[0].Y), $"The laser at {laser[0]} must be a straight line");
            Check(EmittersOf(laser).Count > 0, $"The laser at {laser[0]} has no emitter (e)");
        }
        foreach (List<Cell> track in Groups(Track))
        {
            Rect area = new Rect(track[0].X, track[0].Y, track.Max(c => c.X) - track[0].X + 1, TrackHeight);
            Check(track.Count == area.Width * area.Height && track.All(area.Contains), $"The track at {track[0]} must be a straight strip of {TrackHeight} rows");
            Check(Enumerable.Range(area.Y, TrackHeight).All(y => At(area.X - 1, y) == Wall && At(area.X + area.Width, y) == Wall),
                $"The track at {track[0]} must run from wall to wall");
        }
        foreach (Cell pipe in Find(SteamPipe))
        {
            Rect? steam = SteamFrom(pipe);
            Check(steam != null, $"The steam pipe at {pipe} must hang on exactly one wall, with a way {SteamWidth} tiles wide across from it");
        }
        void CheckShape(char letter, int width, int height)
        {
            foreach (List<Cell> group in Groups(letter))
                Check(group.Count == width * height && group.All(new Rect(group[0].X, group[0].Y, width, height).Contains),
                    $"The '{letter}' at {group[0]} must be {width}x{height} tiles");
        }
        foreach (List<Cell> container in Groups(Container))
            Check(container.Count == 8 && (container.All(new Rect(container[0].X, container[0].Y, 4, 2).Contains) || container.All(new Rect(container[0].X, container[0].Y, 2, 4).Contains)),
                $"The container at {container[0]} must be 4x2 or 2x4 tiles");
        foreach (List<Cell> zone in DropZones())
        {
            Check(zone.Count == DropLength * DropWidth && (zone.All(new Rect(zone[0].X, zone[0].Y, DropLength, DropWidth).Contains) || zone.All(new Rect(zone[0].X, zone[0].Y, DropWidth, DropLength).Contains)),
                $"The drop zone at {zone[0]} must be {DropLength}x{DropWidth} or {DropWidth}x{DropLength} tiles");
            Check(CranesOf(zone).Count == 1, $"The drop zone at {zone[0]} needs exactly one crane (y)");
        }
        Check(Find(Crane).Count == 0 || DropZones().Count > 0, "A crane (y) needs a place to drop its container on (% or +)");
        foreach (Cell crane in Find(Crane))
            Check(Neighbours(crane).Any(reached.Contains), $"The crane at {crane} cannot be reached");
        foreach (Cell cable in Find(TornCable))
            Check(PoolsNextTo(cable).Count == 1, $"The torn cable at {cable} must hang into exactly one pool of shallow water");
        foreach (List<Cell> pool in Pools())
            Check(Find(TornCable).Count(c => pool.Any(Neighbours(c).Contains)) <= 1, $"The pool at {pool[0]} has more than one torn cable");
        foreach (List<Cell> passage in Groups(HiddenPassage))
        {
            Check(passage.All(c => c.X == passage[0].X) || passage.All(c => c.Y == passage[0].Y), $"The hidden passage at {passage[0]} must be a straight line");
            Check(IsCovered(passage), $"Something to jump over has to stand in front of all of the hidden passage at {passage[0]}");
        }
        foreach (Cell coupling in Find(Coupling))
        {
            List<Cell> shutter = ShutterOf(coupling);
            Check(shutter.Count >= MinimumOpening, $"The coupling at {coupling} must sit in the wall next to a way through");
            for (int y = 0; y < Height; y++)
            {
                Cell cell = new Cell(coupling.X, y);
                Check(At(cell) == Wall || At(cell) == Nothing || cell.Equals(coupling) || shutter.Contains(cell), $"There is a second way past the coupling at {coupling}");
            }
            Check(DoorOf(coupling).Count > 0 && !Find(Coupling).Any(c => !c.Equals(coupling) && DoorOf(c).SequenceEqual(DoorOf(coupling))),
                $"The coupling at {coupling} needs a door (7) of its own to its right");
            // Who still needs it cannot go back
            foreach ((char key, char door) in new[] { (Button, ButtonDoor), (Keycard, KeycardDoor), (PowerSwitch, PowerDoor), (LockdownTerminal, LockdownDoor), (Plate, PlateDoor), (Cure, Exit) })
                Check(!Find(key).Any(c => c.X < coupling.X) || !Find(door).Any(c => c.X >= coupling.X), $"'{key}' stays behind at the coupling at {coupling}, but '{door}' does not");
        }
        foreach (List<Cell> door in Groups(SideDoor))
        {
            Check(door.All(c => c.Y == door[0].Y), $"The side door at {door[0]} must be a straight line along the train");
            Check(door.All(c => At(c.X, c.Y - 1) == Nothing) || door.All(c => At(c.X, c.Y + 1) == Nothing), $"The side door at {door[0]} must lead outside");
            Check(LeversOf(door).Count == 1, $"The side door at {door[0]} needs exactly one lever (8)");
            Check(LeversOf(door).All(l => door.All(c => Distance(l, c) >= 4)), $"The lever of the side door at {door[0]} is too close to it");
        }
        foreach (string letter in new[] { DeskParts, Shelf.ToString(), BedParts })
            foreach (List<Cell> group in GroupsOfAny(letter))
                Check(group.Count % 2 == 0 && (group.All(c => c.X == group[0].X) || group.All(c => c.Y == group[0].Y)),
                    $"The '{letter}' at {group[0]} must be a straight row of an even number of tiles");
        foreach (List<Cell> desk in Pieces(DeskParts, 2))
            Check(desk.Count(c => At(c) == StoryTerminal) <= 1, $"The desk at {desk[0]} can only hold one log");
        foreach (List<Cell> bed in Pieces(BedParts, 2))
            Check(bed.Count(c => At(c) == Sleeper) <= 1, $"Only one can sleep in the bed at {bed[0]}");

        foreach (char letter in new[] { BreakableCrate, CrackedWall, Window, ButtonDoor, KeycardDoor, PowerDoor, LockdownDoor, PlateDoor, Laser, HiddenPassage, CouplingDoor, SideDoor })
            foreach (List<Cell> opening in Groups(letter))
                Check(opening.Count >= MinimumOpening, $"The opening '{letter}' at {opening[0]} is narrower than {MinimumOpening} tiles");

        foreach (Cell enemy in Enemies.SelectMany(Find))
            Check(Rooms.Count(r => r.Area.Contains(enemy)) == 1, $"The enemy at {enemy} must be in exactly one room");

        // A door that can be walked around has no purpose
        foreach ((char key, char door) in new[] { (Button, ButtonDoor), (Keycard, KeycardDoor), (PowerSwitch, PowerDoor), (LockdownTerminal, LockdownDoor), (Plate, PlateDoor), (Emitter, Laser), (Coupling, CouplingDoor) })
            if (Find(key).Count > 0)
                Check(!Find(Exit).Any(Reachable(key.ToString()).Contains), $"The exit can be reached without using '{key}'");

        return problems;
    }

    private HashSet<Cell> Flood(HashSet<Cell> opened)
    {
        HashSet<Cell> reached = new HashSet<Cell>(Find(PlayerSpawn));
        Queue<Cell> queue = new Queue<Cell>(reached);
        while (queue.Count > 0)
            foreach (Cell next in Neighbours(queue.Dequeue()))
                if (At(next) != Nothing && (Solid.IndexOf(At(next)) < 0 || opened.Contains(next)) && reached.Add(next))
                    queue.Enqueue(next);
        return reached;
    }

    private static IEnumerable<Cell> Neighbours(Cell c)
    {
        yield return new Cell(c.X + 1, c.Y);
        yield return new Cell(c.X - 1, c.Y);
        yield return new Cell(c.X, c.Y + 1);
        yield return new Cell(c.X, c.Y - 1);
    }

    // A car explodes in its middle
    private static double DistanceToMiddle(Cell a, List<Cell> cells)
    {
        double x = a.X - cells.Average(c => c.X), y = a.Y - cells.Average(c => c.Y);
        return Math.Sqrt(x * x + y * y);
    }

    private static double Distance(Cell a, Cell b)
    {
        return Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
    }
}
