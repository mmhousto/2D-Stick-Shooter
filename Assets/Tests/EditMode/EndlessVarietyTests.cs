using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// Bosses, twists and challenges
public class EndlessVarietyTests
{
    private const int RUNS = 200, AREAS = 30;

    private static readonly WaveEnemy[] ENEMIES =
    {
        new WaveEnemy { name = "Zomb", weight = 3f },
        new WaveEnemy { name = "Fast", cost = 1.5f, weight = 2f, firstAreaEarliest = 2, firstAreaLatest = 3 },
        new WaveEnemy { name = "Late", cost = 2f, firstAreaEarliest = 12, firstAreaLatest = 14 }
    };

    private static WaveRules Rules() => new WaveRules
    {
        kinds = new[] { new WaveKind { name = "Horde" } },
        twists = new[]
        {
            new AreaTwist { name = "Dark", isDark = true },
            new AreaTwist { name = "Fast only", only = new[] { "Fast" } },
            new AreaTwist { name = "Late only", only = new[] { "Late" } },
            new AreaTwist { name = "Crowded", size = 1.5f }
        }
    };

    private static EndlessRun Run(int seed) => new EndlessRun(Rules(), ENEMIES, seed);

    private static float Points(IEnumerable<int> enemies) => enemies.Sum(enemy => ENEMIES[enemy].cost);

    [Test]
    public void TwistsComeLateNeverWithABossAndNeverTwiceInARow()
    {
        HashSet<int> seen = new HashSet<int>();
        int areas = 0, twisted = 0;
        for (int seed = 1; seed <= RUNS; seed++)
        {
            EndlessRun run = Run(seed);
            int last = -1;
            for (int area = 1; area <= AREAS; area++)
            {
                int twist = run.TwistIn(area);
                Assert.That(Run(seed).TwistIn(area), Is.EqualTo(twist), "the same without asking for those before");
                if (area < 6 || area % 5 == 0) Assert.That(twist, Is.EqualTo(-1));
                else areas++;
                if (twist < 0) continue;
                Assert.That(twist, Is.Not.EqualTo(last));
                last = twist;
                twisted++;
                seen.Add(twist);
            }
        }
        Assert.That(seen.Count, Is.EqualTo(4));
        Assert.That(twisted / (float)areas, Is.InRange(0.55f, 0.65f));
    }

    [Test]
    public void ATwistDecidesWhoComesAndHowMany()
    {
        for (int seed = 1; seed <= RUNS; seed++)
        {
            EndlessRun run = Run(seed);
            for (int area = 6; area <= AREAS; area++)
            {
                int twist = run.TwistIn(area);
                List<List<int>> all = run.Rooms(area, 4).Concat(run.Lockdown(area, 1).Select(w => w.Enemies)).ToList();
                Assert.That(all.All(e => e.Count > 0));
                if (twist == 1) Assert.That(all.SelectMany(e => e).All(e => e == 1));
                if (twist == 2) Assert.That(all.SelectMany(e => e).All(e => e == 2 && run.JoinsIn(2) <= area));
                float usual = 8f + 2f * (area - 1);
                // Later ones reach the most that can come in one wave
                if (area <= 12) Assert.That(Points(run.Lockdown(area, 1)[0].Enemies), Is.InRange(usual * (twist == 3 ? 1.5f : 1f) - 2f, usual * (twist == 3 ? 1.5f : 1f) + 2.5f));
            }
        }
    }

    [Test]
    public void ChallengesFitTheTeam()
    {
        HashSet<Challenge> alone = new HashSet<Challenge>(), team = new HashSet<Challenge>();
        for (int seed = 1; seed <= RUNS; seed++)
        {
            EndlessRun run = Run(seed);
            Assert.That(run.ChallengeIn(1, 1), Is.EqualTo(Challenge.None));
            Assert.That(run.ChallengeIn(5, 1), Is.EqualTo(Challenge.None));
            for (int area = 2; area <= AREAS; area++)
            {
                alone.Add(run.ChallengeIn(area, 1));
                team.Add(run.ChallengeIn(area, 4));
            }
        }
        Assert.That(alone, Is.EquivalentTo(new[] { Challenge.None, Challenge.Quick, Challenge.Careful }));
        Assert.That(team, Is.EquivalentTo(new[] { Challenge.None, Challenge.Quick, Challenge.NobodyDown }));
    }

    [Test]
    public void ThereIsMoreTimeForMoreZombies()
    {
        EndlessRun run = Run(3);
        Assert.That(run.QuickSeconds(run.Lockdown(4, 1)), Is.InRange(30, 120));
        Assert.That(run.QuickSeconds(run.Lockdown(4, 4)), Is.GreaterThan(run.QuickSeconds(run.Lockdown(4, 1))));
    }

    [Test]
    public void ABossBringsASmallWaveForEachPhase()
    {
        EndlessRun run = Run(5);
        List<Wave> waves = run.WithBoss(10, 1, 5);
        Assert.That(waves.Count, Is.EqualTo(5));
        Assert.That(Points(waves[0].Enemies), Is.LessThan(Points(run.Lockdown(10, 1)[0].Enemies)));
    }

    private static List<RoomShape> Shapes() => LabRooms.Create().SelectMany(map => new[] { map.Shape(), map.Mirrored().Shape() }).ToList();

    [Test]
    public void EveryFifthAreaHasTheArenaAndOnlyThose()
    {
        List<RoomShape> shapes = Shapes();
        for (int seed = 1; seed <= RUNS; seed++)
        {
            AreaPlanner planner = new AreaPlanner(shapes, seed);
            for (int i = 1; i <= AREAS; i++)
            {
                PlannedArea area = planner.Next();
                PlannedRoom lockdown = area.Rooms.Single(r => shapes[r.Shape].Kind == RoomKind.Lockdown);
                Assert.That(area.HasBoss, Is.EqualTo(area.Number % 5 == 0));
                Assert.That(shapes[lockdown.Shape].HasBoss, Is.EqualTo(area.HasBoss));
                Assert.That(lockdown.Loot.Count, Is.EqualTo(area.HasBoss ? 2 : 0));
                Assert.That(lockdown.Loot.Count, Is.LessThanOrEqualTo(shapes[lockdown.Shape].Loot));
            }
        }
    }

    // Until the rooms are built again
    [Test]
    public void WithoutAnArenaThereIsAUsualLockdown()
    {
        AreaPlanner planner = new AreaPlanner(Shapes().Where(s => !s.HasBoss).ToList(), 1);
        Assert.That(Enumerable.Range(0, 10).Select(i => planner.Next()).Any(a => a.HasBoss), Is.False);
    }

    [Test]
    public void AnArenaHasOnlyPillarsInTheWay()
    {
        EndlessRoomMap arena = LabRooms.Create().Single(m => m.HasBoss);
        Assert.That(arena.Validate(), Is.Empty);
        string[] map = arena.Layout.Map.ToArray();
        map[1] = map[1].Substring(0, 10) + "C" + map[1].Substring(11);
        Assert.That(new EndlessRoomMap("With a crate", RoomKind.Lockdown, "FloorHall", map).Validate(), Is.Not.Empty);
    }
}
