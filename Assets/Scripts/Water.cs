using System.Collections.Generic;
using UnityEngine;

// One pool. Shallow water slows down everybody in it, and carries current, see TornCable. Deep water only looks like this,
// DeepWater keeps people out of it.
public class Water : MonoBehaviour
{
    // What is left of the speed of those who wade through it
    private const float SPEED = 0.55f;
    // Zombies are slow already, with less they seem to stand still
    private const float ENEMY_SPEED = 0.75f;
    private const float TILES_PER_RIPPLE = 9f;
    private const int MOST_RIPPLES = 30;
    private const float SECONDS_BETWEEN_STEPS = 0.35f;
    private const int STEP_RIPPLES = 8;

    private static readonly List<Water> shallow = new List<Water>();

    [Tooltip("In the world. Together they are the whole pool.")]
    public Rect[] areas = new Rect[0];
    public bool isDeep;
    [Tooltip("A ring, one tile wide")]
    public Sprite ripple;
    public Material material;
    public int rippleOrder;

    // One ring that grows and fades
    private class Ripple
    {
        public SpriteRenderer Look;
        public float Age, Seconds, Size, Strength;
    }

    private readonly List<Ripple> ripples = new List<Ripple>();
    private readonly List<Ripple> steps = new List<Ripple>();
    private float tiles;
    private float nextStep;
    private int step;
    // Where everybody was at the last ripple, standing still is quiet
    private readonly Dictionary<Health, Vector2> waded = new Dictionary<Health, Vector2>();

    private void OnEnable()
    {
        if (!isDeep) shallow.Add(this);
    }

    private void OnDisable()
    {
        shallow.Remove(this);
    }

    // 1 on dry land
    public static float SpeedAt(Vector2 position, bool isEnemy = false)
    {
        foreach (Water pool in shallow)
            if (pool.Contains(position)) return isEnemy ? ENEMY_SPEED : SPEED;
        return 1f;
    }

    public bool Contains(Vector2 position)
    {
        foreach (Rect area in areas)
            if (area.Contains(position)) return true;
        return false;
    }

    private void Start()
    {
        foreach (Rect area in areas) tiles += area.width * area.height;
        int count = Mathf.Clamp(Mathf.CeilToInt(tiles / TILES_PER_RIPPLE), 2, MOST_RIPPLES);
        for (int i = 0; i < count; i++)
        {
            Ripple ring = Create();
            Drop(ring);
            // Not all at the same time
            ring.Age = Random.value * ring.Seconds;
            ripples.Add(ring);
        }
        SoundLoop.On(this, "water", 0.2f, 12f, ClosestTo);
        if (isDeep) return;
        for (int i = 0; i < STEP_RIPPLES; i++) steps.Add(Create());
    }

    private void Update()
    {
        foreach (Ripple ring in ripples)
        {
            Grow(ring);
            if (ring.Age >= ring.Seconds) Drop(ring);
        }
        foreach (Ripple ring in steps) Grow(ring);
        if (isDeep || Time.time < nextStep) return;

        // Around everybody who wades through it
        nextStep = Time.time + SECONDS_BETWEEN_STEPS;
        foreach (Health player in Health.Players)
            if (!player.IsDead && Contains(player.transform.position))
            {
                Place(steps[step++ % steps.Count], player.transform.position, 0.8f, 1.9f, 0.7f);
                Vector2 position = player.transform.position;
                if (waded.TryGetValue(player, out Vector2 last) && (last - position).sqrMagnitude > 0.04f) Sounds.Play("wade", position, 0.35f);
                waded[player] = position;
            }
    }

    private Vector2 ClosestTo(Vector2 ear)
    {
        Vector2 best = ear;
        float nearest = float.MaxValue;
        foreach (Rect area in areas)
        {
            Vector2 candidate = Sounds.Closest(area, ear);
            float distance = (candidate - ear).sqrMagnitude;
            if (distance >= nearest) continue;
            nearest = distance;
            best = candidate;
        }
        return best;
    }

    private Ripple Create()
    {
        SpriteRenderer look = new GameObject("Ripple").AddComponent<SpriteRenderer>();
        look.transform.SetParent(transform, false);
        look.sprite = ripple;
        look.sharedMaterial = material;
        look.sortingOrder = rippleOrder;
        look.color = Color.clear;
        return new Ripple { Look = look };
    }

    // Somewhere in the pool, bigger parts get more of them
    private void Drop(Ripple ring)
    {
        float at = Random.value * tiles;
        Rect area = areas[0];
        foreach (Rect candidate in areas)
        {
            area = candidate;
            at -= candidate.width * candidate.height;
            if (at <= 0f) break;
        }
        // Stays off the edges
        const float margin = 0.45f;
        Vector2 position = new Vector2(Random.Range(area.xMin + margin, area.xMax - margin), Random.Range(area.yMin + margin, area.yMax - margin));
        Place(ring, position, Random.Range(2f, 3.5f), Random.Range(0.6f, 0.9f), 0.4f);
    }

    private static void Place(Ripple ring, Vector2 position, float seconds, float size, float strength)
    {
        ring.Age = 0f;
        ring.Seconds = seconds;
        ring.Size = size;
        ring.Strength = strength;
        Transform place = ring.Look.transform;
        place.position = new Vector3(position.x, position.y, place.position.z);
    }

    private static void Grow(Ripple ring)
    {
        if (ring.Seconds <= 0f) return;
        ring.Age += Time.deltaTime;
        float progress = Mathf.Clamp01(ring.Age / ring.Seconds);
        ring.Look.transform.localScale = Vector3.one * Mathf.Lerp(0.15f, ring.Size, progress);
        ring.Look.color = new Color(1f, 1f, 1f, ring.Strength * (1f - progress));
    }
}
