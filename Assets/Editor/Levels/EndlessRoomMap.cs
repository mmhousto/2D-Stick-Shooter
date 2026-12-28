using System;
using System.Collections.Generic;
using System.Linq;

// One room of Endless as a text map. Edit the maps in LabRooms, then run ZombSquare > Build Endless Rooms.
// The letters are those of the story levels, with these on top:
//   D  a way out, three tiles in the outer wall. A room next to it opens it, or a wall closes it.
//   E  a place where a zombie can wait     V  where the waves of the lockdown come in
//   $  a place for ammo, health or a weapon
//   R  the inner door of a mantrap: a safe room has one behind each way out, with a few tiles between them
//   P  where players come in               Z  the lockdown terminal     T  the upgrade terminal
//   X and O that touch are one pile. A run leaves some of the piles out.
public class EndlessRoomMap
{
    public const char Door = 'D', Loot = '$', Upgrades = 'T', InnerDoor = 'R';
    public const string Piles = "XO";
    private const string Known = "#.DCdsbrNMYIJXOEV$PZTR";
    private const int DoorLength = 3;
    // So that a whole team fits between the doors
    private const int ShortestMantrap = 5;
    private const int FewestEnemies = 8, FewestWaveSpawns = 6, FewestLoot = 2;
    // They appear when a player comes close to the room, nobody should stand in the door then
    private const int EnemiesFromDoor = 3;

    public readonly string Name;
    public readonly RoomKind Kind;
    public readonly string Floor;
    public readonly LevelLayout Layout;

    public EndlessRoomMap(string name, RoomKind kind, string floor, params string[] map)
    {
        Name = name;
        Kind = kind;
        Floor = floor;
        Layout = new LevelLayout(map);
    }

    public EndlessRoomMap Mirrored() => new EndlessRoomMap(Name, Kind, Floor, Layout.Map.Select(row => new string(row.Reverse().ToArray())).ToArray());

    // For the parts of the level builder that make both
    public LevelDefinition AsLevel(string look) => new LevelDefinition
    {
        Name = look,
        Layout = Layout,
        Floors = new[] { new LevelDefinition.Floor(Floor, 1, 1, Layout.Width - 2, Layout.Height - 2, hasWalls: true) }
    };

    public List<(RoomDoor door, List<LevelLayout.Cell> cells)> Doors()
    {
        List<(RoomDoor, List<LevelLayout.Cell>)> doors = new List<(RoomDoor, List<LevelLayout.Cell>)>();
        foreach (List<LevelLayout.Cell> group in Layout.Groups(Door))
        {
            List<LevelLayout.Cell> cells = group.OrderBy(c => c.X).ThenBy(c => c.Y).ToList();
            LevelLayout.Cell middle = cells[cells.Count / 2];
            Side side = middle.X == 0 ? Side.West : middle.X == Layout.Width - 1 ? Side.East : middle.Y == 0 ? Side.North : Side.South;
            doors.Add((new RoomDoor { side = side, at = side == Side.West || side == Side.East ? middle.Y : middle.X }, cells));
        }
        return doors;
    }

    // The second door behind a way out, null where there is none
    public List<LevelLayout.Cell> InnerDoorOf(RoomDoor door)
    {
        bool isLeft = door.side == Side.West;
        return Layout.Groups(InnerDoor).FirstOrDefault(group => group.All(c => Math.Abs(c.Y - door.at) <= 1 && c.X < Layout.Width / 2 == isLeft));
    }

    public RoomShape Shape() => new RoomShape
    {
        Name = Name, Kind = Kind, Width = Layout.Width, Height = Layout.Height,
        Loot = Layout.Find(Loot).Count, Doors = Doors().Select(d => d.door).ToArray()
    };

    // Every problem found, empty when the room is fine
    public List<string> Validate()
    {
        List<string> problems = new List<string>();
        void Check(bool ok, string problem) { if (!ok) problems.Add($"{Name}: {problem}"); }

        Check(Layout.Map.All(row => row.Length == Layout.Width), "all rows need the same length");
        Check(Layout.Map.All(row => row.All(letter => Known.IndexOf(letter) >= 0)), "there is a letter it cannot have");
        if (problems.Count > 0) return problems;

        bool IsOutside(LevelLayout.Cell c) => c.X == 0 || c.Y == 0 || c.X == Layout.Width - 1 || c.Y == Layout.Height - 1;
        for (int y = 0; y < Layout.Height; y++)
            for (int x = 0; x < Layout.Width; x++)
            {
                LevelLayout.Cell cell = new LevelLayout.Cell(x, y);
                char letter = Layout.At(cell);
                Check(IsOutside(cell) ? letter == LevelLayout.Wall || letter == Door : letter != Door, $"'{letter}' at {cell} is wrong for the outer wall, or a door is not in it");
            }

        List<(RoomDoor door, List<LevelLayout.Cell> cells)> doors = Doors();
        foreach ((RoomDoor door, List<LevelLayout.Cell> cells) in doors)
        {
            Check(cells.Count == DoorLength && (cells.All(c => c.X == cells[0].X) || cells.All(c => c.Y == cells[0].Y)), $"the door in the {door.side} must be {DoorLength} tiles in a row");
            int length = door.side == Side.West || door.side == Side.East ? Layout.Height : Layout.Width;
            Check(door.at >= DoorLength && door.at < length - DoorLength, $"the door in the {door.side} is too close to a corner");
        }
        Check(doors.Select(d => d.door.side).Distinct().Count() == doors.Count, "only one door on each side");
        foreach (Side side in new[] { Side.West, Side.East }) Check(doors.Any(d => d.door.side == side), $"it needs a door in the {side}");
        if (problems.Count > 0) return problems;

        CheckShape(LevelLayout.Pod, 2, 2);
        CheckShape(LevelLayout.Generator, 2, 3);
        CheckShape(LevelLayout.Pillar, 2, 2);
        CheckShape(LevelLayout.MedicalCabinet, 1, 3);
        CheckShape(LevelLayout.FuseCabinet, 1, 3);
        void CheckShape(char letter, int width, int height)
        {
            foreach (List<LevelLayout.Cell> group in Layout.Groups(letter))
                Check(group.Count == width * height && group.All(new LevelLayout.Rect(group[0].X, group[0].Y, width, height).Contains), $"the '{letter}' at {group[0]} must be {width}x{height} tiles");
        }
        foreach (char letter in new[] { LevelLayout.Desk, LevelLayout.Shelf, LevelLayout.Bed })
            foreach (List<LevelLayout.Cell> group in Layout.Groups(letter))
                Check(group.Count % 2 == 0 && (group.All(c => c.X == group[0].X) || group.All(c => c.Y == group[0].Y)), $"the '{letter}' at {group[0]} must be a straight row of an even number of tiles");

        // Nobody can shoot out of a safe room
        int innerDoors = 0;
        foreach ((RoomDoor door, List<LevelLayout.Cell> cells) in doors.Where(d => Kind == RoomKind.Safe))
        {
            List<LevelLayout.Cell> inner = InnerDoorOf(door);
            bool isRight = inner != null && inner.Count == DoorLength && inner.All(c => c.X == inner[0].X) && Math.Abs(inner[0].X - cells[0].X) >= ShortestMantrap;
            Check(isRight, $"the door in the {door.side} needs an inner door in the same rows, at least {ShortestMantrap} tiles further in");
            if (!isRight) continue;
            innerDoors++;
            for (int x = Math.Min(inner[0].X, cells[0].X) + 1; x < Math.Max(inner[0].X, cells[0].X); x++)
                Check(Enumerable.Range(0, Layout.Height).All(y => Layout.At(new LevelLayout.Cell(x, y)) == (Math.Abs(y - door.at) <= 1 ? LevelLayout.Floor : LevelLayout.Wall)), $"the mantrap in the {door.side} must be empty, with walls above and below");
        }
        Check(Layout.Groups(InnerDoor).Count == innerDoors, "it has an inner door that belongs to no way out");

        CheckCount(LevelLayout.Enemy, Kind == RoomKind.Explore, FewestEnemies);
        CheckCount(Loot, Kind == RoomKind.Explore, FewestLoot);
        CheckCount(LevelLayout.LockdownSpawn, Kind == RoomKind.Lockdown, FewestWaveSpawns);
        CheckCount(LevelLayout.PlayerSpawn, Kind != RoomKind.Explore, 4);
        CheckCount(LevelLayout.LockdownTerminal, Kind == RoomKind.Lockdown, 1);
        CheckCount(Upgrades, Kind == RoomKind.Safe, 1);
        void CheckCount(char letter, bool isNeeded, int fewest)
        {
            int count = Layout.Find(letter).Count;
            Check(isNeeded ? count >= fewest : count == 0, isNeeded ? $"it needs at least {fewest} of '{letter}'" : $"'{letter}' does not belong in there");
        }
        // Their other sides would never open
        if (Kind != RoomKind.Explore) Check(doors.Count == 2, "it can only have doors in the west and in the east");
        foreach (LevelLayout.Cell enemy in Layout.Find(LevelLayout.Enemy))
            Check(doors.SelectMany(d => d.cells).All(c => (c.X - enemy.X) * (c.X - enemy.X) + (c.Y - enemy.Y) * (c.Y - enemy.Y) >= EnemiesFromDoor * EnemiesFromDoor), $"the zombie at {enemy} stands in a door");

        // With all piles, without any, and each of them gone
        List<List<LevelLayout.Cell>> piles = Layout.GroupsOfAny(Piles);
        CheckWalking(Layout, "");
        if (piles.Count > 0) CheckWalking(Without(piles.SelectMany(p => p)), " without its piles");
        foreach (List<LevelLayout.Cell> pile in piles) CheckWalking(Without(pile), $" without the pile at {pile[0]}");
        void CheckWalking(LevelLayout layout, string when)
        {
            foreach (string squeeze in new LevelDefinition { Layout = layout }.Squeezes()) Check(false, squeeze + when);
            HashSet<LevelLayout.Cell> reached = WalkFrom(layout, doors[0].cells[1]);
            foreach (LevelLayout.Cell cell in layout.FindAny(".DEV$PZTR")) Check(reached.Contains(cell), $"{cell} cannot be reached without breaking or jumping over something{when}");
        }
        return problems.Distinct().ToList();
    }

    private LevelLayout Without(IEnumerable<LevelLayout.Cell> cells)
    {
        HashSet<LevelLayout.Cell> gone = new HashSet<LevelLayout.Cell>(cells);
        return new LevelLayout(Layout.Map.Select((row, y) => new string(row.Select((letter, x) => gone.Contains(new LevelLayout.Cell(x, y)) ? LevelLayout.Floor : letter).ToArray())).ToArray());
    }

    private static HashSet<LevelLayout.Cell> WalkFrom(LevelLayout layout, LevelLayout.Cell start)
    {
        const string InTheWay = "# CdsbrNMYIJXO";
        HashSet<LevelLayout.Cell> reached = new HashSet<LevelLayout.Cell> { start };
        Queue<LevelLayout.Cell> open = new Queue<LevelLayout.Cell>(reached);
        while (open.Count > 0)
        {
            LevelLayout.Cell c = open.Dequeue();
            foreach (LevelLayout.Cell next in new[] { new LevelLayout.Cell(c.X + 1, c.Y), new LevelLayout.Cell(c.X - 1, c.Y), new LevelLayout.Cell(c.X, c.Y + 1), new LevelLayout.Cell(c.X, c.Y - 1) })
                if (InTheWay.IndexOf(layout.At(next)) < 0 && reached.Add(next)) open.Enqueue(next);
        }
        return reached;
    }
}
