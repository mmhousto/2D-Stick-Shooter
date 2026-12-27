using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// The lever of a door in the side of the train. At this speed it pulls everything out that is not holding on:
// zombies are gone, players hang in the safety net and get hurt until they walk away from it.
public class SideDoor : InteractableObject
{
    private const float SECONDS_OF_WARNING = 1f;
    private const float SECONDS_OPEN = 5f;
    private const float SECONDS_TO_REST = 9f;
    private const float SECONDS_BETWEEN_HITS = 0.4f;
    private const float BLINKS_PER_SECOND = 3f;
    private const int PLAYER_DAMAGE = 6;
    private const int ENEMY_DAMAGE = 600;
    // Plates and the small one on top take one each
    private const int HITS = 3;
    // This close to the opening nothing helps anymore, in tiles
    private const float EDGE = 1.6f;

    [Tooltip("Everything that is pulled along")]
    public Draft draft;
    [Tooltip("In front of the door, inside the car")]
    public Rect edge;
    [Tooltip("Stays solid when it is open: that is the safety net")]
    public GameObject door;
    public SpriteRenderer warning;

    // How deep the strip in front of the door is. The builder uses the same number.
    public static float EdgeDepth => EDGE;

    private void Awake()
    {
        draft.enabled = false;
        warning.enabled = false;
    }

    // The car is gone, see Coupling
    private void OnDisable()
    {
        if (draft != null) draft.enabled = false;
    }

    protected override void OnActivated()
    {
        StartCoroutine(Open());
    }

    private IEnumerator Open()
    {
        warning.enabled = true;
        Sounds.Play("lever", transform.position, 0.8f);
        for (float time = 0f; time < SECONDS_OF_WARNING; time += Time.deltaTime)
        {
            float swell = GameSettings.ReduceFlashes.IsOn ? 1f : 0.5f - 0.5f * Mathf.Cos(time * BLINKS_PER_SECOND * 2f * Mathf.PI);
            warning.color = new Color(1f, 0.25f, 0.15f, Mathf.Lerp(0.1f, 0.45f, swell));
            yield return null;
        }

        Show(false);
        draft.enabled = true;
        Sounds.Play("door", edge.center);
        float nextHit = 0f;
        for (float time = 0f; time < SECONDS_OPEN; time += Time.deltaTime)
        {
            if (HasControl) ThrowOut();
            if (time >= nextHit)
            {
                nextHit = time + SECONDS_BETWEEN_HITS;
                // Each machine decides about its own player, like the cranes
                Health player = Health.Local;
                if (player != null && !player.IsDead && edge.Contains((Vector2)player.transform.position)) player.TakeDamage(PLAYER_DAMAGE);
            }
            yield return null;
        }
        draft.enabled = false;
        warning.enabled = false;
        Show(true);
        Sounds.Play("door", edge.center, 0.8f, 0.7f);

        yield return new WaitForSeconds(SECONDS_TO_REST);
        MakeUsableAgain();
    }

    private void Show(bool isClosed)
    {
        foreach (SpriteRenderer piece in door.GetComponentsInChildren<SpriteRenderer>()) piece.enabled = isClosed;
        if (door.TryGetComponent(out ShadowCaster2D shadow)) shadow.enabled = isClosed;
    }

    private void ThrowOut()
    {
        // Killing one takes it off the list
        foreach (EnemyAI enemy in new List<EnemyAI>(EnemyPool.instance.Active))
            if (enemy != null && edge.Contains((Vector2)enemy.transform.position) && enemy.TryGetComponent(out Health health))
                for (int i = 0; i < HITS && !health.IsDead; i++) health.TakeDamage(ENEMY_DAMAGE, LevelStats.NOBODY);
    }
}
