using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class WeaponTierTests
{
    private const int Blaster = 0, Shotblaster = 1, Sniper = 2, WEAPONS = 5;

    private static WeaponLoadout Create() => new WeaponLoadout(new[] { new AmmoLimits(0, 0, 0), new AmmoLimits(8, 30, 10), new AmmoLimits(10, 20, 6) });

    [Test]
    public void UncommonIsLikeInTheStory()
    {
        foreach (int damage in new[] { 12, 20, 25, 150 }) Assert.That(WeaponTiers.DamageOf(damage, WeaponTier.Uncommon), Is.EqualTo(damage));
        Assert.That(WeaponTiers.AmmoOf(WeaponTier.Uncommon), Is.EqualTo(1f));
        for (WeaponTier tier = WeaponTier.Common; tier < WeaponTier.Legendary; tier++)
        {
            Assert.That(WeaponTiers.DamageOf(12, tier), Is.LessThan(WeaponTiers.DamageOf(12, WeaponTiers.Better(tier))));
            Assert.That(WeaponTiers.AmmoOf(tier), Is.LessThan(WeaponTiers.AmmoOf(WeaponTiers.Better(tier))));
        }
        Assert.That(WeaponTiers.Better(WeaponTier.Epic, 5), Is.EqualTo(WeaponTier.Legendary));
    }

    [Test]
    public void AThirdOneReplacesTheWorseOneOnlyIfItIsBetter()
    {
        WeaponLoadout loadout = Create();
        Assert.That(loadout.Take(Shotblaster, WeaponTier.Common, out WeaponTier? leftOver), Is.EqualTo(Hand.Right));
        Assert.That(leftOver, Is.Null);
        Assert.That(loadout.Take(Shotblaster, WeaponTier.Rare, out leftOver), Is.EqualTo(Hand.Left));
        Assert.That(loadout.MaxAmmo(Shotblaster), Is.EqualTo(60), "27 and 33");

        Assert.That(loadout.CanUse(Shotblaster, WeaponTier.Common), Is.False);
        Assert.That(loadout.Take(Shotblaster, WeaponTier.Common, out leftOver), Is.Null);
        Assert.That(leftOver, Is.EqualTo(WeaponTier.Common));
        Assert.That(loadout.Take(Shotblaster, WeaponTier.Epic, out leftOver), Is.Null);
        Assert.That(leftOver, Is.EqualTo(WeaponTier.Common), "the old one goes");
        Assert.That(loadout.TierFor(Hand.Right, Shotblaster), Is.EqualTo(WeaponTier.Epic));
        Assert.That(loadout.TierFor(Hand.Left, Shotblaster), Is.EqualTo(WeaponTier.Rare));
        Assert.That(loadout.Ammo(Shotblaster), Is.EqualTo(32), "the ammo of all four");
    }

    [Test]
    public void OneAloneIsAlwaysTheBetterOne()
    {
        WeaponLoadout loadout = Create();
        loadout.Take(Shotblaster, WeaponTier.Rare, out _);
        loadout.Take(Shotblaster, WeaponTier.Common, out _);
        loadout.Equip(Hand.Right, Blaster);
        Assert.That(loadout.TierFor(Hand.Left, Shotblaster), Is.EqualTo(WeaponTier.Rare));
    }

    [Test]
    public void TwoOfTheSameTierBecomeOneOfTheNext()
    {
        WeaponLoadout loadout = Create();
        loadout.Take(Shotblaster, WeaponTier.Common, out _);
        Assert.That(loadout.Merge(Shotblaster), Is.False);
        loadout.Take(Shotblaster, WeaponTier.Common, out _);
        for (int i = 0; i < 9; i++) loadout.TakeAmmoBox();
        Assert.That(loadout.Merge(Shotblaster), Is.True);
        Assert.That(loadout.BestOf(Shotblaster), Is.EqualTo(WeaponTier.Uncommon));
        Assert.That(loadout.Equipped(Hand.Right), Is.EqualTo(Shotblaster));
        Assert.That(loadout.Equipped(Hand.Left), Is.EqualTo(Blaster), "there is only one left");
        Assert.That(loadout.Ammo(Shotblaster), Is.EqualTo(30), "not more than one can hold");
        Assert.That(loadout.CanTake(Shotblaster), Is.True);

        Assert.That(loadout.Merge(Blaster), Is.False);
        // From another machine
        Assert.That(loadout.CanMerge(-1), Is.False);
        Assert.That(loadout.CanMerge(99), Is.False);
    }

    [Test]
    public void DifferentOnesAndLegendaryOnesCannotBeMerged()
    {
        WeaponStock stock = new WeaponStock(3);
        stock.Take(Sniper, WeaponTier.Rare);
        stock.Take(Sniper, WeaponTier.Epic);
        Assert.That(stock.CanMerge(Sniper), Is.False);
        stock.Take(Sniper, WeaponTier.Legendary);
        stock.Take(Sniper, WeaponTier.Legendary);
        Assert.That(stock.CanMerge(Sniper), Is.False);
        Assert.That(stock.HasLegendary(Sniper), Is.True);
        Assert.That(stock.CanUse(Sniper, WeaponTier.Legendary), Is.False);
    }

    [Test]
    public void TheBlasterGetsBetterInBothHands()
    {
        WeaponLoadout loadout = Create();
        int times = 0;
        for (; loadout.CanImproveFirst; times++) loadout.ImproveFirst();
        Assert.That(times, Is.EqualTo(3));
        Assert.That(loadout.TierFor(Hand.Left, Blaster), Is.EqualTo(WeaponTier.Legendary));
        Assert.That(loadout.TierFor(Hand.Right, Blaster), Is.EqualTo(WeaponTier.Legendary));
    }

    [Test]
    public void EndlessStartsWithCommonBlasters()
    {
        Assert.That(new EndlessArsenal(WEAPONS).Stock.Of(Blaster), Is.EqualTo(new[] { WeaponTier.Common, WeaponTier.Common }));
        WeaponLoadout loadout = new WeaponLoadout(new[] { new AmmoLimits(0, 0, 0) }, EndlessArsenal.FirstTier);
        Assert.That(loadout.TierFor(Hand.Left, Blaster), Is.EqualTo(WeaponTier.Common));
        Assert.That(loadout.Copy().TierFor(Hand.Right, Blaster), Is.EqualTo(WeaponTier.Common));
        for (WeaponTier tier = WeaponTier.Uncommon; tier <= WeaponTier.Legendary; tier++)
            Assert.That(ScrapRules.Of(new ScrapRules().blasterPrices, tier), Is.GreaterThan(0));
    }

    [Test]
    public void ACopyDoesNotChangeWithTheOriginal()
    {
        WeaponLoadout loadout = Create(), copy = loadout.Copy();
        loadout.ImproveFirst();
        loadout.Take(Sniper, WeaponTier.Epic, out _);
        Assert.That(copy.BestOf(Blaster), Is.EqualTo(WeaponTier.Uncommon));
        Assert.That(copy.CanTake(Sniper), Is.True);
        Assert.That(copy.Owned, Has.Count.EqualTo(1));
    }

    [Test]
    public void ChestsGetBetterAndBadLuckEnds()
    {
        float[] stars = new float[5];
        for (int sector = 0; sector < stars.Length; sector++)
        {
            int legendary = 0;
            for (int run = 0; run < 200; run++)
            {
                EndlessArsenal arsenal = new EndlessArsenal(WEAPONS);
                int bad = 0;
                for (int chest = 0; chest < 20; chest++)
                {
                    (int weapon, WeaponTier tier) = arsenal.OpenChest(sector, 0, new Dice(run, sector, chest));
                    Assert.That(weapon, Is.InRange(1, WEAPONS - 1));
                    arsenal.Stock.Take(weapon, tier);
                    bad = tier < WeaponTier.Rare ? bad + 1 : 0;
                    Assert.That(bad, Is.LessThanOrEqualTo(WeaponLoot.MostBadChests));
                    stars[sector] += WeaponTiers.StarsOf(tier) / 4000f;
                    if (tier == WeaponTier.Legendary) legendary++;
                }
            }
            if (sector == 0) Assert.That(legendary, Is.Zero, "those are for later");
            else Assert.That(stars[sector], Is.GreaterThan(stars[sector - 1]));
        }
    }

    [Test]
    public void HiddenChestsAreOneTierBetter()
    {
        for (int i = 0; i < 100; i++)
        {
            WeaponTier usual = new EndlessArsenal(WEAPONS).OpenChest(1, 0, new Dice(i, 1, 1)).tier;
            Assert.That(new EndlessArsenal(WEAPONS).OpenChest(1, 1, new Dice(i, 1, 1)).tier, Is.EqualTo(WeaponTiers.Better(usual)));
        }
    }

    [Test]
    public void ShopsSellTheSameToEverybody()
    {
        List<(int, WeaponTier)> sales = Enumerable.Range(0, 40).Select(i => WeaponLoot.ForSale(i / 5, WEAPONS, new Dice(3, i, 5))).ToList();
        Assert.That(sales, Is.EqualTo(Enumerable.Range(0, 40).Select(i => WeaponLoot.ForSale(i / 5, WEAPONS, new Dice(3, i, 5)))));
        Assert.That(sales.All(s => s.Item1 > 0 && s.Item1 < WEAPONS));
        Assert.That(sales.Distinct().Count(), Is.GreaterThan(8));
    }

    [Test]
    public void ScrapFromWeaponsCanBeSpent()
    {
        ScrapRules rules = new ScrapRules();
        EndlessPurse purse = new EndlessPurse(rules);
        purse.Add(60);
        purse.Add(-1000);
        Assert.That(purse.Left(50), Is.EqualTo(110));
        Assert.That(purse.Pay(ScrapRules.Of(rules.weaponPrices, WeaponTier.Uncommon), 50), Is.False);
        Assert.That(purse.Pay(ScrapRules.Of(rules.weaponPrices, WeaponTier.Common), 50), Is.True);
        Assert.That(purse.Pay(-10, 50), Is.False);
        Assert.That(purse.Left(50), Is.EqualTo(10));
        for (WeaponTier tier = WeaponTier.Common; tier <= WeaponTier.Legendary; tier++)
            Assert.That(ScrapRules.Of(rules.weaponWorth, tier), Is.LessThan(ScrapRules.Of(rules.weaponPrices, tier)), "or buying and scrapping would be a mine");
    }

    [Test]
    public void KillsCoolAWeaponButNotAnOverheatedOneAtOnce()
    {
        WeaponHeat heat = new WeaponHeat();
        heat.Add(0.5f);
        heat.Lose(0.2f);
        Assert.That(heat.Heat, Is.EqualTo(0.3f).Within(0.001f));
        heat.Add(1f);
        heat.Lose(2f);
        Assert.That(heat.IsOverheated, Is.True);
        Assert.That(heat.Cool(1f, 0.5f), Is.True);
    }
}
