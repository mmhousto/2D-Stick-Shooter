using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

// What characters wear, and the achievements that bring it
public class AvatarTests
{
    private static string Pictures([System.Runtime.CompilerServices.CallerFilePath] string here = "")
        => Path.Combine(Path.GetDirectoryName(here), "../../Resources/Avatar");

    private static IEnumerable<AvatarLook> EveryPart()
    {
        foreach (AvatarSlot slot in AvatarParts.Slots)
            for (int i = 0; i < AvatarParts.CountOf(slot); i++)
            {
                AvatarLook look = new AvatarLook();
                look[slot] = i;
                yield return look;
            }
    }

    [Test]
    public void EveryPictureIsThere()
    {
        HashSet<string> needed = new HashSet<string> { "Hand", "Lock", "Check" };
        foreach (AvatarLook look in EveryPart())
            foreach (AvatarMood mood in System.Enum.GetValues(typeof(AvatarMood)))
                needed.UnionWith(AvatarLayers.Of(look, mood).Select(layer => layer.File).Where(file => file != null));
        string[] drawn = Directory.GetFiles(Pictures(), "*.png").Select(Path.GetFileNameWithoutExtension).ToArray();
        Assert.That(needed.Except(drawn), Is.Empty, "missing");
        Assert.That(drawn.Except(needed), Is.Empty, "nothing uses them");
    }

    [Test]
    public void LookSurvivesTheNetwork()
    {
        foreach (AvatarLook look in EveryPart()) Assert.That(AvatarLook.Unpack(look.Pack()).IsLike(look));
        AvatarLook last = new AvatarLook();
        foreach (AvatarSlot slot in AvatarParts.Slots) last[slot] = AvatarParts.CountOf(slot) - 1;
        Assert.That(AvatarLook.Unpack(last.Pack()).IsLike(last));
        // More would not fit into the number
        Assert.That(AvatarParts.Slots.Max(AvatarParts.CountOf), Is.LessThanOrEqualTo(63));
    }

    [Test]
    public void TheMenuShowsEveryColorOnce()
    {
        Assert.That(AvatarParts.Palette, Is.EquivalentTo(Enumerable.Range(0, AvatarParts.Colors.Length)));
        Assert.That(AvatarParts.Palette.Length % AvatarParts.HUES, Is.Zero, "no holes in the last row");
        Assert.That(AvatarParts.Colors.Select(color => color.Name), Is.Unique);
        Assert.That(AvatarParts.Colors.Select(color => color.Value), Is.Unique);
        // Saved looks and other machines know them by these numbers
        Assert.That(AvatarParts.Colors[0].Name, Is.EqualTo("Sky"));
        Assert.That(AvatarParts.Colors[13].Name, Is.EqualTo("Night"));
    }

    // Another machine can send anything
    [Test]
    public void NonsenseBecomesTheStandard()
    {
        Assert.That(AvatarLook.Unpack(ulong.MaxValue).IsLike(new AvatarLook()));
        System.Random random = new System.Random(1);
        byte[] bytes = new byte[8];
        for (int i = 0; i < 5000; i++)
        {
            random.NextBytes(bytes);
            Assert.DoesNotThrow(() => AvatarLayers.Of(AvatarLook.Unpack(System.BitConverter.ToUInt64(bytes, 0))));
        }
        foreach (int[] parts in new[] { null, new int[0], new[] { -1, 99, int.MaxValue }, Enumerable.Repeat(int.MinValue, 30).ToArray() })
        {
            AvatarLook look = new AvatarLook { parts = parts };
            look.Repair();
            Assert.That(look.IsLike(new AvatarLook()));
        }
    }

    [Test]
    public void LockedPartsAreTakenOff()
    {
        AvatarLook look = new AvatarLook();
        look[AvatarSlot.Hat] = 6;
        look[AvatarSlot.Color] = 5;
        AvatarLook unlocked = look.Copy();
        unlocked.Keep(id => id == "government-lab");
        Assert.That(unlocked.IsLike(look));
        look.Keep(id => false);
        Assert.That(look[AvatarSlot.Hat], Is.Zero);
        Assert.That(look[AvatarSlot.Color], Is.EqualTo(5));
    }

    [Test]
    public void ThereAreFortyAchievementsAndEachBringsSomething()
    {
        Assert.That(AchievementList.All.Length, Is.EqualTo(40));
        Assert.That(AchievementList.All.Select(one => one.Id), Is.Unique);
        Assert.That(AchievementList.All.Select(one => one.Name), Is.Unique);
        foreach (Achievement one in AchievementList.All) Assert.That(AvatarParts.RewardsOf(one.Id), Is.Not.Empty, one.Id);
        foreach (AvatarSlot slot in AvatarParts.Slots)
            for (int i = 0; i < AvatarParts.CountOf(slot); i++)
                if (AvatarParts.AchievementFor(slot, i) is string id) Assert.That(AchievementList.Find(id), Is.Not.Null, id);
    }

    // The standard look has to work without any achievement
    [Test]
    public void EverybodyStartsWithEnoughToChooseFrom()
    {
        AvatarLook look = new AvatarLook();
        look.Keep(id => false);
        Assert.That(look.IsLike(new AvatarLook()));
        foreach (AvatarSlot slot in AvatarParts.Slots)
            Assert.That(Enumerable.Range(0, AvatarParts.CountOf(slot)).Count(i => AvatarParts.AchievementFor(slot, i) == null), Is.GreaterThanOrEqualTo(2), slot.ToString());
    }

    // The achievement says "the relic", so there can only be one. A new level with one needs an achievement, too.
    [Test]
    public void EachRelicInTheStoryHasItsAchievement()
    {
        LevelDefinition[] levels = LevelTests.Levels().Select(level => (LevelDefinition)level.Arguments[0]).ToArray();
        string[] scenes = levels.Select(level => Path.GetFileNameWithoutExtension(level.ScenePath)).ToArray();
        // In the order of the story, all of them
        Assert.That(scenes.Select(AchievementList.NumberOf), Is.EqualTo(Enumerable.Range(0, AchievementList.StoryLength)));
        for (int i = 0; i < levels.Length; i++)
        {
            Assert.That(levels[i].Relics.Length, Is.LessThanOrEqualTo(1), scenes[i]);
            Assert.That(AchievementList.OfRelic(scenes[i]) != null, Is.EqualTo(levels[i].Relics.Length == 1), scenes[i]);
            Assert.That(AchievementList.Find(AchievementList.OfLevel(scenes[i])), Is.Not.Null);
        }
        Assert.That(AchievementList.All.Count(one => one.Id.StartsWith("relic-")), Is.EqualTo(5));
        Assert.That(AchievementList.OfRelic("Endless"), Is.Null);
        Assert.That(AchievementList.OfLevel("MainMenu"), Is.Null);
    }

    [Test]
    public void CountsUpToTheGoalAndTellsOnce()
    {
        AchievementRecords records = new AchievementRecords();
        Achievement kills = AchievementList.Find("kills-100");
        Assert.That(records.Add(kills, 99), Is.False);
        Assert.That(records.Add(kills, 0), Is.False);
        Assert.That(records.Add(kills, -5), Is.False);
        Assert.That(records.Of(kills.Id), Is.EqualTo(99));
        Assert.That(records.Add(kills, int.MaxValue), Is.True);
        Assert.That(records.Of(kills.Id), Is.EqualTo(100));
        Assert.That(records.Add(kills), Is.False);
        Assert.That(records.Done, Is.EqualTo(1));
    }

    // Bookworm: every level once, and none of them can be without something to read
    [Test]
    public void EveryLevelHasSomethingToReadAndCountsOnce()
    {
        AchievementRecords records = new AchievementRecords();
        Achievement bookworm = AchievementList.Find("all-notes");
        LevelDefinition[] levels = LevelTests.Levels().Select(level => (LevelDefinition)level.Arguments[0]).ToArray();
        Assert.That(bookworm.Goal, Is.EqualTo(levels.Length));
        for (int i = 0; i < levels.Length; i++)
        {
            string scene = Path.GetFileNameWithoutExtension(levels[i].ScenePath);
            Assert.That(levels[i].Logs, Is.Not.Empty, scene);
            Assert.That(records.Remember(AchievementList.ReadIn(scene)), Is.True, scene);
            Assert.That(records.Remember(AchievementList.ReadIn(scene)), Is.False, scene);
            Assert.That(records.Add(bookworm), Is.EqualTo(i == levels.Length - 1), scene);
            records.Repair();
            Assert.That(records.Remember(AchievementList.ReadIn(scene)), Is.False, "after a restart of the game");
        }
        Assert.That(records.Done, Is.EqualTo(1), "the levels are no achievements");
        Assert.That(records.Remember(AchievementList.ReadIn("Endless")), Is.False);
    }

    [Test]
    public void BrokenRecordsAreRepaired()
    {
        AchievementRecords records = new AchievementRecords { entries = null };
        records.Repair();
        Assert.That(records.Done, Is.Zero);
        records.entries = new List<AchievementRecords.Entry>
        {
            null, new AchievementRecords.Entry(), new AchievementRecords.Entry { id = "lab", count = int.MaxValue }, new AchievementRecords.Entry { id = "lab", count = 1 },
            new AchievementRecords.Entry { id = "kills-100", count = -3 }, new AchievementRecords.Entry { id = "from-later", count = 2 }
        };
        records.Repair();
        Assert.That(records.Of("lab"), Is.EqualTo(1));
        Assert.That(records.Of("kills-100"), Is.Zero);
        Assert.That(records.Of("from-later"), Is.EqualTo(2), "a newer version keeps its own");
        Assert.That(records.entries.Count, Is.EqualTo(2));
    }

    private static bool Play(StoryRun run, int from, int deathsIn = -1, int failIn = -1)
    {
        bool isDone = false;
        for (int i = from; i < 10; i++)
        {
            run.Enter(i, false);
            if (i == failIn) run.Enter(i, true);
            isDone = run.Complete(i, i == deathsIn ? 1 : 0, 10);
        }
        return isDone;
    }

    [Test]
    public void NoBeanIsLeftBehindOnlyInAWholeStory()
    {
        StoryRun run = new StoryRun();
        Assert.That(Play(run, 0), Is.True);
        Assert.That(Play(run, 1), Is.False, "started in the second level");
        Assert.That(Play(run, 0, deathsIn: 4), Is.False, "somebody went down");
        Assert.That(Play(run, 0, deathsIn: 9), Is.False, "somebody went down at the end");
        Assert.That(Play(run, 0, failIn: 5), Is.False, "a level was tried again");
        Assert.That(Play(run, 0, failIn: 0), Is.True, "trying the first one again is a new story");
        Assert.That(Play(run, 0), Is.True, "the next story counts again");
    }
}
