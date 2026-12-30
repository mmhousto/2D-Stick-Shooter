using System.Collections.Generic;
using System.Linq;

// Which weapon somebody finds in Endless, and how good it is
public static class WeaponLoot
{
    // After this many chests without a rare one or better, the next has one
    public const int MostBadChests = 4;
    // One they do not have yet comes up this much more often
    private const int NewWeight = 3;

    // In percent, by sector. The last one goes on.
    private static readonly int[][] CHANCES =
    {
        new[] { 48, 38, 12, 2, 0 },
        new[] { 25, 44, 24, 6, 1 },
        new[] { 10, 36, 36, 14, 4 },
        new[] { 0, 25, 40, 27, 8 },
        new[] { 0, 12, 38, 35, 15 }
    };

    public static WeaponTier TierIn(int sector, Dice dice)
    {
        int[] chances = CHANCES[System.Math.Max(0, System.Math.Min(sector, CHANCES.Length - 1))];
        int roll = dice.Range(0, 100);
        for (int tier = 0; tier < chances.Length; tier++)
        {
            roll -= chances[tier];
            if (roll < 0) return (WeaponTier)tier;
        }
        return WeaponTier.Common;
    }

    // Never the first weapon, everybody has that one. Always throws the same number of dice.
    public static int WeaponFor(WeaponStock stock, Dice dice)
    {
        List<int> choice = Enumerable.Range(1, stock.Weapons - 1).SelectMany(w => Enumerable.Repeat(w, stock.Count(w) == 0 ? NewWeight : 1)).ToList();
        return dice.Pick(choice);
    }

    // The same for everybody
    public static (int weapon, WeaponTier tier) ForSale(int sector, int weapons, Dice dice) => (dice.Range(1, weapons), TierIn(sector, dice));
}

// What the server knows about the weapons of one player
public class EndlessArsenal
{
    public const WeaponTier FirstTier = WeaponTier.Common;

    public readonly WeaponStock Stock;
    private int badChests;
    // The last shop they bought the weapon of
    private int boughtIn = -1;

    public EndlessArsenal(int weapons)
    {
        Stock = new WeaponStock(weapons, FirstTier);
    }

    public void Save(EndlessSave into)
    {
        Stock.Save(into);
        into.badChests = badChests;
        into.boughtIn = boughtIn;
    }

    public void Load(EndlessSave from)
    {
        Stock.Load(from);
        badChests = from.badChests;
        boughtIn = from.boughtIn;
    }

    // Better: that many tiers more than usual
    public (int weapon, WeaponTier tier) OpenChest(int sector, int better, Dice dice)
    {
        int weapon = WeaponLoot.WeaponFor(Stock, dice);
        WeaponTier tier = WeaponTiers.Better(WeaponLoot.TierIn(sector, dice), better);
        if (tier < WeaponTier.Rare && badChests >= WeaponLoot.MostBadChests) tier = WeaponTier.Rare;
        badChests = tier < WeaponTier.Rare ? badChests + 1 : 0;
        return (weapon, tier);
    }

    // Each shop has only one for each player
    public bool HasBoughtIn(int shop) => boughtIn == shop;
    public void BoughtIn(int shop) => boughtIn = shop;
}
