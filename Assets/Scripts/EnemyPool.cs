using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Pool;

// Pools every enemy type. Coop: only the server pools, clients receive enemies through Spawn/Despawn.
public class EnemyPool : NetworkBehaviour
{
    [Serializable]
    public class EnemyType
    {
        public EnemyAI prefab;
        [Tooltip("How often it spawns, relative to the other types")]
        public float weight = 1f;
        [Tooltip("Team level from which it can spawn")]
        public int minLevel = 1;
    }

    public static EnemyPool instance;

    [Tooltip("The standard enemy of this mode. Its speed is the base for all other types.")]
    public EnemyAI enemyPrefab;
    public float enemyWeight = 6f;
    public EnemyType[] specialEnemies = new EnemyType[0];

    public int spawnAmount = 20;
    public int spawnMax = 100;

    // For each player after the first. There are also more enemies then, see Encounter.ForTeam.
    private const float HEALTH_PER_EXTRA_PLAYER = 0.2f;

    // Endless raises it over time
    [NonSerialized] public float healthScale = 1f;

    // Every living enemy. Filled where enemies are spawned: on the server, or in solo.
    public readonly HashSet<EnemyAI> Active = new HashSet<EnemyAI>();

    private readonly Dictionary<EnemyAI, ObjectPool<EnemyAI>> pools = new Dictionary<EnemyAI, ObjectPool<EnemyAI>>();

    public int CountActive => Active.Count;

    // How much health, armor or shield an enemy that spawns now really gets
    public static int Toughen(int amount, float perExtraPlayer = HEALTH_PER_EXTRA_PLAYER)
    {
        float scale = instance != null ? instance.healthScale : 1f;
        return Mathf.RoundToInt(amount * scale * (1f + perExtraPlayer * Mathf.Max(0, Health.Players.Count - 1)));
    }

    private void Awake()
    {
        instance = this;
    }

    public EnemyAI SpawnRandom(Vector3 position)
    {
        return Spawn(PickType(), position);
    }

    public EnemyAI Spawn(EnemyAI prefab, Vector3 position)
    {
        EnemyAI enemy = GetPool(prefab).Get();
        Active.Add(enemy);
        enemy.agent.enabled = false;
        enemy.transform.position = position;
        enemy.agent.enabled = true;

        // Spawned after positioning so clients never see it at its old spot
        if (MainManager.players == MainManager.Players.Coop)
            enemy.GetComponent<NetworkObject>().Spawn(true);

        // Special types adopt the mode's behaviour: in Endless everything chases from the start
        if (enemyPrefab is EndlessEnemy) enemy.Chase();

        return enemy;
    }

    public void Release(EnemyAI enemy)
    {
        Active.Remove(enemy);
        GetPool(enemy.sourcePrefab).Release(enemy);
    }

    // Stays in the scene, but is no enemy anymore
    public void Retire(EnemyAI enemy)
    {
        Active.Remove(enemy);
    }

    private EnemyAI PickType()
    {
        float total = enemyWeight;
        foreach (EnemyType type in specialEnemies)
            if (CanSpawn(type)) total += type.weight;

        float roll = UnityEngine.Random.Range(0f, total) - enemyWeight;
        if (roll < 0f) return enemyPrefab;

        foreach (EnemyType type in specialEnemies)
        {
            if (!CanSpawn(type)) continue;
            roll -= type.weight;
            if (roll < 0f) return type.prefab;
        }
        return enemyPrefab;
    }

    private static bool CanSpawn(EnemyType type)
    {
        return type.prefab != null && type.weight > 0f && XPManager.level >= type.minLevel;
    }

    private ObjectPool<EnemyAI> GetPool(EnemyAI prefab)
    {
        if (!pools.TryGetValue(prefab, out ObjectPool<EnemyAI> pool))
        {
            pool = new ObjectPool<EnemyAI>(() => CreateObject(prefab), OnGet, OnRelease, OnEnd, false, spawnAmount, spawnMax);
            pools.Add(prefab, pool);
        }
        return pool;
    }

    private EnemyAI CreateObject(EnemyAI prefab)
    {
        EnemyAI enemy = Instantiate(prefab);
        enemy.sourcePrefab = prefab;
        enemy.agent.speed = enemyPrefab.GetComponent<UnityEngine.AI.NavMeshAgent>().speed * prefab.data.speed;
        return enemy;
    }

    private void OnGet(EnemyAI enemy)
    {
        enemy.gameObject.SetActive(true);
    }

    private void OnRelease(EnemyAI enemy)
    {
        // Removes it on the clients, the server keeps its instance for reuse
        NetworkObject networkObject = enemy.GetComponent<NetworkObject>();
        if (networkObject.IsSpawned) networkObject.Despawn(false);

        enemy.gameObject.SetActive(false);
    }

    private void OnEnd(EnemyAI enemy)
    {
        if (enemy != null) Destroy(enemy.gameObject);
    }
}
