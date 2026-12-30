using System;
using System.Reflection;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Creates the special enemies as variants of Enemy.prefab and adds them to the enemy pool.
// Existing prefabs are kept, so balance changes made in the Inspector survive. Delete one to have it recreated.
// Who makes way for whom in a crowd: the lower number of avoidancePriority goes first. Bosses 10, BlastSquare 20, FastSquare 30,
// DupeSquare 40, ZombSquare 50, ShieldedSquare 60. The ones with armor have the number of the enemy they are made from.
public static class EnemyPrefabBuilder
{
    private const string Folder = "Assets/Prefabs/";
    private const string NetworkPrefabsPath = "Assets/DefaultNetworkPrefabs.asset";

    [MenuItem("ZombSquare/Build Enemy Prefabs")]
    private static void Build()
    {
        Material glow = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Default 1.mat");

        EnemyAI fast = GetOrCreate("FastSquare", root =>
        {
            Configure(root, health: 75, damage: 5, xp: 15, speed: 1.6f, new Color(0.08f, 0.68f, 0f));
            root.GetComponent<NavMeshAgent>().acceleration = 12f;
            root.GetComponent<NavMeshAgent>().avoidancePriority = 30;
            Mark(root, "MarkFast");
        });

        EnemyAI duped = GetOrCreate("DupedSquare", root =>
        {
            Configure(root, health: 50, damage: 2, xp: 5, speed: 1.3f, Color.red);
            root.GetComponent<SpriteRenderer>().sharedMaterial = glow;
            root.GetComponent<NavMeshAgent>().avoidancePriority = 40;
            root.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
        });

        EnemyAI dupe = GetOrCreate("DupeSquare", root =>
        {
            Configure(root, health: 100, damage: 5, xp: 10, speed: 1f, Color.red);
            root.GetComponent<SpriteRenderer>().sharedMaterial = glow;
            root.GetComponent<NavMeshAgent>().avoidancePriority = 40;
            root.AddComponent<SplitOnDeath>().splitInto = duped;
            Mark(root, "MarkSplits");
        });

        RegisterNetworkPrefabs(fast, duped, dupe);
        AddToPool(fast, dupe);
        AssetDatabase.SaveAssets();
        Debug.Log("FastSquare, DupeSquare and DupedSquare are ready and in EnemyPool.prefab");
    }

    private static void Configure(GameObject root, int health, int damage, int xp, float speed, Color color)
    {
        root.GetComponent<SpriteRenderer>().color = color;

        // Kept when it is there already, like the prefabs
        string path = $"Assets/Enemies/{root.name}.asset";
        EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<EnemyData>();
            data.health = health;
            data.contactDamage = damage;
            data.xp = xp;
            data.speed = speed;
            AssetDatabase.CreateAsset(data, path);
        }
        root.GetComponent<EnemyAI>().data = data;
    }

    // For players who cannot go by the color, see GameSettings.EnemyMarkings
    private static void Mark(GameObject root, string sprite)
    {
        EnemyAI enemy = root.GetComponent<EnemyAI>();
        enemy.marking = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprites/Enemies/{sprite}.png");
        enemy.markingMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Default.mat");
    }

    private static EnemyAI GetOrCreate(string name, Action<GameObject> setup)
    {
        string path = $"{Folder}{name}.prefab";
        EnemyAI existing = AssetDatabase.LoadAssetAtPath<EnemyAI>(path);
        if (existing != null) return existing;

        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "Enemy.prefab");

        // A preview scene, so nothing touches the scene that is open
        Scene preview = EditorSceneManager.NewPreviewScene();
        try
        {
            GameObject root = (GameObject)PrefabUtility.InstantiatePrefab(source, preview);
            root.name = name;
            root.transform.position = Vector3.zero;
            setup(root);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(preview);
        }

        // Netcode tells prefabs apart by this id, a variant must not keep the one of Enemy.prefab
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        NetworkObject networkObject = asset.GetComponent<NetworkObject>();
        typeof(NetworkObject).GetMethod("OnValidate", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
            ?.Invoke(networkObject, null);
        EditorUtility.SetDirty(networkObject);
        PrefabUtility.SavePrefabAsset(asset);

        if (NetworkId(asset) == NetworkId(source))
            Debug.LogError($"{path} has the same network id as Enemy.prefab. Right-click it, choose Reimport, and check again.");

        return asset.GetComponent<EnemyAI>();
    }

    private static uint NetworkId(GameObject prefab)
    {
        return new SerializedObject(prefab.GetComponent<NetworkObject>()).FindProperty("GlobalObjectIdHash").uintValue;
    }

    // Netcode usually does this on import, but not when that setting is turned off
    private static void RegisterNetworkPrefabs(params EnemyAI[] enemies)
    {
        NetworkPrefabsList list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(NetworkPrefabsPath);
        foreach (EnemyAI enemy in enemies)
        {
            if (!list.Contains(enemy.gameObject)) list.Add(new NetworkPrefab { Prefab = enemy.gameObject });
        }
        EditorUtility.SetDirty(list);
    }

    // On the prefab, so every scene's pool gets them
    private static void AddToPool(EnemyAI fast, EnemyAI dupe)
    {
        GameObject poolPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "ObjectPool/EnemyPool.prefab");
        EnemyPool pool = poolPrefab.GetComponent<EnemyPool>();

        AddType(pool, fast, weight: 3f, minLevel: 1);
        AddType(pool, dupe, weight: 2f, minLevel: 2);
        EditorUtility.SetDirty(pool);
        PrefabUtility.SavePrefabAsset(poolPrefab);
    }

    private static void AddType(EnemyPool pool, EnemyAI prefab, float weight, int minLevel)
    {
        // A deleted and recreated prefab leaves an empty entry behind
        ArrayUtility.Remove(ref pool.specialEnemies, Array.Find(pool.specialEnemies, type => type.prefab == null));
        if (Array.Exists(pool.specialEnemies, type => type.prefab == prefab)) return;

        ArrayUtility.Add(ref pool.specialEnemies, new EnemyPool.EnemyType { prefab = prefab, weight = weight, minLevel = minLevel });
    }
}
