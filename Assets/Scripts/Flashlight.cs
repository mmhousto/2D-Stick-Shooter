using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// In a dark room (see FuseBox) the light around a player shrinks, and a flashlight points where the right gun aims.
// Every player has one, on every peer: the aim is synced, and everybody knows which rooms are dark.
public class Flashlight : MonoBehaviour
{
    private const float SECONDS_TO_ADAPT = 0.4f;
    private const float RADIUS_IN_THE_DARK = 4f;
    private const float REACH = 15f;
    private const float ANGLE = 50f;
    private const float INTENSITY = 0.9f;

    private Light2D around;
    private Light2D beam;
    private Transform aim;
    private Health health;
    private float radius;
    // 0 in the light, 1 in the dark
    private float darkness;

    private void Awake()
    {
        health = GetComponent<Health>();
        aim = GetComponent<PlayerShoot>().rightFacingDirection.transform;
        around = GetComponentsInChildren<Light2D>(true).OrderByDescending(l => l.pointLightOuterRadius).First();
        radius = around.pointLightOuterRadius;

        // On the player and not on the gun, whose size is distorted
        beam = new GameObject("Flashlight").AddComponent<Light2D>();
        beam.transform.SetParent(transform, false);
        beam.lightType = Light2D.LightType.Point;
        beam.color = new Color(1f, 0.96f, 0.85f);
        beam.pointLightOuterRadius = REACH;
        beam.pointLightInnerRadius = REACH * 0.3f;
        beam.pointLightOuterAngle = ANGLE;
        beam.pointLightInnerAngle = ANGLE * 0.5f;
        beam.shadowsEnabled = around.shadowsEnabled;
        beam.shadowIntensity = around.shadowIntensity;
        beam.enabled = false;
    }

    private void LateUpdate()
    {
        float target = FuseBox.IsDark(transform.position) ? 1f : 0f;
        darkness = Mathf.MoveTowards(darkness, target, Time.deltaTime / SECONDS_TO_ADAPT);

        around.pointLightOuterRadius = Mathf.Lerp(radius, RADIUS_IN_THE_DARK, darkness);
        beam.enabled = darkness > 0f && !health.IsDead;
        beam.intensity = INTENSITY * darkness;
        // A light points up, a gun to the right
        beam.transform.rotation = Quaternion.Euler(0f, 0f, aim.eulerAngles.z - 90f);
    }
}
