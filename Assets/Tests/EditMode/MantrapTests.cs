using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class MantrapTests
{
    private const float FRAME = 0.02f, SPEED = 5f;
    private Mantrap trap;
    private List<(float x, float y)> players;

    // The safe room is left of 0, the next room right of 5
    [SetUp]
    public void SetUp()
    {
        trap = new Mantrap(0f, 5f, 10f);
        players = new List<(float x, float y)>();
    }

    private Mantrap.Door Wait(float seconds)
    {
        for (float time = 0f; time < seconds; time += FRAME) trap.Step(players, FRAME);
        return trap.Open;
    }

    // Everybody walks on to the goal as far as the doors let them. Returns how long the last one took.
    private float Walk(float goal)
    {
        float time = 0f;
        while (players.Any(p => System.Math.Abs(p.x - goal) > 0.2f))
        {
            Mantrap.Door open = trap.Step(players, FRAME);
            for (int i = 0; i < players.Count; i++)
            {
                float x = players[i].x, next = x + System.Math.Sign(goal - x) * System.Math.Min(SPEED * FRAME, System.Math.Abs(goal - x));
                if (IsStopped(x, next, 0f, open == Mantrap.Door.Inner) || IsStopped(x, next, 5f, open == Mantrap.Door.Outer)) continue;
                players[i] = (next, players[i].y);
            }
            time += FRAME;
            Assert.That(time, Is.LessThan(60f), "somebody never gets through");
        }
        return time;
    }

    private static bool IsStopped(float from, float to, float door, bool isOpen)
    {
        bool Touches(float x) => System.Math.Abs(x - door) < 0.95f;
        Assert.That(isOpen || !Touches(from), "a door shut on somebody");
        return !isOpen && Touches(to);
    }

    [Test]
    public void StaysShutWithoutAnybodyNear()
    {
        players.Add((-8f, 10f));
        players.Add((0f, 20f));
        Assert.That(Wait(2f), Is.EqualTo(Mantrap.Door.None));
    }

    [Test]
    public void OnePlayerWalksThroughBothWaysWithoutLongWaits()
    {
        players.Add((-6f, 10f));
        Assert.That(Walk(11f), Is.LessThan(6f));
        Assert.That(Walk(-6f), Is.LessThan(6f));
        Assert.That(Wait(1f), Is.EqualTo(Mantrap.Door.None));
    }

    [TestCase(2)]
    [TestCase(4)]
    public void ATeamGetsThrough(int count)
    {
        for (int i = 0; i < count; i++) players.Add((-4f - i * 1.5f, 9f + i % 3));
        Assert.That(Walk(12f), Is.LessThan(15f));
    }

    [Test]
    public void PlayersFromBothSidesTakeTurns()
    {
        players.Add((-2f, 10f));
        players.Add((7f, 10f));
        HashSet<Mantrap.Door> opened = new HashSet<Mantrap.Door>();
        for (int i = 0; i < 10; i++) opened.Add(Wait(1f));
        Assert.That(opened, Is.SupersetOf(new[] { Mantrap.Door.Inner, Mantrap.Door.Outer }));
    }

    [Test]
    public void SomebodyWhoStaysInTheMiddleDoesNotLockOthersOut()
    {
        players.Add((-6f, 10f));
        Walk(2.5f);
        players.Add((-2f, 10f));
        bool canJoin = false;
        for (int i = 0; i < 100; i++) canJoin |= Wait(0.1f) == Mantrap.Door.Inner;
        Assert.That(canJoin);
    }

    // The point of it all
    [Test]
    public void BothShutBeforeTheOtherOneOpens()
    {
        System.Random random = new System.Random(5);
        for (int i = 0; i < 4; i++) players.Add((-3f, 10f));
        Mantrap.Door before = Mantrap.Door.None;
        for (int frame = 0; frame < 50000; frame++)
        {
            for (int i = 0; i < 4; i++) players[i] = (System.Math.Clamp(players[i].x + ((float)random.NextDouble() - 0.5f), -6f, 11f), 10f);
            Mantrap.Door now = trap.Step(players, FRAME);
            Assert.That(now == before || now == Mantrap.Door.None || before == Mantrap.Door.None);
            before = now;
        }
    }
}
