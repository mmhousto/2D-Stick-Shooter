using System;

// How good a weapon is. In the story all are uncommon, only Endless has the others.
public enum WeaponTier { Common, Uncommon, Rare, Epic, Legendary }

// What only a legendary weapon can do. Each weapon has one of them, see Weapon.special.
public enum WeaponSpecial : byte
{
    None,
    // Each kill takes away some of its heat
    CoolsWithKills,
    // What it hits goes on burning, instead of being pushed back
    Burns,
    // Every tenth shot hits three in a row
    Pierces,
    // The last shot of ten explodes, without hurting players
    Explodes,
    // A kill gives the shot back
    GivesShotsBack
}

public static class WeaponTiers
{
    // Damage only, not how fast it fires: that is an upgrade already
    private static readonly float[] DAMAGE = { 0.85f, 1f, 1.15f, 1.35f, 1.6f };
    private static readonly float[] AMMO = { 0.9f, 1f, 1.1f, 1.2f, 1.3f };

    public static int DamageOf(int damage, WeaponTier tier) => (int)Math.Round(damage * DAMAGE[(int)tier], MidpointRounding.AwayFromZero);
    public static float AmmoOf(WeaponTier tier) => AMMO[(int)tier];
    public static int StarsOf(WeaponTier tier) => (int)tier + 1;

    // Not above the best one
    public static WeaponTier Better(WeaponTier tier, int by = 1) => (WeaponTier)Math.Min((int)WeaponTier.Legendary, (int)tier + by);

    // A tier can come from another machine
    public static bool Exists(int tier) => tier >= 0 && tier <= (int)WeaponTier.Legendary;
}
