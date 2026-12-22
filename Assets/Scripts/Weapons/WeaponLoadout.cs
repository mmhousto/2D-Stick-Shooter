using System;
using System.Collections.Generic;

public enum Hand { Left, Right }

// The weapons one player carries in each hand, as numbers in the list of all weapons. Weapon 0 is the one both hands start with.
public class WeaponLoadout
{
    private readonly List<int>[] owned = { new List<int> { 0 }, new List<int> { 0 } };
    private readonly int[] equipped = new int[2];

    public IReadOnlyList<int> Owned(Hand hand) => owned[(int)hand];
    public int Equipped(Hand hand) => equipped[(int)hand];

    // The first one of a kind goes in the right hand, the second in the left. Nobody needs a third.
    public Hand? HandFor(int weapon)
    {
        if (!owned[(int)Hand.Right].Contains(weapon)) return Hand.Right;
        if (!owned[(int)Hand.Left].Contains(weapon)) return Hand.Left;
        return null;
    }

    // Also puts it in that hand
    public Hand? Take(int weapon)
    {
        Hand? hand = HandFor(weapon);
        if (hand == null) return null;

        owned[(int)hand].Add(weapon);
        // The order of the list of all weapons, so the wheel does not depend on which one was found first
        owned[(int)hand].Sort();
        equipped[(int)hand] = weapon;
        return hand;
    }

    // False when nothing changed
    public bool Equip(Hand hand, int weapon)
    {
        if (equipped[(int)hand] == weapon || !owned[(int)hand].Contains(weapon)) return false;
        equipped[(int)hand] = weapon;
        return true;
    }

    public bool EquipNext(Hand hand)
    {
        List<int> weapons = owned[(int)hand];
        return Equip(hand, weapons[(weapons.IndexOf(equipped[(int)hand]) + 1) % weapons.Count]);
    }

    // Which part of a wheel a direction points at. Part 0 is centered at the top, the others follow clockwise.
    public static int WheelPart(float x, float y, int parts)
    {
        double turn = Math.Atan2(x, y) / (2 * Math.PI);
        return ((int)Math.Round(turn * parts, MidpointRounding.AwayFromZero) + parts) % parts;
    }
}
