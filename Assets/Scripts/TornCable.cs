using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Hangs into a pool. Now and then the whole pool is under current, it lights up before. A shot at the cable always sets it off,
// almost right away, which is good when the zombies are in the water and nobody else is.
public class TornCable : InteractableObject
{
    // Counted from when it can go off again
    private const float SECONDS_BETWEEN = 6f;
    private const float SECONDS_OF_WARNING = 1.3f;
    // Whoever shoots at it knows what comes
    private const float SECONDS_AFTER_A_SHOT = 0.4f;
    private const float SECONDS_LIVE = 1.4f;
    private const float SECONDS_BETWEEN_HITS = 0.35f;
    // Until it can go off again
    private const float SECONDS_TO_CHARGE = 1f;
    private const int PLAYER_DAMAGE = 8;
    private const int ENEMY_DAMAGE = 40;
    // Rests while nobody is around, in tiles
    private const float WITHIN = 22f;
    private const float FLICKERS_PER_SECOND = 11f;

    private static readonly Color WARNING = new Color(1f, 0.85f, 0.25f, 0.35f);
    private static readonly Color LIVE = new Color(1f, 0.95f, 0.6f, 0.95f);

    public Water pool;
    [Tooltip("Sparks all over the pool, hidden until there is current")]
    public SpriteRenderer[] sparks = new SpriteRenderer[0];

    private float wait;
    // Shot at while it charged, only known where the shot came from. While the water is live one more changes nothing.
    private bool isWaitingToGoOff;
    private bool wasStruck;
    private bool isCharging;

    private void Start()
    {
        // Two cables close to each other take turns
        wait = Mathf.Repeat(transform.position.x * 1.7f, SECONDS_BETWEEN) + 2f;
        Show(Color.clear);
    }

    // Shot at, not used with Interact
    protected override bool CanInteract() => false;

    // Call on the machine that detected the hit
    public void Strike()
    {
        Sounds.Play("spark", transform.position, 0.4f);
        if (WasUsed)
        {
            isWaitingToGoOff = isCharging;
            return;
        }
        isWaitingToGoOff = false;
        NetworkGameManager.StrikeCable(this);
    }

    // Runs on every peer
    public void GoOff()
    {
        if (WasUsed) return;
        wasStruck = true;
        Activate();
    }

    // The server decides when, like for the trains
    private void Update()
    {
        if (WasUsed) return;
        if (isWaitingToGoOff) Strike();
        if (!HasControl || WasUsed) return;
        wait -= Time.deltaTime;
        if (wait > 0f) return;
        wait = SECONDS_BETWEEN;
        if (IsSomebodyNear()) ActivateForEveryone();
    }

    private bool IsSomebodyNear()
    {
        foreach (Health player in Health.Players)
            if (!player.IsDead && ((Vector2)(player.transform.position - transform.position)).sqrMagnitude < WITHIN * WITHIN) return true;
        return false;
    }

    protected override void OnActivated()
    {
        wait = SECONDS_BETWEEN;
        StartCoroutine(Pulse(wasStruck ? SECONDS_AFTER_A_SHOT : SECONDS_OF_WARNING));
        wasStruck = false;
        Sounds.Play("spark", transform.position, 0.6f);
    }

    private IEnumerator Pulse(float warning)
    {
        bool isSteady = GameSettings.ReduceFlashes.IsOn;
        for (float time = 0f; time < warning; time += Time.deltaTime)
        {
            float swell = isSteady ? 1f : 0.55f + 0.45f * Mathf.Sin(time * 12f);
            Show(new Color(WARNING.r, WARNING.g, WARNING.b, WARNING.a * swell));
            yield return null;
        }

        float nextHit = 0f;
        Sounds.Play("zap", transform.position, 0.7f);
        for (float time = 0f; time < SECONDS_LIVE; time += Time.deltaTime)
        {
            bool isDim = !isSteady && Mathf.FloorToInt(time * FLICKERS_PER_SECOND) % 2 == 1;
            Show(new Color(LIVE.r, LIVE.g, LIVE.b, LIVE.a * (isDim ? 0.55f : 1f)));
            // Never the same pattern twice in a row
            foreach (SpriteRenderer spark in sparks) spark.flipX = isDim;
            if (time >= nextHit)
            {
                nextHit = time + SECONDS_BETWEEN_HITS;
                HurtEverybody();
            }
            yield return null;
        }
        Show(Color.clear);

        isCharging = true;
        yield return new WaitForSeconds(SECONDS_TO_CHARGE);
        isCharging = false;
        MakeUsableAgain();
    }

    private void HurtEverybody()
    {
        // Each machine decides about its own player, so nobody is hit who already got out on their screen
        Health player = Health.Local;
        if (player != null && !player.IsDead && pool.Contains(player.transform.position)) player.TakeDamage(PLAYER_DAMAGE);

        if (!HasControl) return;
        // Killing one takes it off the list
        foreach (EnemyAI enemy in new List<EnemyAI>(EnemyPool.instance.Active))
            if (enemy != null && pool.Contains(enemy.transform.position) && enemy.TryGetComponent(out Health health))
                health.TakeDamage(ENEMY_DAMAGE, LevelStats.NOBODY);
    }

    private void Show(Color color)
    {
        foreach (SpriteRenderer spark in sparks)
        {
            spark.enabled = color.a > 0f;
            spark.color = color;
        }
    }
}
