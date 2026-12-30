using System;
using System.Collections.Generic;
using System.Linq;

public enum Hand { Left, Right }

// How much ammo a weapon has. Max 0 means it never runs out.
public readonly struct AmmoLimits
{
    // What a weapon has in it when it is found, what one weapon can hold, and what an ammo box adds
    public readonly int Found, Max, Box;

    public AmmoLimits(int found, int max, int box)
    {
        Found = found;
        Max = max;
        Box = box;
    }
}

// The weapons and ammo one player carries, as numbers in the list of all weapons. Every weapon is one thing: it can be
// in either hand, but only in both once the player owns two. Weapon 0 is the exception, players start with two.
public class WeaponLoadout
{
    private const float ReservePerUpgrade = 1.2f;

    private readonly IReadOnlyList<AmmoLimits> limits;
    private readonly WeaponStock stock;
    private readonly int[] ammo;
    private readonly int[] equipped = new int[2];
    private readonly List<int> owned = new List<int> { 0 };
    // How much more than usual every weapon can hold, from upgrades
    private float reserve = 1f;

    // First: how good the two are that players start with
    public WeaponLoadout(IReadOnlyList<AmmoLimits> limits, WeaponTier first = WeaponTier.Uncommon) : this(limits, new WeaponStock(limits.Count, first))
    {
    }

    private WeaponLoadout(IReadOnlyList<AmmoLimits> limits, WeaponStock stock)
    {
        this.limits = limits;
        this.stock = stock;
        ammo = new int[limits.Count];
    }

    public WeaponLoadout Copy()
    {
        WeaponLoadout copy = new WeaponLoadout(limits, stock.Copy());
        ammo.CopyTo(copy.ammo, 0);
        equipped.CopyTo(copy.equipped, 0);
        copy.reserve = reserve;
        copy.owned.Clear();
        copy.owned.AddRange(owned);
        return copy;
    }

    public void Save(EndlessSave into)
    {
        stock.Save(into);
        into.ammo = ammo.ToArray();
        into.leftHand = equipped[(int)Hand.Left];
        into.rightHand = equipped[(int)Hand.Right];
    }

    public void Load(EndlessSave from)
    {
        stock.Load(from);
        owned.Clear();
        owned.AddRange(Enumerable.Range(0, limits.Count).Where(weapon => stock.Count(weapon) > 0));
        reserve = (float)Math.Pow(ReservePerUpgrade, from.TimesBought(UpgradeKind.AmmoReserve));
        for (int i = 0; i < ammo.Length; i++) ammo[i] = Math.Max(0, Math.Min(EndlessSave.At(from.ammo, i), MaxAmmo(i)));
        equipped[0] = equipped[1] = 0;
        if (owned.Contains(from.leftHand)) Equip(Hand.Left, from.leftHand);
        if (owned.Contains(from.rightHand)) Equip(Hand.Right, from.rightHand);
    }

    // In the order of the list of all weapons, so the wheel does not depend on what was found first
    public IReadOnlyList<int> Owned => owned;
    public int Equipped(Hand hand) => equipped[(int)hand];
    public bool CanTake(int weapon) => stock.Count(weapon) < WeaponStock.MostOfAKind;

    // Only different in Endless
    public bool CanUse(int weapon, WeaponTier tier) => stock.CanUse(weapon, tier);
    public bool CanMerge(int weapon) => stock.CanMerge(weapon);
    public WeaponTier BestOf(int weapon) => stock.Of(weapon)[0];
    public bool CanImproveFirst => stock.CanImproveFirst;
    public void ImproveFirst() => stock.ImproveFirst();

    // Nobody has to choose: one hand always gets the better one, and with two of a kind that is the right hand
    public WeaponTier TierFor(Hand hand, int weapon)
    {
        IReadOnlyList<WeaponTier> own = stock.Of(weapon);
        bool isInOtherHand = equipped[1 - (int)hand] == weapon;
        return own[isInOtherHand && hand == Hand.Left ? own.Count - 1 : 0];
    }

    // Two of a kind share their ammo, and can hold twice as much
    public int Ammo(int weapon) => ammo[weapon];
    public int MaxAmmo(int weapon) => (int)Math.Round(limits[weapon].Max * stock.Of(weapon).Sum(WeaponTiers.AmmoOf) * reserve);
    public bool IsUnlimited(int weapon) => limits[weapon].Max == 0;
    public bool HasAmmo(int weapon) => IsUnlimited(weapon) || ammo[weapon] > 0;

    // Goes in the right hand, or in the left when the right one already holds the same
    public Hand? Take(int weapon) => CanTake(weapon) ? Take(weapon, WeaponTier.Uncommon, out _) : null;

    // Null when the player had two already. Then one of the three is left over, its ammo stays.
    public Hand? Take(int weapon, WeaponTier tier, out WeaponTier? leftOver)
    {
        bool isFirst = stock.Count(weapon) == 0;
        leftOver = stock.Take(weapon, tier);
        if (isFirst)
        {
            owned.Add(weapon);
            owned.Sort();
        }
        AddAmmo(weapon, limits[weapon].Found);
        if (leftOver != null) return null;

        Hand hand = Equipped(Hand.Right) == weapon ? Hand.Left : Hand.Right;
        equipped[(int)hand] = weapon;
        return hand;
    }

    // Two of the same tier become one of the next. The left hand has to let go of the second one.
    public bool Merge(int weapon)
    {
        if (!CanMerge(weapon)) return false;
        stock.Merge(weapon);
        AddAmmo(weapon, 0);
        if (Equipped(Hand.Left) == weapon && Equipped(Hand.Right) == weapon) equipped[(int)Hand.Left] = 0;
        return true;
    }

    // False while the only one is in the other hand
    public bool IsFree(Hand hand, int weapon)
    {
        int inOtherHand = equipped[1 - (int)hand] == weapon ? 1 : 0;
        return stock.Count(weapon) > inOtherHand;
    }

    // False when nothing changed
    public bool Equip(Hand hand, int weapon)
    {
        if (Equipped(hand) == weapon || !IsFree(hand, weapon)) return false;
        equipped[(int)hand] = weapon;
        return true;
    }

    // Skips what the other hand holds, and what is empty
    public bool EquipNext(Hand hand)
    {
        int current = owned.IndexOf(Equipped(hand));
        for (int i = 1; i < owned.Count; i++)
        {
            int next = owned[(current + i) % owned.Count];
            if (HasAmmo(next) && Equip(hand, next)) return true;
        }
        return false;
    }

    // False when it is empty
    public bool Spend(int weapon)
    {
        if (IsUnlimited(weapon)) return true;
        if (ammo[weapon] == 0) return false;
        ammo[weapon]--;
        return true;
    }

    // Not above what it can hold
    public void GiveBack(int weapon, int shots) => AddAmmo(weapon, shots);

    public bool NeedsAmmo()
    {
        foreach (int weapon in owned)
            if (ammo[weapon] < MaxAmmo(weapon)) return true;
        return false;
    }

    // One box has something for every weapon
    public void TakeAmmoBox()
    {
        foreach (int weapon in owned) AddAmmo(weapon, limits[weapon].Box);
    }

    // False with only weapons that never run out
    public bool UsesAmmo() => owned.Exists(weapon => !IsUnlimited(weapon));

    // Comes with the ammo for the new room, also for weapons found later it holds more
    public void ImproveReserve()
    {
        int[] before = new int[limits.Count];
        foreach (int weapon in owned) before[weapon] = MaxAmmo(weapon);
        reserve *= ReservePerUpgrade;
        foreach (int weapon in owned) AddAmmo(weapon, MaxAmmo(weapon) - before[weapon]);
    }

    private void AddAmmo(int weapon, int amount)
    {
        ammo[weapon] = Math.Min(ammo[weapon] + amount, MaxAmmo(weapon));
    }

    // Which part of a wheel a direction points at. Part 0 is centered at the top, the others follow clockwise.
    public static int WheelPart(float x, float y, int parts)
    {
        double turn = Math.Atan2(x, y) / (2 * Math.PI);
        return ((int)Math.Round(turn * parts, MidpointRounding.AwayFromZero) + parts) % parts;
    }
}
