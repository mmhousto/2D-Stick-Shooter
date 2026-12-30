using System;

// What a character wears: for each slot the number of a part. Fields that are public, so it can be written to a file.
[Serializable]
public class AvatarLook
{
    // Enough for 63 parts in each slot, and all of them fit into one number
    private const int BITS = 6;
    private static readonly int[] STANDARD = { 0, 1, 4, 0, 0, 0, 0, 0, 0, 0 };

    // In the order of AvatarSlot
    public int[] parts = (int[])STANDARD.Clone();

    public int this[AvatarSlot slot]
    {
        get => parts[(int)slot];
        set => parts[(int)slot] = value;
    }

    public AvatarLook Copy() => new AvatarLook { parts = (int[])parts.Clone() };

    public bool IsLike(AvatarLook other)
    {
        for (int i = 0; i < parts.Length; i++)
            if (parts[i] != other.parts[i]) return false;
        return true;
    }

    // It comes from a file or from another machine: whatever does not exist becomes the standard part
    public void Repair()
    {
        int[] known = (int[])STANDARD.Clone();
        for (int i = 0; parts != null && i < known.Length && i < parts.Length; i++)
            if (parts[i] >= 0 && parts[i] < AvatarParts.CountOf((AvatarSlot)i)) known[i] = parts[i];
        parts = known;
    }

    // Takes off what is not unlocked
    public void Keep(Func<string, bool> isDone)
    {
        foreach (AvatarSlot slot in AvatarParts.Slots)
        {
            string needs = AvatarParts.AchievementFor(slot, this[slot]);
            if (needs != null && !isDone(needs)) this[slot] = STANDARD[(int)slot];
        }
    }

    // For the network: only numbers of parts, never a picture or a text
    public ulong Pack()
    {
        ulong packed = 0;
        for (int i = 0; i < parts.Length; i++) packed |= (ulong)parts[i] << (i * BITS);
        return packed;
    }

    public static AvatarLook Unpack(ulong packed)
    {
        AvatarLook look = new AvatarLook();
        for (int i = 0; i < look.parts.Length; i++) look.parts[i] = (int)(packed >> (i * BITS)) & ((1 << BITS) - 1);
        look.Repair();
        return look;
    }
}
