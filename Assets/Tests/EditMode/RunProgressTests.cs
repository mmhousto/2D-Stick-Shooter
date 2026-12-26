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
        RunProgress.ImproveHeatCapacity();
        RunProgress.ImproveCooling();
        RunProgress.SetMaxHealth(0, 110);
        RunProgress.Loadout(Create()).Take(1);

        RunProgress.Reset();
        Assert.That(RunProgress.Level, Is.EqualTo(1));
        Assert.That(new[] { RunProgress.FireInterval, RunProgress.MoveSpeed, RunProgress.SlowMo, RunProgress.HeatPerShot, RunProgress.Cooling }, Is.All.EqualTo(1f));
        Assert.That(RunProgress.MaxHealthOf(0, 100), Is.EqualTo(100));
        Assert.That(RunProgress.Loadout(Create()).Owned.Count, Is.EqualTo(1));
    }

    [Test]
    public void TryingALevelAgainStartsWithWhatThePlayersCameWith()
    {
        RunProgress.AddXP(50);
        RunProgress.SetMaxHealth(3, 110);
        RunProgress.Loadout(Create()).Take(1);
        Assert.That(RunProgress.EnterLevel("Lab"), Is.False);

        // Twice, the second try must not change what the third one gets
        for (int i = 0; i < 2; i++)
        {
            RunProgress.AddXP(60);
            RunProgress.ImproveFireRate();
            RunProgress.ImproveHeatCapacity();
            RunProgress.ImproveCooling();
            RunProgress.SetMaxHealth(3, 121);
            RunProgress.SetMaxHealth(4, 121);
            RunProgress.Loadout(Create()).Spend(1);

            Assert.That(RunProgress.EnterLevel("Lab"), Is.True);
            Assert.That(RunProgress.Level, Is.EqualTo(1));
            Assert.That(RunProgress.Xp, Is.EqualTo(50));
            Assert.That(RunProgress.FireInterval, Is.EqualTo(1f));
            Assert.That(RunProgress.HeatPerShot, Is.EqualTo(1f));
            Assert.That(RunProgress.Cooling, Is.EqualTo(1f));
            Assert.That(RunProgress.MaxHealthOf(3, 100), Is.EqualTo(110));
            Assert.That(RunProgress.MaxHealthOf(4, 100), Is.EqualTo(100));
            Assert.That(RunProgress.Loadout(Create()).Ammo(1), Is.EqualTo(16));
            Assert.That(RunProgress.Loadout(Create()).Equipped(Hand.Right), Is.EqualTo(1));
        }
    }

    [Test]
    public void TheNextLevelIsNotANewTry()
    {
        RunProgress.EnterLevel("Lab");
        RunProgress.AddXP(101);
        Assert.That(RunProgress.EnterLevel("Quarantine"), Is.False);
        Assert.That(RunProgress.Level, Is.EqualTo(2));

        RunProgress.Reset();
        Assert.That(RunProgress.EnterLevel("Quarantine"), Is.False);
    }

    [TestCase(7.9f, "0:07")]
    [TestCase(247f, "4:07")]
    [TestCase(3847f, "1:04:07")]
    public void TimesAreReadable(float seconds, string expected)
    {
        Assert.That(new LevelStats { Seconds = seconds }.Time, Is.EqualTo(expected));
    }
}
