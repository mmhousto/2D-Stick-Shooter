using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// What barrels, cars and the BlastSquare do. Started by NetworkGameManager.Explode.
public class Explosion : MonoBehaviour
{
    // In tiles. The level rules use the same reach, see LevelLayout.BlastRadius.
    public const float RADIUS = 3f;
    private const int ENEMY_DAMAGE = 150;
    public const int PLAYER_DAMAGE = 20;
    private const float SECONDS = 1.9f;
    private const float SECONDS_OF_LIGHT = 0.4f;
    private const int SMOKE = 22, FIRE = 12;
    // Puts one after the other into the largest gap that is left
    private const float GOLDEN_ANGLE = 2.4f;
    // How far the smoke drifts up, in tiles
    private const float RISE = 0.7f;
    private const float VOLUME = 0.8f;

    private class Cloud
    {
        public SpriteRenderer Look;
        public bool IsFire;
        public Vector2 To;
        public float Size, Spin, Seconds, Shade;
    }

    // Server in coop, local in solo. By is the player who set it off, also through other barrels.
    public static void Damage(Vector3 position, ulong by, int playerDamage)
    {
        SleepingZombie.Hear(position, SleepingZombie.EXPLOSION);
        HashSet<Health> hit = new HashSet<Health>();
        foreach (Collider2D found in Physics2D.OverlapCircleAll(position, RADIUS))
        {
            GlassWindow window = found.GetComponentInParent<GlassWindow>();
            if (window != null) window.Shatter();
            if (found.TryGetComponent(out SteamPipe pipe)) pipe.Burst();

            // Enemies also carry a large trigger for noticing players
            if (found.isTrigger || !found.TryGetComponent(out Health health) || !hit.Add(health)) continue;
            health.TakeDamage(found.CompareTag("Player") ? playerDamage : ENEMY_DAMAGE, by);
        }
    }

    // Runs on every peer
    public static void Show(Vector3 position, AudioClip sound)
    {
        for (int i = CrackedWall.All.Count - 1; i >= 0; i--)
            if (CrackedWall.All[i].IsWithin(position, RADIUS)) CrackedWall.All[i].Break();
        FuelTrail.LightNear(position, RADIUS);

        GameObject flash = new GameObject("Explosion");
        flash.transform.position = position;
        flash.AddComponent<Explosion>();
        // Ends on its own, long after the light
        if (sound == null) return;
        AudioSource boom = new GameObject("Boom").AddComponent<AudioSource>();
        boom.volume = VOLUME;
        SoundVolume.Follow(boom, GameSettings.Sfx);
        // Never quite the same, several go off together
        boom.pitch = Random.Range(0.9f, 1.1f);
        boom.PlayOneShot(sound, SoundVolume.At(position));
        Destroy(boom.gameObject, sound.length * 1.2f);
    }

    private IEnumerator Start()
    {
        bool isCalm = GameSettings.ReduceFlashes.IsOn;
        Light2D glow = gameObject.AddComponent<Light2D>();
        glow.lightType = Light2D.LightType.Point;
        glow.color = new Color(1f, 0.55f, 0.15f);
        glow.pointLightOuterRadius = RADIUS * 2f;

        // Smoke below, fire on top of it. The fire is over first.
        Cloud[] clouds = new Cloud[SMOKE + FIRE];
        for (int i = 0; i < clouds.Length; i++) clouds[i] = CreateCloud(i, i >= SMOKE);

        for (float time = 0f; time < SECONDS; time += Time.deltaTime)
        {
            glow.intensity = (isCalm ? 0.8f : 3f) * (1f - Mathf.Clamp01(time / SECONDS_OF_LIGHT));
            foreach (Cloud cloud in clouds) Move(cloud, time, isCalm);
            yield return null;
        }
        Destroy(gameObject);
    }

    private Cloud CreateCloud(int index, bool isFire)
    {
        SpriteRenderer look = new GameObject(isFire ? "Fire" : "Smoke").AddComponent<SpriteRenderer>();
        look.transform.SetParent(transform, false);
        look.transform.rotation = Quaternion.Euler(0f, 0f, Random.value * 360f);
        look.sprite = Smoke.Picture;
        look.sortingOrder = isFire ? 11 : 10;
        look.color = Color.clear;

        // Even over the whole circle, also its edge: this is what shows how far it hurts
        float angle = index * GOLDEN_ANGLE + Random.Range(-0.3f, 0.3f);
        float distance = Mathf.Sqrt((isFire ? index - SMOKE + 0.5f : index + 0.5f) / (isFire ? FIRE : SMOKE)) * RADIUS * (isFire ? 0.7f : 0.85f);
        return new Cloud
        {
            Look = look,
            IsFire = isFire,
            To = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance,
            Size = isFire ? Random.Range(1.4f, 2.4f) : Random.Range(1.8f, 3.2f),
            Spin = Random.Range(-50f, 50f),
            Seconds = isFire ? Random.Range(0.3f, 0.55f) : Random.Range(1.1f, SECONDS),
            Shade = Random.Range(0.36f, 0.66f)
        };
    }

    // Bursts out, then hangs there, rises a little and thins out
    private static void Move(Cloud cloud, float time, bool isCalm)
    {
        float progress = Mathf.Clamp01(time / cloud.Seconds);
        float slowing = 1f - progress;
        float spread = 1f - slowing * slowing * slowing * slowing;
        Transform place = cloud.Look.transform;
        place.localPosition = cloud.To * spread + Vector2.up * (cloud.IsFire ? 0f : RISE * progress);
        place.localScale = Vector3.one * (cloud.Size * Mathf.Lerp(0.35f, 1f, spread));
        place.Rotate(0f, 0f, cloud.Spin * slowing * Time.deltaTime);

        Color color;
        if (cloud.IsFire)
        {
            color = Color.Lerp(new Color(1f, 0.85f, 0.45f), new Color(0.75f, 0.2f, 0.05f), progress);
            color.a = (isCalm ? 0.4f : 0.85f) * slowing;
        }
        else
        {
            // Lit by the fire at first
            Color smoke = new Color(cloud.Shade, cloud.Shade * 0.96f, cloud.Shade * 0.92f);
            color = Color.Lerp(new Color(0.55f, 0.27f, 0.1f), smoke, Mathf.Clamp01(progress * 4f));
            color.a = 0.75f * Mathf.Clamp01(slowing * 1.5f);
        }
        cloud.Look.color = color;
    }
}
