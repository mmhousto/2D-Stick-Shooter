using NUnit.Framework;

public class WeaponLoadoutTests
{
    private const int Blaster = 0, Shotblaster = 1, Sniper = 2;

    private static WeaponLoadout Create() => new WeaponLoadout(new[]
    {
        new AmmoLimits(0, 0, 0),
        new AmmoLimits(16, 30, 10),
        new AmmoLimits(2, 4, 3)
    });

    [Test]
    public void OneWeaponIsNeverInBothHands()
    {
        WeaponLoadout loadout = Create();
        Assert.That(loadout.Take(Shotblaster), Is.EqualTo(Hand.Right));
        Assert.That(loadout.Equipped(Hand.Left), Is.EqualTo(Blaster));

        Assert.That(loadout.Equip(Hand.Left, Shotblaster), Is.False);
        Assert.That(loadout.EquipNext(Hand.Left), Is.False);

        Assert.That(loadout.Equip(Hand.Right, Blaster), Is.True);
        Assert.That(loadout.Equip(Hand.Left, Shotblaster), Is.True);
        Assert.That(loadout.IsFree(Hand.Right, Shotblaster), Is.False);
    }

    [TestCase(Hand.Right)]
    [TestCase(Hand.Left)]
    public void TheSecondOneGoesInTheOtherHand(Hand first)
    {
        WeaponLoadout loadout = Create();
        loadout.Take(Shotblaster);
        if (first == Hand.Left)
        {
            loadout.Equip(Hand.Right, Blaster);
            loadout.Equip(Hand.Left, Shotblaster);
        }

        loadout.Take(Shotblaster);
        Assert.That(loadout.Equipped(Hand.Left), Is.EqualTo(Shotblaster));
        Assert.That(loadout.Equipped(Hand.Right), Is.EqualTo(Shotblaster));
        Assert.That(loadout.CanTake(Shotblaster), Is.False);
        Assert.That(loadout.Take(Shotblaster), Is.Null);
    }

    [Test]
    public void SwitchingSkipsWhatIsEmptyOrInTheOtherHand()
    {
        WeaponLoadout loadout = Create();
        Assert.That(loadout.EquipNext(Hand.Right), Is.False, "with one weapon there is nothing to switch to");

        loadout.Take(Sniper);
        loadout.Take(Shotblaster);
        Assert.That(loadout.Owned, Is.EqualTo(new[] { Blaster, Shotblaster, Sniper }));

        loadout.EquipNext(Hand.Left);
        Assert.That(loadout.Equipped(Hand.Left), Is.EqualTo(Sniper), "the right hand holds the Shotblaster");

        loadout.EquipNext(Hand.Left);
        while (loadout.Ammo(Sniper) > 0) loadout.Spend(Sniper);
        Assert.That(loadout.EquipNext(Hand.Left), Is.False, "the sniper is empty");
    }

    [Test]
    public void TheBlasterNeverRunsOut()
    {
        WeaponLoadout loadout = Create();
        for (int i = 0; i < 100; i++) Assert.That(loadout.Spend(Blaster), Is.True);
        Assert.That(loadout.HasAmmo(Blaster), Is.True);
        Assert.That(loadout.NeedsAmmo(), Is.False, "an ammo box would be wasted");
    }

    [Test]
    public void AmmoRunsOutAndBoxesFillEveryWeaponUpToItsLimit()
    {
        WeaponLoadout loadout = Create();
        loadout.Take(Shotblaster);
        loadout.Take(Sniper);

        Assert.That(loadout.Spend(Sniper) && loadout.Spend(Sniper), Is.True);
        Assert.That(loadout.Spend(Sniper), Is.False);
        Assert.That(loadout.Ammo(Sniper), Is.EqualTo(0));

        loadout.TakeAmmoBox();
        Assert.That(loadout.Ammo(Shotblaster), Is.EqualTo(26));
        Assert.That(loadout.Ammo(Sniper), Is.EqualTo(3));

        loadout.TakeAmmoBox();
        Assert.That(loadout.Ammo(Shotblaster), Is.EqualTo(30));
        Assert.That(loadout.Ammo(Sniper), Is.EqualTo(4));
        Assert.That(loadout.NeedsAmmo(), Is.False);
    }

    [Test]
    public void TwoOfAKindHoldTwiceAsMuch()
    {
        WeaponLoadout loadout = Create();
        loadout.Take(Shotblaster);
        loadout.Take(Shotblaster);
        Assert.That(loadout.Ammo(Shotblaster), Is.EqualTo(32));
        Assert.That(loadout.MaxAmmo(Shotblaster), Is.EqualTo(60));
    }

    [Test]
    public void ABiggerReserveComesWithAmmoAndStays()
    {
        WeaponLoadout loadout = Create();
        Assert.That(loadout.UsesAmmo(), Is.False, "nothing to upgrade with only the Blaster");
        loadout.Take(Shotblaster);
        Assert.That(loadout.UsesAmmo(), Is.True);

        WeaponLoadout before = loadout.Copy();
        loadout.ImproveReserve();
        Assert.That(loadout.MaxAmmo(Shotblaster), Is.EqualTo(36));
        Assert.That(loadout.Ammo(Shotblaster), Is.EqualTo(22));
        Assert.That(before.MaxAmmo(Shotblaster), Is.EqualTo(30), "trying a level again gives back the old one");
        Assert.That(loadout.Copy().MaxAmmo(Shotblaster), Is.EqualTo(36));

        loadout.Take(Shotblaster);
        Assert.That(loadout.MaxAmmo(Shotblaster), Is.EqualTo(72));
        loadout.Take(Sniper);
        Assert.That(loadout.MaxAmmo(Sniper), Is.EqualTo(5), "also for weapons found later");
        Assert.That(loadout.IsUnlimited(Blaster) && loadout.MaxAmmo(Blaster) == 0, Is.True);
    }

    [TestCase(0f, 1f, 1, 0)]
    [TestCase(0f, -1f, 1, 0)]
    [TestCase(0.1f, 1f, 2, 0)]
    [TestCase(-0.1f, -1f, 2, 1)]
    [TestCase(1f, 0f, 4, 1)]
    [TestCase(0f, -1f, 4, 2)]
    [TestCase(-1f, 0f, 4, 3)]
    [TestCase(-0.1f, 1f, 5, 0)]
    [TestCase(-1f, 0.4f, 5, 4)]
    public void WheelStartsAtTheTopAndGoesClockwise(float x, float y, int parts, int expected)
    {
        Assert.That(WeaponLoadout.WheelPart(x, y, parts), Is.EqualTo(expected));
    }
}
