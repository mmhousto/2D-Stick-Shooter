using System.Collections.Generic;

// Random numbers that come out the same on every machine. Rooms, zombies and offers each have their own,
// so what a player does with one of them never changes the others.
public class Dice
{
    private ulong state;

    public Dice(int seed, int area, int purpose)
    {
        state = (uint)seed;
        Next();
        state ^= (ulong)(uint)area << 32 | (uint)purpose;
        Next();
    }

    // To go on later where it is now
    public long State => unchecked((long)state);
    public static Dice GoOn(long state) => new Dice(0, 0, 0) { state = unchecked((ulong)state) };

    // SplitMix64. System.Random does not promise the same numbers in every version of .NET.
    private ulong Next()
    {
        unchecked
        {
            state += 0x9E3779B97F4A7C15UL;
            ulong z = state;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }

    // From 0 up to 1, never 1 itself
    public float Value() => (Next() >> 40) / (float)(1 << 24);

    // Never the last one
    public int Range(int from, int to) => to <= from ? from : from + (int)(Next() % (ulong)(to - from));

    public T Pick<T>(IReadOnlyList<T> from) => from[Range(0, from.Count)];

    public void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
