using System;
using System.Collections.Generic;

// Everything players earn in a run: XP, weapons, ammo and upgrades. It outlives the levels, every scene reads it again.
// The main menu resets it, so each run starts from nothing. Each machine keeps its own, except for max health:
// in coop the server keeps that for everybody, clients never tell it how much they have.
public static class RunProgress
{
    public static int Level { get; private set; }
    public static int Xp { get; private set; }
    // In Endless about one level for each area, for as long as somebody lasts
    public static int XpNeeded => IsEndless ? 300 + 75 * (Level - 1) : (int)(100 * (float)Math.Pow(1.9f, Level - 1));
    // Set by the scene, on every machine
    public static bool IsEndless { get; set; }

    // The upgrades, as factors of what the player prefab starts with
    public static float FireInterval { get; private set; }
    public static float MoveSpeed { get; private set; }
    public static float SlowMo { get; private set; }
    // Only for weapons that overheat
    public static float HeatPerShot { get; private set; }
    public static float Cooling { get; private set; }

    private static readonly Dictionary<ulong, int> maxHealth = new Dictionary<ulong, int>();
    private static WeaponLoadout loadout;

    // What the players had when they came into the level they are in, for starting it again
    private static Checkpoint checkpoint;

    private class Checkpoint
    {
        public string levelName;
        public int level, xp;
        public float fireInterval, moveSpeed, slowMo, heatPerShot, cooling;
        public Dictionary<ulong, int> maxHealth;
        public WeaponLoadout loadout;
    }

    static RunProgress()
    {
        Reset();
    }

    public static void Reset()
    {
        IsEndless = false;
        Level = 1;
        Xp = 0;
        FireInterval = MoveSpeed = SlowMo = HeatPerShot = Cooling = 1f;
        maxHealth.Clear();
        loadout = null;
        checkpoint = null;
    }

    // Call before anything in the level reads this. Coming into the same level again puts everything back to how it was
    // the first time, so nobody gets stronger by failing. Every machine does it for itself. True if it is a new try.
    public static bool EnterLevel(string levelName)
    {
        if (checkpoint == null || checkpoint.levelName != levelName)
        {
            checkpoint = new Checkpoint
            {
                levelName = levelName, level = Level, xp = Xp,
                fireInterval = FireInterval, moveSpeed = MoveSpeed, slowMo = SlowMo,
                heatPerShot = HeatPerShot, cooling = Cooling,
                maxHealth = new Dictionary<ulong, int>(maxHealth), loadout = loadout?.Copy()
            };
            return false;
        }

        Level = checkpoint.level;
        Xp = checkpoint.xp;
        FireInterval = checkpoint.fireInterval;
        MoveSpeed = checkpoint.moveSpeed;
        SlowMo = checkpoint.slowMo;
        HeatPerShot = checkpoint.heatPerShot;
        Cooling = checkpoint.cooling;
        maxHealth.Clear();
        foreach (KeyValuePair<ulong, int> player in checkpoint.maxHealth) maxHealth[player.Key] = player.Value;
        loadout = checkpoint.loadout?.Copy();
        return true;
    }

    // Who starts later has the points of the areas that were left out, one for each
    public static void StartLater(int areas)
    {
        if (Level <= areas) SetXP(areas + 1, 0);
    }

    public static void Save(EndlessSave into, int health)
    {
        into.level = Level;
        into.xp = Xp;
        into.maxHealth = health;
    }

    // Of a run that goes on, after EnterLevel. Starting again after that begins a new one.
    public static void Load(EndlessSave from)
    {
        SetXP(from.level, from.xp);
        maxHealth[0] = from.maxHealth;
        for (int i = 0; i < from.TimesBought(UpgradeKind.FireRate); i++) ImproveFireRate();
        for (int i = 0; i < from.TimesBought(UpgradeKind.MoveSpeed); i++) ImproveMoveSpeed();
        for (int i = 0; i < from.TimesBought(UpgradeKind.SlowMo); i++) ImproveSlowMo();
        for (int i = 0; i < from.TimesBought(UpgradeKind.HeatCapacity); i++) ImproveHeatCapacity();
        for (int i = 0; i < from.TimesBought(UpgradeKind.Cooling); i++) ImproveCooling();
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
    // A quarter more shots until it overheats
    public static void ImproveHeatCapacity() => HeatPerShot *= 0.8f;
    public static void ImproveCooling() => Cooling *= 1.25f;

    // Solo there is only player 0
    public static int MaxHealthOf(ulong player, int atStart)
    {
        return maxHealth.TryGetValue(player, out int health) ? health : atStart;
    }

    public static void SetMaxHealth(ulong player, int health) => maxHealth[player] = health;

    // The weapons of the player on this machine. The first level brings the empty ones to start with.
    public static WeaponLoadout Loadout(WeaponLoadout atStart) => loadout ??= atStart;
}
