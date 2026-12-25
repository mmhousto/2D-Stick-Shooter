using System.Collections;
using UnityEngine;

// One shot bursts it, and for a while nothing gets through the steam alive. Works once.
public class SteamPipe : InteractableObject
{
    private const float SECONDS = 14f;
    private const float SECONDS_TO_CLEAR = 1.5f;
    private const float SECONDS_BETWEEN_HITS = 0.25f;
    private const int ENEMY_DAMAGE = 40;
    private const int PLAYER_DAMAGE = 5;

    [Tooltip("The picture of the steam, hidden until the pipe bursts. It hurts everybody inside of it.")]
    public SpriteRenderer steam;

    private bool wasHit;

    private void Start()
    {
        steam.enabled = false;
    }

    // Shot at, not used with Interact
    protected override bool CanInteract() => false;

    // Call on the machine that detected the hit. Several pellets hit at once, once is enough.
    public void Burst()
    {
        if (wasHit || WasUsed) return;
        wasHit = true;
        ActivateForEveryone();
    }

    protected override void OnActivated()
    {
        StartCoroutine(Blow());
    }

    private IEnumerator Blow()
    {
        Color color = steam.color;
        steam.enabled = true;
        float nextHit = 0f;
        for (float time = 0f; time < SECONDS + SECONDS_TO_CLEAR; time += Time.deltaTime)
        {
            float density = Mathf.Clamp01((SECONDS + SECONDS_TO_CLEAR - time) / SECONDS_TO_CLEAR);
            float drift = 0.9f + 0.1f * Mathf.Sin(time * 7f);
            steam.color = new Color(color.r, color.g, color.b, color.a * density * drift);

            // What is left while it clears is harmless
            if (HasControl && time < SECONDS && time >= nextHit)
            {
                nextHit = time + SECONDS_BETWEEN_HITS;
                HurtEverybody();
            }
            yield return null;
        }
        steam.enabled = false;
    }

    private void HurtEverybody()
    {
        Bounds area = steam.bounds;
        foreach (Collider2D found in Physics2D.OverlapBoxAll(area.center, area.size, 0f))
        {
            // Enemies also carry a large trigger for noticing players
            if (found.isTrigger || !(found.CompareTag("Player") || found.CompareTag("Enemy"))) continue;
            // Not somebody next to it who only touches it
            Vector2 position = found.transform.position;
            if (position.x < area.min.x || position.x > area.max.x || position.y < area.min.y || position.y > area.max.y) continue;
            if (found.TryGetComponent(out Health health))
                health.TakeDamage(found.CompareTag("Player") ? PLAYER_DAMAGE : ENEMY_DAMAGE, LevelStats.NOBODY);
        }
    }
}
