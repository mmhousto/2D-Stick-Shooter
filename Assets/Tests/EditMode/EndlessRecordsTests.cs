using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// Daily runs, records, later starts, and runs that are stopped and go on
public class EndlessRecordsTests
{
    private static List<RoomShape> Shapes() => EndlessLooks.Create().SelectMany(map => new[] { map.Shape(), map.Mirrored().Shape() }).ToList();
    private static WeaponLoadout Loadout() => new WeaponLoadout(new[] { new AmmoLimits(0, 0, 0), new AmmoLimits(8, 30, 10), new AmmoLimits(10, 20, 6) }, EndlessArsenal.FirstTier);

    [TearDown]
    public void Forget() => RunProgress.Reset();

    [Test]
    public void DayIsWrittenLikeADate()
    {
        int day = DailyRun.DayOf(new DateTime(2027, 3, 9, 23, 59, 59, DateTimeKind.Utc));
        Assert.That(day, Is.EqualTo(20270309));
        Assert.That(DailyRun.TextFor(day), Is.EqualTo("2027-03-09"));
        Assert.That(DailyRun.HoursLeft(new DateTime(2027, 3, 9, 23, 59, 59)), Is.EqualTo(1));
        Assert.That(DailyRun.HoursLeft(new DateTime(2027, 3, 9)), Is.EqualTo(24));
    }

    // If this changes, players with another version have another run on the same day
    [Test]
    public void EachDayHasARunOfItsOwn()
    {
        int[] seeds = Enumerable.Range(0, 1000).Select(i => DailyRun.SeedOf(DailyRun.DayOf(new DateTime(2027, 1, 1).AddDays(i)))).ToArray();
        Assert.That(seeds, Is.Unique);
        Assert.That(seeds, Has.All.GreaterThan(0));
        Assert.That(DailyRun.SeedOf(20270101), Is.EqualTo(seeds[0]));
    }

    [Test]
    public void KeepsTheBestAloneAndInATeam()
    {
        EndlessRecords records = new EndlessRecords();
        records.AreaCleared(false, 7, 0, 0);
        records.AreaCleared(false, 3, 0, 0);
        records.AreaCleared(true, 4, 0, 0);
        Assert.That(records.alone.most, Is.EqualTo(7));
        Assert.That(records.team.most, Is.EqualTo(4));
        Assert.That(records.sectors, Is.EqualTo(1));

        Assert.That(records.SectorCleared(false, 600f), Is.True);
        Assert.That(records.SectorCleared(false, 700f), Is.False);
        Assert.That(records.SectorCleared(false, 0f), Is.False);
        Assert.That(records.SectorCleared(false, float.NaN), Is.False);
        Assert.That(records.alone.fastestSector, Is.EqualTo(600f));
        Assert.That(records.team.fastestSector, Is.Zero);
    }

    [Test]
    public void LaterStartsCountOnTheirOwn()
    {
        EndlessRecords records = new EndlessRecords();
        records.AreaCleared(false, 13, 10, 0);
        Assert.That(records.alone.most, Is.Zero);
        Assert.That(records.Best(false, 10, 0), Is.EqualTo(3));
        Assert.That(records.Best(false, 5, 0), Is.Zero);
        Assert.That(records.Best(true, 10, 0), Is.Zero);
        // It still opens the way to the next one
        records.AreaCleared(false, 15, 10, 0);
        Assert.That(records.sectors, Is.EqualTo(3));
        // Nothing was cleared, or the numbers are wrong
        records.AreaCleared(false, 10, 10, 0);
        records.AreaCleared(false, int.MaxValue, int.MaxValue - 5, 0);
        Assert.That(records.Best(false, 10, 0), Is.EqualTo(5));
        Assert.That(records.sectors, Is.EqualTo(3));
    }

    [Test]
    public void DailyRunsAreCountedByDay()
    {
        EndlessRecords records = new EndlessRecords();
        records.AreaCleared(false, 8, 0, 20270101);
        records.AreaCleared(false, 2, 0, 20270102);
        Assert.That(records.Best(false, 0, 20270102), Is.EqualTo(2));
        Assert.That(records.Best(false, 0, 20270101), Is.Zero);
        Assert.That(records.alone.bestDaily, Is.EqualTo(8));
        Assert.That(records.alone.most, Is.EqualTo(8));
        // One from yesterday that goes on
        records.AreaCleared(false, 9, 0, 20270101);
        Assert.That(records.Best(false, 0, 20270102), Is.EqualTo(2));
        Assert.That(records.alone.bestDaily, Is.EqualTo(9));
    }

    [Test]
    public void BrokenRecordsArePutRight()
    {
        EndlessRecords records = new EndlessRecords { sectors = int.MaxValue, alone = null, team = new EndlessRecords.Board { later = null, fastestSector = float.NaN } };
        records.Repair();
        Assert.That(records.sectors, Is.EqualTo(EndlessRecords.MostSectors));
        Assert.That(records.alone, Is.Not.Null);
        Assert.That(records.team.fastestSector, Is.Zero);
        records.AreaCleared(true, 6, 5, 0);
        Assert.That(records.Best(true, 5, 0), Is.EqualTo(1));
    }

    [Test]
    public void StartsLaterAreNeverInTheLab([Values(5, 10, 50)] int start)
    {
        List<RoomShape> shapes = Shapes();
        HashSet<string> looks = new HashSet<string>();
        for (int seed = 1; seed <= 60; seed++)
        {
            AreaPlanner planner = new AreaPlanner(shapes, seed, 0, start);
            PlannedArea area = planner.Next();
            Assert.That(area.Number, Is.EqualTo(start + 1));
            Assert.That(area.Look, Is.Not.EqualTo("Lab").And.Not.EqualTo(AreaPlanner.RareLook));
            looks.Add(area.Look);
            for (int i = 2; i <= 5; i++) Assert.That(planner.Next().HasBoss, Is.EqualTo(i == 5));
        }
        Assert.That(looks.Count, Is.GreaterThan(3));
    }

    [Test]
    public void StartingLaterGivesAPointForEachArea()
    {
        RunProgress.StartLater(10);
        Assert.That(RunProgress.Level, Is.EqualTo(11));
        RunProgress.StartLater(0);
        Assert.That(RunProgress.Level, Is.EqualTo(11));
    }

    [Test]
    public void DiceGoOnWhereTheyWere()
    {
        Dice dice = new Dice(5, 1, 2);
        for (int i = 0; i < 10; i++) dice.Range(0, 100);
        Dice other = Dice.GoOn(dice.State);
        for (int i = 0; i < 20; i++) Assert.That(other.Range(0, 1000), Is.EqualTo(dice.Range(0, 1000)));
    }

    [Test]
    public void WeaponsComeBack()
    {
        WeaponLoadout before = Loadout();
        before.Take(1, WeaponTier.Epic, out _);
        before.Take(1, WeaponTier.Common, out _);
        before.Take(2, WeaponTier.Rare, out _);
        before.ImproveReserve();
        before.TakeAmmoBox();
        before.Spend(1);
        before.Equip(Hand.Left, 2);
        before.Equip(Hand.Right, 1);
        EndlessSave save = new EndlessSave { upgrades = EndlessSave.Kinds.Select(kind => kind == UpgradeKind.AmmoReserve ? 1 : 0).ToArray() };
        before.Save(save);

        WeaponLoadout after = Loadout();
        after.Load(save);
        Assert.That(after.Owned, Is.EqualTo(before.Owned));
        for (int i = 0; i < 3; i++)
        {
            Assert.That(after.Ammo(i), Is.EqualTo(before.Ammo(i)));
            Assert.That(after.MaxAmmo(i), Is.EqualTo(before.MaxAmmo(i)));
            if (before.Owned.Contains(i)) Assert.That(after.BestOf(i), Is.EqualTo(before.BestOf(i)));
        }
        Assert.That(after.Equipped(Hand.Left), Is.EqualTo(before.Equipped(Hand.Left)));
        Assert.That(after.Equipped(Hand.Right), Is.EqualTo(before.Equipped(Hand.Right)));
    }

    // Somebody changed the file: nothing breaks, and nobody is without a weapon
    [Test]
    public void WrongWeaponsAreLeftOut()
    {
        EndlessSave save = new EndlessSave { seed = 1, area = 1, tiers = new[] { -5, 99, 77, 2 }, ammo = new[] { 5, 1000000, -4 }, leftHand = 40, rightHand = -3, upgrades = new[] { 1000000, -5 } };
        Assert.That(save.Repair(), Is.True);
        WeaponLoadout loadout = Loadout();
        loadout.Load(save);
        Assert.That(loadout.Owned, Is.EqualTo(new[] { 0, 1 }));
        Assert.That(loadout.BestOf(0), Is.EqualTo(EndlessArsenal.FirstTier));
        Assert.That(loadout.Ammo(1), Is.EqualTo(loadout.MaxAmmo(1)));
        Assert.That(loadout.Ammo(2), Is.Zero);
        Assert.That(loadout.Equipped(Hand.Left), Is.Zero);
        Assert.That(loadout.Equipped(Hand.Right), Is.Zero);
        Assert.That(save.TimesBought(UpgradeKind.FireRate), Is.EqualTo(EndlessUpgrades.LimitOf(UpgradeKind.FireRate)));
        Assert.That(save.TimesBought(UpgradeKind.MoveSpeed), Is.Zero);
        Assert.That(save.TimesBought(UpgradeKind.AmmoReserve), Is.Zero);
    }

    [Test]
    public void SavesWithoutARunAreNotTaken()
    {
        Assert.That(new EndlessSave().Repair(), Is.False);
        Assert.That(new EndlessSave { seed = 1, area = 3 }.Repair(), Is.True);
        Assert.That(new EndlessSave { seed = 1, area = 3, version = 99 }.Repair(), Is.False);
        Assert.That(new EndlessSave { seed = 1, area = int.MaxValue }.Repair(), Is.False);
        Assert.That(new EndlessSave { seed = 1, area = -1 }.Repair(), Is.False);
        Assert.That(new EndlessSave { seed = 1, area = 5, start = 5 }.Repair(), Is.False);
        Assert.That(new EndlessSave { seed = 1, area = 5, start = 3 }.Repair(), Is.False);

        EndlessSave odd = new EndlessSave { seed = 1, area = 3, scrap = int.MaxValue, level = -4, health = -10, seconds = float.NaN, tiers = null };
        Assert.That(odd.Repair(), Is.True);
        Assert.That(odd.scrap + odd.scrap, Is.Positive);
        Assert.That(odd.level, Is.EqualTo(1));
        Assert.That(odd.health, Is.EqualTo(1));
        Assert.That(odd.seconds, Is.Zero);
        Assert.That(odd.tiers, Is.Empty);
    }

    [Test]
    public void ProgressAndCountsComeBack()
    {
        RunProgress.SetXP(7, 12);
        EndlessUpgrades upgrades = new EndlessUpgrades();
        Assert.That(upgrades.Buy(UpgradeKind.FireRate, 7), Is.True);
        Assert.That(upgrades.Buy(UpgradeKind.SlowMo, 7), Is.True);
        RunProgress.ImproveFireRate();
        RunProgress.ImproveSlowMo();
        float fire = RunProgress.FireInterval, slow = RunProgress.SlowMo;
        LevelStats stats = new LevelStats { Seconds = 90f };
        stats.CountKill(0);
        EndlessPurse purse = new EndlessPurse(new ScrapRules());
        purse.Add(40);
        EndlessSave save = new EndlessSave { seed = 1, area = 3 };
        upgrades.Save(save);
        stats.Save(save);
        purse.Save(save);
        RunProgress.Save(save, 120);
        Assert.That(save.Repair(), Is.True);

        RunProgress.Reset();
        RunProgress.Load(save);
        EndlessUpgrades after = new EndlessUpgrades();
        after.Load(save);
        LevelStats counted = new LevelStats();
        counted.Load(save);
        EndlessPurse money = new EndlessPurse(new ScrapRules());
        money.Load(save);
        Assert.That((RunProgress.Level, RunProgress.Xp), Is.EqualTo((7, 12)));
        Assert.That((RunProgress.FireInterval, RunProgress.SlowMo), Is.EqualTo((fire, slow)));
        Assert.That(after.Spent, Is.EqualTo(2));
        Assert.That(money.Left(10), Is.EqualTo(50));
        Assert.That((counted.Time, counted.Kills), Is.EqualTo((stats.Time, stats.Kills)));
    }
}
