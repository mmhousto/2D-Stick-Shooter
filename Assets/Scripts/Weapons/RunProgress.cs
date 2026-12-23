using System;
using System.Collections.Generic;

// Everything players earn in a run: XP, weapons, ammo and upgrades. It outlives the levels, every scene reads it again.
// The main menu resets it, so each run starts from nothing. Each machine keeps its own, except for max health:
// in coop the server keeps that for everybody, clients never tell it how much they have.
public static class RunProgress
{
    public static int Level { get; private set; }
    public static int Xp { get; private set; }
    public static int XpNeeded => (int)(100 * (float)Math.Pow(1.9f, Level - 1));

    // The upgrades, as factors of what the player prefab starts with
    public static float FireInterval { get; private set; }
    public static float MoveSpeed { get; private set; }
    public static float SlowMo { get; private set; }

    private static readonly Dictionary<ulong, int> maxHealth = new Dictionary<ulong, int>();
    private static WeaponLoadout loadout;

    static RunProgress()
    {
        Reset();
    }

    public static void Reset()
    {
        Level = 1;
        Xp = 0;
        FireInterval = MoveSpeed = SlowMo = 1f;
        maxHealth.Clear();
        loadout = null;
    }

    // Returns true on level up
    public static bool AddXP(int amount)
    {
        Xp += amount;
        if (Xp <= XpNeeded) return false;

        Level++;
        Xp = 0;
        return true;
    }

    // Coop clients take over what the server has
    public static void SetXP(int level, int xp)
    {
        Level = level;
        Xp = xp;
    }

    public static void ImproveFireRate() => FireInterval *= 0.9f;
    public static void ImproveMoveSpeed() => MoveSpeed *= 1.1f;
    public static void ImproveSlowMo() => SlowMo *= 1.1f;

    // Solo there is only player 0
    public static int MaxHealthOf(ulong player, int atStart)
    {
        return maxHealth.TryGetValue(player, out int health) ? health : atStart;
    }

    public static void SetMaxHealth(ulong player, int health) => maxHealth[player] = health;

    // The weapons of the player on this machine. The first level brings the empty ones to start with.
    public static WeaponLoadout Loadout(WeaponLoadout atStart) => loadout ??= atStart;
}
