using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

// The EndlessRoomBuilder stops at the first picture it cannot find. This finds all of them, without Unity.
public class EndlessPicturesTests
{
    // What the LevelBuilder asks for when it finds a letter on a map. A new letter, or a new picture for one, belongs in here, too.
    private static readonly Dictionary<char, string[]> PICTURES = new Dictionary<char, string[]>
    {
        [LevelLayout.LowCrate] = new[] { "CrateLow" },
        [LevelLayout.Barrier] = new[] { "Barrier" },
        [LevelLayout.Shelf] = new[] { "ShelfBoxes", "ShelfChemicals" },
        [LevelLayout.Desk] = new[] { "DeskPapers", "DeskComputer" },
        [LevelLayout.Bed] = new[] { "Bed", "BedStained" },
        [LevelLayout.Sleeper] = new[] { "Bed", "BedStained", "ZombieAsleep", "ZombieAwake" },
        [LevelLayout.Pod] = new[] { "PodBroken", "PodCracked", "PodSealed" },
        [LevelLayout.Generator] = new[] { "Generator" },
        [LevelLayout.Pillar] = new[] { "Pillar", "PillarBroken" },
        [LevelLayout.MedicalCabinet] = new[] { "MedicalCabinet" },
        [LevelLayout.FuseCabinet] = new[] { "FuseCabinet" },
        [LevelLayout.BreakableCrate] = new[] { "CrateBreakable" },
        [LevelLayout.Barrel] = new[] { "Barrel" },
        [LevelLayout.CrackedWall] = new[] { "CrackedWall" },
        [LevelLayout.HiddenPassage] = new[] { "BrokenWall" },
        [LevelLayout.Window] = new[] { "Window", "WindowBroken" },
        [LevelLayout.GasValve] = new[] { "Gas", "GasValveOpen", "GasValveClosed" },
        [LevelLayout.Car] = new[] { "CarWreck", "Fire" },
        [LevelLayout.Fuel] = new[] { "Fuel", "FuelBurnt", "Fire" },
        [LevelLayout.Dumpster] = new[] { "Dumpster" },
        [LevelLayout.StreetLamp] = new[] { "StreetLamp" },
        [LevelLayout.Track] = new[] { "Track", "TrackEdge", "TrackTunnel", "TrainFront", "TrainCar" },
        [LevelLayout.SteamPipe] = new[] { "SteamPipe", "SteamPipeBurst", "Steam" },
        [LevelLayout.FuseBox] = new[] { "FuseBoxOff", "FuseBoxOn" },
        [LevelLayout.Turret] = new[] { "TurretBase", "TurretBarrel", "TurretBarrelOurs" },
        [LevelLayout.TurretTerminal] = new[] { "TurretTerminal", "TurretTerminalOurs" },
        [LevelLayout.Laser] = new[] { "Laser" },
        [LevelLayout.Emitter] = new[] { "LaserEmitter" },
        [LevelLayout.ShallowWater] = new[] { "WaterShallow", "WaterEdge", "Ripple" },
        [LevelLayout.DeepWater] = new[] { "WaterDeep", "WaterEdge", "Ripple" },
        [LevelLayout.Bridge] = new[] { "WaterDeep", "WaterEdge", "Ripple" },
        [LevelLayout.TornCable] = new[] { "TornCable", "Sparks" },
        [LevelLayout.Crane] = new[] { "CraneConsole", "CraneConsoleUsed", "DropZone", "CraneContainer" },
        [LevelLayout.Container] = new[] { "ContainerBlue", "ContainerOrange", "ContainerGray" },
        [LevelLayout.Mine] = new[] { "Mine", "MineHole" },
        [LevelLayout.SearchLamp] = new[] { "SearchLamp", "SearchHead", "SearchSpot", "SearchBeam" },
        [LevelLayout.LockdownTerminal] = new[] { "LockdownTerminal", "LockdownTerminalAlarm" },
        [EndlessRoomMap.Upgrades] = new[] { "UpgradeTerminal" },
        [EndlessRoomMap.Way] = new[] { "WayConsole", "WayConsoleOpen", "WayConsoleShut" },
        [EndlessRoomMap.Secret] = new[] { "Scratches" }
    };
    // Walls and floors are asked for by name. The others only mark a place.
    private const string WITHOUT = "#. DPEV$KRm%";
    private static readonly string[] ALWAYS = { "Wall", "RoomEdge", "Threshold", "Door" };
    // Not in a room, but made by the same menu item
    private static readonly string[] USABLES = { "HealthStation", "HealthStationEmpty", "WeaponChest", "WeaponChestOpen", "Relic", "RelicFound" };

    [Test]
    public void EveryRoomHasAllItsPictures()
    {
        string sprites = Path.Combine(Project(), "Assets", "Sprites");
        SortedSet<string> missing = new SortedSet<string>();
        foreach (EndlessRoomMap map in EndlessLooks.Create())
        {
            LevelDefinition level = map.AsLevel();
            foreach (string picture in USABLES) Find(map, picture + ".png");
            foreach (string picture in ALWAYS) Find(map, picture + ".png");
            Find(map, "Wall.asset");
            foreach (LevelDefinition.Floor floor in level.Floors) Find(map, floor.Picture + ".png");
            foreach (LevelDefinition.Decoration decoration in level.Decorations) Find(map, decoration.Picture + ".png");
            foreach (LevelDefinition.Swap swap in level.Swaps) Find(map, swap.To + (swap.From == "Wall" ? ".asset" : ".png"));
            if (level.StormAreas.Length > 0)
                foreach (string picture in new[] { "Ash", "Shelter" }) Find(map, picture + ".png");

            for (int y = 0; y < level.Layout.Height; y++)
                for (int x = 0; x < level.Layout.Width; x++)
                {
                    char letter = level.Layout.At(x, y);
                    if (WITHOUT.IndexOf(letter) >= 0) continue;
                    Assert.That(PICTURES.ContainsKey(letter), $"{map.Look}, {map.Name}: which pictures does '{letter}' need?");
                    foreach (string picture in PICTURES[letter]) Find(map, picture + ".png");
                    if (letter != LevelLayout.Car || level.PictureAt(new LevelLayout.Cell(x, y), "Car") != "Car") continue;
                    foreach (string car in new[] { "CarBlue", "CarTaxi", "CarWhite", "CarPolice" }) Find(map, car + ".png");
                }
        }
        Assert.That(missing, Is.Empty, "neither in the folder of the look nor in the one of the Lab");

        // Where LevelBuilder.ArtPath looks. Unity makes a picture of its own guess without the .meta next to it.
        void Find(EndlessRoomMap map, string file)
        {
            if (new[] { map.Look, "Lab" }.Select(look => Path.Combine(sprites, look, file)).Any(path => File.Exists(path) && File.Exists(path + ".meta"))) return;
            missing.Add($"{map.Look}: {file} for {map.Name}");
        }
    }

    // Unity runs tests in it, dotnet somewhere below
    private static string Project()
    {
        DirectoryInfo folder = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (folder != null && !Directory.Exists(Path.Combine(folder.FullName, "Assets", "Sprites"))) folder = folder.Parent;
        Assert.That(folder, Is.Not.Null, "not in the project");
        return folder.FullName;
    }
}
