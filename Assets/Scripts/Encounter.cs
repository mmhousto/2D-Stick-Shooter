using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// The enemies of one room. They appear once, just before a player walks in. Not for who is only on the other side of a wall:
// they would be there far too early, and walk into the traps of their room.
public class Encounter : MonoBehaviour
{
    [Serializable]
    public class Spawn
    {
        public Vector3 position;
        [Tooltip("Empty: the standard enemy")]
        public EnemyAI enemy;
    }

    private const float CHECK_INTERVAL = 0.25f;
    // With this many around, noise brings no further rooms. Coming close to one always does.
    private const int ENOUGH = 50;
    // Appear in any case
    private const int FEWEST = 3;
    private const float PER_EXTRA_PLAYER = 0.5f;

    private static readonly Vector2[] STEPS = { Vector2.up, Vector2.right, Vector2.down, Vector2.left };
    // Shared, only one looks at a time
    private static readonly Queue<(Vector2 place, int steps)> toVisit = new Queue<(Vector2, int)>();
    private static readonly HashSet<Vector2> visited = new HashSet<Vector2>();

    // Those whose enemies have not appeared yet
    private static readonly List<Encounter> waiting = new List<Encounter>();

    public Rect room;
    [Tooltip("How far a player still has to walk to get in, in tiles")]
    public float margin = 3f;
    public Spawn[] spawns = new Spawn[0];
    [Tooltip("Fewer of them appear while this many are around already")]
    public int mostAround = int.MaxValue;

    private float nextCheck;

    private void OnEnable()
    {
        waiting.Add(this);
    }

    private void OnDisable()
    {
        waiting.Remove(this);
    }

    // Server in coop, local in solo. Everything that hears it comes, also from rooms nobody has been to.
    public static void DrawOut(Vector2 noise, float radius)
    {
        // Backwards, those that appear leave the list
        for (int i = waiting.Count - 1; i >= 0 && EnemyPool.instance.CountActive < ENOUGH; i--)
        {
            Rect room = waiting[i].room;
            Vector2 closest = new Vector2(Mathf.Clamp(noise.x, room.xMin, room.xMax), Mathf.Clamp(noise.y, room.yMin, room.yMax));
            if ((closest - noise).sqrMagnitude <= radius * radius) waiting[i].Appear();
        }
        foreach (EnemyAI enemy in EnemyPool.instance.Active)
            if (((Vector2)enemy.transform.position - noise).sqrMagnitude <= radius * radius) enemy.Chase();
    }

    // Extra enemies per player after the first
    public static int ForTeam(int enemies)
    {
        return Mathf.CeilToInt(enemies * TeamFactor);
    }

    public static float TeamFactor => 1f + PER_EXTRA_PLAYER * Mathf.Max(0, Health.Players.Count - 1);

    private void Update()
    {
        // The server decides in coop
        if (MainManager.players == MainManager.Players.Coop && !NetworkManager.Singleton.IsServer) return;
        if (Time.time < nextCheck) return;
        nextCheck = Time.time + CHECK_INTERVAL;

        foreach (Health player in Health.Players)
        {
            if (player.IsDead || !IsNear(player.transform.position) || !CanWalkIn(player.transform.position)) continue;
            Appear();
            return;
        }
    }

    private void Appear()
    {
        SpawnAll();
        enabled = false;
    }

    private bool IsNear(Vector2 position)
    {
        return position.x > room.xMin - margin && position.x < room.xMax + margin
            && position.y > room.yMin - margin && position.y < room.yMax + margin;
    }

    // Tile by tile from the player, around walls and through doors that are open
    private bool CanWalkIn(Vector2 from)
    {
        toVisit.Clear();
        visited.Clear();
        toVisit.Enqueue((from, 0));
        visited.Add(from);
        while (toVisit.Count > 0)
        {
            (Vector2 place, int steps) = toVisit.Dequeue();
            if (room.Contains(place)) return true;
            if (steps >= margin) continue;
            foreach (Vector2 step in STEPS)
            {
                Vector2 next = place + step;
                if (!visited.Contains(next) && Shot.IsFree(place, next))
                {
                    visited.Add(next);
                    toVisit.Enqueue((next, steps + 1));
                }
            }
        }
        return false;
    }

    private void SpawnAll()
    {
        if (spawns.Length == 0) return;

        int count = Mathf.Min(ForTeam(spawns.Length), Mathf.Max(FEWEST, mostAround - EnemyPool.instance.CountActive));
        for (int i = 0; i < count; i++)
        {
            Spawn spawn = spawns[i % spawns.Length];
            EnemyAI prefab = spawn.enemy != null ? spawn.enemy : EnemyPool.instance.enemyPrefab;
            EnemyPool.instance.Spawn(prefab, spawn.position);
        }
    }
}
