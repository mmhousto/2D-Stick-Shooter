using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class EndlessRunTests
{
    private const int RUNS = 300;

    private static readonly WaveEnemy[] ENEMIES =
    {
        new WaveEnemy { name = "Zomb", weight = 3f },
        new WaveEnemy { name = "Fast", cost = 1.5f, weight = 2f, firstWaveEarliest = 2, firstWaveLatest = 3 },
        new WaveEnemy { name = "Dupe", cost = 2f, weight = 1.5f, firstWaveEarliest = 3, firstWaveLatest = 5 },
        new WaveEnemy { name = "Armor", cost = 2.5f, firstWaveEarliest = 5, firstWaveLatest = 8 },
        new WaveEnemy { name = "Shielded", cost = 2.5f, firstWaveEarliest = 8, firstWaveLatest = 11 }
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

    private static List<Wave> Play(int seed, int waves, int players = 1, WaveRules rules = null)
    {
        EndlessRun run = new EndlessRun(rules ?? Rules(), ENEMIES, seed);
        return Enumerable.Range(0, waves).Select(i => run.Next(players)).ToList();
    }

    private static string Text(IEnumerable<Wave> waves) =>
        string.Join("|", waves.Select(w => $"{w.Number} {w.Kind} {w.NewEnemy} {string.Join(",", w.Enemies)}"));

    [Test]
    public void TheSameNumberGivesTheSameRunAndOthersDiffer()
    {
        Assert.That(Text(Play(7, 30)), Is.EqualTo(Text(Play(7, 30))));
        Assert.That(Enumerable.Range(1, RUNS).Select(seed => Text(Play(seed, 15))).Distinct().Count(), Is.EqualTo(RUNS));
    }

    [Test]
    public void TypesJoinOneAfterAnotherInTheirWindow()
    {
        for (int seed = 1; seed <= RUNS; seed++)
        {
            EndlessRun run = new EndlessRun(Rules(), ENEMIES, seed);
            for (int i = 1; i < ENEMIES.Length; i++)
            {
                Assert.That(run.JoinsIn(i), Is.GreaterThan(run.JoinsIn(i - 1)));
                Assert.That(run.JoinsIn(i), Is.InRange(ENEMIES[i].firstWaveEarliest, ENEMIES[i].firstWaveLatest));
            }

            for (int number = 1; number <= 15; number++)
            {
                Wave wave = run.Next(1);
                Assert.That(wave.Enemies.All(enemy => run.JoinsIn(enemy) <= number), $"run {seed}, wave {number}");
                if (wave.NewEnemy < 0) continue;
                // The first one out, so the tip is about what they see
                Assert.That(run.JoinsIn(wave.NewEnemy), Is.EqualTo(number));
                Assert.That(wave.Enemies[0], Is.EqualTo(wave.NewEnemy));
            }
        }
    }

    [Test]
    public void WavesGrowAndEveryFifthIsBig()
    {
        float Points(Wave wave) => wave.Enemies.Sum(enemy => ENEMIES[enemy].cost);
        for (int seed = 1; seed <= RUNS; seed++)
        {
            List<Wave> waves = Play(seed, 25);
            Assert.That(waves.All(wave => wave.IsBig == (wave.Number % 5 == 0)));
            Assert.That(waves[0].Enemies, Is.EqualTo(new[] { 0, 0, 0, 0, 0, 0 }));
            foreach (Wave wave in waves)
            {
                float points = (6f + 2.5f * (wave.Number - 1)) * (wave.IsBig ? 1.5f : 1f);
                // What is left over is less than the cheapest enemy, apart from the one that is always there
                Assert.That(Points(wave), Is.InRange(points - 1f, points + 2.5f), $"run {seed}, wave {wave.Number}");
            }
        }
    }

    [Test]
    public void NoKindTwiceInARowAndNoneBeforeItsTypes()
    {
        for (int seed = 1; seed <= RUNS; seed++)
        {
            List<int> kinds = Play(seed, 30).Select(wave => wave.Kind).Where(kind => kind >= 0).ToList();
            for (int i = 1; i < kinds.Count; i++)
                if (kinds[i] == kinds[i - 1]) Assert.That(kinds[i], Is.EqualTo(0), "only while there is nothing else");

            EndlessRun run = new EndlessRun(Rules(), ENEMIES, seed);
            foreach (Wave wave in Play(seed, 12))
            {
                if (wave.Kind == 1) Assert.That(wave.Enemies, Does.Contain(1));
                if (wave.Kind == 2) Assert.That(wave.Number, Is.GreaterThan(run.JoinsIn(3)));
            }
        }
    }

    [Test]
    public void MorePlayersGetMoreEnemies()
    {
        int alone = Play(3, 20).Sum(wave => wave.Enemies.Count);
        int four = Play(3, 20, players: 4).Sum(wave => wave.Enemies.Count);
        Assert.That(four, Is.GreaterThan(alone * 2));
    }

    [Test]
    public void VeryLateWavesStayWithinTheLimits()
    {
        Wave late = Play(5, 300, players: 4).Last();
        Assert.That(late.Enemies.Count, Is.EqualTo(80));
        Assert.That(late.Health, Is.EqualTo(4f));
        Assert.That(Play(5, 10).All(wave => wave.Health == 1f));
    }

    // Somebody will try these in the Inspector
    [Test]
    public void StrangeNumbersStillGiveAWave()
    {
        WaveRules rules = new WaveRules { firstWavePoints = 0f, pointsPerWave = -1f, mostEnemies = 0, bigWaveEvery = 0, variety = 5f, mostHealth = 0f };
        foreach (Wave wave in Play(1, 20, 0, rules))
        {
            Assert.That(wave.Enemies, Is.Not.Empty);
            Assert.That(wave.Health, Is.GreaterThanOrEqualTo(1f));
        }

        EndlessRun free = new EndlessRun(Rules(), new[] { new WaveEnemy { cost = 0f, weight = 0f } }, 1);
        Assert.That(free.Next(1).Enemies, Is.Not.Empty);
    }
}
