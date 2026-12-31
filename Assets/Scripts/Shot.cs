using System;
using System.Collections.Generic;
using UnityEngine;

// What turrets and the boss fire. Flies straight and slow enough to step aside. Not a network object: every peer flies its own copy
// and only decides about its own player, the server about enemies.
public class Shot : MonoBehaviour
{
    [Serializable]
    public class Look
    {
        public Sprite picture;
        public Material material;
        public Color color = Color.white;
        public float speed = 9f;
        public float radius = 0.2f;
        public int damage = 10;
        [Tooltip("For shots that are not ours: what they do to enemies. 0 flies past them.")]
        public int enemyDamage;
        [Tooltip("Draws it above the floor and below whoever fires it")]
        public int order = 1;
    }

    private const float SECONDS = 5f;
    // Half of a player, who is one tile wide
    private const float PLAYER = 0.5f;

    // Shots are reused. Those of the last scene are gone with it.
    private static readonly Stack<Shot> unused = new Stack<Shot>();
    private static readonly RaycastHit2D[] hits = new RaycastHit2D[16];

    private SpriteRenderer sprite;
    private Look look;
    private Vector2 direction;
    private bool isOurs;
    private Collider2D shooter;
    private Health attacker;
    private float left;

    // Ours hits enemies, the others hit players, and enemies when their look says so. Goes through the collider it is fired from.
    // The attacker is healed by what it does to players, turrets have none.
    public static void Fire(Look look, Vector2 from, Vector2 direction, bool isOurs, Collider2D shooter = null, Health attacker = null)
    {
        Shot shot = null;
        while (shot == null && unused.Count > 0) shot = unused.Pop();
        if (shot == null)
        {
            shot = new GameObject("Shot").AddComponent<Shot>();
            shot.sprite = shot.gameObject.AddComponent<SpriteRenderer>();
        }

        shot.look = look;
        shot.direction = direction.normalized;
        shot.isOurs = isOurs;
        shot.shooter = shooter;
        shot.attacker = attacker;
        shot.left = SECONDS;
        shot.sprite.sprite = look.picture;
        shot.sprite.sharedMaterial = look.material;
        shot.sprite.color = look.color;
        shot.sprite.sortingOrder = look.order;
        shot.transform.position = from;
        shot.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        shot.gameObject.SetActive(true);
    }

    private void Update()
    {
        float distance = look.speed * Time.deltaTime;
        Vector2 from = transform.position;
        left -= Time.deltaTime;

        if (left <= 0f || HitsPlayer(from, distance) || HitsSomething(from, distance)) Stop();
        else transform.position = from + direction * distance;
    }

    private void Stop()
    {
        gameObject.SetActive(false);
        unused.Push(this);
    }

    // Stops at every player, but each machine only hurts its own
    private bool HitsPlayer(Vector2 from, float distance)
    {
        if (isOurs) return false;
        foreach (Health player in Health.Players)
        {
            if (player.IsDead) continue;
            Vector2 toPlayer = (Vector2)player.transform.position - from;
            Vector2 closest = toPlayer - direction * Mathf.Clamp(Vector2.Dot(toPlayer, direction), 0f, distance);
            if (closest.sqrMagnitude > (PLAYER + look.radius) * (PLAYER + look.radius)) continue;

            if (player == Health.Local) player.TakeDamageFrom(attacker, look.damage);
            return true;
        }
        return false;
    }

    private bool HitsSomething(Vector2 from, float distance)
    {
        int count = Cast(from, direction, distance, look.radius);
        for (int i = 0; i < count; i++)
        {
            Collider2D found = hits[i].collider;
            if (found == shooter) continue;
            if (found.CompareTag("Enemy"))
            {
                int damage = isOurs ? look.damage : look.enemyDamage;
                if (damage == 0) continue;
                // Also the small one on top of an enemy
                if (InteractableObject.HasControl)
                {
                    Health enemy = found.GetComponentInParent<Health>();
                    if (enemy != null) enemy.TakeDamage(damage, LevelStats.NOBODY);
                }
                return true;
            }
            if (Blocks(found)) return true;
        }
        return false;
    }

    // Nothing solid in between, seen from one point to the other. Enemies do not count.
    public static bool IsFree(Vector2 from, Vector2 to, Collider2D except = null)
    {
        Vector2 way = to - from;
        int count = Cast(from, way.normalized, way.magnitude, 0.1f);
        for (int i = 0; i < count; i++)
        {
            Collider2D found = hits[i].collider;
            if (found != except && !found.CompareTag("Enemy") && Blocks(found)) return false;
        }
        return true;
    }

    // How far something gets in this direction before a wall, a pillar or the like stops it
    public static float Reach(Vector2 from, Vector2 direction, float distance)
    {
        ContactFilter2D filter = new ContactFilter2D { useTriggers = false };
        // Without the enemies, a crowd would not leave room for the wall behind it
        filter.SetLayerMask(~LayerMask.GetMask("Crate", "Floor", "Bullet", "Player", "Enemy"));
        int count = Physics2D.CircleCast(from, 0.1f, direction, filter, hits, distance);
        for (int i = 0; i < count; i++)
            if (!hits[i].collider.CompareTag("Enemy") && Blocks(hits[i].collider)) distance = Mathf.Min(distance, hits[i].distance);
        return distance;
    }

    private static int Cast(Vector2 from, Vector2 direction, float distance, float radius)
    {
        ContactFilter2D filter = new ContactFilter2D { useTriggers = false };
        // Flies over crates, like the bullets of the players do
        filter.SetLayerMask(~LayerMask.GetMask("Crate", "Floor", "Bullet", "Player"));
        return Physics2D.CircleCast(from, radius, direction, filter, hits, distance);
    }

    // Lasers and water stop people, not shots
    private static bool Blocks(Collider2D found) => !found.CompareTag("Player") && !found.TryGetComponent(out LaserGrid _)
        && !found.TryGetComponent(out DeepWater _);
}
