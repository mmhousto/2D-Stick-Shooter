using System;
using System.Linq;

// A run of somebody who plays alone, stopped in a safe room. Fields that are public, so it can be written to a file.
// Everything that can be made again from the number of the run is not in here. Each class writes its own part.
[Serializable]
public class EndlessSave
{
    public const int Newest = 1;
    // Far more than anybody gets to. The rooms before are planned again, so a wrong number would take forever.
    private const int MostAreas = 1000;

    public int version = Newest;

    // Which run it is, and where
    public int seed, area, start, day, firstLook;
    public bool isTest;
    public int scrap, relics, challenge, challengeState;
    public int choices;
    // One bit for each choice
    public long ways;
    public int firstTwist = -1, secondTwist = -1;
    // Behind the doors the player chose
    public int[] twistAreas = new int[0], twists = new int[0];
    // Of this safe room
    public int[] openedChests = new int[0];

    public int spent, extra, changes, changedIn;
    // How often each one was bought, and what the shop has now
    public int[] upgrades = new int[0], offers = new int[0];
    public long offerDice;

    // Two for each weapon, -1 for none
    public int[] tiers = new int[0];
    public int[] ammo = new int[0];
    public int leftHand, rightHand, badChests, boughtIn = -1;

    public int level = 1, xp, maxHealth = 100, health = 100, armor;

    public int kills, deaths, trapKills;
    public float seconds;
    public int sectorFrom;
    public float sectorSeconds;

    // A file can be broken, or changed by somebody. False if there is no run in it, and what is only a bit off is put right.
    public bool Repair()
    {
        if (version != Newest || seed == 0 || area < 1 || area > MostAreas) return false;
        if (start < 0 || start >= area || start % AreaPlanner.AreasInSector != 0) return false;

        twistAreas = twistAreas ?? new int[0];
        twists = twists ?? new int[0];
        openedChests = openedChests ?? new int[0];
        upgrades = upgrades ?? new int[0];
        offers = offers ?? new int[0];
        tiers = tiers ?? new int[0];
        ammo = ammo ?? new int[0];

        day = Math.Max(0, day);
        firstLook = Math.Max(0, firstLook);
        scrap = NotBelow(0, scrap);
        relics = NotBelow(0, relics);
        spent = NotBelow(0, spent);
        extra = NotBelow(0, extra);
        level = NotBelow(1, level);
        xp = NotBelow(0, xp);
        maxHealth = NotBelow(1, maxHealth);
        health = Math.Min(maxHealth, NotBelow(1, health));
        armor = NotBelow(0, armor);
        kills = NotBelow(0, kills);
        deaths = NotBelow(0, deaths);
        trapKills = NotBelow(0, trapKills);
        if (!(seconds >= 0f) || float.IsInfinity(seconds)) seconds = 0f;
        if (!(sectorSeconds >= 0f) || float.IsInfinity(sectorSeconds)) sectorFrom = 0;
        return true;
    }

    // Leaves room to go on counting
    private static int NotBelow(int least, int number) => Math.Max(least, Math.Min(int.MaxValue / 4, number));

    // 0 for what is not in the file, it can be from before there was so much
    public static int At(int[] list, int place) => place >= 0 && place < list.Length ? list[place] : 0;

    public int TimesBought(UpgradeKind kind) => Math.Max(0, Math.Min(EndlessUpgrades.LimitOf(kind), At(upgrades, (int)kind)));

    public static UpgradeKind[] Kinds => Enum.GetValues(typeof(UpgradeKind)).Cast<UpgradeKind>().ToArray();
}
