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
    private const float SECONDS = 0.4f;
    private const float VOLUME = 0.8f;

    private Sprite picture;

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
    public static void Show(Vector3 position, Sprite picture, AudioClip sound)
    {
        for (int i = CrackedWall.All.Count - 1; i >= 0; i--)
            if (CrackedWall.All[i].IsWithin(position, RADIUS)) CrackedWall.All[i].Break();
        FuelTrail.LightNear(position, RADIUS);

        GameObject flash = new GameObject("Explosion");
        flash.transform.position = position;
        flash.AddComponent<Explosion>().picture = picture;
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
        float brightness = GameSettings.ReduceFlashes.IsOn ? 0.8f : 3f;
        Light2D glow = gameObject.AddComponent<Light2D>();
        glow.lightType = Light2D.LightType.Point;
        glow.color = new Color(1f, 0.55f, 0.15f);
        glow.pointLightOuterRadius = RADIUS * 2f;

        // A child, so growing it leaves the light alone
        SpriteRenderer blast = new GameObject("Blast").AddComponent<SpriteRenderer>();
        blast.transform.SetParent(transform, false);
        blast.sprite = picture;
        blast.sortingOrder = 10;

        for (float time = 0f; time < SECONDS; time += Time.deltaTime)
        {
            float progress = time / SECONDS;
            glow.intensity = brightness * (1f - progress);
            blast.color = new Color(1f, 0.5f, 0.1f, (GameSettings.ReduceFlashes.IsOn ? 0.4f : 0.8f) * (1f - progress));
            blast.transform.localScale = Vector3.one * Mathf.Lerp(1f, RADIUS * 2f, Mathf.Sqrt(progress));
            yield return null;
        }
        Destroy(gameObject);
    }
}
