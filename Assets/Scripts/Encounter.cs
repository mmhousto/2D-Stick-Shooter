using System;
using Unity.Netcode;
using UnityEngine;

// The enemies of one room. They appear once, when a player comes close to the room.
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

    public Rect room;
    [Tooltip("How close a player has to come, in tiles")]
    public float margin = 3f;
    public Spawn[] spawns = new Spawn[0];

    private float nextCheck;

    // Extra enemies per player after the first
    public static int ForTeam(int enemies)
    {
        return Mathf.CeilToInt(enemies * (1f + 0.5f * Mathf.Max(0, Health.Players.Count - 1)));
    }

    private void Update()
    {
        // The server decides in coop
        if (MainManager.players == MainManager.Players.Coop && !NetworkManager.Singleton.IsServer) return;
        if (Time.time < nextCheck) return;
        nextCheck = Time.time + CHECK_INTERVAL;

        foreach (Health player in Health.Players)
        {
            if (player.IsDead || !IsNear(player.transform.position)) continue;
            SpawnAll();
            enabled = false;
            return;
        }
    }

    private bool IsNear(Vector2 position)
    {
        return position.x > room.xMin - margin && position.x < room.xMax + margin
            && position.y > room.yMin - margin && position.y < room.yMax + margin;
    }

    private void SpawnAll()
    {
        if (spawns.Length == 0) return;

        int count = ForTeam(spawns.Length);
        for (int i = 0; i < count; i++)
        {
            Spawn spawn = spawns[i % spawns.Length];
            EnemyAI prefab = spawn.enemy != null ? spawn.enemy : EnemyPool.instance.enemyPrefab;
            EnemyPool.instance.Spawn(prefab, spawn.position);
        }
    }
}
