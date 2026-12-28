using System;

public enum Supply { Ammo, Health, Armor, NewOffers }

// Where scrap comes from in Endless, and what it buys
[Serializable]
public class ScrapRules
{
    // Everybody gets all of it, so with more players each zombie is worth less. See EndlessDirector.DropScrap.
    public float perXP = 0.15f;
    public float perCrate = 2f;
    public int forArea = 25;
    public int forAreaGrowth = 5;
    // Small amounts wait until they are worth a drop
    public int smallestDrop = 5;

    public int ammoPrice = 30;
    public int healthPrice = 40;
    public int armorPrice = 50;
    public int armorAmount = 50;
    // Again for each time in the same area
    public int newOffersPrice = 20;

    // Prices go up by this part of the first ones
    public float dearerPerSector = 0.2f;
    public int areasInSector = 5;

    public int ForArea(int area) => forArea + forAreaGrowth * area;

    // The first price, a number that ends in 0 or 5
    public int PriceOf(Supply supply, int area)
    {
        int sector = Math.Max(0, area - 1) / Math.Max(1, areasInSector);
        double price = BasePrice(supply) * (1 + dearerPerSector * sector);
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
    // How often the offers were changed, in this area
    private int changes;
    private int changedIn;

    public EndlessPurse(ScrapRules rules)
    {
        this.rules = rules;
    }

    public int Left(int earned) => Math.Max(0, earned - spent);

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
