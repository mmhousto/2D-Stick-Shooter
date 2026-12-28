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

    private static List<RoomShape> Shapes() => EndlessLooks.Create().SelectMany(map => new[] { map.Shape(), map.Mirrored().Shape() }).ToList();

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

    [Test]
    public void TheTeamChoosesWhereEachSectorIs()
    {
        List<RoomShape> shapes = Shapes();
        HashSet<string> seen = new HashSet<string>();
        for (int seed = 1; seed <= RUNS; seed++)
        {
            AreaPlanner planner = new AreaPlanner(shapes, seed);
            PlannedArea before = null;
            for (int number = 1; number <= AREAS; number++)
            {
                int way = (seed + number / 5) % 2;
                PlannedArea area = planner.Next(way);
                bool isFirst = number > 1 && number % 5 == 1;
                Assert.That(area.Look, Is.EqualTo(before == null ? "Lab" : isFirst ? before.Ways[way].Look : before.Look));
                Assert.That(area.Extra, Is.EqualTo(isFirst ? before.Ways[way].Extra : WayExtra.None));
                Assert.That(area.Rooms.All(r => shapes[r.Shape].Look == area.Look), $"run {seed}, area {number}");
                Assert.That(shapes[area.Safe.Shape].HasTwoWays, Is.EqualTo(number % 5 == 0));
                Assert.That(area.Ways.Count, Is.EqualTo(number % 5 == 0 ? 2 : 0));
                before = area;
                if (area.Ways.Count == 0) continue;

                Assert.That(area.Ways.All(w => w.Look != "Lab"), "that is only where a run starts");
                Assert.That(area.Ways.Select(w => w.Look).Append(area.Look).Distinct().Count(), Is.EqualTo(3), "somewhere else, and not the same twice");
                Assert.That(area.Ways[0].Door, Is.Not.EqualTo(area.Ways[1].Door));
                Assert.That(area.Ways[0].Extra, Is.Not.EqualTo(area.Ways[1].Extra));
                WayOut hard = area.Ways.Single(w => w.IsHard);
                Assert.That(hard.Extra, hard.Look == AreaPlanner.RareLook ? Is.EqualTo(WayExtra.Both) : Is.EqualTo(WayExtra.BetterChest).Or.EqualTo(WayExtra.MoreScrap));
                foreach (WayOut one in area.Ways) seen.Add($"{one.Look} {one.Extra} {one.IsHard}");
            }
        }
        // Two extras for the hard one and three for the other, in each look but the first. The rare one is always the same.
        Assert.That(seen.Count, Is.EqualTo(5 * (AreaPlanner.LooksOf(shapes).Count - 2) + 1));
    }

    [Test]
    public void TheRareLookOnlyComesLateAndNobodyHasToGoThere()
    {
        List<RoomShape> shapes = Shapes();
        int offered = 0, choices = 0;
        for (int seed = 1; seed <= RUNS; seed++)
        {
            AreaPlanner planner = new AreaPlanner(shapes, seed);
            foreach (PlannedArea area in Enumerable.Range(1, AREAS).Select(i => planner.Next(seed % 2)).Where(a => a.Ways.Count > 0))
            {
                List<WayOut> rare = area.Ways.Where(w => w.Look == AreaPlanner.RareLook).ToList();
                if (area.Number < 15) Assert.That(rare, Is.Empty, $"run {seed}, area {area.Number}");
                if (area.Look == AreaPlanner.RareLook) Assert.That(rare, Is.Empty, "not twice in a row");
                Assert.That(rare.Count, Is.LessThan(2));
                Assert.That(rare.All(w => w.IsHard && w.Extra == WayExtra.Both));
                if (area.Number < 15 || area.Look == AreaPlanner.RareLook) continue;
                choices++;
                offered += rare.Count;
            }
        }
        Assert.That(offered / (float)choices, Is.InRange(0.18f, 0.32f));

        // Without a choice nobody ends up there by accident
        AreaPlanner straight = new AreaPlanner(shapes.Where(s => !s.HasTwoWays).ToList(), 3);
        Assert.That(Enumerable.Range(0, 50).Select(i => straight.Next().Look), Has.None.EqualTo(AreaPlanner.RareLook));
        // Until its rooms are built
        AreaPlanner before = new AreaPlanner(shapes.Where(s => s.Look != AreaPlanner.RareLook).ToList(), 3);
        Assert.That(Enumerable.Range(0, 50).SelectMany(i => before.Next().Ways).All(w => w.Look != AreaPlanner.RareLook && w.Extra != WayExtra.Both));
    }

    [Test]
    public void WithoutARoomForItThereIsNoChoice()
    {
        List<RoomShape> old = Shapes().Where(s => !s.HasTwoWays).ToList();
        AreaPlanner planner = new AreaPlanner(old, 4);
        List<PlannedArea> areas = Enumerable.Range(0, 20).Select(i => planner.Next()).ToList();
        Assert.That(areas.All(a => a.Ways.Count == 0));
        Assert.That(areas.Where(a => a.Number % 5 == 1).Select(a => a.Look), Is.EqualTo(new[] { "Lab", "Quarantine", "Streets", "Subway" }));
    }

    // For playtests, see EndlessTestWindow
    [Test]
    public void ATestCanStartInEachLook()
    {
        List<RoomShape> shapes = Shapes();
        List<string> looks = AreaPlanner.LooksOf(shapes);
        for (int first = 0; first < looks.Count; first++)
        {
            AreaPlanner planner = new AreaPlanner(shapes, 11, first);
            List<PlannedArea> areas = Enumerable.Range(0, 6).Select(i => planner.Next()).ToList();
            Assert.That(areas.Take(5).All(a => a.Look == looks[first] && a.Rooms.All(r => shapes[r.Shape].Look == a.Look)), looks[first]);
            Assert.That(areas[5].Look, Is.Not.EqualTo(looks[first]).And.Not.EqualTo("Lab"));
        }
    }

    // Until all looks are built
    [Test]
    public void WithFewLooksTheDoorsStillNeverLeadToTheLab()
    {
        foreach (string[] looks in new[] { new[] { "Lab", "Quarantine" }, new[] { "Lab", "Quarantine", "Streets" } })
        {
            AreaPlanner planner = new AreaPlanner(Shapes().Where(s => looks.Contains(s.Look)).ToList(), 2);
            foreach (PlannedArea area in Enumerable.Range(0, 20).Select(i => planner.Next(i % 2)).ToList().Where(a => a.Ways.Count > 0))
                Assert.That(area.Ways.Count == 2 && area.Ways.All(w => looks.Skip(1).Contains(w.Look)), $"area {area.Number}");
        }
    }

    [Test]
    public void OneOfTheTwoDoorsAlwaysHasATwist()
    {
        int others = 0, all = 0;
        for (int seed = 1; seed <= RUNS; seed++)
        {
            EndlessRun run = Run(seed);
            for (int area = 6; area <= AREAS; area += 5)
            {
                int last = Enumerable.Range(1, area - 1).Select(run.TwistIn).LastOrDefault(t => t >= 0);
                bool hadOne = Enumerable.Range(1, area - 1).Any(a => run.TwistIn(a) >= 0);
                (int hard, int other) = run.TwistsBehindDoors(area);
                Assert.That(hard, Is.GreaterThanOrEqualTo(0));
                Assert.That(other, Is.Not.EqualTo(hard));
                if (hadOne) Assert.That(new[] { hard, other }, Has.No.Member(last));
                Assert.That(run.TwistsBehindDoors(area), Is.EqualTo((hard, other)), "the same when asked again");
                all++;
                if (other >= 0) others++;

                int chosen = seed % 2 == 0 ? hard : other;
                run.ChooseTwist(area, chosen);
                Assert.That(run.TwistIn(area), Is.EqualTo(chosen));
                if (chosen >= 0) Assert.That(run.TwistIn(area + 1), Is.Not.EqualTo(chosen));
            }
        }
        Assert.That(others / (float)all, Is.InRange(0.27f, 0.43f));
    }

    // The numbers of rooms for the first look are the same without the others
    [Test]
    public void ANewLookChangesNothingBefore()
    {
        List<RoomShape> shapes = Shapes();
        // A new look changes nothing about the sectors before it
        List<RoomShape> lab = shapes.Where(s => s.Look == "Lab").ToList();
        AreaPlanner one = new AreaPlanner(lab, 9), both = new AreaPlanner(shapes, 9);
        for (int i = 0; i < 5; i++)
            Assert.That(both.Next().Rooms.Select(r => (r.Shape, r.X, r.Y)), Is.EqualTo(one.Next().Rooms.Select(r => (r.Shape, r.X, r.Y))));
    }

    [Test]
    public void EveryLookHasEverything()
    {
        foreach (IGrouping<string, EndlessRoomMap> look in EndlessLooks.Create().GroupBy(m => m.Look))
        {
            Assert.That(look.Count(m => m.Kind == RoomKind.Explore), Is.GreaterThanOrEqualTo(8), look.Key);
            Assert.That(look.Count(m => m.Kind == RoomKind.Explore && m.SecretRoom() != null), Is.GreaterThanOrEqualTo(4), look.Key);
            Assert.That(look.Count(m => m.Kind == RoomKind.Lockdown && !m.HasBoss), Is.GreaterThanOrEqualTo(2), look.Key);
            Assert.That(look.Count(m => m.HasBoss), Is.EqualTo(1), look.Key);
            Assert.That(look.Count(m => m.Kind == RoomKind.Safe && !m.Shape().HasTwoWays), Is.EqualTo(1), look.Key);
            Assert.That(look.Count(m => m.Shape().HasTwoWays), Is.EqualTo(1), look.Key);
        }
        // They are files
        Assert.That(EndlessLooks.Create().Select(m => m.Name).Distinct().Count(), Is.EqualTo(EndlessLooks.Create().Length));
    }

    [Test]
    public void NobodyHasToGoThroughGas()
    {
        LevelDefinition.Floor gas = new LevelDefinition.Floor("FloorTheatre", 17, 1, 8, 5);
        string[] map = EndlessLooks.Create().First(m => m.Name == "Triage").Layout.Map.ToArray();
        EndlessRoomMap Triage() => new EndlessRoomMap("Gas", RoomKind.Explore, "FloorTile", map).With(gas);
        Assert.That(Triage().Validate(), Is.Empty);
        Assert.That(new EndlessRoomMap("No part", RoomKind.Explore, "FloorTile", map).Validate(), Is.Not.Empty);
        string old = map[2];
        map[2] = old.Substring(0, 20) + "E" + old.Substring(21);
        Assert.That(Triage().Validate(), Is.Not.Empty, "a zombie in the gas");
        map[2] = old.Substring(0, 20) + "v" + old.Substring(21);
        map[5] = map[5].Replace('v', '.');
        Assert.That(Triage().Validate(), Is.Empty, "still close enough");
        map[2] = old;
        map[1] = map[1].Substring(0, 24) + "v#";
        Assert.That(Triage().Validate(), Is.Not.Empty, "too far away");
    }

    [Test]
    public void CarsAndDumpstersNeedTheirPlace()
    {
        string[] map = EndlessLooks.Create().First(m => m.Name == "Back Alley").Layout.Map.ToArray();
        List<string> ProblemsWith(int row, string from, string to)
        {
            string[] changed = map.ToArray();
            Assert.That(changed[row], Does.Contain(from));
            changed[row] = changed[row].Replace(from, to);
            EndlessRoomMap room = new EndlessRoomMap("Alley", RoomKind.Explore, "FloorSidewalk", changed);
            // The other way round it rolls the other way, so both have the same problems
            Assert.That(room.Mirrored().Validate().Count > 0, Is.EqualTo(room.Validate().Count > 0));
            return room.Validate();
        }
        Assert.That(ProblemsWith(4, "qq.....", "qq....."), Is.Empty);
        Assert.That(ProblemsWith(4, "qq.....", "qq...E."), Has.Some.Contains("free tiles to roll"));
        Assert.That(ProblemsWith(9, "E", "f"), Has.Some.Contains("no car can light"));
    }

    [Test]
    public void TracksPipesAndFuseBoxesNeedTheirPlace()
    {
        List<string> ProblemsWith(string name, int row, string from, string to)
        {
            EndlessRoomMap room = EndlessLooks.Create().First(m => m.Name == name);
            string[] map = room.Layout.Map.ToArray();
            Assert.That(map[row], Does.Contain(from));
            map[row] = map[row].Replace(from, to);
            return new EndlessRoomMap("Changed", room.Kind, room.Floor, map).Validate();
        }
        Assert.That(ProblemsWith("Crossing", 4, "tttt#", "ttt.#"), Has.Some.Contains("from wall to wall"));
        Assert.That(ProblemsWith("Steam Tunnel", 7, "D.", "Dp"), Has.Some.Contains("must hang on exactly one wall"));
        Assert.That(ProblemsWith("Maintenance", 8, "u", "."), Is.Empty);
        Assert.That(ProblemsWith("Ticket Hall", 8, "D.", "Du"), Has.Some.Contains("needs a lamp"));

        // One row lower, right behind the doors in the west and in the east
        EndlessRoomMap line = EndlessLooks.Create().First(m => m.Name == "Green Line");
        List<string> rows = line.Layout.Map.ToList();
        string free = rows[13];
        rows.RemoveAt(13);
        rows.Insert(17, free);
        Assert.That(new EndlessRoomMap("Close", line.Kind, line.Floor, rows.ToArray()).Validate(), Has.Some.Contains("too close to a door"));
    }

    [Test]
    public void TurretsAndLasersNeedTheirPlace()
    {
        List<string> ProblemsWith(string name, int row, string from, string to)
        {
            EndlessRoomMap room = EndlessLooks.Create().First(m => m.Name == name);
            string[] map = room.Layout.Map.ToArray();
            Assert.That(map[row], Does.Contain(from));
            map[row] = map[row].Replace(from, to);
            return new EndlessRoomMap("Changed", room.Kind, room.Floor, map).Validate();
        }
        Assert.That(ProblemsWith("Security Hall", 2, "j", "."), Has.Some.Contains("exactly one terminal"));
        Assert.That(ProblemsWith("Decontamination", 1, "e", "."), Has.Some.Contains("need an emitter"));
        Assert.That(ProblemsWith("Decontamination", 2, "g", "."), Is.Not.Empty, "a hole in the lasers");
        Assert.That(ProblemsWith("Decontamination", 3, "g.", "gE"), Has.Some.Contains("behind the lasers"));
        Assert.That(ProblemsWith("Guard Post", 1, "e", "j"), Is.Not.Empty, "nobody gets to the terminal");
    }

    [Test]
    public void WaterAndCranesNeedTheirPlace()
    {
        List<string> ProblemsWith(string name, int row, string from, string to)
        {
            EndlessRoomMap room = EndlessLooks.Create().First(m => m.Name == name);
            string[] map = room.Layout.Map.ToArray();
            Assert.That(map[row], Does.Contain(from));
            map[row] = map[row].Replace(from, to);
            return new EndlessRoomMap("Changed", room.Kind, room.Floor, map).Validate();
        }
        Assert.That(ProblemsWith("Quay", 1, "n", "$"), Is.Empty, "a pool without a cable is only water");
        Assert.That(ProblemsWith("Quay", 7, ".....E", "...n.E"), Has.Some.Contains("exactly one pool"));
        Assert.That(ProblemsWith("Slipway", 8, "~~E~~", "~~$~~"), Has.Some.Contains("only zombies"));
        Assert.That(ProblemsWith("Container Yard", 1, "y", "."), Has.Some.Contains("exactly one crane"));
        Assert.That(ProblemsWith("Container Yard", 6, "%%%%%%", "%%%%%."), Has.Some.Contains("must be 6x3"));
        Assert.That(ProblemsWith("Canal", 2, "$", "E"), Has.Some.Contains("behind the bridge"));
        Assert.That(ProblemsWith("Drowned Dock", 12, "~", ","), Has.Some.Contains("only pillars"));
        Assert.That(ProblemsWith("Customs House", 6, "...", "~~~"), Has.Some.Contains("do not belong in there"));
    }

    [Test]
    public void MinesNeedTheirPlace()
    {
        List<string> ProblemsWith(string name, int row, string from, string to)
        {
            EndlessRoomMap room = EndlessLooks.Create().First(m => m.Name == name);
            string[] map = room.Layout.Map.ToArray();
            Assert.That(map[row], Does.Contain(from));
            map[row] = map[row].Replace(from, to);
            return new EndlessRoomMap("Changed", room.Kind, room.Floor, map).Validate();
        }
        Assert.That(ProblemsWith("Train Wreck", 8, "D.", "D:"), Has.Some.Contains("where players come in"));
        Assert.That(ProblemsWith("Train Wreck", 8, "E.", "E:"), Has.Some.Contains("too close to a zombie"));
        Assert.That(ProblemsWith("Ground Zero", 12, ".:.", ".O."), Has.Some.Contains("only pillars"));
        Assert.That(ProblemsWith("Command Post", 6, "...", ".:."), Has.Some.Contains("do not belong in there"));
    }

    [Test]
    public void StormsNeedShelters()
    {
        EndlessRoomMap field = EndlessLooks.Create().First(m => m.Name == "Minefield");
        EndlessRoomMap With(params LevelLayout.Rect[] roofs) => new EndlessRoomMap("Changed", field.Kind, field.Floor, field.Layout.Map.ToArray()).WithStorm(roofs);
        Assert.That(With(new LevelLayout.Rect(10, 6, 9, 6)).Validate(), Is.Empty);
        Assert.That(With(new LevelLayout.Rect(10, 6, 8, 6)).Validate(), Has.Some.Contains("must be 9x6"));
        Assert.That(With(new LevelLayout.Rect(0, 6, 9, 6)).Validate(), Has.Some.Contains("into a wall"));
        Assert.That(With(new LevelLayout.Rect(2, 4, 9, 6)).Validate(), Has.Some.Contains("a mine in the shelter"));

        // Where it blows is the other way round, too, and never what is hidden
        foreach (EndlessRoomMap room in EndlessLooks.Create().Where(m => m.AsLevel().Shelters.Length > 0))
            foreach (EndlessRoomMap one in new[] { room, room.Mirrored() })
            {
                LevelDefinition level = one.AsLevel();
                Assert.That(level.Storm(), Is.Not.Empty);
                Assert.That(level.TooFarFromShelter(), Is.Empty, room.Name);
                Assert.That(one.Layout.Find(EndlessRoomMap.Secret).Any(level.IsInStorm), Is.False, room.Name);
                Assert.That(level.Storm().Sum(a => a.Width * a.Height), Is.EqualTo(room.AsLevel().Storm().Sum(a => a.Width * a.Height)));
            }
    }

    [Test]
    public void SearchlightsStayInTheirField()
    {
        EndlessRoomMap park = EndlessLooks.Create().First(m => m.Name == "Vehicle Park");
        List<string> ProblemsWith(params int[] way) => new EndlessRoomMap("Changed", park.Kind, park.Floor, park.Layout.Map.ToArray()).WithLights(new LevelDefinition.Searchlight(14, 9, way)).Validate();
        Assert.That(ProblemsWith(10, 6, 19, 6, 19, 12, 10, 12), Is.Empty);
        Assert.That(ProblemsWith(10, 6), Has.Some.Contains("needs a lamp and a way"));
        Assert.That(ProblemsWith(10, 6, 10, 16), Has.Some.Contains("up a wall"));
        Assert.That(ProblemsWith(4, 8, 19, 8), Has.Some.Contains("behind a door"));
        Assert.That(new EndlessRoomMap("Changed", park.Kind, park.Floor, park.Layout.Map.ToArray()).Validate(), Has.Some.Contains("needs exactly one searchlight"));

        foreach (EndlessRoomMap room in EndlessLooks.Create().Where(m => m.AsLevel().Searchlights.Length > 0))
            Assert.That(room.Mirrored().Validate(), Is.Empty, room.Name);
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
        EndlessRoomMap arena = EndlessLooks.Create().First(m => m.HasBoss);
        Assert.That(arena.Validate(), Is.Empty);
        string[] map = arena.Layout.Map.ToArray();
        map[1] = map[1].Substring(0, 10) + "C" + map[1].Substring(11);
        Assert.That(new EndlessRoomMap("With a crate", RoomKind.Lockdown, "FloorHall", map).Validate(), Is.Not.Empty);
    }
}
