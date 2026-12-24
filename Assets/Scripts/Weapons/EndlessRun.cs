using System;
using System.Collections.Generic;
using System.Linq;

// Where the enemies of a wave come from, seen from the players
public enum WavePattern { AllAround, OneSide, TwoSides, Groups }

// How one type of enemy takes part in Endless
[Serializable]
public class WaveEnemy
{
    public string name = "";
    // What it takes from the points of a wave. The weakest type should cost 1.
    public float cost = 1f;
    // How often it is chosen, relative to the others. Every run changes it a bit, see WaveRules.variety.
    public float weight = 1f;
    // It joins somewhere between these waves, different in every run. The types keep their order.
    public int firstWaveEarliest = 1;
    public int firstWaveLatest = 1;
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
    public float firstWavePoints = 6f;
    public float pointsPerWave = 2.5f;
    // More for each player after the first, as a part of the points
    public float pointsPerExtraPlayer = 0.5f;
    // From here on waves only get tougher, not larger
    public int mostEnemies = 80;
    // Every so many waves there is a big one. 0: never.
    public int bigWaveEvery = 5;
    public float bigWaveSize = 1.5f;
    // How far the weights of the types can be off in a run. 0.6: from 40% to 160%.
    public float variety = 0.6f;
    // How much of a wave the types of its kind get
    public float mostlyShare = 0.7f;
    // How much of its first wave a new type gets
    public float newTypeShare = 0.4f;
    // Enemies get this much more health with every wave after this one, up to a limit
    public int tougherAfterWave = 10;
    public float healthPerWave = 0.04f;
    public float mostHealth = 4f;
    public WaveKind[] kinds = new WaveKind[0];
}

public class Wave
{
    public int Number;
    // Places in the lists the run was made with. No kind, or no new type: -1.
    public int Kind = -1;
    public int NewEnemy = -1;
    public bool IsBig;
    // In the order they come
    public List<int> Enemies = new List<int>();
    public float SecondsBetweenEnemies = 0.6f;
    public WavePattern Pattern;
    public float Health = 1f;
}

// One run of Endless, made up from a number. The same number and rules give the same run again.
// Only the server or a solo player makes one, the others see what it does.
public class EndlessRun
{
    private readonly WaveRules rules;
    private readonly WaveEnemy[] enemies;
    private readonly Random random;
    private readonly int[] joins;
    private readonly float[] weights;
    private int number;
    private int lastKind = -1;

    public EndlessRun(WaveRules rules, IEnumerable<WaveEnemy> enemies, int seed)
    {
        this.rules = rules;
        this.enemies = enemies.ToArray();
        if (this.enemies.Length == 0) throw new ArgumentException("Endless needs at least one type of enemy");

        random = new Random(seed);
        joins = new int[this.enemies.Length];
        weights = new float[this.enemies.Length];
        for (int i = 0; i < joins.Length; i++)
        {
            WaveEnemy enemy = this.enemies[i];
            int earliest = Math.Max(1, enemy.firstWaveEarliest);
            int wave = random.Next(earliest, Math.Max(earliest, enemy.firstWaveLatest) + 1);
            // The first type is there from the start, and never two new ones at once
            joins[i] = i == 0 ? 1 : Math.Max(wave, joins[i - 1] + 1);
            weights[i] = enemy.weight * (1f + rules.variety * (2f * (float)random.NextDouble() - 1f));
        }
    }

    // The first wave a type is in
    public int JoinsIn(int enemy) => joins[enemy];

    public Wave Next(int players)
    {
        number++;
        Wave wave = new Wave
        {
            Number = number,
            NewEnemy = number == 1 ? -1 : Array.IndexOf(joins, number),
            IsBig = rules.bigWaveEvery > 0 && number % rules.bigWaveEvery == 0
        };
        if (number > rules.tougherAfterWave)
            wave.Health = Math.Min(Math.Max(1f, rules.mostHealth), 1f + rules.healthPerWave * (number - rules.tougherAfterWave));

        float points = (rules.firstWavePoints + rules.pointsPerWave * (number - 1)) * (1f + rules.pointsPerExtraPlayer * Math.Max(0, players - 1));
        if (wave.IsBig) points *= rules.bigWaveSize;

        List<int> joined = Enumerable.Range(0, enemies.Length).Where(i => joins[i] <= number).ToList();
        List<int> main = null;
        float share = 0f;
        if (wave.NewEnemy >= 0)
        {
            // Nothing else special, so everybody gets a look at it
            main = new List<int> { wave.NewEnemy };
            share = rules.newTypeShare;
        }
        else
        {
            wave.Kind = PickKind(joined);
            lastKind = wave.Kind;
            if (wave.Kind >= 0)
            {
                WaveKind kind = rules.kinds[wave.Kind];
                points *= kind.size;
                wave.Pattern = kind.pattern;
                wave.SecondsBetweenEnemies = kind.secondsBetweenEnemies;
                main = MainTypes(kind, joined);
                share = main.Count > 0 ? rules.mostlyShare : 0f;
            }
        }

        // The rest of the points go to whatever has joined
        if (share > 0f) points -= Fill(wave.Enemies, main, points * share, atLeastOne: true);
        Fill(wave.Enemies, joined, points, atLeastOne: wave.Enemies.Count == 0);
        Shuffle(wave.Enemies);

        if (wave.NewEnemy >= 0)
        {
            wave.Enemies.Remove(wave.NewEnemy);
            wave.Enemies.Insert(0, wave.NewEnemy);
        }
        return wave;
    }

    private List<int> MainTypes(WaveKind kind, List<int> joined) => joined.Where(i => kind.mostly.Contains(enemies[i].name)).ToList();

    // Never the same twice in a row, unless there is nothing else
    private int PickKind(List<int> joined)
    {
        List<int> possible = Enumerable.Range(0, rules.kinds.Length)
            .Where(i => rules.kinds[i].weight > 0f && (rules.kinds[i].mostly.Length == 0 || MainTypes(rules.kinds[i], joined).Count > 0)).ToList();
        if (possible.Count > 1) possible.Remove(lastKind);
        return possible.Count == 0 ? -1 : Pick(possible, i => rules.kinds[i].weight);
    }

    // Returns the points it used
    private float Fill(List<int> into, List<int> from, float points, bool atLeastOne)
    {
        float used = 0f;
        while (into.Count < Math.Max(1, rules.mostEnemies))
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
        double roll = random.NextDouble() * from.Sum(i => Math.Max(0f, weightOf(i)));
        foreach (int i in from)
        {
            roll -= Math.Max(0f, weightOf(i));
            if (roll < 0) return i;
        }
        return from[from.Count - 1];
    }

    private void Shuffle(List<int> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
