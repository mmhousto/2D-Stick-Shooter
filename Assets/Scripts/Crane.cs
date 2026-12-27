using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// A console that drops a container onto its marked area. On land it crushes everybody below it and is lifted again.
// In deep water it stays, as a bridge.
public class Crane : InteractableObject
{
    private const float SECONDS_TO_FALL = 1.5f;
    private const float SECONDS_ON_THE_GROUND = 1.5f;
    private const float SECONDS_TO_LIFT = 1.2f;
    // From then until it can be called again
    private const float SECONDS_TO_REST = 8f;
    private const float BLINKS_PER_SECOND = 3f;
    // How much bigger it looks high up
    private const float HIGH = 1.7f;
    private const int ENEMY_DAMAGE = 600;
    private const int PLAYER_DAMAGE = 60;
    // Plates and the small one on top take one each
    private const int HITS = 3;

    private static readonly Color QUIET = new Color(1f, 1f, 1f, 0.75f);
    private static readonly Color DANGER = new Color(1f, 0.25f, 0.15f);

    [Tooltip("In the world")]
    public Rect area;
    public SpriteRenderer mark;
    [Tooltip("Hidden until it is called")]
    public SpriteRenderer container;
    public Collider2D containerCollider;
    [Tooltip("The deep water it closes. None on land.")]
    public GameObject water;
    [Tooltip("Below everybody who walks over it")]
    public int bridgeOrder;

    private Vector3 size;

    private void Awake()
    {
        size = container.transform.localScale;
        container.enabled = false;
        containerCollider.enabled = false;
        mark.color = QUIET;
    }

    protected override void OnActivated()
    {
        StartCoroutine(Drop());
    }

    private IEnumerator Drop()
    {
        container.enabled = true;
        Sounds.Play("beep", transform.position, 0.5f);
        Sounds.Play("crane", area.center, 0.7f);
        for (float time = 0f; time < SECONDS_TO_FALL; time += Time.deltaTime)
        {
            float progress = time / SECONDS_TO_FALL;
            float swell = GameSettings.ReduceFlashes.IsOn ? 1f : 0.5f - 0.5f * Mathf.Cos(time * BLINKS_PER_SECOND * 2f * Mathf.PI);
            mark.color = Color.Lerp(QUIET, DANGER, Mathf.Max(0.4f, swell));
            // Faster and faster
            ShowAt(1f - progress * progress);
            yield return null;
        }
        ShowAt(0f);
        mark.color = QUIET;
        Crush();
        Sounds.Play("container", area.center);

        if (water != null)
        {
            // Everybody walks over it from now on
            container.sortingOrder = bridgeOrder;
            mark.enabled = false;
            Destroy(water);
            LevelNavMesh.Rebuild();
            yield break;
        }

        containerCollider.enabled = true;
        yield return new WaitForSeconds(SECONDS_ON_THE_GROUND);
        containerCollider.enabled = false;
        Sounds.Play("crane", area.center, 0.6f, 1.15f);
        for (float time = 0f; time < SECONDS_TO_LIFT; time += Time.deltaTime)
        {
            ShowAt(time / SECONDS_TO_LIFT);
            yield return null;
        }
        container.enabled = false;
        yield return new WaitForSeconds(SECONDS_TO_REST);
        MakeUsableAgain();
    }

    // From 0 on the ground to 1 out of sight
    private void ShowAt(float height)
    {
        container.transform.localScale = size * Mathf.Lerp(1f, HIGH, height);
        container.color = new Color(1f, 1f, 1f, 1f - height * height * 0.9f);
    }

    private void Crush()
    {
        // Each machine decides about its own player, like the trains
        Health player = Health.Local;
        if (player != null && !player.IsDead && area.Contains((Vector2)player.transform.position)) player.TakeDamage(PLAYER_DAMAGE);

        if (!HasControl) return;
        // Killing one takes it off the list
        foreach (EnemyAI enemy in new List<EnemyAI>(EnemyPool.instance.Active))
            if (enemy != null && area.Contains((Vector2)enemy.transform.position) && enemy.TryGetComponent(out Health health))
                for (int i = 0; i < HITS && !health.IsDead; i++) health.TakeDamage(ENEMY_DAMAGE, LevelStats.NOBODY);
    }
}
