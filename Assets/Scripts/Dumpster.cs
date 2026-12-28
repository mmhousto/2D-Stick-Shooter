using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Blocks a gap until somebody shoves it. Then it rolls away, over every zombie in its way, and stays there as cover.
// Always the same distance, so every peer can move its own copy.
public class Dumpster : InteractableObject
{
    // In tiles. The level rules keep this much free, see LevelLayout.DumpsterRoll.
    public const int ROLL = 5;
    private const float SECONDS = 0.9f;
    private const int DAMAGE = 200;

    [Tooltip("Shoved from the right. Only in mirrored rooms of Endless.")]
    public bool rollsLeft;
    [Tooltip("The part that rolls: the picture and the collider")]
    public Rigidbody2D body;

    protected override void OnActivated()
    {
        Sounds.Play("dumpster", body.position);
        StartCoroutine(Roll());
    }

    private IEnumerator Roll()
    {
        BoxCollider2D box = body.GetComponent<BoxCollider2D>();
        HashSet<Health> hit = new HashSet<Health>();
        Vector2 start = body.position, way = (rollsLeft ? Vector2.left : Vector2.right) * ROLL;

        for (float time = 0f; time < SECONDS; time += Time.fixedDeltaTime)
        {
            // Fast at first, then it runs out
            float progress = 1f - time / SECONDS;
            body.MovePosition(start + way * (1f - progress * progress));
            if (HasControl) RunOver(box, hit);
            yield return new WaitForFixedUpdate();
        }
        body.MovePosition(start + way);
        yield return new WaitForFixedUpdate();
        LevelNavMesh.Rebuild();
    }

    // Players are pushed along by the physics, that is enough for them
    private static void RunOver(BoxCollider2D box, HashSet<Health> hit)
    {
        Vector2 size = box.size + Vector2.one * 0.3f;
        foreach (Collider2D found in Physics2D.OverlapBoxAll(box.transform.position, size, 0f))
            if (!found.isTrigger && found.CompareTag("Enemy") && found.TryGetComponent(out Health health) && hit.Add(health))
                health.TakeDamage(DAMAGE, LevelStats.NOBODY);
    }
}
