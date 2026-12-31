using UnityEngine;
using UnityEngine.Rendering.Universal;

// How bright one light makes a place. The same way Unity draws it, so a short shadow can take away just that.
public readonly struct LightReach
{
    private readonly Vector2 position, up;
    // Weaker than this nobody sees it
    private const float FAINT = 0.003f;
    // The flashlights are on the guns, and not in the middle of the player
    private const float BESIDE = 15f;

    private readonly float far;
    private readonly float intensity, inner, outer, innerAngle, outerAngle, falloff;
    private readonly bool isEverywhere;

    public LightReach(Light2D light)
    {
        position = light.transform.position;
        up = light.transform.up;
        intensity = light.intensity;
        isEverywhere = light.lightType == Light2D.LightType.Global;
        inner = light.pointLightInnerRadius;
        outer = light.pointLightOuterRadius;
        innerAngle = light.pointLightInnerAngle / 2f;
        outerAngle = light.pointLightOuterAngle / 2f;
        // From how fast it falls off at 0.5 in its inspector, which is a straight line
        float curve = 0.25f + light.falloffIntensity * 0.5f;
        falloff = Mathf.Log(1f - curve) / Mathf.Log(curve);
        far = intensity > FAINT ? outer - (outer - inner) * Mathf.Pow(Mathf.LinearToGammaSpace(FAINT / intensity), 1f / falloff) : 0f;
    }

    public bool Reaches(Vector2 place, float around) => isEverywhere || (place - position).sqrMagnitude < (outer + around) * (outer + around);

    // Where it ends, seen from the player who carries it
    public float FarFrom(Vector2 player) => far > 0f ? far + Vector2.Distance(player, position) : 0f;

    // The same, but only that way
    public float FarFrom(Vector2 player, float angle)
    {
        bool isThatWay = outerAngle >= 180f || Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(up.y, up.x) * Mathf.Rad2Deg, angle)) < outerAngle + BESIDE;
        return isThatWay ? FarFrom(player) : 0f;
    }

    public float At(Vector2 place)
    {
        if (isEverywhere) return intensity;
        Vector2 way = place - position;
        if (way.sqrMagnitude >= outer * outer) return 0f;
        float distance = way.magnitude;
        float strength = Mathf.Clamp01((outer - distance) / Mathf.Max(outer - inner, 0.01f));
        if (outerAngle < 180f) strength *= Mathf.Clamp01((outerAngle - Vector2.Angle(up, way)) / Mathf.Max(outerAngle - innerAngle, 0.01f));
        if (strength <= 0f) return 0f;
        // Unity keeps this curve in a picture, that is where the second step comes from
        return intensity * Mathf.GammaToLinearSpace(Mathf.Pow(strength, falloff));
    }
}
