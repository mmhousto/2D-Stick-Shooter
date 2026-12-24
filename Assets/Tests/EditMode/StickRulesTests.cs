using NUnit.Framework;

public class StickRulesTests
{
    [Test]
    public void TheSmallestDeadZoneChangesNothing()
    {
        Assert.That(StickRules.DeadZoneScale(0.01f, 0), Is.EqualTo(1f));
        Assert.That(StickRules.DeadZoneScale(1f, 0), Is.EqualTo(1f));
    }

    [Test]
    public void LargerDeadZonesIgnoreSmallPushesAndStillReachFullSpeed([Values(1, 2, 3)] int zone)
    {
        Assert.That(StickRules.DeadZoneScale(0.05f, zone), Is.EqualTo(0f));
        Assert.That(StickRules.DeadZoneScale(1f, zone), Is.EqualTo(1f).Within(0.001f));

        float before = 0f;
        for (float push = 0.05f; push <= 1f; push += 0.05f)
        {
            float value = push * StickRules.DeadZoneScale(push, zone);
            Assert.That(value, Is.GreaterThanOrEqualTo(before));
            before = value;
        }
    }

    [Test]
    public void OffNeverTurnsTheGun([Values(-5f, 0f, 5f)] float off)
    {
        Assert.That(StickRules.AssistTurn(off, 0), Is.EqualTo(0f));
    }

    [Test]
    public void AssistNeverJumpsOrTurnsTooFar([Values(1, 2, 3)] int assist)
    {
        float cone = StickRules.Cone(assist);
        Assert.That(StickRules.AssistTurn(cone + 1f, assist), Is.EqualTo(0f));

        // What is left between the gun and the enemy keeps growing with the stick
        float before = -cone;
        for (float off = -cone; off <= cone; off += 0.1f)
        {
            float left = off - StickRules.AssistTurn(off, assist);
            Assert.That(left, Is.GreaterThanOrEqualTo(before - 0.0001f));
            Assert.That(left - before, Is.LessThan(0.35f));
            Assert.That(left * off, Is.GreaterThanOrEqualTo(-0.0001f));
            before = left;
        }
    }

    [Test]
    public void StrongerHelpsMore()
    {
        Assert.That(StickRules.AssistTurn(4f, 2), Is.GreaterThan(StickRules.AssistTurn(4f, 1)));
        Assert.That(StickRules.AssistTurn(4f, 3), Is.GreaterThan(StickRules.AssistTurn(4f, 2)));
    }
}
