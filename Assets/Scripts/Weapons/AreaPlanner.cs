using System;
using System.Collections.Generic;
using System.Linq;

public enum RoomKind { Explore, Lockdown, Safe }
public enum Side { West, East, North, South }

// A way through the outer wall of a room, always three tiles wide. At is its middle tile, counted from the left or from the top.
[Serializable]
public struct RoomDoor
{
    public Side side;
    public int at;
}

// What the planner has to know about a room that was made by hand. Rows are counted from the top, like in the maps.
public class RoomShape
{
    public string Name = "";
    // All rooms of a sector have the same
    public string Look = "";
    public RoomKind Kind;
    public int Width, Height;
    // How many things can lie in it
    public int Loot;
    // Whether it has a hidden room in it
    public bool HasSecret;
    // Whether it is made for a fight against a boss
    public bool HasBoss;
    public RoomDoor[] Doors = new RoomDoor[0];

    public int DoorOn(Side side) => Array.FindIndex(Doors, door => door.side == side);
    // A safe room where the team chooses where to go
    public bool HasTwoWays => Doors.Count(door => door.side == Side.East) > 1;
}

public enum LootKind { Ammo, Health, Chest, Relic }

// What a team gets in the first area behind a door it has chosen
// Both are the first two at once, only the rare look has that.
public enum WayExtra { None, BetterChest, MoreScrap, Supplies, Both }

// One of the two doors at the end of a sector
public class WayOut
{
    // Its place in the doors of the safe room
    public int Door;
    // Of the whole next sector
    public string Look = "";
    public WayExtra Extra;
    // That one always has a twist. Which one is up to the EndlessRun.
    public bool IsHard;
}

public class PlannedRoom
{
    // Its place in the list of shapes
    public int Shape;
    // The tile in its top left corner
    public int X, Y;
    // The doors that lead somewhere. A wall closes the others.
    public readonly List<int> Open = new List<int>();
    public readonly List<LootKind> Loot = new List<LootKind>();
    // What is in its hidden room. Without anything nobody can find it.
    public LootKind? Secret;
    // Not on the way to the lockdown
    public bool IsAside;
}

// Rooms to explore, then the room of the lockdown, then the safe room
public class PlannedArea
{
    public int Number;
    public string Look = "";
    public readonly List<PlannedRoom> Rooms = new List<PlannedRoom>();
    public PlannedRoom Lockdown => lockdown;
    public PlannedRoom Safe => safe;
    // A boss instead of the usual lockdown
    public bool HasBoss;
    // From the door the team came through
    public WayExtra Extra;
    // Empty where there is only one way on
    public readonly List<WayOut> Ways = new List<WayOut>();
    public IEnumerable<PlannedRoom> Explore => Rooms.Where(r => r != lockdown && r != safe);

    internal PlannedRoom lockdown, safe;
}

// Puts the rooms of Endless next to each other, one area after the other. Every machine does it for itself and gets
// the same areas from the same number. Each area lies completely to the right of the one before, so they never meet
// anywhere but at the door between them.
public class AreaPlanner
{
    // Each sector ends with a boss
    public const int AreasInSector = 5;
    // Everything of the others at once. It only comes late, not in each run, and a run never has to go there.
    public const string RareLook = "GovernmentLab";
    // The third boss
    public const int FirstRareChoice = 3 * AreasInSector;
    // How often one of the doors leads there from then on, in percent
    private const int RARE = 25;
    private const int TRIES = 40;
    private const int AMMO_FOR_BOSS = 2;
    // The areas with a hidden room, in percent. Some have no place for one.
    private const int SECRETS = 64;
    // Own dice, so nothing else changes with them
    private enum Purpose { Rooms, Secrets, Ways, Look }
    // A chest twice as often as the others
    private static readonly LootKind[] IN_SECRETS = { LootKind.Chest, LootKind.Chest, LootKind.Ammo, LootKind.Health, LootKind.Relic };

    private readonly IReadOnlyList<RoomShape> shapes;
    // In the order they come, and the same without the rare one
    private readonly List<string> looks, usual;
    private readonly int seed;
    // Where the first sector is, a place in the looks
    private readonly int firstLook;
    // How many areas the run leaves out
    private readonly int start;
    private PlannedArea last;
    private WayOut chosen;

    // Only tests start in another look than the first one, see EndlessDirector.TEST_LOOK
    public AreaPlanner(IReadOnlyList<RoomShape> shapes, int seed, int firstLook = 0, int start = 0)
    {
        this.shapes = shapes;
        this.seed = seed;
        looks = LooksOf(shapes);
        usual = looks.Where(look => look != RareLook).ToList();
        this.firstLook = firstLook;
        this.start = start;
        last = Start(shapes, start);
    }

    public static List<string> LooksOf(IEnumerable<RoomShape> shapes) => shapes.Select(s => s.Look).Distinct().ToList();

    public static bool IsBossArea(int area) => area > 0 && area % AreasInSector == 0;

    // Which choice between two doors leads into an area, counted from 0. -1 for the first sector.
    public static int ChoiceBefore(int area) => (area - 1) / AreasInSector - 1;

    private static bool StartsSector(int area) => (area - 1) % AreasInSector == 0;

    // The order without a choice. Who starts later has seen enough of the first look, and comes out somewhere else each time.
    private string LookOf(int area) => area == start + 1 && start > 0 && firstLook == 0 && usual.Count > 1 ? new Dice(seed, area, (int)Purpose.Look).Pick(usual.Skip(1).ToList())
        : area <= AreasInSector ? looks[firstLook] : usual[(firstLook + (area - 1) / AreasInSector) % usual.Count];

    // Only a safe room, the same one in each run. It is area 0, or the last one that was left out.
    public static PlannedArea Start(IReadOnlyList<RoomShape> shapes, int number = 0)
    {
        PlannedArea area = new PlannedArea { Number = number };
        area.safe = new PlannedRoom { Shape = IndicesOf(shapes, RoomKind.Safe).OrderBy(i => shapes[i].HasTwoWays).First() };
        area.Look = shapes[area.safe.Shape].Look;
        area.safe.Open.Add(shapes[area.safe.Shape].DoorOn(Side.East));
        area.Rooms.Add(area.safe);
        return area;
    }

    // Way is the door the team has chosen, only used after an area with two of them
    public PlannedArea Next(int way = 0)
    {
        chosen = last.Ways.Count == 0 ? null : last.Ways[way];
        int number = last.Number + 1;
        Dice dice = new Dice(seed, number, (int)Purpose.Rooms);
        PlannedArea area = null;
        for (int i = 0; i < TRIES && area == null; i++) area = Try(number, dice, false);
        // In a straight line there is always room
        area = area ?? Try(number, dice, true) ?? throw new InvalidOperationException("Endless needs rooms to explore, a lockdown room and a safe room, each with a door in the west and in the east");

        PlaceLoot(area, dice);
        HideSomething(area, new Dice(seed, number, (int)Purpose.Secrets));
        if (shapes[area.Safe.Shape].HasTwoWays) AddWays(area, new Dice(seed, number, (int)Purpose.Ways));
        last = area;
        return area;
    }

    // Two other looks if there are that many, but not the first one, and never the same extra twice. The harder one pays more.
    private void AddWays(PlannedArea area, Dice dice)
    {
        // Everybody has seen enough of the first look, each run starts there
        List<string> others = usual.Skip(1).Where(look => look != area.Look).ToList();
        dice.Shuffle(others);
        if (others.Count == 0) others.Add(area.Look);
        if (others.Count == 1) others.Add(area.Look == looks[0] || area.Look == RareLook ? others[0] : area.Look);
        WayExtra high = dice.Range(0, 2) == 0 ? WayExtra.BetterChest : WayExtra.MoreScrap;
        WayExtra other = dice.Range(0, 2) == 0 ? WayExtra.Supplies : high == WayExtra.BetterChest ? WayExtra.MoreScrap : WayExtra.BetterChest;
        int hard = dice.Range(0, 2);
        List<int> doors = area.Safe.Open.Where(door => shapes[area.Safe.Shape].Doors[door].side == Side.East).ToList();
        for (int i = 0; i < 2; i++)
            area.Ways.Add(new WayOut { Door = doors[i], Look = others[i], Extra = i == hard ? high : other, IsHard = i == hard });

        if (area.Number < FirstRareChoice || area.Look == RareLook || !looks.Contains(RareLook) || dice.Range(0, 100) >= RARE) return;
        area.Ways[hard].Look = RareLook;
        area.Ways[hard].Extra = WayExtra.Both;
    }

    private PlannedArea Try(int number, Dice dice, bool straight)
    {
        // Without a room for it there is a usual lockdown
        PlannedArea area = new PlannedArea { Number = number, Look = chosen != null ? chosen.Look : StartsSector(number) ? LookOf(number) : last.Look, Extra = chosen?.Extra ?? WayExtra.None, HasBoss = IsBossArea(number) && shapes.Any(s => s.HasBoss) };
        // The first one is short, everybody wants to see how it works
        int along = number == 1 ? 2 : dice.Range(3, 5);
        int aside = number == 1 ? 1 : dice.Range(1, 6 - along);
        int border = last.Safe.X + shapes[last.Safe.Shape].Width;

        PlannedRoom from = last.Safe;
        Side side = Side.East;
        for (int i = 0; i < along; i++)
        {
            PlannedRoom room = Attach(area, from, side, RoomKind.Explore, dice, border);
            if (room == null) return null;
            if (from != last.Safe) Connect(from, side, room);
            else room.Open.Add(shapes[room.Shape].DoorOn(Side.West));
            area.Rooms.Add(room);

            // Never back to where it came from. The room of the lockdown is always in the east.
            Side back = Opposite(side);
            List<Side> sides = new List<Side> { Side.East, Side.North, Side.South }.Where(s => s != back && shapes[room.Shape].DoorOn(s) >= 0).ToList();
            side = straight || i == along - 1 ? Side.East : dice.Pick(sides);
            from = room;
        }

        area.lockdown = Attach(area, from, Side.East, RoomKind.Lockdown, dice, border);
        if (area.lockdown == null) return null;
        Connect(from, Side.East, area.lockdown);
        area.Rooms.Add(area.lockdown);
        area.safe = Attach(area, area.lockdown, Side.East, RoomKind.Safe, dice, border);
        if (area.safe == null) return null;
        Connect(area.lockdown, Side.East, area.safe);
        // On to the next area. Behind the door that is not chosen is nothing, it stays shut.
        RoomDoor[] doors = shapes[area.safe.Shape].Doors;
        area.safe.Open.AddRange(Enumerable.Range(0, doors.Length).Where(i => doors[i].side == Side.East));
        area.Rooms.Add(area.safe);

        for (int i = 0; i < aside && !straight; i++) AddAside(area, dice, border);
        // The next area starts there
        int end = area.safe.X + shapes[area.safe.Shape].Width;
        return area.Rooms.All(r => r.X + shapes[r.Shape].Width <= end) ? area : null;
    }

    // A dead end with something in it. Left out where there is no room for one.
    private void AddAside(PlannedArea area, Dice dice, int border)
    {
        List<(PlannedRoom room, Side side)> places = area.Explore
            .SelectMany(r => shapes[r.Shape].Doors.Select((door, i) => (r, door.side, i)))
            .Where(p => !p.r.IsAside && !p.r.Open.Contains(p.i)).Select(p => (p.r, p.side)).ToList();
        dice.Shuffle(places);
        foreach ((PlannedRoom from, Side side) in places)
        {
            PlannedRoom room = Attach(area, from, side, RoomKind.Explore, dice, border);
            if (room == null) continue;
            room.IsAside = true;
            Connect(from, side, room);
            area.Rooms.Add(room);
            return;
        }
    }

    // Null where nothing fits
    private PlannedRoom Attach(PlannedArea area, PlannedRoom from, Side side, RoomKind kind, Dice dice, int border)
    {
        List<int> possible = IndicesOf(shapes, kind).Where(i => shapes[i].DoorOn(Opposite(side)) >= 0 && (kind != RoomKind.Lockdown || shapes[i].HasBoss == area.HasBoss)).ToList();
        // Two ways only at the end of a sector
        if (kind == RoomKind.Safe && possible.Any(i => shapes[i].HasTwoWays == IsBossArea(area.Number)))
            possible = possible.Where(i => shapes[i].HasTwoWays == IsBossArea(area.Number)).ToList();
        // Rather another look than nothing
        if (possible.Any(i => shapes[i].Look == area.Look)) possible = possible.Where(i => shapes[i].Look == area.Look).ToList();
        // Not the same twice in one area, also not mirrored
        List<int> fresh = possible.Where(i => area.Rooms.All(r => shapes[r.Shape].Name != shapes[i].Name)).ToList();
        if (fresh.Count > 0) possible = fresh;
        dice.Shuffle(possible);
        foreach (int shape in possible)
        {
            PlannedRoom room = new PlannedRoom { Shape = shape };
            (int x, int y) = from == last.Safe && chosen != null ? DoorOf(from, chosen.Door) : DoorOf(from, side);
            (int right, int down) = Step(side);
            (int ownX, int ownY) = DoorOf(room, Opposite(side));
            room.X = x + right - ownX;
            room.Y = y + down - ownY;
            if (room.X >= border && area.Rooms.All(other => !Overlap(room, other))) return room;
        }
        return null;
    }

    private void Connect(PlannedRoom from, Side side, PlannedRoom to)
    {
        from.Open.Add(shapes[from.Shape].DoorOn(side));
        to.Open.Add(shapes[to.Shape].DoorOn(Opposite(side)));
    }

    private bool Overlap(PlannedRoom a, PlannedRoom b)
    {
        RoomShape sizeA = shapes[a.Shape], sizeB = shapes[b.Shape];
        return a.X < b.X + sizeB.Width && b.X < a.X + sizeA.Width && a.Y < b.Y + sizeB.Height && b.Y < a.Y + sizeA.Height;
    }

    // Nobody runs dry on the way: there is always ammo in the open. More is in the rooms aside. Chests are only in hidden rooms and safe rooms.
    private void PlaceLoot(PlannedArea area, Dice dice)
    {
        List<PlannedRoom> along = area.Explore.Where(r => !r.IsAside).ToList();
        List<PlannedRoom> aside = area.Explore.Where(r => r.IsAside).ToList();
        if (aside.Count == 0) aside = along;

        Add(along, LootKind.Ammo);
        Add(aside, LootKind.Health);
        if (area.Number > 1) Add(aside, LootKind.Ammo);
        if (area.Extra == WayExtra.Supplies)
        {
            Add(aside, LootKind.Health);
            Add(along, LootKind.Ammo);
        }
        // That one takes a lot of shots
        if (area.HasBoss) area.lockdown.Loot.AddRange(Enumerable.Repeat(LootKind.Ammo, AMMO_FOR_BOSS));

        void Add(List<PlannedRoom> rooms, LootKind kind)
        {
            List<PlannedRoom> free = rooms.Where(r => r.Loot.Count < shapes[r.Shape].Loot).ToList();
            if (free.Count == 0) free = area.Explore.Where(r => r.Loot.Count < shapes[r.Shape].Loot).ToList();
            if (free.Count > 0) dice.Pick(free).Loot.Add(kind);
        }
    }

    // Never something a team needs, not everybody looks for it
    private void HideSomething(PlannedArea area, Dice dice)
    {
        List<PlannedRoom> possible = area.Explore.Where(r => shapes[r.Shape].HasSecret).ToList();
        if (possible.Count > 0 && dice.Range(0, 100) < SECRETS) dice.Pick(possible).Secret = dice.Pick(IN_SECRETS);
    }

    // The middle tile of a door
    public (int x, int y) DoorOf(PlannedRoom room, Side side) => DoorOf(room, shapes[room.Shape].DoorOn(side));

    private (int x, int y) DoorOf(PlannedRoom room, int door)
    {
        RoomShape shape = shapes[room.Shape];
        int at = shape.Doors[door].at;
        switch (shape.Doors[door].side)
        {
            case Side.West: return (room.X, room.Y + at);
            case Side.East: return (room.X + shape.Width - 1, room.Y + at);
            case Side.North: return (room.X + at, room.Y);
            default: return (room.X + at, room.Y + shape.Height - 1);
        }
    }

    private static IEnumerable<int> IndicesOf(IReadOnlyList<RoomShape> shapes, RoomKind kind) => Enumerable.Range(0, shapes.Count).Where(i => shapes[i].Kind == kind);

    public static Side Opposite(Side side)
    {
        switch (side)
        {
            case Side.West: return Side.East;
            case Side.East: return Side.West;
            case Side.North: return Side.South;
            default: return Side.North;
        }
    }

    private static (int, int) Step(Side side)
    {
        switch (side)
        {
            case Side.West: return (-1, 0);
            case Side.East: return (1, 0);
            case Side.North: return (0, -1);
            default: return (0, 1);
        }
    }
}
