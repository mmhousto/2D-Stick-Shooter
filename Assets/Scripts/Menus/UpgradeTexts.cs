using System.Collections.Generic;

// What the upgrades are called and what they do. The shop of Endless and the cards of the story say the same.
public static class UpgradeTexts
{
    private static readonly Dictionary<UpgradeKind, (string name, string effect)> TEXTS = new Dictionary<UpgradeKind, (string, string)>
    {
        { UpgradeKind.FireRate, ("FIRE RATE", "All weapons fire 10% sooner") },
        { UpgradeKind.MoveSpeed, ("MOVEMENT SPEED", "10% faster") },
        { UpgradeKind.MaxHealth, ("MAX HEALTH", "10% more, and heals you now") },
        { UpgradeKind.SlowMo, ("SLOW MOTION", "Lasts 10% longer") },
        { UpgradeKind.HeatCapacity, ("HEAT CAPACITY", "A quarter more shots until the Blaster overheats") },
        { UpgradeKind.Cooling, ("COOLING", "The Blaster cools down a quarter faster") },
        { UpgradeKind.AmmoReserve, ("AMMO RESERVE", "Carry more ammo for every weapon") }
    };

    public static string NameOf(UpgradeKind kind) => TEXTS[kind].name;
    public static string EffectOf(UpgradeKind kind) => TEXTS[kind].effect;
}
