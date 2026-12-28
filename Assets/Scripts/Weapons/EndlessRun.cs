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
    private enum Purpose { Types = 100, Rooms, Lockdown }
    // More is no different for a player, and numbers have an end
    private const double UNBEATABLE = 1000000;

    private readonly WaveRules rules;
    private readonly WaveEnemy[] enemies;
    private readonly int seed;
    private readonly int[] joins;
    private readonly float[] weights;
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

    // Who waits in each of the rooms, for one player. The first room is where everybody meets the new type.
    public List<int>[] Rooms(int area, int count)
    {
        dice = new Dice(seed, area, (int)Purpose.Rooms);
        List<int> joined = JoinedBy(area);
        List<int>[] rooms = new List<int>[count];
        for (int i = 0; i < count; i++)
        {
            rooms[i] = new List<int>();
            // Not all of them the same
            float points = (rules.roomPoints + rules.roomPointsPerArea * (area - 1)) * (0.75f + 0.5f * dice.Value());
            if (i == 0 && NewIn(area) >= 0) points -= Fill(rooms[i], new List<int> { NewIn(area) }, points * rules.newTypeShare, rules.mostInRoom, true);
            Fill(rooms[i], joined, points, rules.mostInRoom, rooms[i].Count == 0);
        }
        return rooms;
    }

    public List<Wave> Lockdown(int area, int players)
    {
        dice = new Dice(seed, area, (int)Purpose.Lockdown);
        List<int> joined = JoinedBy(area);
        float first = (rules.firstWavePoints + rules.wavePointsPerArea * (area - 1)) * (1f + rules.pointsPerExtraPlayer * Math.Max(0, players - 1));
        int count = Math.Max(1, rules.lockdownWaves + (rules.bigAreaEvery > 0 && area % rules.bigAreaEvery == 0 ? 1 : 0));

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
                if (main.Count > 0) points -= Fill(wave.Enemies, main, points * rules.mostlyShare, rules.mostEnemies, true);
            }

            // The rest of the points go to whatever has joined
            Fill(wave.Enemies, joined, points, rules.mostEnemies, wave.Enemies.Count == 0);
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
