using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class EndlessRunTests
{
    private const int RUNS = 300;

    private static readonly WaveEnemy[] ENEMIES =
    {
        new WaveEnemy { name = "Zomb", weight = 3f },
        new WaveEnemy { name = "Fast", cost = 1.5f, weight = 2f, firstAreaEarliest = 2, firstAreaLatest = 3 },
        new WaveEnemy { name = "Dupe", cost = 2f, weight = 1.5f, firstAreaEarliest = 3, firstAreaLatest = 5 },
        new WaveEnemy { name = "Armor", cost = 2.5f, firstAreaEarliest = 5, firstAreaLatest = 8 },
        new WaveEnemy { name = "Shielded", cost = 2.5f, firstAreaEarliest = 8, firstAreaLatest = 11 }
    };

    private static WaveRules Rules() => new WaveRules
    {
        kinds = new[]
        {
            new WaveKind { name = "Horde", weight = 3f },
            new WaveKind { name = "Stampede", mostly = new[] { "Fast" }, pattern = WavePattern.OneSide },
            new WaveKind { name = "Siege", mostly = new[] { "Armor", "Shielded" }, pattern = WavePattern.TwoSides }
        }
    };

    private static EndlessRun Run(int seed) => new EndlessRun(Rules(), ENEMIES, seed);

    private static string Text(EndlessRun run, int area) =>
        string.Join("|", run.Rooms(area, 4).Concat(run.Lockdown(area, 1).Select(w => w.Enemies)).Select(e => string.Join(",", e)));

    private static float Points(IEnumerable<int> enemies) => enemies.Sum(enemy => ENEMIES[enemy].cost);

    [Test]
    public void TheSameNumberGivesTheSameZombiesInAnyOrder()
    {
        EndlessRun run = Run(7), again = Run(7);
        string[] first = Enumerable.Range(1, 20).Select(area => Text(run, area)).ToArray();
        // The other way around, and with something else in between
        again.Lockdown(3, 4);
        Assert.That(Enumerable.Range(1, 20).Reverse().Select(area => Text(again, area)).Reverse(), Is.EqualTo(first));
        Assert.That(Enumerable.Range(1, RUNS).Select(seed => Text(Run(seed), 8)).Distinct().Count(), Is.EqualTo(RUNS));
    }

    [Test]
    public void TypesJoinOneAfterAnotherAndInTheFirstRoom()
    {
        for (int seed = 1; seed <= RUNS; seed++)
        {
            EndlessRun run = Run(seed);
            Assert.That(run.NewIn(1), Is.EqualTo(-1));
            for (int i = 1; i < ENEMIES.Length; i++)
            {
                Assert.That(run.JoinsIn(i), Is.GreaterThan(run.JoinsIn(i - 1)));
                Assert.That(run.JoinsIn(i), Is.InRange(ENEMIES[i].firstAreaEarliest, ENEMIES[i].firstAreaLatest));
                Assert.That(run.NewIn(run.JoinsIn(i)), Is.EqualTo(i));
                Assert.That(run.Rooms(run.JoinsIn(i), 4)[0], Does.Contain(i));
            }
            for (int area = 1; area <= 15; area++)
                Assert.That(run.Rooms(area, 4).Concat(run.Lockdown(area, 1).Select(w => w.Enemies)).SelectMany(e => e).All(e => run.JoinsIn(e) <= area));
        }
    }

    [Test]
    public void AreasGrowAndEveryFifthHasOneMoreWave()
    {
        for (int seed = 1; seed <= RUNS; seed++)
        {
            EndlessRun run = Run(seed);
            Assert.That(run.Rooms(1, 3).All(room => room.All(enemy => enemy == 0) && room.Count >= 3 && room.Count <= 7));
            for (int area = 1; area <= 20; area++)
            {
                List<Wave> waves = run.Lockdown(area, 1);
                Assert.That(waves.Count, Is.EqualTo(area % 5 == 0 ? 4 : 3));
                for (int i = 0; i < waves.Count; i++)
                {
                    float points = (8f + 2f * (area - 1)) * (1f + 0.25f * i);
                    // What is left over is less than the cheapest one, apart from the one that is always there
                    Assert.That(Points(waves[i].Enemies), Is.InRange(points - 1f, points + 2.5f), $"run {seed}, area {area}, wave {i}");
                }
            }
        }
    }

    [Test]
    public void NoKindTwiceInARowAndNoneBeforeItsTypes()
    {
        for (int seed = 1; seed <= RUNS; seed++)
        {
            EndlessRun run = Run(seed);
            for (int area = 1; area <= 12; area++)
            {
                List<Wave> waves = run.Lockdown(area, 1);
                for (int i = 0; i < waves.Count; i++)
                {
                    if (i > 0 && waves[i].Kind == waves[i - 1].Kind) Assert.That(waves[i].Kind, Is.EqualTo(0), "only while there is nothing else");
                    if (waves[i].Kind == 1) Assert.That(waves[i].Enemies, Does.Contain(1));
                    if (waves[i].Kind == 2) Assert.That(area, Is.GreaterThanOrEqualTo(run.JoinsIn(3)));
                }
            }
        }
    }

    [Test]
    public void MorePlayersGetMoreEnemies()
    {
        int alone = Run(3).Lockdown(10, 1).Sum(wave => wave.Enemies.Count);
        int four = Run(3).Lockdown(10, 4).Sum(wave => wave.Enemies.Count);
        Assert.That(four, Is.GreaterThan(alone * 2));
    }

    [Test]
    public void HealthNeverStopsGrowingAndNumbersHoldIt()
    {
        EndlessRun run = Run(5);
        Assert.That(run.HealthIn(1), Is.EqualTo(1f));
        Assert.That(run.HealthIn(2), Is.EqualTo(1.1f).Within(0.001f));
        Assert.That(run.HealthIn(20), Is.EqualTo(6.116f).Within(0.01f));
        Assert.That(run.HealthIn(60), Is.GreaterThan(200f));
        // Times 100 for the team and the type it still has to fit into an int
        Assert.That(run.HealthIn(100000) * 100f * 1.6f, Is.LessThan(int.MaxValue));

        Assert.That(run.Lockdown(1000, 4).All(wave => wave.Enemies.Count == 60));
        Assert.That(run.Rooms(1000, 5).All(room => room.Count == 14));
    }

    // Somebody will try these in the Inspector
    [Test]
    public void StrangeNumbersStillGiveZombies()
    {
        WaveRules rules = new WaveRules { firstWavePoints = 0f, wavePointsPerArea = -1f, roomPoints = 0f, mostInRoom = 0, mostEnemies = 0, lockdownWaves = 0, bigAreaEvery = 0, variety = 5f, healthPerArea = -3f };
        EndlessRun strange = new EndlessRun(rules, ENEMIES, 1);
        for (int area = 0; area < 20; area++)
        {
            Assert.That(strange.Lockdown(area, 0), Is.Not.Empty.And.All.Matches<Wave>(wave => wave.Enemies.Count > 0));
            Assert.That(strange.Rooms(area, 3).All(room => room.Count > 0));
            Assert.That(strange.HealthIn(area), Is.GreaterThanOrEqualTo(1f));
        }

        EndlessRun free = new EndlessRun(Rules(), new[] { new WaveEnemy { cost = 0f, weight = 0f } }, 1);
        Assert.That(free.Lockdown(1, 1)[0].Enemies, Is.Not.Empty);
    }
}
