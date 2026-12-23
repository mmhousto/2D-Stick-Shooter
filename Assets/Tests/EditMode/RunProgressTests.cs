using NUnit.Framework;

public class RunProgressTests
{
    private static WeaponLoadout Create() => new WeaponLoadout(new[] { new AmmoLimits(0, 0, 0), new AmmoLimits(16, 30, 10) });

    [SetUp]
    [TearDown]
    public void Reset() => RunProgress.Reset();

    [Test]
    public void XpLevelsUpPastTheLimit()
    {
        Assert.That(RunProgress.AddXP(100), Is.False);
        Assert.That(RunProgress.AddXP(1), Is.True);
        Assert.That(RunProgress.Level, Is.EqualTo(2));
        Assert.That(RunProgress.Xp, Is.EqualTo(0));
        Assert.That(RunProgress.XpNeeded, Is.EqualTo(190));
    }

    [Test]
    public void TheNextLevelGetsTheSameWeapons()
    {
        WeaponLoadout first = RunProgress.Loadout(Create());
        first.Take(1);
        first.Spend(1);

        WeaponLoadout next = RunProgress.Loadout(Create());
        Assert.That(next.Equipped(Hand.Right), Is.EqualTo(1));
        Assert.That(next.Ammo(1), Is.EqualTo(15));
    }

    [Test]
    public void EachPlayerHasTheirOwnMaxHealth()
    {
        RunProgress.SetMaxHealth(2, 121);
        Assert.That(RunProgress.MaxHealthOf(2, 100), Is.EqualTo(121));
        Assert.That(RunProgress.MaxHealthOf(1, 100), Is.EqualTo(100));
    }

    [Test]
    public void ANewRunStartsFromNothing()
    {
        RunProgress.AddXP(101);
        RunProgress.ImproveFireRate();
        RunProgress.ImproveMoveSpeed();
        RunProgress.ImproveSlowMo();
        RunProgress.SetMaxHealth(0, 110);
        RunProgress.Loadout(Create()).Take(1);

        RunProgress.Reset();
        Assert.That(RunProgress.Level, Is.EqualTo(1));
        Assert.That(new[] { RunProgress.FireInterval, RunProgress.MoveSpeed, RunProgress.SlowMo }, Is.All.EqualTo(1f));
        Assert.That(RunProgress.MaxHealthOf(0, 100), Is.EqualTo(100));
        Assert.That(RunProgress.Loadout(Create()).Owned.Count, Is.EqualTo(1));
    }
}
