using System;
using System.Collections.Generic;
using System.Linq;

public enum UpgradeKind { FireRate, MoveSpeed, MaxHealth, SlowMo, HeatCapacity, Cooling, AmmoReserve }

// The upgrades of one player in Endless. Each level up is worth a point, and each upgrade costs one.
// In coop the server keeps one of these for everybody, and only what it agrees to counts.
public class EndlessUpgrades
{
    // Zombies get tougher without a limit and upgrades stop, or a run would never end
    private static readonly Dictionary<UpgradeKind, int> LIMITS = new Dictionary<UpgradeKind, int>
    {
        { UpgradeKind.FireRate, 6 },
        { UpgradeKind.MoveSpeed, 4 },
        { UpgradeKind.MaxHealth, 15 },
        { UpgradeKind.SlowMo, 8 },
        { UpgradeKind.HeatCapacity, 5 },
        { UpgradeKind.Cooling, 5 },
        { UpgradeKind.AmmoReserve, 6 }
    };

    private readonly Dictionary<UpgradeKind, int> bought = new Dictionary<UpgradeKind, int>();

    public void Save(EndlessSave into) => into.upgrades = EndlessSave.Kinds.Select(Bought).ToArray();

    public void Load(EndlessSave from)
    {
        foreach (UpgradeKind kind in EndlessSave.Kinds) bought[kind] = from.TimesBought(kind);
    }

    public int Spent => bought.Values.Sum();
    public int PointsAt(int level) => Math.Max(0, level - 1 - Spent);
    public int Bought(UpgradeKind kind) => bought.TryGetValue(kind, out int times) ? times : 0;
    public static int LimitOf(UpgradeKind kind) => LIMITS.TryGetValue(kind, out int limit) ? limit : 0;

    // The kind can come from another machine, so it does not have to exist
    public bool IsLeft(UpgradeKind kind) => Bought(kind) < LimitOf(kind);

    // False when it cannot be bought
    public bool Buy(UpgradeKind kind, int level)
    {
        if (PointsAt(level) == 0 || !IsLeft(kind)) return false;
        bought[kind] = Bought(kind) + 1;
        return true;
    }

    // Something else than what is offered now. What was there only comes back when there is not enough else.
    public void Replace(List<UpgradeKind> offered, int count, bool usesAmmo, Dice dice)
    {
        List<UpgradeKind> before = offered.ToList();
        Refill(offered, LIMITS.Count, usesAmmo, dice);
        offered.RemoveAll(before.Contains);
        if (offered.Count > count) offered.RemoveRange(count, offered.Count - count);
        Refill(offered, count, usesAmmo, dice);
    }

    // Whether Replace would bring anything new
    public bool HasOthers(IReadOnlyList<UpgradeKind> offered, bool usesAmmo) => Others(offered, usesAmmo).Any();

    private IEnumerable<UpgradeKind> Others(IReadOnlyList<UpgradeKind> offered, bool usesAmmo)
    {
        return LIMITS.Keys.Where(kind => IsLeft(kind) && !offered.Contains(kind) && (usesAmmo || kind != UpgradeKind.AmmoReserve));
    }

    // Fills up what is offered with other ones, up to a number. What is there and still left stays.
    public void Refill(List<UpgradeKind> offered, int count, bool usesAmmo, Dice dice)
    {
        offered.RemoveAll(kind => !IsLeft(kind));
        List<UpgradeKind> others = Others(offered, usesAmmo).ToList();
        dice.Shuffle(others);
        offered.AddRange(others.Take(Math.Max(0, count - offered.Count)));
    }
}
