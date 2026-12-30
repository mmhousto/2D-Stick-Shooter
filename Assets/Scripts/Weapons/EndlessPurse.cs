using System;

public enum Supply { Ammo, Health, Armor, NewOffers }

// What the shop has for the hands: the weapon of this safe room, the next tier of the Blaster, and one weapon made out of two
public enum Ware { Weapon, Blaster, Merge }

// Where scrap comes from in Endless, and what it buys
[Serializable]
public class ScrapRules
{
    // Everybody gets all of it, so with more players each zombie is worth less. See EndlessDirector.DropScrap.
    public float perXP = 0.15f;
    public float perCrate = 2f;
    public int forArea = 25;
    public int forAreaGrowth = 5;
    // For who starts later, for each area left out
    public int perSkippedArea = 200;
    // Small amounts wait until they are worth a drop
    public int smallestDrop = 5;

    public int ammoPrice = 30;
    public int healthPrice = 40;
    public int armorPrice = 50;
    public int armorAmount = 50;
    // Again for each time in the same area
    public int newOffersPrice = 20;

    // Each list goes from common to legendary
    public int[] weaponPrices = { 100, 160, 260, 400, 600 };
    // For the next tier of the first weapon. It starts as an uncommon one.
    public int[] blasterPrices = { 0, 90, 180, 320, 500 };
    // For what two of the tier below become
    public int[] mergePrices = { 0, 30, 60, 100, 150 };
    // What a weapon that is left over turns into
    public int[] weaponWorth = { 15, 25, 40, 60, 100 };

    // Prices go up by this part of the first ones
    public float dearerPerSector = 0.2f;
    public int areasInSector = 5;

    public int ForArea(int area) => forArea + forAreaGrowth * area;

    public int SectorOf(int area) => Math.Max(0, area - 1) / Math.Max(1, areasInSector);

    // Lists can be made shorter by mistake in the Inspector
    public static int Of(int[] byTier, WeaponTier tier) => byTier.Length == 0 ? 0 : Math.Max(0, byTier[Math.Min((int)tier, byTier.Length - 1)]);

    // The first price, a number that ends in 0 or 5
    public int PriceOf(Supply supply, int area)
    {
        double price = BasePrice(supply) * (1 + dearerPerSector * SectorOf(area));
        return Math.Max(5, (int)Math.Round(price / 5, MidpointRounding.AwayFromZero) * 5);
    }

    private int BasePrice(Supply supply)
    {
        switch (supply)
        {
            case Supply.Ammo: return ammoPrice;
            case Supply.Health: return healthPrice;
            case Supply.Armor: return armorPrice;
            default: return newOffersPrice;
        }
    }
}

// What one player did with the scrap. Everybody earns the same, so only what was spent is kept here.
// In coop the server has one of these for everybody, and only what it agrees to counts.
public class EndlessPurse
{
    private readonly ScrapRules rules;
    private int spent;
    // From weapons that were left over, only this player gets it
    private int extra;
    // How often the offers were changed, in this area
    private int changes;
    private int changedIn;

    public EndlessPurse(ScrapRules rules)
    {
        this.rules = rules;
    }

    public void Save(EndlessSave into)
    {
        into.spent = spent;
        into.extra = extra;
        into.changes = changes;
        into.changedIn = changedIn;
    }

    public void Load(EndlessSave from)
    {
        spent = from.spent;
        extra = from.extra;
        changes = Math.Max(0, Math.Min(1000, from.changes));
        changedIn = from.changedIn;
    }

    public int Left(int earned) => Math.Max(0, earned + extra - spent);
    public void Add(int scrap) => extra += Math.Max(0, scrap);

    public int PriceOf(Supply supply, int area)
    {
        int price = rules.PriceOf(supply, area);
        return supply == Supply.NewOffers && changedIn == area ? price * (changes + 1) : price;
    }

    // The supply can come from another machine, so it does not have to exist. False when it cannot be bought.
    public bool Buy(Supply supply, int earned, int area, out int price)
    {
        price = 0;
        if (!Enum.IsDefined(typeof(Supply), supply)) return false;
        price = PriceOf(supply, area);
        if (price > Left(earned)) return false;
        Pay(supply, price, area);
        return true;
    }

    // For what does not get more expensive. False when there is not enough.
    public bool Pay(int price, int earned)
    {
        if (price < 0 || price > Left(earned)) return false;
        spent += price;
        return true;
    }

    // What somebody else already agreed to
    public void Pay(Supply supply, int price, int area)
    {
        spent += price;
        if (supply != Supply.NewOffers) return;
        if (changedIn != area) changes = 0;
        changedIn = area;
        changes++;
    }
}
