using System;
using System.Collections.Generic;
using System.Linq;

// Where in the room of the lockdown the enemies of a wave come from
public enum WavePattern { AllAround, OneSide, TwoSides, Groups }

// How one type of enemy takes part in Endless
[Serializable]
public class WaveEnemy
{
    public string name = "";
    // What it takes from the points of a room or a wave. The weakest type should cost 1.
    public float cost = 1f;
    // How often it is chosen, relative to the others. Every run changes it a bit, see WaveRules.variety.
    public float weight = 1f;
    // It joins somewhere between these areas, different in every run. The types keep their order.
    public int firstAreaEarliest = 1;
    public int firstAreaLatest = 1;
    // Shown when it joins
    public string tip = "";
}

// A character a wave can have
[Serializable]
public class WaveKind
{
    public string name = "";
    // Names of the types this is mostly made of. Empty: all types. It waits until one of them has joined.
    public string[] mostly = new string[0];
    public float weight = 1f;
    // Times the points of the wave
    public float size = 1f;
    public float secondsBetweenEnemies = 0.6f;
    public WavePattern pattern;
}

// What makes a whole area different from the others. It is said at the door, and pays more.
[Serializable]
public class AreaTwist
{
    public string name = "";
    public string tip = "";
    // Names of the only types that come. Empty: all types. It waits until one of them has joined.
    public string[] only = new string[0];
    // Times the points of its rooms and waves
    public float size = 1f;
    // In the rooms before the lockdown
    public bool isDark;
    // Times the scrap from zombies and for clearing it
    public float scrap = 1.5f;
}

// Something extra to do in a lockdown, for a second chest
public enum Challenge
{
    None,
    // Every wave within a time
    Quick,
    // Nobody of the team goes down
    NobodyDown,
    // For those who play alone: never below half of their health
    Careful
}

// What every run has in common. The numbers in use are in Assets/Endless/EndlessRules.asset.
[Serializable]
public class WaveRules
{
    // For one room, before the lockdown. Encounter makes more of them for a larger team.
    public float roomPoints = 5f;
    public float roomPointsPerArea = 0.8f;
    public int mostInRoom = 14;

    // The lockdown
    public int lockdownWaves = 3;
    public float firstWavePoints = 8f;
    public float wavePointsPerArea = 2f;
    // Each wave of a lockdown is this much larger than the first one of it, once more with each
    public float growthInLockdown = 0.25f;
    // More for each player after the first, as a part of the points
    public float pointsPerExtraPlayer = 0.5f;
    // From here on waves only get tougher, not larger
    public int mostEnemies = 60;
    // Every so many areas the lockdown has one more wave. 0: never.
    public int bigAreaEvery = 5;

    // How far the weights of the types can be off in a run. 0.6: from 40% to 160%.
    public float variety = 0.6f;
    // How much of a wave the types of its kind get
    public float mostlyShare = 0.7f;
    // How much of the first room a new type gets
    public float newTypeShare = 0.4f;
    // Enemies get this much more health with every area, on top of the one before and without a limit
    public float healthPerArea = 0.1f;
    public WaveKind[] kinds = new WaveKind[0];

    public int firstTwistArea = 6;
    // For each area from there on, but never for one with a boss
    public float twistChance = 0.6f;
    public AreaTwist[] twists = new AreaTwist[0];
    // After a boss there are two doors. One always has a twist, this is for the other one.
    public float twistBehindOther = 0.35f;

    // Times the usual health of a boss, next to what the area adds
    public float bossHealth = 0.7f;
    // One wave comes with each phase of a boss, smaller than the usual ones
    public float bossWaveSize = 0.6f;

    public int firstChallengeArea = 2;
    public float challengeChance = 0.5f;
    // How long a quick lockdown can take: for each wave, and for each point of its zombies
    public float quickSecondsPerWave = 10f;
    public float quickSecondsPerPoint = 1.1f;
}

public class Wave
{
    // Its place in the list the run was made with, -1 for none
    public int Kind = -1;
    // In the order they come
    public List<int> Enemies = new List<int>();
    public float SecondsBetweenEnemies = 0.5f;
    public WavePattern Pattern;
}

// The zombies of one run of Endless, made up from a number. The same number and rules give the same ones again, and it
// does not matter what was asked for before. Only the server or a solo player makes one, the others see what it does.
public class EndlessRun
{
    private enum Purpose { Types = 100, Rooms, Lockdown, Twist, Challenge, Ways }
    // More is no different for a player, and numbers have an end
    private const double UNBEATABLE = 1000000;

    private readonly WaveRules rules;
    private readonly WaveEnemy[] enemies;
    private readonly int seed;
    private readonly int[] joins;
    private readonly float[] weights;
    // By area, from the doors the team went through
    private readonly Dictionary<int, int> chosen = new Dictionary<int, int>();
    private Dice dice;

    public EndlessRun(WaveRules rules, IEnumerable<WaveEnemy> enemies, int seed)
    {
        this.rules = rules;
        this.enemies = enemies.ToArray();
        this.seed = seed;
        if (this.enemies.Length == 0) throw new ArgumentException("Endless needs at least one type of enemy");

        dice = new Dice(seed, 0, (int)Purpose.Types);
        joins = new int[this.enemies.Length];
        weights = new float[this.enemies.Length];
        for (int i = 0; i < joins.Length; i++)
        {
            WaveEnemy enemy = this.enemies[i];
            int earliest = Math.Max(1, enemy.firstAreaEarliest);
            int area = dice.Range(earliest, Math.Max(earliest, enemy.firstAreaLatest) + 1);
            // The first type is there from the start, and never two new ones at once
            joins[i] = i == 0 ? 1 : Math.Max(area, joins[i - 1] + 1);
            weights[i] = enemy.weight * (1f + rules.variety * (2f * dice.Value() - 1f));
        }
    }

    // The first area a type is in
    public int JoinsIn(int enemy) => joins[enemy];

    // The type that is new in an area, or -1
    public int NewIn(int area) => area <= 1 ? -1 : Array.IndexOf(joins, area);

    // Times the usual health
    public float HealthIn(int area)
    {
        return (float)Math.Min(UNBEATABLE, Math.Pow(1.0 + Math.Max(0f, rules.healthPerArea), Math.Max(0, area - 1)));
    }

    // Its place in the list of the rules, or -1. Never the same twice in a row.
    public int TwistIn(int area)
    {
        int last = -1;
        for (int i = Math.Max(1, rules.firstTwistArea); i <= area; i++)
        {
            if (!chosen.TryGetValue(i, out int twist)) twist = RollTwist(i, last);
            if (i == area) return twist;
            if (twist >= 0) last = twist;
        }
        return -1;
    }

    // Behind the two doors into an area, the harder one first. Never the same, and the other one often has none.
    public (int hard, int other) TwistsBehindDoors(int area)
    {
        Dice own = new Dice(seed, area, (int)Purpose.Ways);
        int last = Enumerable.Range(1, Math.Max(0, area - 1)).Select(TwistIn).Where(twist => twist >= 0).DefaultIfEmpty(-1).Last();
        List<int> possible = area < rules.firstTwistArea ? new List<int>() : PossibleTwists(area, last);
        if (possible.Count == 0) return (-1, -1);
        int hard = own.Pick(possible);
        possible.Remove(hard);
        return (hard, possible.Count > 0 && own.Value() < rules.twistBehindOther ? own.Pick(possible) : -1);
    }

    public void ChooseTwist(int area, int twist) => chosen[area] = twist;

    public void Save(EndlessSave into)
    {
        into.twistAreas = chosen.Keys.OrderBy(area => area).ToArray();
        into.twists = into.twistAreas.Select(area => chosen[area]).ToArray();
    }

    // The list of twists can be another one by now
    public void Load(EndlessSave from)
    {
        for (int i = 0; i < Math.Min(from.twistAreas.Length, from.twists.Length); i++)
            chosen[from.twistAreas[i]] = from.twists[i] >= 0 && from.twists[i] < rules.twists.Length ? from.twists[i] : -1;
    }

    private List<int> PossibleTwists(int area, int last) => Enumerable.Range(0, rules.twists.Length).Where(i => i != last && IsPossible(rules.twists[i], area)).ToList();

    private int RollTwist(int area, int last)
    {
        Dice own = new Dice(seed, area, (int)Purpose.Twist);
        if (AreaPlanner.IsBossArea(area) || own.Value() >= rules.twistChance) return -1;
        List<int> possible = PossibleTwists(area, last);
        return possible.Count == 0 ? -1 : own.Pick(possible);
    }

    // Where a type is new it has to be allowed in
    private bool IsPossible(AreaTwist twist, int area)
    {
        if (twist.only.Length == 0) return true;
        int newest = NewIn(area);
        return newest >= 0 ? twist.only.Contains(enemies[newest].name) : JoinedBy(area).Any(i => twist.only.Contains(enemies[i].name));
    }

    // Everybody alone gets Careful instead of NobodyDown, going down ends the run anyway
    public Challenge ChallengeIn(int area, int players)
    {
        Dice own = new Dice(seed, area, (int)Purpose.Challenge);
        if (area < rules.firstChallengeArea || AreaPlanner.IsBossArea(area) || own.Value() >= rules.challengeChance) return Challenge.None;
        if (own.Range(0, 2) == 0) return Challenge.Quick;
        return players > 1 ? Challenge.NobodyDown : Challenge.Careful;
    }

    public int QuickSeconds(List<Wave> waves)
    {
        return (int)Math.Ceiling(waves.Sum(wave => rules.quickSecondsPerWave + rules.quickSecondsPerPoint * wave.Enemies.Sum(Cost)));
    }

    private float SizeOf(int twist) => twist < 0 ? 1f : rules.twists[twist].size;

    private List<int> TypesIn(int area, int twist)
    {
        List<int> joined = JoinedBy(area);
        return twist < 0 || rules.twists[twist].only.Length == 0 ? joined : joined.Where(i => rules.twists[twist].only.Contains(enemies[i].name)).ToList();
    }

    // The simplest one that comes there
    public int SleeperIn(int area) => TypesIn(area, TwistIn(area)).First();

    // Who waits in each of the rooms, for one player. The first room is where everybody meets the new type.
    public List<int>[] Rooms(int area, int count)
    {
        dice = new Dice(seed, area, (int)Purpose.Rooms);
        int twist = TwistIn(area);
        List<int> joined = TypesIn(area, twist);
        List<int>[] rooms = new List<int>[count];
        for (int i = 0; i < count; i++)
        {
            rooms[i] = new List<int>();
            // Not all of them the same
            float points = (rules.roomPoints + rules.roomPointsPerArea * (area - 1)) * (0.75f + 0.5f * dice.Value()) * SizeOf(twist);
            if (i == 0 && NewIn(area) >= 0) points -= Fill(rooms[i], new List<int> { NewIn(area) }, points * rules.newTypeShare, rules.mostInRoom, true);
            Fill(rooms[i], joined, points, rules.mostInRoom, rooms[i].Count == 0);
        }
        return rooms;
    }

    public List<Wave> Lockdown(int area, int players)
    {
        return Waves(area, players, Math.Max(1, rules.lockdownWaves + (rules.bigAreaEvery > 0 && area % rules.bigAreaEvery == 0 ? 1 : 0)), 1f);
    }

    // One for each phase of the boss
    public List<Wave> WithBoss(int area, int players, int phases) => Waves(area, players, phases, rules.bossWaveSize);

    private List<Wave> Waves(int area, int players, int count, float size)
    {
        dice = new Dice(seed, area, (int)Purpose.Lockdown);
        int twist = TwistIn(area);
        List<int> joined = TypesIn(area, twist);
        float first = (rules.firstWavePoints + rules.wavePointsPerArea * (area - 1)) * (1f + rules.pointsPerExtraPlayer * Math.Max(0, players - 1)) * size * SizeOf(twist);
        int most = (int)(rules.mostEnemies * SizeOf(twist));

        List<Wave> waves = new List<Wave>();
        int lastKind = -1;
        for (int i = 0; i < count; i++)
        {
            Wave wave = new Wave { Kind = PickKind(joined, lastKind) };
            lastKind = wave.Kind;
            float points = first * (1f + rules.growthInLockdown * i);
            if (wave.Kind >= 0)
            {
                WaveKind kind = rules.kinds[wave.Kind];
                points *= kind.size;
                wave.Pattern = kind.pattern;
                wave.SecondsBetweenEnemies = kind.secondsBetweenEnemies;
                List<int> main = MainTypes(kind, joined);
                if (main.Count > 0) points -= Fill(wave.Enemies, main, points * rules.mostlyShare, most, true);
            }

            // The rest of the points go to whatever has joined
            Fill(wave.Enemies, joined, points, most, wave.Enemies.Count == 0);
            dice.Shuffle(wave.Enemies);
            waves.Add(wave);
        }
        return waves;
    }

    private List<int> JoinedBy(int area) => Enumerable.Range(0, enemies.Length).Where(i => joins[i] <= Math.Max(1, area)).ToList();

    private List<int> MainTypes(WaveKind kind, List<int> joined) => joined.Where(i => kind.mostly.Contains(enemies[i].name)).ToList();

    // Never the same twice in a row, unless there is nothing else
    private int PickKind(List<int> joined, int lastKind)
    {
        List<int> possible = Enumerable.Range(0, rules.kinds.Length)
            .Where(i => rules.kinds[i].weight > 0f && (rules.kinds[i].mostly.Length == 0 || MainTypes(rules.kinds[i], joined).Count > 0)).ToList();
        if (possible.Count > 1) possible.Remove(lastKind);
        return possible.Count == 0 ? -1 : Pick(possible, i => rules.kinds[i].weight);
    }

    // Returns the points it used
    private float Fill(List<int> into, List<int> from, float points, int most, bool atLeastOne)
    {
        float used = 0f;
        while (into.Count < Math.Max(1, most))
        {
            List<int> affordable = from.Where(i => Cost(i) <= points - used + 0.001f).ToList();
            if (affordable.Count == 0)
            {
                if (!atLeastOne) break;
                affordable = from;
            }
            atLeastOne = false;

            int enemy = Pick(affordable, i => weights[i]);
            into.Add(enemy);
            used += Cost(enemy);
        }
        return used;
    }

    // A cost of 0 would never use up the points
    private float Cost(int enemy) => Math.Max(0.1f, enemies[enemy].cost);

    private int Pick(List<int> from, Func<int, float> weightOf)
    {
        double roll = dice.Value() * from.Sum(i => Math.Max(0f, weightOf(i)));
        foreach (int i in from)
        {
            roll -= Math.Max(0f, weightOf(i));
            if (roll < 0) return i;
        }
        return from[from.Count - 1];
    }
}
