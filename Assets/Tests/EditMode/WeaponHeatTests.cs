using NUnit.Framework;

public class WeaponHeatTests
{
    private const float PerShot = 1f / 16f;
    private const float Cooling = 0.5f;

    // Holds the trigger, returns how many shots it takes
    private static int Overheat(WeaponHeat heat, float secondsBetweenShots)
    {
        for (int shots = 1; shots <= 100; shots++)
        {
            if (heat.Add(PerShot)) return shots;
            heat.Cool(secondsBetweenShots, Cooling);
        }
        return 0;
    }

    [TestCase(0.35f)]
    [TestCase(0.1f)]
    public void HoldingTheTriggerOverheats(float secondsBetweenShots)
    {
        Assert.That(Overheat(new WeaponHeat(), secondsBetweenShots), Is.EqualTo(16));
    }

    [Test]
    public void ShortBreaksKeepItGoing()
    {
        Assert.That(Overheat(new WeaponHeat(), 0.8f), Is.EqualTo(0));
    }

    [Test]
    public void AfterOverheatingItHasToGetCold()
    {
        WeaponHeat heat = new WeaponHeat();
        Overheat(heat, 0.35f);

        heat.Cool(WeaponHeat.SecondsUntilCooling, Cooling);
        Assert.That(heat.Heat, Is.EqualTo(1f));
        heat.Cool(1.9f, Cooling);
        Assert.That(heat.IsOverheated, Is.True);
        heat.Cool(0.2f, Cooling);
        Assert.That(heat.IsOverheated, Is.False);
        Assert.That(heat.Heat, Is.EqualTo(0f));
    }

    [Test]
    public void TellsOnceThatItCanFireAgain()
    {
        WeaponHeat heat = new WeaponHeat();
        // Only warm, that is no news
        heat.Add(PerShot);
        Assert.That(heat.Cool(10f, Cooling), Is.False);

        Overheat(heat, 0.35f);
        int told = 0;
        for (int i = 0; i < 100; i++)
            if (heat.Cool(0.1f, Cooling)) told++;
        Assert.That(told, Is.EqualTo(1));
    }

    [Test]
    public void WeaponsWithAmmoStayCold()
    {
        WeaponHeat heat = new WeaponHeat();
        for (int i = 0; i < 100; i++) Assert.That(heat.Add(0f), Is.False);
        Assert.That(heat.Heat, Is.EqualTo(0f));
    }
}
