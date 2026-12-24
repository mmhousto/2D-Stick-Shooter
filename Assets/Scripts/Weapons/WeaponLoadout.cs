using System;
using System.Collections.Generic;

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
    private const int MaxCopies = 2;

    private readonly IReadOnlyList<AmmoLimits> limits;
    private readonly int[] copies;
    private readonly int[] ammo;
    private readonly int[] equipped = new int[2];
    private readonly List<int> owned = new List<int> { 0 };

    public WeaponLoadout(IReadOnlyList<AmmoLimits> limits)
    {
        this.limits = limits;
        copies = new int[limits.Count];
        ammo = new int[limits.Count];
        copies[0] = MaxCopies;
    }

    public WeaponLoadout Copy()
    {
        WeaponLoadout copy = new WeaponLoadout(limits);
        copies.CopyTo(copy.copies, 0);
        ammo.CopyTo(copy.ammo, 0);
        equipped.CopyTo(copy.equipped, 0);
        copy.owned.Clear();
        copy.owned.AddRange(owned);
        return copy;
    }

    // In the order of the list of all weapons, so the wheel does not depend on what was found first
    public IReadOnlyList<int> Owned => owned;
    public int Equipped(Hand hand) => equipped[(int)hand];
    public bool CanTake(int weapon) => copies[weapon] < MaxCopies;

    // Two of a kind share their ammo, and can hold twice as much
    public int Ammo(int weapon) => ammo[weapon];
    public int MaxAmmo(int weapon) => limits[weapon].Max * copies[weapon];
    public bool IsUnlimited(int weapon) => limits[weapon].Max == 0;
    public bool HasAmmo(int weapon) => IsUnlimited(weapon) || ammo[weapon] > 0;

    // Goes in the right hand, or in the left when the right one already holds the same
    public Hand? Take(int weapon)
    {
        if (!CanTake(weapon)) return null;

        if (copies[weapon]++ == 0)
        {
            owned.Add(weapon);
            owned.Sort();
        }
        AddAmmo(weapon, limits[weapon].Found);

        Hand hand = Equipped(Hand.Right) == weapon ? Hand.Left : Hand.Right;
        equipped[(int)hand] = weapon;
        return hand;
    }

    // False while the only one is in the other hand
    public bool IsFree(Hand hand, int weapon)
    {
        int inOtherHand = equipped[1 - (int)hand] == weapon ? 1 : 0;
        return copies[weapon] > inOtherHand;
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
