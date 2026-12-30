using System.Collections.Generic;
using System.Linq;

// How many of each weapon one player has, and how good they are. At most two of a kind, one for each hand.
// Weapon 0 is the exception, players start with two. In Endless the server keeps one of these for everybody as well.
public class WeaponStock
{
    public const int MostOfAKind = 2;

    // The better one first
    private readonly List<WeaponTier>[] tiers;

    public WeaponStock(int weapons, WeaponTier first = WeaponTier.Uncommon)
    {
        tiers = Enumerable.Range(0, weapons).Select(i => new List<WeaponTier>()).ToArray();
        for (int i = 0; i < MostOfAKind; i++) tiers[0].Add(first);
    }

    public WeaponStock Copy()
    {
        WeaponStock copy = new WeaponStock(tiers.Length);
        for (int i = 0; i < tiers.Length; i++)
        {
            copy.tiers[i].Clear();
            copy.tiers[i].AddRange(tiers[i]);
        }
        return copy;
    }

    public void Save(EndlessSave into)
    {
        into.tiers = tiers.SelectMany(own => Enumerable.Range(0, MostOfAKind).Select(i => i < own.Count ? (int)own[i] : -1)).ToArray();
    }

    // The first weapon stays when it is missing, nobody can be without one
    public void Load(EndlessSave from)
    {
        for (int i = 0; i < tiers.Length; i++)
        {
            List<WeaponTier> own = from.tiers.Skip(i * MostOfAKind).Take(MostOfAKind).Where(WeaponTiers.Exists).Select(tier => (WeaponTier)tier).OrderByDescending(tier => tier).ToList();
            if (i == 0 && own.Count < MostOfAKind) continue;
            tiers[i].Clear();
            tiers[i].AddRange(own);
        }
    }

    public int Weapons => tiers.Length;
    public IReadOnlyList<WeaponTier> Of(int weapon) => tiers[weapon];
    public int Count(int weapon) => tiers[weapon].Count;
    public bool HasLegendary(int weapon) => tiers[weapon].Contains(WeaponTier.Legendary);

    // Whether another one is better than nothing
    public bool CanUse(int weapon, WeaponTier tier) => Count(weapon) < MostOfAKind || tier > tiers[weapon].Last();

    // A third one takes the place of the worse one, if it is better. Gives back what is left over then.
    public WeaponTier? Take(int weapon, WeaponTier tier)
    {
        List<WeaponTier> own = tiers[weapon];
        own.Add(tier);
        own.Sort((a, b) => b.CompareTo(a));
        if (own.Count <= MostOfAKind) return null;

        WeaponTier leftOver = own.Last();
        own.RemoveAt(own.Count - 1);
        return leftOver;
    }

    // Two of the same tier become one of the next. The number can come from another machine.
    public bool CanMerge(int weapon)
    {
        return weapon > 0 && weapon < tiers.Length && Count(weapon) == MostOfAKind
            && tiers[weapon][0] == tiers[weapon][1] && tiers[weapon][0] < WeaponTier.Legendary;
    }

    public void Merge(int weapon)
    {
        WeaponTier better = WeaponTiers.Better(tiers[weapon][0]);
        tiers[weapon].Clear();
        tiers[weapon].Add(better);
    }

    // The one that never runs out always gets better in both hands
    public bool CanImproveFirst => tiers[0][0] < WeaponTier.Legendary;

    public void ImproveFirst()
    {
        for (int i = 0; i < tiers[0].Count; i++) tiers[0][i] = WeaponTiers.Better(tiers[0][i]);
    }
}
