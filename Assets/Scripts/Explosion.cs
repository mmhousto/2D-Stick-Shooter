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
    private const int SMOKE = 11, FIRE = 6;
    // Puts one after the other into the largest gap that is left
    private const float GOLDEN_ANGLE = 2.4f;
    // How far the smoke drifts up, in tiles
    private const float RISE = 0.9f;
    // For a moment the fire shines on it
    private static readonly Color LIT_SMOKE = new Color(0.68f, 0.33f, 0.13f);
    private const float VOLUME = 0.8f;

    private class Cloud
    {
        public SpriteRenderer Look;
        public bool IsFire;
        public Vector2 To;
        public float Size, Seconds;
        public Color Color;
    }

    // Server in coop, local in solo. By is the player who set it off, also through other barrels.
    // Returns how many zombies it killed. The attacker is healed by what it does to players, most explosions have none.
    public static int Damage(Vector3 position, ulong by, int playerDamage, Health attacker = null)
    {
        SleepingZombie.Hear(position, SleepingZombie.EXPLOSION);
        HashSet<Health> hit = new HashSet<Health>();
        int kills = 0;
        foreach (Collider2D found in Physics2D.OverlapCircleAll(position, RADIUS))
        {
            GlassWindow window = found.GetComponentInParent<GlassWindow>();
            if (window != null) window.Shatter();
            if (found.TryGetComponent(out SteamPipe pipe)) pipe.Burst();
            if (found.TryGetComponent(out Mine mine)) mine.Strike();
            if (found.TryGetComponent(out RoomProp prop) && EndlessDirector.Instance != null) EndlessDirector.Instance.HurtProp(prop, ENEMY_DAMAGE, by);

            // Enemies also carry a large trigger for noticing players
            if (found.isTrigger || !found.TryGetComponent(out Health health) || !hit.Add(health)) continue;
            bool isZombie = !health.IsDead && health.TryGetComponent(out EnemyAI _);
            if (found.CompareTag("Player")) health.TakeDamageFrom(attacker, playerDamage, by);
            else health.TakeDamage(ENEMY_DAMAGE, by);
            if (isZombie && health.IsDead) kills++;
        }
        return kills;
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
        Juice.ShakeAt(position, 0.75f);
        if (Health.Local != null && Vector2.Distance(position, Health.Local.transform.position) < 2f * RADIUS) Juice.Pause(0.05f);
        // Ends on its own, long after the light
        if (sound == null) return;
        AudioSource boom = new GameObject("Boom").AddComponent<AudioSource>();
        boom.volume = VOLUME;
        SoundVolume.Follow(boom);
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
        SpriteRenderer look = Smoke.CreatePuff(isFire ? "Fire" : "Smoke", transform, index);
        look.sortingOrder = isFire ? 11 : 10;

        // Even over the whole circle, also its edge: this is what shows how far it hurts
        float angle = index * GOLDEN_ANGLE + Random.Range(-0.3f, 0.3f);
        float distance = Mathf.Sqrt((isFire ? index - SMOKE + 0.5f : index + 0.5f) / (isFire ? FIRE : SMOKE)) * RADIUS * (isFire ? 0.55f : 0.78f);
        float shade = Random.Range(0.45f, 0.7f);
        return new Cloud
        {
            Look = look,
            IsFire = isFire,
            To = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance,
            Size = isFire ? Random.Range(1.15f, 1.85f) : Random.Range(1.5f, 2.4f),
            Seconds = isFire ? Random.Range(0.35f, 0.55f) : Random.Range(1.1f, SECONDS),
            Color = new Color(shade, shade * 0.97f, shade * 0.95f)
        };
    }

    // Bursts out, then hangs there, rises a little and shrinks to nothing.
    // Never see-through, that would show the outlines of those behind it.
    private static void Move(Cloud cloud, float time, bool isCalm)
    {
        float progress = Mathf.Clamp01(time / cloud.Seconds);
        float left = 1f - progress;
        float spread = 1f - left * left * left * left;
        Transform place = cloud.Look.transform;
        float rise = cloud.IsFire ? 0f : RISE * progress;
        place.localPosition = new Vector3(cloud.To.x * spread, cloud.To.y * spread + rise, place.localPosition.z);
        place.localScale = Vector3.one * (cloud.Size * Mathf.Lerp(0.35f, 1f, spread) * Mathf.Clamp01(left * 2f));
        cloud.Look.color = cloud.IsFire ? FireColor(progress, isCalm) : progress < 0.1f ? LIT_SMOKE : cloud.Color;
    }

    // In steps, like drawn by hand
    private static Color FireColor(float progress, bool isCalm)
    {
        if (progress < 0.35f && !isCalm) return new Color(1f, 0.88f, 0.32f);
        if (progress < 0.7f) return new Color(1f, 0.58f, 0.13f);
        return new Color(0.9f, 0.27f, 0.09f);
    }
}
