using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Spilled fuel. An explosion close by lights it, and the fire runs along all of it. It hurts everybody who stands in it,
// burns down crates, and sets off the barrels and cars it reaches. Its children are the puddles.
public class FuelTrail : MonoBehaviour
{
    private static readonly List<FuelTrail> all = new List<FuelTrail>();

    // Tiles per second
    private const float SPREAD = 6f;
    private const float SECONDS = 10f;
    private const float SECONDS_BETWEEN_HITS = 0.5f;
    private const int PLAYER_DAMAGE = 8;
    private const int ENEMY_DAMAGE = 30;
    private const int OBJECT_DAMAGE = 25;
    // A bit more than its tile, to touch what stands next to it
    private const float TOUCHES = 1.3f;
    private const int PUDDLES_PER_LIGHT = 3;

    private class Puddle
    {
        public SpriteRenderer picture;
        public SpriteRenderer fire;
        public float start;
    }

    public Sprite flame;
    [Tooltip("What is left on the floor")]
    public Sprite burnt;

    private readonly List<Puddle> puddles = new List<Puddle>();
    private bool isLit;
    private float time;
    private float nextHit;
    private SoundLoop crackling;

    private void OnEnable()
    {
        all.Add(this);
    }

    private void OnDisable()
    {
        all.Remove(this);
    }

    // Endless takes rooms away, also while they burn
    private void OnDestroy()
    {
        foreach (Puddle puddle in puddles)
            if (puddle.fire != null) Destroy(puddle.fire.gameObject);
    }

    // Runs on every peer, with every explosion
    public static void LightNear(Vector3 position, float radius)
    {
        foreach (FuelTrail trail in all) trail.Light(position, radius);
    }

    private void Light(Vector3 position, float radius)
    {
        if (isLit) return;

        float nearest = float.MaxValue;
        foreach (Transform puddle in transform)
            nearest = Mathf.Min(nearest, ((Vector2)(puddle.position - position)).magnitude);
        if (nearest > radius) return;

        isLit = true;
        foreach (Transform puddle in transform)
            puddles.Add(new Puddle
            {
                picture = puddle.GetComponent<SpriteRenderer>(),
                start = (((Vector2)(puddle.position - position)).magnitude - nearest) / SPREAD
            });
        // After that, its other children are the puddles
        crackling = SoundLoop.On(this, "fire", 0.5f, 14f, ClosestFire);
    }

    private Vector2 ClosestFire(Vector2 ear)
    {
        // Far away when nothing burns
        Vector2 best = ear + Vector2.up * 1000f;
        foreach (Puddle puddle in puddles)
            if (puddle.fire != null && ((Vector2)puddle.fire.transform.position - ear).sqrMagnitude < (best - ear).sqrMagnitude)
                best = puddle.fire.transform.position;
        return best;
    }

    private void Update()
    {
        if (puddles.Count == 0)
        {
            if (crackling != null) crackling.IsOn = false;
            return;
        }
        time += Time.deltaTime;

        bool hits = InteractableObject.HasControl && time >= nextHit;
        if (hits) nextHit = time + SECONDS_BETWEEN_HITS;
        HashSet<Health> burning = hits ? new HashSet<Health>() : null;
        HashSet<RoomProp> props = hits ? new HashSet<RoomProp>() : null;

        for (int i = puddles.Count - 1; i >= 0; i--)
        {
            Puddle puddle = puddles[i];
            if (time < puddle.start) continue;
            if (time > puddle.start + SECONDS)
            {
                Destroy(puddle.fire.gameObject);
                puddles.RemoveAt(i);
                continue;
            }

            if (puddle.fire == null) StartFire(puddle, i % PUDDLES_PER_LIGHT == 0);
            float flicker = GameSettings.ReduceFlashes.IsOn ? 0f : 0.1f * Mathf.Sin(time * 11f + i * 1.7f);
            puddle.fire.transform.localScale = new Vector3(1f - flicker / 2f, 1f + flicker, 1f);
            if (hits) FindBurning(puddle.picture.transform.position, burning, props);
        }

        // Once each, however many puddles somebody touches
        if (!hits) return;
        foreach (RoomProp prop in props)
            if (EndlessDirector.Instance != null) EndlessDirector.Instance.HurtProp(prop, OBJECT_DAMAGE, LevelStats.NOBODY);
        foreach (Health health in burning)
            health.TakeDamage(health.CompareTag("Player") ? PLAYER_DAMAGE : health.CompareTag("Enemy") ? ENEMY_DAMAGE : OBJECT_DAMAGE, LevelStats.NOBODY);
    }

    private void StartFire(Puddle puddle, bool hasLight)
    {
        puddle.picture.sprite = burnt;
        puddle.fire = new GameObject("Fire").AddComponent<SpriteRenderer>();
        // Not below the puddle: those are the children that count
        puddle.fire.transform.position = puddle.picture.transform.position;
        puddle.fire.sprite = flame;
        puddle.fire.sortingOrder = puddle.picture.sortingOrder + 6;
        if (!hasLight) return;

        Light2D glow = puddle.fire.gameObject.AddComponent<Light2D>();
        glow.lightType = Light2D.LightType.Point;
        glow.color = new Color(1f, 0.55f, 0.15f);
        glow.intensity = 0.8f;
        glow.pointLightOuterRadius = 4f;
    }

    private static void FindBurning(Vector2 puddle, HashSet<Health> burning, HashSet<RoomProp> props)
    {
        foreach (Collider2D found in Physics2D.OverlapBoxAll(puddle, Vector2.one * TOUCHES, 0f))
        {
            if (found.TryGetComponent(out RoomProp prop)) props.Add(prop);
            // Enemies also carry a large trigger for noticing players
            if (found.isTrigger || !found.TryGetComponent(out Health health)) continue;
            // Players and enemies have to stand in it, not only touch it
            Vector2 distance = (Vector2)found.transform.position - puddle;
            bool canWalk = found.CompareTag("Player") || found.CompareTag("Enemy");
            if (canWalk && (Mathf.Abs(distance.x) > 0.6f || Mathf.Abs(distance.y) > 0.6f)) continue;
            burning.Add(health);
        }
    }
}
