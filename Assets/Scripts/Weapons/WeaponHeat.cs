using System;

// How hot the weapon in one hand is. Shots heat it up, and once it stops firing for a moment it cools down.
// Too many in a row overheat it, then it does not fire until it is all the way cold again.
public class WeaponHeat
{
    // Longer than between two shots, so holding the trigger always gets there
    public const float SecondsUntilCooling = 0.6f;
    // Sixteen times a sixteenth must be enough
    private const float Tolerance = 0.0001f;

    private float wait;

    // From 0 to 1
    public float Heat { get; private set; }
    public bool IsOverheated { get; private set; }

    // True if this shot was one too many
    public bool Add(float heat)
    {
        if (heat <= 0f || IsOverheated) return false;
        Heat = Math.Min(1f, Heat + heat);
        wait = SecondsUntilCooling;
        IsOverheated = Heat >= 1f - Tolerance;
        return IsOverheated;
    }

    // Loses some of it at once. One that is overheated still has to get all the way cold.
    public void Lose(float heat) => Heat = Math.Max(0f, Heat - heat);

    // True if it was overheated and can fire again
    public bool Cool(float seconds, float perSecond)
    {
        float waited = Math.Min(wait, seconds);
        wait -= waited;
        Heat = Math.Max(0f, Heat - (seconds - waited) * perSecond);
        if (!IsOverheated || Heat > Tolerance) return false;
        IsOverheated = false;
        return true;
    }
}
