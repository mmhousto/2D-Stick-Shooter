using System.Linq;
using NUnit.Framework;

public class LevelStatsTests
{
    [Test]
    public void EveryPlayerCountsAndTheTeamIsAllOfThem()
    {
        LevelStats stats = new LevelStats();
        stats.CountKill(0);
        stats.CountKill(2);
        stats.CountKill(2);
        stats.CountKill(LevelStats.NOBODY);
        stats.CountDeath(1);

        Assert.That(stats.Kills, Is.EqualTo(4));
        Assert.That(stats.Deaths, Is.EqualTo(1));
        Assert.That(stats.IsTeam, Is.True);
        Assert.That(stats.Players.Select(p => p.Name), Is.EqualTo(new[] { "Player 1", "Player 3", "Player 2", "Traps" }));
        Assert.That(stats.Players[1].Kills, Is.EqualTo(2));
    }

    [Test]
    public void AloneWithTrapsIsNoTeam()
    {
        LevelStats stats = new LevelStats();
        stats.CountKill(0);
        stats.CountKill(LevelStats.NOBODY);
        Assert.That(stats.IsTeam, Is.False);
        Assert.That(stats.Kills, Is.EqualTo(2));
    }

    [Test]
    public void ArrivesAsItWasSent()
    {
        LevelStats stats = new LevelStats();
        stats.Add(3, "Zed#1234", 12, 2);
        stats.Add(0, "", 5, 0);
        Assert.That(stats.Players.Select(p => p.Name), Is.EqualTo(new[] { "Zed", "Player 1" }));
        Assert.That(stats.Kills, Is.EqualTo(17));
        Assert.That(stats.Deaths, Is.EqualTo(2));
    }

    [TestCase("Zed#1234", "Zed")]
    [TestCase("<size=900>Zed</size>", "size=900Zed/size")]
    [TestCase("a\nb\u202Ec\0", "abc")]
    [TestCase("  \t ", "")]
    [TestCase(null, "")]
    [TestCase("ABCDEFGHIJKLMNOPQRSTUVWXYZ", "ABCDEFGHIJKLMNOP")]
    public void NamesCannotChangeTheScreen(string sent, string shown)
    {
        Assert.That(LevelStats.CleanName(sent), Is.EqualTo(shown));
    }

    [TestCase(247f, "4:07")]
    [TestCase(3847f, "1:04:07")]
    public void TimeIsReadable(float seconds, string text)
    {
        Assert.That(new LevelStats { Seconds = seconds }.Time, Is.EqualTo(text));
    }
}
