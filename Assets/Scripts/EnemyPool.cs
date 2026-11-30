using Unity.Netcode;
using UnityEngine;
using UnityEngine.Pool;

// Coop: only the server pools. Clients receive enemies through Spawn/Despawn.
public class EnemyPool : NetworkBehaviour
{
    public static EnemyPool instance;

    public EnemyAI enemyPrefab;
    public ObjectPool<EnemyAI> enemyPool;

    public int spawnAmount = 20;
    public int spawnMax = 100;

    private void Awake()
    {
        instance = this;
        enemyPool = new ObjectPool<EnemyAI>(CreateObject, OnGet, OnRelease, OnEnd, false, spawnAmount, spawnMax);
    }

    private EnemyAI CreateObject()
    {
        return Instantiate(enemyPrefab);
    }

    public EnemyAI Spawn(Vector3 position)
    {
        EnemyAI enemy = enemyPool.Get();
        enemy.agent.enabled = false;
        enemy.transform.position = position;
        enemy.agent.enabled = true;

        // Spawned after positioning so clients never see it at its old spot
        if (MainManager.players == MainManager.Players.Coop)
            enemy.GetComponent<NetworkObject>().Spawn(true);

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
