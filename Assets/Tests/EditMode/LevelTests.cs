using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// Runs in Unity's Test Runner, and without Unity in the pull request checks (Tools/LevelTests)
public class LevelTests
{
    // Add new levels here, every rule then applies to them too
    internal static IEnumerable<TestCaseData> Levels()
    {
        yield return new TestCaseData(LabLevel.Create()).SetName("Lab");
        yield return new TestCaseData(QuarantineLevel.Create()).SetName("Quarantine");
        yield return new TestCaseData(StreetsLevel.Create()).SetName("Streets");
        yield return new TestCaseData(SubwayLevel.Create()).SetName("Subway");
        yield return new TestCaseData(CureFacilityLevel.Create()).SetName("CureFacility");
        yield return new TestCaseData(HarborLevel.Create()).SetName("Harbor");
        yield return new TestCaseData(MaglevLevel.Create()).SetName("Maglev");
        yield return new TestCaseData(ExclusionZoneLevel.Create()).SetName("ExclusionZone");
        yield return new TestCaseData(BlockadeLevel.Create()).SetName("Blockade");
        yield return new TestCaseData(GovernmentLabLevel.Create()).SetName("GovernmentLab");
    }

    [TestCaseSource(nameof(Levels))]
    public void FollowsAllLevelRules(LevelDefinition level)
    {
        Assert.That(string.Join("\n", level.Validate().Select(p => "\"" + p + "\"")), Is.Empty);
    }

    // Both would otherwise be decoration
    [TestCaseSource(nameof(Levels))]
    public void CratesAreNeededToFinish(LevelDefinition level)
    {
        LevelLayout.Cell exit = level.Layout.Find(LevelLayout.Exit)[0];
        Assert.That(level.Layout.Reachable("X").Contains(exit), Is.False, "breakable crates can be ignored");
        Assert.That(level.Layout.Reachable("O").Contains(exit), Is.False, "explosive barrels can be ignored");
    }

    // Players should get to try it before they need it
    [Test]
    public void ShotblasterIsFoundBeforeTheFirstFight()
    {
        LevelDefinition level = QuarantineLevel.Create();
        HashSet<LevelLayout.Cell> start = level.Layout.Reachable("B");
        Assert.That(level.Layout.Find(LevelLayout.WeaponPickup).Any(start.Contains), Is.True);
        Assert.That(level.Layout.FindAny(LevelLayout.Enemies).Any(start.Contains), Is.False);
    }

    [Test]
    public void SubmachineBlasterIsFoundBeforeTheFirstFight()
    {
        LevelDefinition level = StreetsLevel.Create();
        HashSet<LevelLayout.Cell> start = level.Layout.Reachable("q");
        Assert.That(level.Layout.Find(LevelLayout.WeaponPickup).Any(start.Contains), Is.True);
        Assert.That(level.Layout.FindAny(LevelLayout.Enemies).Any(start.Contains), Is.False);
    }

    [Test]
    public void SniperBlasterIsFoundBeforeTheFirstFight()
    {
        LevelDefinition level = SubwayLevel.Create();
        HashSet<LevelLayout.Cell> start = level.Layout.Reachable("X");
        Assert.That(level.Layout.Find(LevelLayout.WeaponPickup).Any(start.Contains), Is.True);
        Assert.That(level.Layout.FindAny(LevelLayout.Enemies).Any(start.Contains), Is.False);
    }

    [Test]
    public void AssaultBlasterIsFoundBeforeTheFirstFight()
    {
        LevelDefinition level = CureFacilityLevel.Create();
        HashSet<LevelLayout.Cell> start = level.Layout.Reachable("X");
        Assert.That(level.Layout.Find(LevelLayout.WeaponPickup).Any(start.Contains), Is.True);
        Assert.That(level.Layout.FindAny(LevelLayout.Enemies).Any(start.Contains), Is.False);
    }

    [Test]
    public void TheCureIsBehindTheBoss()
    {
        LevelLayout layout = CureFacilityLevel.Create().Layout;
        Assert.That(layout.Find(LevelLayout.Boss).Count, Is.EqualTo(1));
        Assert.That(layout.Reachable("Z").Overlaps(layout.Find(LevelLayout.Cure)), Is.False);
    }

    // The vial can only be handed over once it is really dead
    [Test]
    public void TheLastTableIsBehindTheFinalBoss()
    {
        LevelDefinition level = GovernmentLabLevel.Create();
        Assert.That(level.HasFinalBoss, Is.True);
        Assert.That(level.LockdownWaves.Length, Is.EqualTo(level.BossPhases));
        Assert.That(level.Layout.Find(LevelLayout.Boss).Count, Is.EqualTo(1));
        Assert.That(level.Layout.Reachable("Z").Overlaps(level.Layout.Find(LevelLayout.Cure)), Is.False);
    }

    [Test]
    public void FindsAFinalBossWithTooFewWaves()
    {
        LevelDefinition level = GovernmentLabLevel.Create();
        level.LockdownWaves = new[] { 1, 2, 3 };
        Assert.That(level.Validate().Any(p => p.Contains("one for each phase")), Is.True);
    }

    [Test]
    public void TheCraneMakesTheOnlyBridge()
    {
        LevelLayout layout = HarborLevel.Create().Layout;
        LevelLayout.Cell exit = layout.Find(LevelLayout.Exit)[0];
        Assert.That(layout.Reachable("y").Contains(exit), Is.False);
        Assert.That(layout.Reachable().Contains(exit), Is.True);
    }

    // Two rooms with nothing in between are a hole in a wall. Only the streets have open borders, road and sidewalk.
    [Test]
    public void NoRoomLeaksIntoTheNext()
    {
        foreach (LevelDefinition level in new[] { LabLevel.Create(), QuarantineLevel.Create(), SubwayLevel.Create(), CureFacilityLevel.Create(), HarborLevel.Create(), MaglevLevel.Create(), ExclusionZoneLevel.Create(), BlockadeLevel.Create(), GovernmentLabLevel.Create() })
        {
            foreach (LevelDefinition.Floor a in level.Floors)
            foreach (LevelDefinition.Floor b in level.Floors)
            {
                if (a == b) continue;
                for (int x = a.Area.X; x < a.Area.X + a.Area.Width; x++)
                for (int y = a.Area.Y; y < a.Area.Y + a.Area.Height; y++)
                foreach (LevelLayout.Cell next in new[] { new LevelLayout.Cell(x + 1, y), new LevelLayout.Cell(x, y + 1) })
                    if (b.Area.Contains(next) && level.Layout.At(new LevelLayout.Cell(x, y)) != LevelLayout.Wall && level.Layout.At(next) != LevelLayout.Wall)
                        Assert.Fail($"{level.Name}: nothing between two rooms at {next}");
            }
        }
    }

    [Test]
    public void FindsASecretEverybodySees()
    {
        LevelDefinition level = HarborLevel.Create();
        level.SecretRooms = level.SecretRooms.Skip(1).ToArray();
        Assert.That(level.Validate().Any(p => p.Contains("not in a secret room")), Is.True);
    }

    [Test]
    public void FindsAnEnemyInASecretRoom()
    {
        LevelDefinition level = MaglevLevel.Create();
        LevelLayout.Cell enemy = level.Layout.Find(LevelLayout.Enemy)[0];
        level.SecretRooms = level.SecretRooms.Append(new LevelLayout.Rect(enemy.X, enemy.Y, 1, 1)).ToArray();
        Assert.That(level.Validate().Any(p => p.Contains("Something dangerous")), Is.True);
    }

    // Everything a coupling leaves behind can be ignored from then on, and nobody gets on without it
    [Test]
    public void BothCouplingsAreNeeded()
    {
        LevelLayout layout = MaglevLevel.Create().Layout;
        List<LevelLayout.Cell> couplings = layout.Find(LevelLayout.Coupling);
        Assert.That(couplings.Count, Is.EqualTo(2));
        HashSet<LevelLayout.Cell> reached = layout.Reachable("6");
        foreach (LevelLayout.Cell coupling in couplings) Assert.That(layout.DoorOf(coupling).Any(reached.Contains), Is.False);
        Assert.That(layout.Reachable().Contains(layout.Find(LevelLayout.Exit)[0]), Is.True);
    }

    [Test]
    public void ACouplingOpensTheDoorAhead()
    {
        Assert.That(new LevelLayout(Train("....", "....")).Validate(), Is.Empty);
    }

    [Test]
    public void FindsWhatACouplingWouldLeaveBehind()
    {
        AssertProblem("stays behind", Train("..K.", "L...", "L...", "L..."));
    }

    [Test]
    public void FindsAWayPastACoupling()
    {
        string[] train = Train("....", "....");
        // Along the bottom, on the other side of the wall
        AssertProblem("second way past", train.Take(5).Append("#.##########.####").Append("#...............#").Append(train[5]).ToArray());
    }

    [Test]
    public void FindsASideDoorThatLeadsNowhere()
    {
        AssertProblem("must lead outside",
            "##########",
            "#PPPP....#",
            "####999###",
            "#........#",
            "#8.....G.#",
            "##########");
    }

    [Test]
    public void FindsASideDoorWithoutALever()
    {
        AssertProblem("only work together",
            "####999####",
            "#PPPP...G.#",
            "###########");
    }

    // One car, a coupling, the place to shoot it from, and the nose
    private static string[] Train(string behind, params string[] nose)
    {
        string Nose(int row) => row < nose.Length ? nose[row] : "....";
        return new[]
        {
            "#################",
            "#" + behind + "6....#......#",
            "#PPPP.....7" + Nose(0) + "..#",
            "#.........7" + Nose(1) + ".G#",
            "#.........7" + Nose(2) + "..#",
            "#################"
        };
    }

    // It blows from wall to wall, but never where there is a roof
    [Test]
    public void TheStormLeavesTheSheltersAlone()
    {
        LevelDefinition level = ExclusionZoneLevel.Create();
        List<LevelLayout.Rect> storm = level.Storm();
        foreach (LevelLayout.Rect area in level.StormAreas)
        for (int x = area.X; x < area.X + area.Width; x++)
        for (int y = area.Y; y < area.Y + area.Height; y++)
        {
            LevelLayout.Cell cell = new LevelLayout.Cell(x, y);
            Assert.That(storm.Count(r => r.Contains(cell)), Is.EqualTo(level.Shelters.Any(s => s.Contains(cell)) ? 0 : 1), $"at {cell}");
        }
    }

    [Test]
    public void FindsAPlaceTooFarFromAnyShelter()
    {
        LevelDefinition level = ExclusionZoneLevel.Create();
        // Without the ones in the middle of the highway
        level.Shelters = level.Shelters.Skip(3).ToArray();
        Assert.That(level.Validate().Any(p => p.Contains("no shelter from the storm")), Is.True);
    }

    [Test]
    public void FindsMinesNobodyCanGetPast()
    {
        AssertProblem("without stepping on a mine",
            "#############",
            "#PPPP..:...G#",
            "#......:....#",
            "#......:....#",
            "#############");
        AssertProblem("too close to where",
            "##########",
            "#PPPP.:..#",
            "#........#",
            "#........#",
            "#.......G#",
            "##########");
    }

    // Players have to be able to walk through its light, and to find cover
    [Test]
    public void EveryLightOfTheBlockadeHasGuns()
    {
        LevelDefinition level = BlockadeLevel.Create();
        Assert.That(level.Searchlights.Length, Is.GreaterThan(0));
        foreach (LevelDefinition.Searchlight light in level.Searchlights)
            Assert.That(light.DistanceTo(light.Way[0]), Is.EqualTo(0f));
    }

    [Test]
    public void NobodyTakesOverTheTurretsOfTheArmy()
    {
        foreach (LevelDefinition level in new[] { BlockadeLevel.Create(), GovernmentLabLevel.Create() })
        {
            Assert.That(level.Layout.Groups(LevelLayout.Turret), Is.Not.Empty, level.Name);
            Assert.That(level.Layout.Find(LevelLayout.TurretTerminal), Is.Empty, level.Name);
        }
        Assert.That(CureFacilityLevel.Create().Layout.Find(LevelLayout.TurretTerminal), Is.Not.Empty);
        foreach (EndlessRoomMap room in EndlessLooks.Create().Where(r => r.Look == BlockadeRooms.Look || r.Look == GovernmentLabRooms.Look))
            Assert.That(room.Layout.Find(LevelLayout.TurretTerminal), Is.Empty, room.Name);
    }

    [Test]
    public void FindsASearchlightThatIsUnfair()
    {
        LevelDefinition level = BlockadeLevel.Create();
        LevelLayout.Cell lamp = level.Searchlights[0].Lamp;
        // Right behind the first door, then into the wall
        level.Searchlights[0] = new LevelDefinition.Searchlight(lamp.X, lamp.Y, 17, 29, 40, 29);
        Assert.That(level.Validate().Any(p => p.Contains("right behind the door")), Is.True);
        level.Searchlights[0] = new LevelDefinition.Searchlight(lamp.X, lamp.Y, 40, 13, 40, 29);
        Assert.That(level.Validate().Any(p => p.Contains("out of its room")), Is.True);
        level.Searchlights = level.Searchlights.Skip(1).ToArray();
        Assert.That(level.Validate().Any(p => p.Contains("needs exactly one searchlight")), Is.True);
    }

    [Test]
    public void FindsACraneThatCannotBeReached()
    {
        AssertProblem("cannot be reached",
            "################",
            "#PP.++++++.....#",
            "#PP.++++++..y..#",
            "#...++++++...G.#",
            "################");
    }

    [Test]
    public void FindsACableOutsideTheWater()
    {
        AssertProblem("must hang into",
            "##########",
            "#PPPP...G#",
            "#~~~~..n.#",
            "##########");
    }

    // Who stands in the water does not split the pool
    [Test]
    public void AnEnemyIsPartOfThePool()
    {
        LevelLayout layout = new LevelLayout(new[]
        {
            "#########",
            "#PPPP..G#",
            "#.~~~~~.#",
            "#.~~E~~.#",
            "#.~~~~~.#",
            "#########"
        }, new LevelLayout.Room("Room", 1, 1, 7, 4));
        Assert.That(layout.Validate(), Is.Empty);
        Assert.That(layout.Pools().Single().Count, Is.EqualTo(15));
    }

    // Otherwise it is only a hole in the wall
    [Test]
    public void AHiddenPassageNeedsSomethingInFrontOfIt()
    {
        string[] map =
        {
            "###########",
            "#PPPPG....#",
            "#..CCC....#",
            "###hhh#####",
            "#.........#",
            "###########"
        };
        Assert.That(new LevelLayout(map).Validate(), Is.Empty);
        AssertProblem("Something to jump over", map.Select(row => row.Replace("CCC", "CC.")).ToArray());
    }

    [TestCaseSource(nameof(Levels))]
    public void ZombiesKeepComingInAFewPlaces(LevelDefinition level)
    {
        Assert.That(level.Layout.Groups(LevelLayout.Nest).Count, Is.InRange(3, 4));
    }

    [Test]
    public void FindsANestThatIsWalledIn()
    {
        LevelLayout.Room room = new LevelLayout.Room("Room", 1, 1, 6, 4);
        string[] map =
        {
            "########",
            "#PPPP.G#",
            "#......#",
            "#55....#",
            "#55....#",
            "########"
        };
        Assert.That(new LevelLayout(map, room).Validate(), Is.Empty);
        map[2] = "#rr....#";
        map[3] = "#55r...#";
        map[4] = "#55r...#";
        Assert.That(new LevelLayout(map, room).Validate().Any(p => p.Contains("needs free floor")), Is.True);
    }

    // Every way that is hidden leads to something, and nobody has to find it to finish
    [TestCaseSource(nameof(Levels))]
    public void SecretsAreWorthFindingButNotNeeded(LevelDefinition level)
    {
        LevelLayout layout = level.Layout;
        foreach (List<LevelLayout.Cell> passage in layout.Groups(LevelLayout.HiddenPassage))
        {
            LevelLayout closed = new LevelLayout(layout.Map.Select((row, y) =>
                new string(row.Select((c, x) => passage.Contains(new LevelLayout.Cell(x, y)) ? LevelLayout.Wall : c).ToArray())).ToArray(), layout.Rooms);
            HashSet<LevelLayout.Cell> without = closed.Reachable();
            Assert.That(without.Contains(layout.Find(LevelLayout.Exit)[0]), Is.True, $"{passage[0]} is needed to finish");
            Assert.That(layout.FindAny("!*$").Any(c => !without.Contains(c)), Is.True, $"there is nothing behind {passage[0]}");
        }
    }

    [Test]
    public void ALaserIsShotThroughItsBeams()
    {
        LevelLayout layout = new LevelLayout(new[]
        {
            "#########",
            "#PP.g...#",
            "#PP.g..e#",
            "#...g.G.#",
            "#########"
        });
        Assert.That(layout.Validate(), Is.Empty);
        AssertProblem("cannot be reached",
            "##########",
            "#PP.g....#",
            "#PP.g.##.#",
            "#...gG#e.#",
            "##########");
    }

    [Test]
    public void FindsPlatesThatNeedTwoPlayers()
    {
        AssertProblem("Nobody alone",
            "###############",
            "#PPPP...oo..aG#",
            "#.oo....oo..aG#",
            "#.oo........aG#",
            "###############");
        Assert.That(new LevelLayout(new[]
        {
            "################",
            "#PPPPqq......aG#",
            "#....qq...oo.aG#",
            "#.oo.qq...oo.aG#",
            "#.oo.........###",
            "################"
        }).Validate(), Is.Empty);
    }

    [Test]
    public void FindsATurretWithoutATerminal()
    {
        LevelDefinition level = CureFacilityLevel.Create();
        level.Floors = level.Floors.Select(f => f.Area.X == 108 ? new LevelDefinition.Floor(f.Picture, 108, 15, 18, 10) : f).ToArray();
        Assert.That(level.Validate().Any(p => p.Contains("exactly one terminal")), Is.True);
    }

    // Standing where the terminal is has to be safe
    [Test]
    public void TheLockdownIsHeldBetweenTwoTracks()
    {
        LevelDefinition level = SubwayLevel.Create();
        LevelLayout.Rect room = level.LockdownRoom().Area;
        int terminal = level.Layout.Find(LevelLayout.LockdownTerminal)[0].Y;
        List<int> tracks = level.Layout.Groups(LevelLayout.Track).Where(t => room.Contains(t[0])).Select(t => t[0].Y).ToList();
        Assert.That(tracks.Count, Is.EqualTo(2));
        Assert.That(tracks.Min() < terminal && tracks.Max() > terminal, Is.True);
        foreach (LevelLayout.Cell spawn in level.Layout.Find(LevelLayout.LockdownSpawn))
            Assert.That(spawn.Y < tracks.Min() || spawn.Y > tracks.Max(), Is.True, $"{spawn} is on the middle platform");
    }

    [Test]
    public void FindsATrackThatEndsInTheRoom()
    {
        AssertProblem("from wall to wall",
            "########",
            "#PPPPG.#",
            "#ttttt.#",
            "#ttttt.#",
            "#ttttt.#",
            "#ttttt.#",
            "########");
        AssertProblem("straight strip",
            "########",
            "#PPPPG.#",
            "#tttttt#",
            "########");
    }

    [Test]
    public void SteamFillsTheWayAcross()
    {
        LevelLayout layout = new LevelLayout(new[]
        {
            "#########",
            "#PP.p...#",
            "#PP.....#",
            "#......G#",
            "#########"
        });
        Assert.That(layout.Validate(), Is.Empty);
        LevelLayout.Rect steam = layout.SteamFrom(layout.Find(LevelLayout.SteamPipe)[0]).Value;
        Assert.That((steam.X, steam.Y, steam.Width, steam.Height), Is.EqualTo((3, 2, 3, 2)));
        AssertProblem("must hang on",
            "########",
            "#PPPPG.#",
            "#...p..#",
            "#......#",
            "########");
    }

    [Test]
    public void FindsADarkRoomWithoutAFuseBox()
    {
        LevelDefinition level = SubwayLevel.Create();
        level.DarkRooms = level.DarkRooms.Append(new LevelLayout.Cell(1, 15)).ToArray();
        Assert.That(level.Validate().Any(p => p.Contains("exactly one fuse box")), Is.True);
    }

    [Test]
    public void ADumpsterIsShovedFromTheLeftOnly()
    {
        string[] map =
        {
            "##############",
            "#PP.qq......G#",
            "#PP.qq......G#",
            "#...qq......G#",
            "##############"
        };
        LevelLayout layout = new LevelLayout(map);
        Assert.That(layout.Validate(), Is.Empty);
        Assert.That(layout.Reachable("q").Contains(layout.Find(LevelLayout.Exit)[0]), Is.False);

        LevelLayout other = new LevelLayout(map.Select(row => row.Replace("PP", "GG").Replace("..G#", ".PP#")).ToArray());
        Assert.That(other.Reachable().Contains(other.Find(LevelLayout.Exit)[0]), Is.False);
    }

    [Test]
    public void FindsADumpsterWithoutRoomToRoll()
    {
        AssertProblem("free tiles to roll",
            "############",
            "#PP.qq..C.G#",
            "#PP.qq....G#",
            "#...qq....G#",
            "############");
    }

    [Test]
    public void FindsFuelThatNothingCanLight()
    {
        AssertProblem("can light the fuel",
            "##############",
            "#PPPPG.cccc..#",
            "#f.....cccc..#",
            "##############");
    }

    [Test]
    public void FindsACarThatIsNotACar()
    {
        AssertProblem("must be 4x2 or 2x4",
            "############",
            "#PPPPG.ccc.#",
            "############");
    }

    [TestCaseSource(nameof(Levels))]
    public void WallRectsCoverEveryWallOnce(LevelDefinition level)
    {
        List<LevelLayout.Rect> rects = level.Layout.WallRects();
        for (int y = 0; y < level.Layout.Height; y++)
        {
            for (int x = 0; x < level.Layout.Width; x++)
            {
                LevelLayout.Cell cell = new LevelLayout.Cell(x, y);
                int expected = level.Layout.At(cell) == LevelLayout.Wall ? 1 : 0;
                Assert.That(rects.Count(r => r.Contains(cell)), Is.EqualTo(expected), $"at {cell}");
            }
        }
    }

    [Test]
    public void GlassOpensWhenShot()
    {
        LevelLayout layout = new LevelLayout(new[]
        {
            "#########",
            "#PP.=...#",
            "#PP.=.G.#",
            "#...=...#",
            "#########"
        });
        LevelLayout.Cell exit = layout.Find(LevelLayout.Exit)[0];
        Assert.That(layout.Validate(), Is.Empty);
        Assert.That(layout.Reachable("=").Contains(exit), Is.False);
    }

    [Test]
    public void OnlyOneSleepsInABed()
    {
        AssertProblem("Only one can sleep",
            "########",
            "#PPPP..#",
            "#.zz.G.#",
            "########");
    }

    [Test]
    public void FindsAnUnreachableExit()
    {
        AssertProblem("cannot be reached",
            "########",
            "#PPPP#G#",
            "########");
    }

    [Test]
    public void FindsADoorThatCanBeWalkedAround()
    {
        AssertProblem("without using 'B'",
            "########",
            "#PPPPDG#",
            "#B.....#",
            "########");
    }

    [Test]
    public void FindsAHoleInTheOuterWall()
    {
        AssertProblem("outer wall is open",
            "#######",
            "#PPPPG",
            "#######");
    }

    [Test]
    public void FindsACrackedWallWithoutABarrel()
    {
        AssertProblem("No barrel can break",
            "###############",
            "#PPPPG..W.....#",
            "###############");
    }

    [Test]
    public void FindsAnEnemyOutsideEveryRoom()
    {
        AssertProblem("exactly one room",
            "########",
            "#PPPPEG#",
            "########");
    }

    [Test]
    public void FindsAnOpeningThatIsTooNarrow()
    {
        AssertProblem("narrower than",
            "########",
            "#PPPPXG#",
            "########");
    }

    [Test]
    public void FindsObjectsTheirPictureDoesNotFit()
    {
        AssertProblem("must be 2x2",
            "########",
            "#PPPPNG#",
            "########");
        AssertProblem("even number",
            "########",
            "#PPPPdG#",
            "########");
    }

    [Test]
    public void ABarrelOpensTheWallNextToIt()
    {
        LevelLayout layout = new LevelLayout(new[]
        {
            "##########",
            "#PPPP..W.#",
            "#.....OWG#",
            "#......W.#",
            "##########"
        });
        Assert.That(layout.Validate(), Is.Empty);
    }

    // Otherwise a barrel moved by hand could end up too far from its wall
    [TestCaseSource(nameof(Levels))]
    public void PlacedBarrelsStillReachTheirWall(LevelDefinition level)
    {
        foreach (List<LevelLayout.Cell> wall in level.Layout.Groups(LevelLayout.CrackedWall))
        {
            Assert.That(level.Layout.Find(LevelLayout.Barrel).Any(barrel =>
            {
                LevelDefinition.Placement placement = level.PlacementOf(barrel);
                return wall.Any(c => System.Math.Pow(barrel.X + placement.Right - c.X, 2) + System.Math.Pow(barrel.Y - placement.Up - c.Y, 2)
                    <= LevelLayout.BlastRadius * LevelLayout.BlastRadius);
            }), Is.True, $"at {wall[0]}");
        }
    }

    [Test]
    public void FindsARoomWithoutAFloor()
    {
        LevelDefinition level = LabLevel.Create();
        level.Floors = level.Floors.Skip(1).ToArray();
        Assert.That(level.Validate().Any(p => p.Contains("no floor")), Is.True);
    }

    [Test]
    public void LockdownShutsTheDoorItWasEnteredThrough()
    {
        LevelDefinition level = LabLevel.Create();
        Assert.That(level.LockdownEntrance(), Is.EquivalentTo(level.Layout.Find(LevelLayout.KeycardDoor)));
    }

    [TestCase("#.C..#", true, TestName = "GapOfOneTileIsASqueeze")]
    [TestCase("#..C.C..#", true, TestName = "GapBetweenTwoObjectsIsASqueeze")]
    [TestCase("#..C..#", false, TestName = "GapOfTwoTilesIsWideEnough")]
    [TestCase("#C..#", false, TestName = "AgainstTheWallIsNoGap")]
    [TestCase("#.l..#", true, TestName = "LampOneTileFromTheWallIsASqueeze")]
    public void FindsSqueezes(string row, bool expected)
    {
        string wall = new string('#', row.Length), open = "#" + new string('.', row.Length - 2) + "#";
        LevelDefinition level = new LevelDefinition { Layout = new LevelLayout(new[] { wall, open, open, row, open, open, wall }) };
        Assert.That(level.Validate().Any(p => p.Contains("gets stuck")), Is.EqualTo(expected));
    }

    private static void AssertProblem(string expected, params string[] map)
    {
        List<string> problems = new LevelLayout(map).Validate();
        Assert.That(problems.Any(p => p.Contains(expected)), Is.True, string.Join("\n", problems));
    }
}
