using System.Linq;
using UnityEngine;

// Beams across a doorway. Nobody gets through, touching them hurts, and shots fly right between them:
// it goes off for good once all of its emitters are destroyed.
public class LaserGrid : InteractableObject
{
    private const float SECONDS_BETWEEN_HITS = 0.5f;
    private const int DAMAGE = 10;

    [Tooltip("Things to shoot, each with Health of its own")]
    public GameObject[] emitters = new GameObject[0];

    private float nextHit;

    protected override bool CanInteract() => false;

    private void Awake()
    {
        GetComponent<Collider2D>().excludeLayers = LayerMask.GetMask("Bullet");
        Collider2D body = GetComponent<Collider2D>();
        SoundLoop.On(this, "laser-grid", 0.6f, 10f, ear => body.bounds.ClosestPoint(ear));
    }

    // Destroyed on every peer, so everybody sees it by itself
    private void Update()
    {
        if (!WasUsed && emitters.All(emitter => emitter == null)) Activate();
    }

    protected override void OnActivated()
    {
        Sounds.Play("power-down", Sounds.MiddleOf(gameObject), 0.7f);
        Destroy(gameObject);
        LevelNavMesh.Rebuild();
    }

    // Each machine hurts its own player
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (Time.time < nextHit || !collision.collider.TryGetComponent(out Health health) || health != Health.Local) return;
        nextHit = Time.time + SECONDS_BETWEEN_HITS;
        health.TakeDamage(DAMAGE);
    }
}
