using UnityEngine;

// Fills a room with gas from the start. It hurts everybody in there, also zombies, until somebody closes the valve.
public class GasValve : InteractableObject
{
    private const float SECONDS_BETWEEN_HITS = 0.5f;
    private const int DAMAGE = 5;
    private const float SECONDS_TO_CLEAR = 1.5f;

    [Tooltip("The picture of the gas. It hurts everybody inside of it, so resize this to change the area.")]
    public SpriteRenderer gas;

    private bool isClosed;
    private float nextHit;
    private float density = 1f;
    private Color color;
    private SoundLoop hiss;

    private void Start()
    {
        color = gas.color;
        Bounds area = gas.bounds;
        hiss = SoundLoop.On(this, "steam", 0.25f, 14f, ear => area.ClosestPoint(ear));
    }

    protected override void OnActivated()
    {
        isClosed = true;
        Sounds.Play("clang", transform.position, 0.5f);
        hiss.IsOn = false;
    }

    private void Update()
    {
        if (gas == null) return;

        if (isClosed) density -= Time.deltaTime / SECONDS_TO_CLEAR;
        if (density <= 0f)
        {
            Destroy(gas.gameObject);
            gas = null;
            return;
        }

        float drift = 0.85f + 0.15f * Mathf.Sin(Time.time * 1.5f);
        gas.color = new Color(color.r, color.g, color.b, color.a * density * drift);

        // What is left while it clears is harmless
        if (isClosed || !HasControl || Time.time < nextHit) return;
        nextHit = Time.time + SECONDS_BETWEEN_HITS;
        HurtEverybody();
    }

    private void HurtEverybody()
    {
        Bounds area = gas.bounds;
        foreach (Collider2D found in Physics2D.OverlapBoxAll(area.center, area.size, 0f))
        {
            // Enemies also carry a large trigger for noticing players. Crates and barrels do not breathe.
            if (found.isTrigger || !(found.CompareTag("Player") || found.CompareTag("Enemy"))) continue;
            // Not somebody in the doorway who only touches it
            if (!Contains(area, found.transform.position)) continue;
            if (found.TryGetComponent(out Health health)) health.TakeDamage(DAMAGE, LevelStats.NOBODY);
        }
    }

    private static bool Contains(Bounds area, Vector2 position)
    {
        return position.x > area.min.x && position.x < area.max.x && position.y > area.min.y && position.y < area.max.y;
    }
}
