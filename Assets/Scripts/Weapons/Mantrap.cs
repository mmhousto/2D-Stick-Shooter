using System;
using System.Collections.Generic;
using System.Linq;

// The two doors between a safe room and what is next to it, with a small space in the middle. They open by themselves for
// who comes close, but never both at once: so nobody can shoot out of a safe room.
// Only decides which one is open. Runs on the server, see EndlessDirector.
public class Mantrap
{
    // Inner is the door on the side of the safe room
    public enum Door { None, Inner, Outer }

    // From the middle of a door, along the way through
    private const float DOORWAY = 1.1f;
    // Opens from here, and stays open a bit further, or it would flicker
    private const float OPENS_AT = 2.5f, SHUTS_AT = 3.5f;
    // Across it. The way through is three tiles wide.
    private const float LANE = 1.5f, BESIDE = 2.5f;
    // Between one shutting and the other one opening
    private const float BOTH_SHUT_SECONDS = 0.3f;
    // How long who comes behind can still join, and how long somebody can stay in the middle while others wait
    private const float WAIT_SECONDS = 2f, MOST_SECONDS_WITHIN = 4f;

    private readonly float inner, y, length;
    private readonly int outwards;
    private Door last;
    private float seconds;
    // Opened for those in the middle, so they are on their way out and not in
    private bool isLettingOut;

    public Door Open { get; private set; }

    // Where the middles of the two doors are
    public Mantrap(float inner, float outer, float y)
    {
        this.inner = inner;
        this.y = y;
        length = Math.Abs(outer - inner);
        outwards = Math.Sign(outer - inner);
    }

    // With where everybody is who is not down
    public Door Step(IEnumerable<(float x, float y)> players, float deltaTime)
    {
        seconds += deltaTime;
        List<(float along, float aside)> all = players.Select(p => ((p.x - inner) * outwards, Math.Abs(p.y - y))).ToList();
        bool isWithin = all.Any(p => p.aside <= LANE && p.along > DOORWAY && p.along < length - DOORWAY);

        if (Open == Door.None)
        {
            if (seconds < BOTH_SHUT_SECONDS) return Open;
            Door next = Next(isWithin, IsAt(all, Door.Inner, OPENS_AT), IsAt(all, Door.Outer, OPENS_AT));
            if (next == Door.None) return Open;
            isLettingOut = isWithin;
            Turn(next);
        }
        else if (CanShut(all) && ShouldShut(isWithin, IsAt(all, Open, SHUTS_AT), IsAt(all, Other(Open), OPENS_AT)))
        {
            last = Open;
            Turn(Door.None);
        }
        return Open;
    }

    private void Turn(Door door)
    {
        Open = door;
        seconds = 0f;
    }

    private Door Next(bool isWithin, bool isAtInner, bool isAtOuter)
    {
        // They came through the last one
        if (isWithin) return last == Door.Inner ? Door.Outer : Door.Inner;
        if (isAtInner && isAtOuter) return Other(last);
        return isAtInner ? Door.Inner : isAtOuter ? Door.Outer : Door.None;
    }

    private bool ShouldShut(bool isWithin, bool isAtThis, bool isAtOther)
    {
        if (!isWithin) isLettingOut = false;
        // Whoever stands around in there does not lock out the others, but alone they can stay
        if (isLettingOut) return (isAtThis || isAtOther) && seconds >= MOST_SECONDS_WITHIN;
        if (isWithin || isAtOther) return !isAtThis || seconds >= WAIT_SECONDS;
        return !isAtThis;
    }

    // Never on top of somebody
    private bool CanShut(List<(float along, float aside)> all)
    {
        float door = Open == Door.Inner ? 0f : length;
        return !all.Any(p => p.aside <= LANE + 0.5f && Math.Abs(p.along - door) <= DOORWAY);
    }

    // In front of it or in it, those in the middle do not count
    private bool IsAt(List<(float along, float aside)> all, Door door, float reach)
    {
        return all.Any(p =>
        {
            float before = door == Door.Inner ? -p.along : p.along - length;
            return p.aside <= BESIDE && before >= -DOORWAY && before <= reach;
        });
    }

    private static Door Other(Door door) => door == Door.Inner ? Door.Outer : Door.Inner;
}
