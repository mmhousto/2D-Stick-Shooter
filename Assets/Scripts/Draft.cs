using System.Collections.Generic;
using UnityEngine;

// Air that carries everybody along: out through an open side door, or against you where the train has no roof.
// Players and enemies ask what it does to them and add it to how they walk.
public class Draft : MonoBehaviour
{
    // Tiles per second towards an opening, close to it and far away. Players walk 5, so they can always get away.
    private const float NEAR = 4.2f, FAR = 1.8f;
    private const float FAR_AWAY = 16f;
    // They do not hold on to anything
    private const float ENEMIES = 1.9f;
    // How far something that stops the wind shelters who is behind it
    private const float SHELTER = 4f;

    private static readonly List<Draft> blowing = new List<Draft>();

    [Tooltip("In the world")]
    public Rect area;
    [Tooltip("Where it goes out. Empty when it blows the same everywhere.")]
    public Rect opening;
    [Tooltip("Only without an opening, in tiles per second")]
    public Vector2 wind;

    [Header("How it looks")]
    [Tooltip("A white square, stretched into streaks of air")]
    public Sprite streak;
    public Material material;
    public int streakOrder;

    private class Streak
    {
        public SpriteRenderer Look;
        public float Age, Seconds;
        public Vector2 Position;
    }

    private const float TILES_PER_STREAK = 9f;
    private const int MOST_STREAKS = 50;

    private Streak[] streaks;
    private SoundLoop howling;

    private void OnEnable()
    {
        blowing.Add(this);
        if (streaks == null) CreateStreaks();
        if (howling == null) howling = SoundLoop.On(this, "wind", opening.width > 0f ? 0.6f : 0.3f, 14f, ear => Sounds.Closest(area, ear));
        howling.IsOn = true;
    }

    private void OnDisable()
    {
        blowing.Remove(this);
        if (howling != null) howling.IsOn = false;
        foreach (Streak air in streaks)
            if (air.Look != null) air.Look.color = Color.clear;
    }

    // In tiles per second. Wind without an opening never does more than mostWind.
    public static Vector2 At(Vector2 position, Collider2D body, bool isEnemy, float mostWind = float.MaxValue)
    {
        Vector2 sum = Vector2.zero;
        foreach (Draft draft in blowing)
            if (draft.area.Contains(position)) sum += draft.opening.width > 0f ? draft.TowardsOpening(position, isEnemy) : mostWind > 0f ? Vector2.ClampMagnitude(draft.Wind(position, body), mostWind) : Vector2.zero;
        return sum;
    }

    private Vector2 TowardsOpening(Vector2 position, bool isEnemy)
    {
        // The closest part of it, so nobody is dragged along it
        Vector2 way = new Vector2(Mathf.Clamp(position.x, opening.xMin + 0.6f, opening.xMax - 0.6f), opening.center.y) - position;
        float distance = way.magnitude;
        if (distance < 0.1f) return Vector2.zero;
        return way / distance * (Mathf.Lerp(NEAR, FAR, distance / FAR_AWAY) * (isEnemy ? ENEMIES : 1f));
    }

    private Vector2 Wind(Vector2 position, Collider2D body)
    {
        return Shot.IsFree(position, position - wind.normalized * SHELTER, body) ? wind : Vector2.zero;
    }

    private void CreateStreaks()
    {
        streaks = new Streak[Mathf.Clamp(Mathf.CeilToInt(area.width * area.height / TILES_PER_STREAK), 10, MOST_STREAKS)];
        for (int i = 0; i < streaks.Length; i++)
        {
            SpriteRenderer look = new GameObject("Air").AddComponent<SpriteRenderer>();
            look.transform.SetParent(transform, false);
            look.sprite = streak;
            look.sharedMaterial = material;
            look.sortingOrder = streakOrder;
            look.color = Color.clear;
            streaks[i] = new Streak { Look = look };
            StartAnew(streaks[i]);
            // Not all at the same time
            streaks[i].Age = Random.value * streaks[i].Seconds;
        }
    }

    private void StartAnew(Streak air)
    {
        air.Age = 0f;
        air.Seconds = Random.Range(0.4f, 0.8f);
        air.Position = new Vector2(Random.Range(area.xMin, area.xMax), Random.Range(area.yMin, area.yMax));
        if (opening.width <= 0f) return;
        // Most of them where it pulls the hardest
        float reach = Random.Range(2f, 10f);
        air.Position.x = Mathf.Clamp(opening.center.x + Random.Range(-reach, reach), area.xMin, area.xMax);
    }

    private void LateUpdate()
    {
        foreach (Streak air in streaks)
        {
            air.Age += Time.deltaTime;
            if (air.Age >= air.Seconds) StartAnew(air);

            Vector2 way = opening.width > 0f ? opening.center - air.Position : wind;
            // Much faster than what it does to people. Speeds up towards an opening.
            air.Position += way * ((opening.width > 0f ? 3.5f : 5f) * Time.deltaTime);
            Transform place = air.Look.transform;
            place.position = new Vector3(air.Position.x, air.Position.y, transform.position.z);
            place.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
            place.localScale = new Vector3(Mathf.Clamp(way.magnitude * 0.35f, 0.3f, 1.6f), 0.05f, 1f);
            // Comes and goes softly
            float strength = Mathf.Sin(Mathf.Clamp01(air.Age / air.Seconds) * Mathf.PI);
            air.Look.color = new Color(0.85f, 0.95f, 1f, area.Contains(air.Position) ? 0.45f * strength : 0f);
        }
    }
}
