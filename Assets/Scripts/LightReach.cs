using UnityEngine;
using UnityEngine.Rendering.Universal;

// How bright one light makes a place. The same way Unity draws it, so a short shadow can take away just that.
public readonly struct LightReach
{
    private readonly Vector2 position, up;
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
    }

    public bool Reaches(Vector2 place, float around) => isEverywhere || (place - position).sqrMagnitude < (outer + around) * (outer + around);

    public float At(Vector2 place)
    {
        if (isEverywhere) return intensity;
        Vector2 way = place - position;
        float distance = way.magnitude;
        if (distance >= outer) return 0f;
        float strength = Mathf.Clamp01((outer - distance) / Mathf.Max(outer - inner, 0.01f));
        if (outerAngle < 180f) strength *= Mathf.Clamp01((outerAngle - Vector2.Angle(up, way)) / Mathf.Max(outerAngle - innerAngle, 0.01f));
        // Unity keeps this curve in a picture, that is where the second step comes from
        return intensity * Mathf.GammaToLinearSpace(Mathf.Pow(strength, falloff));
    }
}
