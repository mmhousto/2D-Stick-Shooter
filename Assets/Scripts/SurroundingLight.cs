using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// The light all around a player shrinks in a dark room (see FuseBox and SecretRoom) and in an ash storm, so only the flashlights on the guns reach far.
// Those are the lights below LeftSpawn and RightSpawn in the player prefab. Runs for every player, on every peer.
public class SurroundingLight : MonoBehaviour
{
    private const float SECONDS_TO_ADAPT = 0.4f;
    private const float RADIUS_IN_THE_DARK = 4f;

    // Next to it a shadow is weaker
    private const float LIGHT_OF_THE_LEVEL = 0.25f;

    public static readonly List<SurroundingLight> All = new List<SurroundingLight>();

    private Light2D[] lights;
    private Light2D around;
    private float radius;
    // 0 in the light, 1 in the dark
    private float darkness;

    private void Awake()
    {
        // The others are on the guns
        lights = GetComponentsInChildren<Light2D>(true);
        around = lights.First(l => l.transform.parent == transform);
        radius = around.pointLightOuterRadius;
    }

    private void OnEnable() => All.Add(this);

    private void OnDisable() => All.Remove(this);

    // How much of the light there comes from this player, from 0 to 1. For the short shadows, see LowShadow.
    public float LightAt(Vector2 position)
    {
        float light = 0f;
        foreach (Light2D one in lights)
        {
            if (!one.isActiveAndEnabled) continue;
            Vector2 way = position - (Vector2)one.transform.position;
            float strength = one.intensity * Mathf.Clamp01(1f - way.magnitude / one.pointLightOuterRadius);
            if (one != around) strength *= Mathf.InverseLerp(one.pointLightOuterAngle / 2f, one.pointLightInnerAngle / 2f, Vector2.Angle(one.transform.up, way));
            light += strength;
        }
        return light / (light + LIGHT_OF_THE_LEVEL);
    }

    private void Update()
    {
        float target = FuseBox.IsDark(transform.position) || AshStorm.IsIn(transform.position) ? 1f : 0f;
        darkness = Mathf.MoveTowards(darkness, target, Time.deltaTime / SECONDS_TO_ADAPT);
        around.pointLightOuterRadius = Mathf.Lerp(radius, RADIUS_IN_THE_DARK, darkness);
    }
}
