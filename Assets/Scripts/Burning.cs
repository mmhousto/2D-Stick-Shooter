using UnityEngine;
using UnityEngine.Rendering.Universal;

// On an enemy that was hit by a legendary Shotblaster. Every machine shows it, only the server or a solo player hurts it.
// Enemies are reused, each life starts without it.
public class Burning : MonoBehaviour
{
    private const float SECONDS = 3f;
    private const float SECONDS_BETWEEN_HITS = 0.5f;
    private const int DAMAGE = 20;
    // All pellets of a shot arrive together, telling about one of them is enough
    private const float WORTH_TELLING = 0.4f;
    private const int FLAMES = 3;
    private const float FLAME_SECONDS = 0.55f, RISE = 0.7f;
    // They are all the same, a few are enough
    private const int MOST_SOUNDS = 3;

    private static int sounds;

    private Health health;
    private ulong by;
    private bool hurts;
    private float until;
    private float nextHit;
    private Transform fire;
    private bool hasSound;
    private readonly SpriteRenderer[] flames = new SpriteRenderer[FLAMES];

    // True if the others should hear about it
    public static bool Light(Health target, ulong by, bool hurts)
    {
        if (!target.gameObject.activeInHierarchy) return false;
        if (!target.TryGetComponent(out Burning burning)) burning = target.gameObject.AddComponent<Burning>();
        return burning.Renew(target, by, hurts);
    }

    private bool Renew(Health target, ulong newBy, bool newHurts)
    {
        health = target;
        by = newBy;
        hurts = newHurts;
        bool isNews = Time.time + SECONDS - until > WORTH_TELLING;
        if (Time.time >= until) nextHit = Time.time + SECONDS_BETWEEN_HITS;
        until = Time.time + SECONDS;
        enabled = true;
        if (fire == null) CreateFire();
        return isNews;
    }

    private void OnDisable()
    {
        until = 0f;
        if (hasSound) sounds--;
        hasSound = false;
        if (fire != null) Destroy(fire.gameObject);
        fire = null;
    }

    private void CreateFire()
    {
        fire = new GameObject("Burning").transform;
        fire.SetParent(transform, false);
        for (int i = 0; i < FLAMES; i++)
        {
            flames[i] = Smoke.CreatePuff("Flame", fire, i);
            flames[i].sortingOrder = GetComponent<SpriteRenderer>().sortingOrder + 6;
        }
        Light2D glow = fire.gameObject.AddComponent<Light2D>();
        glow.lightType = Light2D.LightType.Point;
        glow.color = new Color(1f, 0.55f, 0.15f);
        glow.pointLightOuterRadius = 1.8f;
        glow.intensity = 0.9f;
        glow.shadowsEnabled = false;

        if (sounds >= MOST_SOUNDS) return;
        sounds++;
        hasSound = true;
        SoundLoop.On(fire, "fire", 0.3f, 12f);
    }

    private void Update()
    {
        if (Time.time >= until)
        {
            enabled = false;
            return;
        }

        for (int i = 0; i < FLAMES; i++)
        {
            // One after the other: up from below, larger, then gone
            float progress = Mathf.Repeat(Time.time / FLAME_SECONDS + (float)i / FLAMES, 1f);
            float side = (i - (FLAMES - 1) / 2f) * 0.32f;
            Transform flame = flames[i].transform;
            flame.position = transform.position + new Vector3(side, (progress - 0.2f) * RISE, flame.localPosition.z);
            flame.rotation = Quaternion.identity;
            flame.localScale = Vector3.one * (0.75f * Mathf.Sin(progress * Mathf.PI));
            flames[i].color = progress < 0.35f ? new Color(1f, 0.88f, 0.32f) : progress < 0.7f ? new Color(1f, 0.58f, 0.13f) : new Color(0.9f, 0.27f, 0.09f);
        }

        if (!hurts || Time.time < nextHit) return;
        nextHit = Time.time + SECONDS_BETWEEN_HITS;
        // May put it back into its pool, so nothing after this
        health.TakeDamage(DAMAGE, by, false);
    }
}
