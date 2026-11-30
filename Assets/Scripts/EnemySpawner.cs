using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] spawns;
    private EnemyPool enemyPool;
    private List<int> spawnedAtIndexes = new List<int>();

    private static bool HasControl => MainManager.players == MainManager.Players.Solo
        || (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer);

    // Start is called before the first frame update
    void Start()
    {
        if (!HasControl) return;

        spawns = GameObject.FindGameObjectsWithTag("SpawnPoint");
        enemyPool = EnemyPool.instance;
    }

    // Update is called once per frame
    void Update()
    {
        if (!HasControl || enemyPool == null || spawns.Length == 0) return;

        if (enemyPool.enemyPool.CountActive < enemyPool.spawnAmount)
        {
            int index = Random.Range(0, spawns.Length);

            // Spawn points attached to a player are destroyed with them
            if (spawns[index] != null && spawnedAtIndexes.Contains(index) == false)
            {
                EnemyAI clone = enemyPool.Spawn(spawns[index].transform.position);
                clone.indexSpawnedAt = index;
                clone.SetSpawner(this);
                spawnedAtIndexes.Add(index);
            }
        }
    }

    public void ResetSpawn(int element)
    {
        // Disabled spawners (dead player) still free their spawn points
        if (gameObject.activeInHierarchy) StartCoroutine(ResetSpawnAfterTime(element));
    }

    IEnumerator ResetSpawnAfterTime(int element)
    {
        yield return new WaitForSeconds(10f);
        spawnedAtIndexes.Remove(element);
    }
}
