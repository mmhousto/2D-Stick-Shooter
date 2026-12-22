using NUnit.Framework;

public class WeaponLoadoutTests
{
    private const int Shotblaster = 1, Sniper = 4;

    [Test]
    public void FirstGoesInTheRightHandAndTheSecondInTheLeft()
    {
        WeaponLoadout loadout = new WeaponLoadout();

        Assert.That(loadout.Take(Shotblaster), Is.EqualTo(Hand.Right));
        Assert.That(loadout.Equipped(Hand.Right), Is.EqualTo(Shotblaster));
        Assert.That(loadout.Equipped(Hand.Left), Is.EqualTo(0));

        Assert.That(loadout.Take(Shotblaster), Is.EqualTo(Hand.Left));
        Assert.That(loadout.Equipped(Hand.Left), Is.EqualTo(Shotblaster));

        Assert.That(loadout.Take(Shotblaster), Is.Null);
    }

    [Test]
    public void SwitchingGoesAroundOneHandOnly()
    {
        WeaponLoadout loadout = new WeaponLoadout();
        Assert.That(loadout.EquipNext(Hand.Right), Is.False, "with one weapon there is nothing to switch to");

        loadout.Take(Sniper);
        loadout.Take(Shotblaster);
        Assert.That(loadout.Owned(Hand.Right), Is.EqualTo(new[] { 0, Shotblaster, Sniper }));

        loadout.EquipNext(Hand.Right);
        Assert.That(loadout.Equipped(Hand.Right), Is.EqualTo(Sniper));
        loadout.EquipNext(Hand.Right);
        Assert.That(loadout.Equipped(Hand.Right), Is.EqualTo(0));
        Assert.That(loadout.Equipped(Hand.Left), Is.EqualTo(0));
    }

    [Test]
    public void OnlyHoldsWhatThatHandOwns()
    {
        WeaponLoadout loadout = new WeaponLoadout();
        loadout.Take(Shotblaster);
        Assert.That(loadout.Equip(Hand.Left, Shotblaster), Is.False);
        Assert.That(loadout.Equipped(Hand.Left), Is.EqualTo(0));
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
