using System;

// How the sticks of a controller are read: dead zones and aim assist
public static class StickRules
{
    // What the Input System already does to every stick, see its Stick Deadzone processor
    private const float UNITY_START = 0.125f;
    private const float UNITY_END = 0.925f;

    // How far the stick has to be pushed before anything happens. The first is what Unity does anyway.
    private static readonly float[] ZONES = { UNITY_START, 0.2f, 0.3f, 0.4f };

    // In degrees to both sides of the aim, and how much of the way is corrected in the middle
    private static readonly float[] CONES = { 0f, 8f, 12f, 16f };
    private static readonly float[] STRENGTHS = { 0f, 0.5f, 0.75f, 0.95f };

    // For a stick value from Unity with this length, what to multiply it with. Starts at 0 right outside of the zone,
    // so walking slowly still works.
    public static float DeadZoneScale(float length, int zone)
    {
        if (length <= 0f) return 0f;
        if (zone <= 0) return 1f;
        float start = ZONES[Math.Min(zone, ZONES.Length - 1)];
        float pushed = UNITY_START + Math.Min(length, 1f) * (UNITY_END - UNITY_START);
        return Math.Max(0f, (pushed - start) / (UNITY_END - start)) / length;
    }

    public static float Cone(int assist) => CONES[Math.Min(Math.Max(assist, 0), CONES.Length - 1)];

    // How far to turn towards an enemy that is this many degrees next to the aim. Fades out to the edge of the cone,
    // so the aim never jumps, and turning the stick always turns the gun.
    public static float AssistTurn(float degreesOff, int assist)
    {
        float cone = Cone(assist);
        if (Math.Abs(degreesOff) >= cone) return 0f;
        float place = degreesOff / cone;
        return degreesOff * STRENGTHS[Math.Min(assist, STRENGTHS.Length - 1)] * (1f - place * place);
    }
}
