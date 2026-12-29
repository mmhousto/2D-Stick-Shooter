using System;
using System.Collections.Generic;
using System.Linq;

// One room of Endless as a text map. Edit the maps in LabRooms and its likes, then run ZombSquare > Build Endless Rooms.
// The letters are those of the story levels, with these on top:
//   D  a way out, three tiles in the outer wall. A room next to it opens it, or a wall closes it.
//   E  a place where a zombie can wait     V  where the waves of the lockdown come in
//   $  a place for ammo, health or a chest   K  the chest of a lockdown, it opens once that is over
//   *  the hidden room, with a way in that is two tiles long: h behind low furniture, or W with a barrel close by.
//      In most runs that way is only a wall.
//   R  the inner door of a mantrap: a safe room has one behind each way out, with a few tiles between them
//   P  where players come in               Z  the lockdown terminal     T  the upgrade terminal
//   =  glass, a shot breaks it     z  a sleeper, in place of one b
//   v  a gas valve. The gas fills the part of the room it is in, see With. Nothing that is needed to go on can be in there.
//   c  a car, 4x2 or 2x4. It burns when shot, and explodes.     f  fuel, a car has to be close enough to light it
//   q  a dumpster, 2x3, rolls to the right and needs five free tiles there     l  a street lamp
//   t  a track, four tiles high from wall to wall. Trains kill everybody on it, so nothing is on it, and no door is close to it.
//   p  a pipe on a wall, once shot it fills the way across with steam
//   u  a fuse box. The part of the room it is in is dark until it is used, see With, or all of the room without one. Its lamps (l) go on then.
//   i  a turret, 2x2, with one terminal (j) in the same part of the room that turns it against the zombies. Never close to a door.
//   g  lasers from wall to wall. They go off once the emitters (e) closest to them are shot, which works through them.
//      Nothing that is needed to go on can be behind them.
//   ~  shallow water, slows everybody down. A zombie can wait in it (E), nothing else.     n  a torn cable next to one pool of it,
//      now and then all of that pool is under current, or when the cable is shot
//   ,  deep water, nobody gets through, but shots fly over it     4  a container, 4x2 or 2x4
//   %  where a crane drops its container, 6x3 or 3x6. The closest console (y) is its own.     +  the same in deep water, it stays there as
//      a bridge. Nothing that is needed to go on can be behind it.
//   :  a mine. It explodes when somebody steps on it, zombies and the boss too, or when it is shot. There is always a way around them.
//   A room without a roof has ash storms, and shelters against them, see WithStorm.
//   0  the lamp of a searchlight, see WithLights. The turrets of a room with them only see what the lights show, zombies too.
//   w  in a safe room with two ways on: the console next to each of them, that says where it leads
//   m  where the boss wakes up. A lockdown room with it is only used at the end of a sector, and the boss breaks its pillars (Y).
//   X and O that touch are one pile. A run leaves some of the piles out.
public class EndlessRoomMap
{
    public const char Door = 'D', Loot = '$', Upgrades = 'T', InnerDoor = 'R', Chest = 'K', Way = 'w', Secret = '*';
    public const string Piles = "XO";
    private const string Known = "#.DCdsbrNMYIJXOEV$PZTRK*hWm=vzcfqlwtpuijge~,n4%y+:0";
    // What players can jump over
    private const string Low = "Cdsbr";
    private const string Walkable = ".DE$PVutj~%:";
    private const string BossWouldIgnore = "CdsbrNMIJXOcfqltpuijge,n4%y+0";
    // They should not shoot at somebody who only looks into the room
    private const int TurretFromDoor = 5;
    // From the edge of what a searchlight shows
    private const int LightFromDoor = 2;
    // Nobody should get hurt who only comes through a door
    private const int CurrentFromDoor = 3;
    // The blast gets nobody in a door, or where players come in
    private const int MineFromDoor = 4;
    // Nobody already stands on it, or has to when they pick something up
    private const int MineFromOthers = 2;
    // Rows between a track and a door
    private const int TrackFromDoor = 2;
    private const int FarthestValve = 6, WidestWayIntoGas = 4;
    private const int SecretWay = 2, SmallestSecret = 2;
    private const int DoorLength = 3, FarthestWay = 4;
    // So that a whole team fits between the doors
    private const int ShortestMantrap = 5;
    private const int FewestEnemies = 8, FewestWaveSpawns = 6, FewestLoot = 2;
    // They appear when a player comes close to the room, nobody should stand in the door then
    private const int EnemiesFromDoor = 3;

    public readonly string Name;
    public readonly RoomKind Kind;
    public readonly string Floor;
    public readonly LevelLayout Layout;
    // Set in EndlessLooks
    public string Look = "";
    private bool isMirrored;
    // Parts with a floor of their own, other pictures for some things, and what is only there to look at
    private LevelDefinition.Floor[] parts = new LevelDefinition.Floor[0];
    private LevelDefinition.Swap[] swaps = new LevelDefinition.Swap[0];
    private LevelDefinition.Decoration[] decorations = new LevelDefinition.Decoration[0];
    private LevelDefinition.Searchlight[] lights = new LevelDefinition.Searchlight[0];
    // None in a room with a roof
    private LevelLayout.Rect[] shelters = new LevelLayout.Rect[0];

    public EndlessRoomMap(string name, RoomKind kind, string floor, params string[] map)
    {
        Name = name;
        Kind = kind;
        Floor = floor;
        Layout = new LevelLayout(map);
    }

    public EndlessRoomMap With(params LevelDefinition.Floor[] own)
    {
        parts = own;
        return this;
    }

    public EndlessRoomMap With(params LevelDefinition.Swap[] own)
    {
        swaps = own;
        return this;
    }

    public EndlessRoomMap With(params LevelDefinition.Decoration[] own)
    {
        decorations = own;
        return this;
    }

    public EndlessRoomMap WithLights(params LevelDefinition.Searchlight[] own)
    {
        lights = own;
        return this;
    }

    // Storms blow through the whole room, but not under these roofs
    public EndlessRoomMap WithStorm(params LevelLayout.Rect[] roofs)
    {
        shelters = roofs;
        return this;
    }

    // Top and bottom are the other way round where two ways lead on, those have to stay in the east
    public EndlessRoomMap Mirrored() => HasTwoWays ? new EndlessRoomMap(Name, Kind, Floor, Layout.Map.Reverse().ToArray()) { Look = Look } : new EndlessRoomMap(Name, Kind, Floor, Layout.Map.Select(row => new string(row.Reverse().ToArray())).ToArray())
    {
        Look = Look,
        isMirrored = !isMirrored,
        parts = parts.Select(p => new LevelDefinition.Floor(p.Picture, Layout.Width - p.Area.X - p.Area.Width, p.Area.Y, p.Area.Width, p.Area.Height)).ToArray(),
        swaps = swaps.Select(s => new LevelDefinition.Swap(s.From, s.To, Layout.Width - s.Area.X - s.Area.Width, s.Area.Y, s.Area.Width, s.Area.Height)).ToArray(),
        decorations = decorations.Select(d => new LevelDefinition.Decoration(d.Picture, Layout.Width - 1 - d.X, d.Y, d.Upright)).ToArray(),
        shelters = shelters.Select(s => new LevelLayout.Rect(Layout.Width - s.X - s.Width, s.Y, s.Width, s.Height)).ToArray(),
        lights = lights.Select(l => new LevelDefinition.Searchlight(Layout.Width - 1 - l.Lamp.X, l.Lamp.Y, l.Way.SelectMany(c => new[] { Layout.Width - 1 - c.X, c.Y }).ToArray())).ToArray()
    };

    // For the parts of the level builder that make both
    public LevelDefinition AsLevel() => new LevelDefinition
    {
        Name = Look,
        Layout = Layout,
        // The smaller ones first, the first one with something in it counts
        Floors = parts.Append(new LevelDefinition.Floor(Floor, 1, 1, Layout.Width - 2, Layout.Height - 2, hasWalls: true)).ToArray(),
        DumpstersRollLeft = isMirrored,
        Swaps = swaps,
        StormAreas = shelters.Length == 0 ? new LevelLayout.Rect[0] : LevelLayout.Cover(WithoutRoof()).ToArray(),
        Shelters = shelters,
        Searchlights = lights,
        Decorations = decorations
    };

    // All of the room, but not its walls and what is hidden behind them
    private List<LevelLayout.Cell> WithoutRoof()
    {
        const string indoors = "#D*hW";
        return Enumerable.Range(0, Layout.Height).SelectMany(y => Enumerable.Range(0, Layout.Width).Select(x => new LevelLayout.Cell(x, y))).Where(c => indoors.IndexOf(Layout.At(c)) < 0).ToList();
    }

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

    private bool HasTwoWays => Doors().Count(d => d.door.side == Side.East) > 1;

    // The door a console belongs to
    public RoomDoor DoorAt(LevelLayout.Cell way) => Doors().Select(d => d.door).Where(d => d.side == Side.East).OrderBy(d => Math.Abs(d.at - way.Y)).First();

    public bool HasBoss => Layout.Find(LevelLayout.Boss).Count > 0;

    // The tiles of the hidden room and of the way into it. Null without one.
    public (List<LevelLayout.Cell> room, List<LevelLayout.Cell> way)? SecretRoom()
    {
        List<LevelLayout.Cell> room = Layout.Find(Secret);
        return room.Count == 0 ? ((List<LevelLayout.Cell>, List<LevelLayout.Cell>)?)null : (room, Layout.FindAny($"{LevelLayout.HiddenPassage}{LevelLayout.CrackedWall}"));
    }

    // The second door behind a way out, null where there is none
    public List<LevelLayout.Cell> InnerDoorOf(RoomDoor door)
    {
        bool isLeft = door.side == Side.West;
        return Layout.Groups(InnerDoor).FirstOrDefault(group => group.All(c => Math.Abs(c.Y - door.at) <= 1 && c.X < Layout.Width / 2 == isLeft));
    }

    public RoomShape Shape() => new RoomShape
    {
        Name = Name, Look = Look, Kind = Kind, Width = Layout.Width, Height = Layout.Height,
        Loot = Layout.Find(Loot).Count, HasSecret = SecretRoom() != null, HasBoss = HasBoss, Doors = Doors().Select(d => d.door).ToArray()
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
        bool isFork = Kind == RoomKind.Safe && HasTwoWays;
        Check(doors.Select(d => d.door.side).Distinct().Count() == doors.Count - (isFork ? 1 : 0), "only one door on each side, and two in the east of a safe room");
        if (isFork) Check(parts.Length + swaps.Length + decorations.Length == 0, "a room with two ways on cannot have parts of its own, see Mirrored");
        foreach ((RoomDoor door, List<LevelLayout.Cell> cells) in doors.Where(d => isFork && d.door.side == Side.East))
            Check(Layout.Find(Way).Count(c => DoorAt(c).at == door.at && Math.Abs(c.Y - door.at) <= FarthestWay && InnerDoorOf(door)?.Any(i => i.X - c.X == 1 || i.X - c.X == 2) == true) == 1, $"the door at {cells[0]} needs one console next to it");
        foreach (Side side in new[] { Side.West, Side.East }) Check(doors.Any(d => d.door.side == side), $"it needs a door in the {side}");
        if (problems.Count > 0) return problems;

        CheckShape(LevelLayout.Pod, 2, 2);
        CheckShape(LevelLayout.Generator, 2, 3);
        CheckShape(LevelLayout.Pillar, 2, 2);
        CheckShape(LevelLayout.MedicalCabinet, 1, 3);
        CheckShape(LevelLayout.FuseCabinet, 1, 3);
        CheckShape(LevelLayout.Dumpster, 2, 3);
        CheckShape(LevelLayout.Turret, 2, 2);
        CheckStreet();
        void CheckShape(char letter, int width, int height)
        {
            foreach (List<LevelLayout.Cell> group in Layout.Groups(letter))
                Check(group.Count == width * height && group.All(new LevelLayout.Rect(group[0].X, group[0].Y, width, height).Contains), $"the '{letter}' at {group[0]} must be {width}x{height} tiles");
        }
        foreach (string letters in new[] { LevelLayout.Desk.ToString(), LevelLayout.Shelf.ToString(), LevelLayout.BedParts })
            foreach (List<LevelLayout.Cell> group in Layout.GroupsOfAny(letters))
                Check(group.Count % 2 == 0 && IsStraight(group), $"the '{letters[0]}' at {group[0]} must be a straight row of an even number of tiles");

        bool IsStraight(List<LevelLayout.Cell> group) => group.All(c => c.X == group[0].X) || group.All(c => c.Y == group[0].Y);
        foreach (List<LevelLayout.Cell> group in Layout.Groups(LevelLayout.Window))
            Check(IsStraight(group) && group.SelectMany(Neighbours).Count(c => Layout.At(c) == LevelLayout.Wall) >= 2, $"the glass at {group[0]} must be a straight piece of a wall");
        if (Kind != RoomKind.Explore) Check(Layout.FindAny("=vz").Count == 0, "glass, sleepers and gas are only for rooms to explore");
        CheckGas();
        CheckSubway();
        CheckGuards();
        CheckLights();
        CheckHarbor();
        CheckZone();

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
                Check(Enumerable.Range(0, Layout.Height).All(y => Layout.At(new LevelLayout.Cell(x, y)) == (doors.Any(d => d.door.side == door.side && Math.Abs(y - d.door.at) <= 1) ? LevelLayout.Floor : LevelLayout.Wall)), $"the mantrap in the {door.side} must be empty, with walls above and below");
        }
        Check(Layout.Groups(InnerDoor).Count == innerDoors, "it has an inner door that belongs to no way out");

        CheckCount(LevelLayout.Enemy, Kind == RoomKind.Explore, FewestEnemies);
        CheckCount(Loot, Kind == RoomKind.Explore || HasBoss, FewestLoot);
        if (HasBoss) CheckBoss();
        void CheckBoss()
        {
            Check(Kind == RoomKind.Lockdown && Layout.Find(LevelLayout.Boss).Count == 1, "only a lockdown room can have a boss, and only one");
            // It walks through everything but walls and pillars
            Check(Layout.FindAny(BossWouldIgnore).Count == 0, "with a boss in it only pillars can stand in the way");
        }
        CheckCount(LevelLayout.LockdownSpawn, Kind == RoomKind.Lockdown, FewestWaveSpawns);
        CheckCount(LevelLayout.PlayerSpawn, Kind != RoomKind.Explore, 4);
        CheckCount(LevelLayout.LockdownTerminal, Kind == RoomKind.Lockdown, 1);
        CheckCount(Upgrades, Kind == RoomKind.Safe, 1);
        CheckCount(Way, isFork, 2);
        CheckCount(Chest, Kind == RoomKind.Safe, 1);
        CheckSecret();
        void CheckCount(char letter, bool isNeeded, int fewest)
        {
            int count = Layout.Find(letter).Count;
            Check(isNeeded ? count >= fewest : count == 0, isNeeded ? $"it needs at least {fewest} of '{letter}'" : $"'{letter}' does not belong in there");
        }
        // Their other sides would never open
        if (Kind != RoomKind.Explore) Check(doors.All(d => d.door.side == Side.West || d.door.side == Side.East), "it can only have doors in the west and in the east");
        foreach (LevelLayout.Cell enemy in Layout.Find(LevelLayout.Enemy))
            Check(doors.SelectMany(d => d.cells).All(c => (c.X - enemy.X) * (c.X - enemy.X) + (c.Y - enemy.Y) * (c.Y - enemy.Y) >= EnemiesFromDoor * EnemiesFromDoor), $"the zombie at {enemy} stands in a door");

        void CheckStreet()
        {
            if (Kind == RoomKind.Safe) Check(Layout.FindAny("cfq").Count == 0, "nothing in a safe room can burn or roll over somebody");
            List<List<LevelLayout.Cell>> cars = Layout.Groups(LevelLayout.Car);
            foreach (List<LevelLayout.Cell> car in cars)
                Check(car.Count == 8 && (car.All(new LevelLayout.Rect(car[0].X, car[0].Y, 4, 2).Contains) || car.All(new LevelLayout.Rect(car[0].X, car[0].Y, 2, 4).Contains)), $"the car at {car[0]} must be 4x2 or 2x4 tiles");
            // From the middle of the car. A barrel may be left out.
            foreach (List<LevelLayout.Cell> fuel in Layout.Groups(LevelLayout.Fuel))
                Check(cars.Any(car => fuel.Any(f => Math.Pow(f.X - car.Average(c => c.X), 2) + Math.Pow(f.Y - car.Average(c => c.Y), 2) <= LevelLayout.BlastRadius * LevelLayout.BlastRadius)), $"no car can light the fuel at {fuel[0]}");
            foreach (List<LevelLayout.Cell> dumpster in Layout.Groups(LevelLayout.Dumpster))
                Check(AfterRolling(dumpster).All(c => dumpster.Contains(c) || Layout.At(c) == LevelLayout.Floor) && RollsOver(dumpster).All(c => Layout.At(c) == LevelLayout.Floor), $"the dumpster at {dumpster[0]} needs {LevelLayout.DumpsterRoll} free tiles to roll");
        }

        void CheckSubway()
        {
            if (Kind == RoomKind.Safe) Check(Layout.FindAny("tpu").Count == 0, "nothing in a safe room can hurt somebody, and it is never dark");
            foreach (List<LevelLayout.Cell> track in Layout.Groups(LevelLayout.Track))
            {
                LevelLayout.Rect area = new LevelLayout.Rect(1, track[0].Y, Layout.Width - 2, LevelLayout.TrackHeight);
                Check(track.Count == area.Width * area.Height && track.All(area.Contains), $"the track at {track[0]} must be {LevelLayout.TrackHeight} rows from wall to wall");
                Check(doors.SelectMany(d => d.cells).All(c => c.Y < area.Y - TrackFromDoor || c.Y >= area.Y + area.Height + TrackFromDoor), $"the track at {track[0]} is too close to a door");
            }
            foreach (LevelLayout.Cell pipe in Layout.Find(LevelLayout.SteamPipe))
                Check(Layout.SteamFrom(pipe) != null, $"the pipe at {pipe} must hang on exactly one wall, with a way {LevelLayout.SteamWidth} tiles wide to the next one");
            List<LevelLayout.Cell> boxes = Layout.Find(LevelLayout.FuseBox);
            Check(boxes.Count <= 1, "one fuse box is enough");
            Check(boxes.Count == 0 || Kind == RoomKind.Explore, "a fuse box does not belong in there");
            foreach (LevelLayout.Cell box in boxes)
            {
                LevelLayout.Rect dark = AsLevel().FloorAt(box).Area;
                Check(Layout.Find(LevelLayout.StreetLamp).Any(dark.Contains), $"the fuse box at {box} needs a lamp to switch on");
            }
        }

        void CheckGuards()
        {
            if (Kind == RoomKind.Safe) Check(Layout.FindAny("ijge").Count == 0, "turrets and lasers do not belong in there");
            List<LevelLayout.Cell> turrets = Layout.Find(LevelLayout.Turret), terminals = Layout.Find(LevelLayout.TurretTerminal);
            Check(terminals.Count == (turrets.Count > 0 && !AsLevel().KeepsItsTurrets ? 1 : 0), "turrets need exactly one terminal, but none in the looks of the army, and it needs turrets");
            foreach (LevelLayout.Cell terminal in terminals)
                Check(turrets.All(AsLevel().FloorAt(terminal).Area.Contains), $"the terminal at {terminal} is not in the same part of the room as all turrets");
            foreach (LevelLayout.Cell turret in turrets)
                Check(doors.SelectMany(d => d.cells).All(c => (c.X - turret.X) * (c.X - turret.X) + (c.Y - turret.Y) * (c.Y - turret.Y) >= TurretFromDoor * TurretFromDoor), $"the turret at {turret} is too close to a door");

            List<List<LevelLayout.Cell>> lasers = Layout.Groups(LevelLayout.Laser);
            Check(lasers.Count > 0 || Layout.Find(LevelLayout.Emitter).Count == 0, "an emitter without lasers does nothing");
            if (lasers.Count == 0) return;
            HashSet<LevelLayout.Cell> reached = WalkFrom(Layout, doors[0].cells[1], null, "ge");
            Check(Layout.FindAny("DEVPZju").All(reached.Contains), "something that is needed is behind the lasers");
            Check(Kind != RoomKind.Explore || Layout.Find(Loot).Any(reached.Contains), "there must also be a place for ammo in front of the lasers");
            foreach (List<LevelLayout.Cell> laser in lasers)
            {
                Check(IsStraight(laser) && laser.SelectMany(Neighbours).Count(c => Layout.At(c) == LevelLayout.Wall) >= 2, $"the lasers at {laser[0]} must go straight from wall to wall");
                List<LevelLayout.Cell> emitters = Layout.EmittersOf(laser);
                Check(emitters.Count > 0 && emitters.All(e => Layout.CanBeShot(e, reached)), $"the lasers at {laser[0]} need an emitter that can be shot from in front of them");
            }
        }

        void CheckLights()
        {
            if (Kind == RoomKind.Safe) Check(Layout.Find(LevelLayout.SearchLamp).Count == 0, "searchlights do not belong in there");
            foreach (LevelLayout.Cell lamp in Layout.Find(LevelLayout.SearchLamp)) Check(lights.Count(l => l.Lamp.Equals(lamp)) == 1, $"the lamp at {lamp} needs exactly one searchlight");
            LevelLayout.Rect inside = new LevelLayout.Rect(1 + LevelDefinition.Searchlight.Radius, 1 + LevelDefinition.Searchlight.Radius, Layout.Width - 2 - 2 * LevelDefinition.Searchlight.Radius, Layout.Height - 2 - 2 * LevelDefinition.Searchlight.Radius);
            foreach (LevelDefinition.Searchlight light in lights)
            {
                Check(Layout.At(light.Lamp) == LevelLayout.SearchLamp && light.Way.Length > 1, $"the searchlight at {light.Lamp} needs a lamp and a way");
                if (light.Way.Length < 2) continue;
                Check(AsLevel().FloorAt(light.Lamp) is LevelDefinition.Floor field && Layout.Find(LevelLayout.Turret).Any(field.Area.Contains), $"the searchlight at {light.Lamp} has nobody to shoot at what it shows");
                Check(light.Way.All(inside.Contains), $"the searchlight at {light.Lamp} shines up a wall");
                Check(doors.SelectMany(d => d.cells).All(c => light.DistanceTo(c) >= LevelDefinition.Searchlight.Radius + LightFromDoor), $"the searchlight at {light.Lamp} shines right behind a door");
                Check(Layout.FindAny("PZj").All(c => light.DistanceTo(c) > LevelDefinition.Searchlight.Radius), $"the searchlight at {light.Lamp} shines on a terminal, or where players come in");
                // The guns would do the work
                Check(Layout.Find(LevelLayout.LockdownSpawn).All(c => light.DistanceTo(c) > LevelDefinition.Searchlight.Radius), $"the searchlight at {light.Lamp} shines on a place where the waves come in");
            }
        }

        void CheckHarbor()
        {
            bool IsCloseToDoor(LevelLayout.Cell cell) => doors.SelectMany(d => d.cells).Any(c => (c.X - cell.X) * (c.X - cell.X) + (c.Y - cell.Y) * (c.Y - cell.Y) < CurrentFromDoor * CurrentFromDoor);

            if (Kind == RoomKind.Safe) Check(Layout.FindAny("~,n%y+").Count == 0, "water, cables and cranes do not belong in there");
            foreach (List<LevelLayout.Cell> container in Layout.Groups(LevelLayout.Container))
                Check(IsBlock(container, 4, 2), $"the container at {container[0]} must be 4x2 or 2x4 tiles");

            List<List<LevelLayout.Cell>> pools = Layout.Pools();
            // The tile below them would be dry
            foreach (LevelLayout.Cell cell in Layout.FindAny("$PZTKXOCr"))
                Check(Neighbours(cell).Count(c => Layout.At(c) == LevelLayout.ShallowWater) < 3, $"only zombies can stand in the water, not the '{Layout.At(cell)}' at {cell}");
            foreach (LevelLayout.Cell cable in Layout.Find(LevelLayout.TornCable))
            {
                List<List<LevelLayout.Cell>> touching = pools.Where(p => p.Any(Neighbours(cable).Contains)).ToList();
                Check(touching.Count == 1, $"the torn cable at {cable} must hang into exactly one pool");
                foreach (List<LevelLayout.Cell> pool in touching)
                {
                    Check(!pool.Any(IsCloseToDoor), $"the pool with the cable at {cable} is too close to a door");
                    Check(Layout.Find(LevelLayout.TornCable).Count(c => pool.Any(Neighbours(c).Contains)) == 1, $"the pool of the cable at {cable} has more than one");
                }
            }

            foreach (List<LevelLayout.Cell> zone in Layout.DropZones())
            {
                Check(IsBlock(zone, LevelLayout.DropLength, LevelLayout.DropWidth), $"the drop zone at {zone[0]} must be {LevelLayout.DropLength}x{LevelLayout.DropWidth} or {LevelLayout.DropWidth}x{LevelLayout.DropLength} tiles");
                Check(!zone.Any(IsCloseToDoor), $"the drop zone at {zone[0]} is too close to a door");
                Check(Layout.CranesOf(zone).Count == 1, $"the drop zone at {zone[0]} needs exactly one crane");
            }
            List<LevelLayout.Cell> cranes = Layout.Find(LevelLayout.Crane);
            Check(cranes.Count == 0 || Layout.DropZones().Count > 0, "a crane needs a place to drop its container on");
            HashSet<LevelLayout.Cell> reached = WalkFrom(Layout, doors[0].cells[1], null, "+");
            foreach (LevelLayout.Cell crane in cranes) Check(Neighbours(crane).Any(reached.Contains), $"the crane at {crane} cannot be reached");
            if (Layout.Find(LevelLayout.Bridge).Count == 0) return;
            Check(Layout.FindAny("DEVPZju").All(reached.Contains), "something that is needed is behind the bridge");
            Check(Kind != RoomKind.Explore || Layout.Find(Loot).Any(reached.Contains), "there must also be a place for ammo in front of the bridge");
        }

        void CheckZone()
        {
            bool IsClose(LevelLayout.Cell a, LevelLayout.Cell b, int tiles) => (a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y) < tiles * tiles;

            List<LevelLayout.Cell> mines = Layout.Find(LevelLayout.Mine);
            if (Kind == RoomKind.Safe) Check(mines.Count == 0 && shelters.Length == 0, "mines and storms do not belong in there");
            foreach (LevelLayout.Cell mine in mines)
            {
                Check(!Layout.FindAny("DPZm").Any(c => IsClose(c, mine, MineFromDoor)), $"the mine at {mine} is too close to where players come in");
                Check(!Layout.FindAny("EV$").Any(c => IsClose(c, mine, MineFromOthers)), $"the mine at {mine} is too close to a zombie or to something to find");
            }
            if (mines.Count > 0)
            {
                // A tile away from all of them
                LevelLayout around = Without(new LevelLayout.Cell[0], mines.SelectMany(m => Enumerable.Range(0, 9).Select(i => new LevelLayout.Cell(m.X + i % 3 - 1, m.Y + i / 3 - 1))).ToList(), LevelLayout.Wall);
                HashSet<LevelLayout.Cell> reached = WalkFrom(around, doors[0].cells[1]);
                Check(Layout.FindAny("DEVPZ$").All(reached.Contains), "there is no way around the mines");
            }

            LevelDefinition level = AsLevel();
            foreach (LevelLayout.Rect roof in shelters)
            {
                Check(roof.Width == LevelDefinition.ShelterWidth && roof.Height == LevelDefinition.ShelterHeight, $"the shelter at ({roof.X}, {roof.Y}) must be {LevelDefinition.ShelterWidth}x{LevelDefinition.ShelterHeight} tiles");
                Check(Enumerable.Range(0, roof.Width * roof.Height).Select(i => new LevelLayout.Cell(roof.X + i % roof.Width, roof.Y + i / roof.Width)).All(c => level.StormAreas.Any(a => a.Contains(c))), $"the shelter at ({roof.X}, {roof.Y}) reaches into a wall");
                Check(!mines.Any(roof.Contains), $"there is a mine in the shelter at ({roof.X}, {roof.Y})");
            }
            if (shelters.Length > 0) foreach (LevelLayout.Cell cell in level.TooFarFromShelter().Take(1)) Check(false, $"there is no shelter from the storm close to {cell}");
        }

        bool IsBlock(List<LevelLayout.Cell> group, int length, int width) => group.Count == length * width
            && (group.All(new LevelLayout.Rect(group[0].X, group[0].Y, length, width).Contains) || group.All(new LevelLayout.Rect(group[0].X, group[0].Y, width, length).Contains));

        void CheckGas()
        {
            foreach (LevelLayout.Cell valve in Layout.Find(LevelLayout.GasValve))
            {
                LevelDefinition.Floor part = parts.FirstOrDefault(p => p.Area.Contains(valve));
                Check(part != null, $"the valve at {valve} needs a part of the room with a floor of its own");
                if (part == null) continue;
                // They would be dead before anybody is there
                Check(Layout.FindAny("EzD").All(c => !part.Area.Contains(c)), $"nobody can wait in the gas of the valve at {valve}");
                LevelLayout.Rect around = new LevelLayout.Rect(part.Area.X - 1, part.Area.Y - 1, part.Area.Width + 2, part.Area.Height + 2);
                List<LevelLayout.Cell> open = Layout.FindAny(Walkable).Where(c => around.Contains(c) && !part.Area.Contains(c)).ToList();
                Check(open.Count > 0 && open.Count <= WidestWayIntoGas && IsStraight(open), $"the gas of the valve at {valve} needs one way in, at most {WidestWayIntoGas} tiles wide");
                Check(open.Any(c => Math.Abs(c.X - valve.X) + Math.Abs(c.Y - valve.Y) <= FarthestValve), $"the valve at {valve} is too far from the way in");
                // Past it, from door to door and to every zombie
                HashSet<LevelLayout.Cell> reached = WalkFrom(Layout, doors[0].cells[1], part.Area);
                Check(Layout.FindAny("DE").All(reached.Contains), $"the way through the room leads through the gas of the valve at {valve}");
                Check(Layout.Find(Loot).Any(c => !part.Area.Contains(c)), "there must also be a place for ammo outside of the gas");
            }
        }

        void CheckSecret()
        {
            List<LevelLayout.Cell> way = Layout.FindAny($"{LevelLayout.HiddenPassage}{LevelLayout.CrackedWall}");
            if (SecretRoom() == null)
            {
                Check(way.Count == 0, "it has a hidden way that leads nowhere");
                return;
            }
            Check(Kind == RoomKind.Explore, "a hidden room does not belong in there");
            List<LevelLayout.Cell> room = SecretRoom().Value.room;
            int left = room.Min(c => c.X), top = room.Min(c => c.Y), width = room.Max(c => c.X) - left + 1, height = room.Max(c => c.Y) - top + 1;
            Check(room.Count == width * height && Math.Min(width, height) >= SmallestSecret, "the hidden room must be a rectangle, and not a narrow one");
            Check(way.Count == SecretWay && (way.All(c => c.X == way[0].X) || way.All(c => c.Y == way[0].Y)) && way.All(c => Layout.At(c) == Layout.At(way[0])), $"it needs one hidden way, {SecretWay} tiles in a row");
            foreach (LevelLayout.Cell cell in room)
                foreach (LevelLayout.Cell next in Neighbours(cell))
                    Check(room.Contains(next) || way.Contains(next) || Layout.At(next) == LevelLayout.Wall, $"the hidden room is open at {next}");
            foreach (LevelLayout.Cell cell in way)
            {
                List<LevelLayout.Cell> outside = Neighbours(cell).Where(c => !way.Contains(c) && !room.Contains(c) && Layout.At(c) != LevelLayout.Wall).ToList();
                Check(Neighbours(cell).Any(room.Contains) && outside.Count == 1, $"the hidden way at {cell} must be a hole in a wall between the two rooms");
                if (Layout.At(cell) == LevelLayout.HiddenPassage) Check(outside.All(c => Low.IndexOf(Layout.At(c)) >= 0), $"something to jump over must stand in front of the hidden way at {cell}");
            }
            if (Layout.At(way[0]) == LevelLayout.CrackedWall)
                Check(PileFor(way) != null, "there is no barrel close enough to the cracked wall");
        }

        // With all piles, without any, and each of them gone
        List<List<LevelLayout.Cell>> piles = Layout.GroupsOfAny(Piles);
        CheckWalking(Layout, "");
        if (piles.Count > 0) CheckWalking(Without(piles.SelectMany(p => p)), " without its piles");
        foreach (List<LevelLayout.Cell> pile in piles) CheckWalking(Without(pile), $" without the pile at {pile[0]}");
        foreach (List<LevelLayout.Cell> dumpster in Layout.Groups(LevelLayout.Dumpster))
        {
            LevelLayout rolled = Without(dumpster, AfterRolling(dumpster), LevelLayout.Dumpster);
            CheckWalking(rolled, $" once the dumpster at {dumpster[0]} has rolled");
        }
        void CheckWalking(LevelLayout layout, string when)
        {
            foreach (string squeeze in new LevelDefinition { Layout = layout }.Squeezes()) Check(false, squeeze + when);
            HashSet<LevelLayout.Cell> reached = WalkFrom(layout, doors[0].cells[1]);
            foreach (LevelLayout.Cell cell in layout.FindAny(".DEV$PZTRKmvfwtuj~%+:")) Check(reached.Contains(cell), $"{cell} cannot be reached without breaking or jumping over something{when}");
        }
        return problems.Distinct().ToList();
    }

    // The one that opens a cracked wall. It has to stay where there is something behind it.
    public List<LevelLayout.Cell> PileFor(List<LevelLayout.Cell> crackedWall)
    {
        return Layout.GroupsOfAny(Piles).FirstOrDefault(pile => pile.Any(c => Layout.At(c) == LevelLayout.Barrel
            && crackedWall.Any(w => (w.X - c.X) * (w.X - c.X) + (w.Y - c.Y) * (w.Y - c.Y) < LevelLayout.BlastRadius * LevelLayout.BlastRadius)));
    }

    private static IEnumerable<LevelLayout.Cell> Neighbours(LevelLayout.Cell c)
    {
        yield return new LevelLayout.Cell(c.X + 1, c.Y);
        yield return new LevelLayout.Cell(c.X - 1, c.Y);
        yield return new LevelLayout.Cell(c.X, c.Y + 1);
        yield return new LevelLayout.Cell(c.X, c.Y - 1);
    }

    // Where a dumpster stops, and all it goes over on the way
    private List<LevelLayout.Cell> AfterRolling(List<LevelLayout.Cell> dumpster) => Moved(dumpster, LevelLayout.DumpsterRoll);
    private IEnumerable<LevelLayout.Cell> RollsOver(List<LevelLayout.Cell> dumpster) => Enumerable.Range(1, LevelLayout.DumpsterRoll).SelectMany(i => Moved(dumpster, i)).Where(c => !dumpster.Contains(c));
    private List<LevelLayout.Cell> Moved(List<LevelLayout.Cell> cells, int tiles) => cells.Select(c => new LevelLayout.Cell(c.X + (isMirrored ? -tiles : tiles), c.Y)).ToList();

    private LevelLayout Without(IEnumerable<LevelLayout.Cell> cells, List<LevelLayout.Cell> instead = null, char letter = LevelLayout.Floor)
    {
        HashSet<LevelLayout.Cell> gone = new HashSet<LevelLayout.Cell>(cells);
        return new LevelLayout(Layout.Map.Select((row, y) => new string(row.Select((old, x) => instead != null && instead.Contains(new LevelLayout.Cell(x, y)) ? letter : gone.Contains(new LevelLayout.Cell(x, y)) ? LevelLayout.Floor : old).ToArray())).ToArray());
    }

    private static HashSet<LevelLayout.Cell> WalkFrom(LevelLayout layout, LevelLayout.Cell start, LevelLayout.Rect? without = null, string alsoInTheWay = "")
    {
        const string InTheWay = "# CdsbrNMYIJXOhW=zcqlpi,n4y0";
        HashSet<LevelLayout.Cell> reached = new HashSet<LevelLayout.Cell> { start };
        Queue<LevelLayout.Cell> open = new Queue<LevelLayout.Cell>(reached);
        while (open.Count > 0)
        {
            LevelLayout.Cell c = open.Dequeue();
            foreach (LevelLayout.Cell next in Neighbours(c))
                if (InTheWay.IndexOf(layout.At(next)) < 0 && alsoInTheWay.IndexOf(layout.At(next)) < 0 && !(without?.Contains(next) ?? false) && reached.Add(next)) open.Enqueue(next);
        }
        return reached;
    }
}
