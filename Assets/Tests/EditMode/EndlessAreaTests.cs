using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class EndlessAreaTests
{
    private const int RUNS = 300, AREAS = 25;

    // In the order the builder puts them into the game
    private static List<RoomShape> Shapes() => EndlessLooks.Create().SelectMany(map => new[] { map.Shape(), map.Mirrored().Shape() }).ToList();

    private static List<PlannedArea> Plan(int seed, List<RoomShape> shapes, int areas = AREAS)
    {
        AreaPlanner planner = new AreaPlanner(shapes, seed);
        return new[] { AreaPlanner.Start(shapes) }.Concat(Enumerable.Range(0, areas).Select(i => planner.Next((seed + i / 5) % 2))).ToList();
    }

    private static string Text(IEnumerable<PlannedArea> areas) => string.Join("|", areas.SelectMany(a => a.Rooms).Select(r =>
        $"{r.Shape} {r.X} {r.Y} {string.Join(",", r.Open)} {string.Join(",", r.Loot)} {r.Secret}"));

    [Test]
    public void EveryRoomFollowsTheRules()
    {
        foreach (EndlessRoomMap map in EndlessLooks.Create())
        {
            Assert.That(map.Validate(), Is.Empty);
            Assert.That(map.Mirrored().Validate(), Is.Empty);
        }
        Assert.That(EndlessLooks.Create().Count(m => m.Kind == RoomKind.Explore), Is.GreaterThanOrEqualTo(8));
    }

    [Test]
    public void TheSameNumberGivesTheSameAreasAndOthersDiffer()
    {
        List<RoomShape> shapes = Shapes();
        Assert.That(Text(Plan(7, shapes)), Is.EqualTo(Text(Plan(7, Shapes()))));
        Assert.That(Enumerable.Range(1, RUNS).Select(seed => Text(Plan(seed, shapes, 3))).Distinct().Count(), Is.EqualTo(RUNS));
    }

    // Changing this would make another run out of every number somebody wrote down, and out of a daily run
    [Test]
    public void DiceNeverChange()
    {
        Dice dice = new Dice(12345, 6, 7);
        Assert.That(Enumerable.Range(0, 6).Select(i => dice.Range(0, 1000)).ToArray(), Is.EqualTo(new[] { 19, 714, 968, 649, 270, 126 }));
    }

    [Test]
    public void RoomsNeverOverlapAndDoorsMeet()
    {
        List<RoomShape> shapes = Shapes();
        for (int seed = 1; seed <= RUNS; seed++)
        {
            List<PlannedArea> areas = Plan(seed, shapes);
            List<PlannedRoom> rooms = areas.SelectMany(a => a.Rooms).ToList();
            HashSet<(int, int)> taken = new HashSet<(int, int)>();
            foreach (PlannedRoom room in rooms)
                for (int x = 0; x < shapes[room.Shape].Width; x += 1)
                    for (int y = 0; y < shapes[room.Shape].Height; y += 1)
                        if (!taken.Add((room.X + x, room.Y + y))) Assert.Fail($"run {seed}: two rooms at {room.X + x}, {room.Y + y}");

            // Every open door has another one right behind it, only the last one waits for the next area.
            // At the end of a sector there are two, and one of them leads nowhere.
            List<(int x, int y, Side side)> doors = rooms.SelectMany(r => r.Open.Select(d => At(shapes[r.Shape], r, d))).ToList();
            int lonely = 0;
            foreach ((int x, int y, Side side) in doors)
            {
                int right = side == Side.East ? 1 : side == Side.West ? -1 : 0, down = side == Side.South ? 1 : side == Side.North ? -1 : 0;
                if (!doors.Contains((x + right, y + down, AreaPlanner.Opposite(side)))) lonely++;
            }
            Assert.That(lonely, Is.EqualTo(1 + areas.Count(a => a.Ways.Count > 0)), $"run {seed}");
        }
    }

    private static (int, int, Side) At(RoomShape shape, PlannedRoom room, int index)
    {
        RoomDoor door = shape.Doors[index];
        switch (door.side)
        {
            case Side.West: return (room.X, room.Y + door.at, door.side);
            case Side.East: return (room.X + shape.Width - 1, room.Y + door.at, door.side);
            case Side.North: return (room.X + door.at, room.Y, door.side);
            default: return (room.X + door.at, room.Y + shape.Height - 1, door.side);
        }
    }

    [Test]
    public void EveryAreaHasWhatItNeeds()
    {
        List<RoomShape> shapes = Shapes();
        for (int seed = 1; seed <= RUNS; seed++)
        {
            List<PlannedArea> areas = Plan(seed, shapes);
            foreach (PlannedArea area in areas.Skip(1))
            {
                List<PlannedRoom> explore = area.Explore.ToList();
                Assert.That(explore.Count, Is.InRange(area.Number == 1 ? 2 : 3, 5), $"run {seed}, area {area.Number}");
                Assert.That(explore.All(r => shapes[r.Shape].Kind == RoomKind.Explore));
                Assert.That(shapes[area.Lockdown.Shape].Kind, Is.EqualTo(RoomKind.Lockdown));
                Assert.That(shapes[area.Safe.Shape].Kind, Is.EqualTo(RoomKind.Safe));
                Assert.That(explore.Select(r => shapes[r.Shape].Name).Distinct().Count(), Is.EqualTo(explore.Count), "no room twice");
                Assert.That(explore[0].IsAside, Is.False);
                Assert.That(area.Rooms.All(r => r.Loot.Count <= shapes[r.Shape].Loot));

                List<LootKind> loot = area.Rooms.SelectMany(r => r.Loot).ToList();
                Assert.That(explore.Where(r => !r.IsAside).SelectMany(r => r.Loot).Contains(LootKind.Ammo), "ammo on the way");
                Assert.That(loot.Count(l => l == LootKind.Health), Is.EqualTo(area.Extra == WayExtra.Supplies ? 2 : 1));
                Assert.That(loot, Has.No.Member(LootKind.Chest), "only in hidden rooms and safe rooms");
                Assert.That(loot, Has.No.Member(LootKind.Relic));
            }
        }
    }

    [Test]
    public void AboutSixOfTenAreasHideSomething()
    {
        List<RoomShape> shapes = Shapes();
        List<PlannedArea> areas = Enumerable.Range(1, RUNS).SelectMany(seed => Plan(seed, shapes).Skip(1)).ToList();
        List<PlannedRoom> hiding = areas.SelectMany(a => a.Rooms).Where(r => r.Secret != null).ToList();
        Assert.That(hiding.All(r => shapes[r.Shape].HasSecret));
        Assert.That(areas.All(a => a.Rooms.Count(r => r.Secret != null) <= 1));
        Assert.That((float)hiding.Count / areas.Count, Is.InRange(0.55f, 0.65f));
        foreach (LootKind kind in new[] { LootKind.Chest, LootKind.Ammo, LootKind.Health, LootKind.Relic })
            Assert.That(hiding.Count(r => r.Secret == kind), Is.GreaterThan(hiding.Count / 10));
    }

    [Test]
    public void MostAreasHaveARoomAside()
    {
        List<RoomShape> shapes = Shapes();
        List<PlannedArea> areas = Enumerable.Range(1, RUNS).SelectMany(seed => Plan(seed, shapes, 8).Skip(1)).ToList();
        Assert.That(areas.Count(a => a.Explore.Any(r => r.IsAside)), Is.GreaterThan(areas.Count * 0.95));
        // Not all of them in a line
        Assert.That(areas.Count(a => a.Rooms.Select(r => r.Y).Max() - a.Rooms.Select(r => r.Y).Min() > 12), Is.GreaterThan(areas.Count * 0.7));
    }

    [Test]
    public void UpgradesCostPointsAndHaveALimit()
    {
        EndlessUpgrades own = new EndlessUpgrades();
        Assert.That(own.Buy(UpgradeKind.FireRate, 1), Is.False, "nobody has a point at the start");
        Assert.That(own.Buy(UpgradeKind.FireRate, 3), Is.True);
        Assert.That(own.PointsAt(3), Is.EqualTo(1));
        Assert.That(own.Buy(UpgradeKind.MaxHealth, 3), Is.True);
        Assert.That(own.Buy(UpgradeKind.MaxHealth, 3), Is.False);
        while (own.Buy(UpgradeKind.FireRate, 1000)) { }
        Assert.That(own.Bought(UpgradeKind.FireRate), Is.EqualTo(EndlessUpgrades.LimitOf(UpgradeKind.FireRate)));
        // From another machine
        Assert.That(own.Buy((UpgradeKind)99, 1000), Is.False);
        Assert.That(own.Buy((UpgradeKind)(-1), 1000), Is.False);
    }

    [Test]
    public void OffersAreDifferentAndStillLeft()
    {
        EndlessUpgrades own = new EndlessUpgrades();
        List<UpgradeKind> offered = new List<UpgradeKind>();
        Dice dice = new Dice(1, 2, 3);
        int level = 1000;
        while (true)
        {
            own.Refill(offered, 4, true, dice);
            Assert.That(offered.Distinct().Count(), Is.EqualTo(offered.Count));
            Assert.That(offered.All(own.IsLeft));
            if (offered.Count == 0) break;
            UpgradeKind bought = offered[0];
            Assert.That(own.Buy(bought, level), Is.True);
            offered.Remove(bought);
        }
        Assert.That(System.Enum.GetValues(typeof(UpgradeKind)).Cast<UpgradeKind>().All(kind => !own.IsLeft(kind) && EndlessUpgrades.LimitOf(kind) > 0));

        offered.Clear();
        for (int i = 0; i < 50; i++)
        {
            offered.Clear();
            new EndlessUpgrades().Refill(offered, 4, false, dice);
            Assert.That(offered, Has.Count.EqualTo(4).And.No.Member(UpgradeKind.AmmoReserve));
        }
    }

    [Test]
    public void ScrapIsSpentOnlyOnce()
    {
        EndlessPurse purse = new EndlessPurse(new ScrapRules());
        Assert.That(purse.Buy(Supply.Armor, 49, 1, out _), Is.False);
        Assert.That(purse.Buy(Supply.Armor, 70, 1, out int price), Is.True);
        Assert.That(price, Is.EqualTo(50));
        Assert.That(purse.Left(70), Is.EqualTo(20));
        Assert.That(purse.Buy(Supply.Ammo, 70, 1, out _), Is.False);
        // Another machine can ask for anything
        Assert.That(purse.Buy((Supply)99, 100000, 1, out _), Is.False);
        Assert.That(purse.Buy((Supply)(-1), 100000, 1, out _), Is.False);
        Assert.That(purse.Left(70), Is.EqualTo(20));
    }

    [Test]
    public void PricesGoUpWithSectorsAndNewOffersWithEachTime()
    {
        EndlessPurse purse = new EndlessPurse(new ScrapRules());
        Assert.That(new[] { 0, 1, 5, 6, 11 }.Select(area => purse.PriceOf(Supply.Armor, area)), Is.EqualTo(new[] { 50, 50, 50, 60, 70 }));
        Assert.That(purse.PriceOf(Supply.NewOffers, 2), Is.EqualTo(20));
        purse.Buy(Supply.NewOffers, 1000, 2, out _);
        purse.Buy(Supply.NewOffers, 1000, 2, out _);
        Assert.That(purse.PriceOf(Supply.NewOffers, 2), Is.EqualTo(60));
        Assert.That(purse.PriceOf(Supply.NewOffers, 3), Is.EqualTo(20));
        Assert.That(purse.Left(1000), Is.EqualTo(940));
        purse.Buy(Supply.NewOffers, 1000, 3, out _);
        Assert.That(purse.PriceOf(Supply.NewOffers, 3), Is.EqualTo(40));
    }

    [Test]
    public void NewOffersAreOtherOnes()
    {
        Dice dice = new Dice(5, 0, 1);
        EndlessUpgrades own = new EndlessUpgrades();
        List<UpgradeKind> offered = new List<UpgradeKind>();
        own.Refill(offered, 4, true, dice);
        for (int i = 0; i < 50; i++)
        {
            List<UpgradeKind> before = offered.ToList();
            Assert.That(own.HasOthers(offered, true));
            own.Replace(offered, 4, true, dice);
            Assert.That(offered, Has.Count.EqualTo(4));
            Assert.That(offered, Is.Unique);
            // Seven kinds, so the three that were not there and one of the others
            Assert.That(offered.Except(before).Count(), Is.EqualTo(3));
        }
        foreach (UpgradeKind kind in System.Enum.GetValues(typeof(UpgradeKind)).Cast<UpgradeKind>().Where(kind => !offered.Contains(kind)))
            while (own.IsLeft(kind)) own.Buy(kind, 1000);
        Assert.That(own.HasOthers(offered, true), Is.False);
    }
}
