using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NavMeshPlus.Components;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Builds Story Level 1, the Lab, as a graybox from the text map below, using GameScene as the template.
// Edit the map and run ZombSquare > Build Lab Level again to rebuild it.
public static class LabLevelBuilder
{
    private const string TemplatePath = "Assets/Scenes/GameScene.unity";
    private const string LabPath = "Assets/Scenes/Lab.unity";
    private const string LabFolder = "Assets/Scenes/Lab";

    private const string Intro = "The experiment went wrong.\nThe Zombie Virus is loose in the Lab.\nBreak out.";
    private const string FirstObjective = "Escape the containment cell";
    private const string AfterButton = "Find a security keycard";
    private const string AfterKeycard = "Open the security door";
    private const string AfterSecurityDoor = "Get everyone to the exit";
    private const int EnemiesAtOnce = 10;

    // Top row is north. Legend:
    // #  wall              .  floor              (space)  nothing
    // P  player spawn      E  enemy spawn point
    // B  button            D  door the button opens
    // K  keycard           L  door the keycard opens
    // C  crate             X  breakable crate    G  exit area
    private static readonly string[] Map =
    {
        "##################################################",
        "#..........#.............#...........#...........#",
        "#..P....P..#...E....C....#.....E.....#...........#",
        "#..........#.............#...........#...GGGG....#",
        "#..........#.....K.......#...........#...GGGG....#",
        "#..........#.............#...........#...GGGG....#",
        "#....B.....######...######...........#...........#",
        "#..........D.........................L...........#",
        "#..........D.........................L.....E.....#",
        "#..P....P..D.........................L...........#",
        "#..........######...########..X.X..###############",
        "#..........#..............#........#.............#",
        "############....C.....E...#...E....#.....E.......#",
        "           #..............#........X.............#",
        "           #..E....C......#...C....#.......C.....#",
        "           #..............#........#.............#",
        "           ##############################.########",
        "                                     #.....E.#",
        "                                     #.......#",
        "                                     #########",
    };

    private static readonly Color ContainmentDoorColor = new Color(0.45f, 0.5f, 0.55f);
    private static readonly Color SecurityDoorColor = new Color(0.6f, 0.1f, 0.1f);
    private static readonly Color KeycardColor = new Color(1f, 0.85f, 0.1f);
    private static readonly Color ExitColor = new Color(0.1f, 0.8f, 0.3f, 0.35f);

    [MenuItem("ZombSquare/Build Lab Level")]
    private static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if (File.Exists(LabPath) && !EditorUtility.DisplayDialog("Rebuild the Lab?",
                $"This replaces {LabPath} with a fresh copy of the template and the map in LabLevelBuilder.cs. Changes made to the Lab scene by hand will be lost.",
                "Rebuild", "Cancel"))
            return;

        AssetDatabase.DeleteAsset(LabPath);
        if (!AssetDatabase.CopyAsset(TemplatePath, LabPath))
        {
            Debug.LogError($"Could not copy {TemplatePath} to {LabPath}");
            return;
        }

        // Before opening it: Netcode only treats objects as placed in a scene when that scene is in the build list
        AddToBuildSettings();
        Scene scene = EditorSceneManager.OpenScene(LabPath, OpenSceneMode.Single);

        GameObject crate = LoadPrefab("Assets/Prefabs/Environment/Crate.prefab");
        GameObject breakable = LoadPrefab("Assets/Prefabs/Environment/Crate Breakable.prefab");
        GameObject button = LoadPrefab("Assets/Prefabs/Environment/Button.prefab");
        RemoveTemplateProps(scene, crate, breakable, button,
            LoadPrefab("Assets/Prefabs/Environment/Door.prefab"),
            LoadPrefab("Assets/Prefabs/Managers/SpawnPoints.prefab"));

        Tilemap walls = FindAll<Tilemap>(scene).First(t => t.GetComponent<TilemapCollider2D>() != null);
        NavMeshSurface surface = FindAll<NavMeshSurface>(scene).First();
        Transform layout = new GameObject("Lab Layout").transform;
        SceneManager.MoveGameObjectToScene(layout.gameObject, scene);

        Dictionary<char, List<Vector3>> cells = PaintAndCollect(walls);
        Sprite crateSprite = crate.GetComponent<SpriteRenderer>().sprite;
        int crateOrder = crate.GetComponent<SpriteRenderer>().sortingOrder;

        PlacePlayers(scene, Get(cells, 'P'));
        PlaceEnemySpawns(layout, Get(cells, 'E'));
        SetEnemyCount(scene);

        GameObject containmentDoor = BuildDoor(scene, layout, "Containment Door", crate, Get(cells, 'D'), ContainmentDoorColor);
        PlaceButton(scene, layout, button, Get(cells, 'B'), containmentDoor, surface);
        PlaceKeycard(layout, Get(cells, 'K'), crateSprite, crateOrder, surface);
        GameObject securityDoor = BuildDoor(scene, layout, "Security Door", crate, Get(cells, 'L'), SecurityDoorColor);
        PlaceKeycardDoor(layout, Get(cells, 'L'), securityDoor, surface);
        PlaceProps(scene, layout, crate, Get(cells, 'C'));
        PlaceProps(scene, layout, breakable, Get(cells, 'X'));
        PlaceExit(layout, Get(cells, 'G'), crateSprite, crateOrder);

        ObjectiveDisplay story = new GameObject("Level Story").AddComponent<ObjectiveDisplay>();
        story.transform.SetParent(layout, false);
        story.intro = Intro;
        story.firstObjective = FirstObjective;

        RegenerateNetworkIds(scene);
        BakeNavMesh(surface);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log($"Built {LabPath}: {Get(cells, 'E').Count} enemy spawn points, {Get(cells, 'P').Count} player spawns. Story mode now starts here.");
    }

    private static GameObject LoadPrefab(string path)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) throw new FileNotFoundException($"Lab builder needs {path}");
        return prefab;
    }

    private static List<T> FindAll<T>(Scene scene) where T : Component
    {
        return scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).ToList();
    }

    private static List<Vector3> Get(Dictionary<char, List<Vector3>> cells, char key)
    {
        return cells.TryGetValue(key, out List<Vector3> found) ? found : new List<Vector3>();
    }

    // The template's test props, so the Lab starts as an empty room
    private static void RemoveTemplateProps(Scene scene, params GameObject[] prefabs)
    {
        HashSet<GameObject> remove = new HashSet<GameObject>(prefabs);
        foreach (Transform candidate in FindAll<Transform>(scene))
        {
            if (candidate == null) continue;
            GameObject go = candidate.gameObject;
            if (!PrefabUtility.IsOutermostPrefabInstanceRoot(go)) continue;
            if (remove.Contains(PrefabUtility.GetCorrespondingObjectFromSource(go))) Object.DestroyImmediate(go);
        }
    }

    // Walls go on the tilemap, everything else is returned by its map letter as world positions
    private static Dictionary<char, List<Vector3>> PaintAndCollect(Tilemap walls)
    {
        TileBase wallTile = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Sprites/Square.asset");
        Dictionary<char, List<Vector3>> cells = new Dictionary<char, List<Vector3>>();

        int height = Map.Length;
        int width = Map.Max(row => row.Length);
        Vector2Int origin = new Vector2Int(-width / 2, -height / 2);

        walls.ClearAllTiles();
        for (int row = 0; row < height; row++)
        {
            for (int column = 0; column < Map[row].Length; column++)
            {
                char letter = Map[row][column];
                if (letter == ' ') continue;

                Vector3Int cell = new Vector3Int(column + origin.x, height - 1 - row + origin.y, 0);
                if (letter == '#')
                {
                    walls.SetTile(cell, wallTile);
                    continue;
                }
                if (letter == '.') continue;

                if (!cells.ContainsKey(letter)) cells[letter] = new List<Vector3>();
                cells[letter].Add(walls.GetCellCenterWorld(cell));
            }
        }

        walls.CompressBounds();
        PrefabUtility.RecordPrefabInstancePropertyModifications(walls);
        return cells;
    }

    private static void PlacePlayers(Scene scene, List<Vector3> spawns)
    {
        if (spawns.Count == 0) throw new System.InvalidOperationException("The Lab map needs at least one P");

        Transform[] spawnPoints = FindAll<NetworkGameManager>(scene).First().spawnPoints;
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            spawnPoints[i].position = spawns[i % spawns.Count];
            PrefabUtility.RecordPrefabInstancePropertyModifications(spawnPoints[i]);
        }
    }

    private static void PlaceEnemySpawns(Transform layout, List<Vector3> spawns)
    {
        GameObject spawner = new GameObject("Enemy Spawn Points");
        spawner.transform.SetParent(layout, false);
        spawner.AddComponent<EnemySpawner>();

        foreach (Vector3 position in spawns)
        {
            GameObject point = new GameObject("SpawnPoint") { tag = "SpawnPoint" };
            point.transform.SetParent(spawner.transform, false);
            point.transform.position = position;
        }
    }

    private static void SetEnemyCount(Scene scene)
    {
        EnemyPool pool = FindAll<EnemyPool>(scene).First();
        pool.spawnAmount = EnemiesAtOnce;
        PrefabUtility.RecordPrefabInstancePropertyModifications(pool);
    }

    private static GameObject BuildDoor(Scene scene, Transform layout, string name, GameObject crate, List<Vector3> cells, Color color)
    {
        GameObject door = new GameObject(name);
        door.transform.SetParent(layout, false);

        foreach (Vector3 position in cells)
        {
            GameObject block = (GameObject)PrefabUtility.InstantiatePrefab(crate, scene);
            block.transform.SetParent(door.transform, false);
            block.transform.position = position;
            SpriteRenderer sprite = block.GetComponent<SpriteRenderer>();
            sprite.color = color;
            PrefabUtility.RecordPrefabInstancePropertyModifications(sprite);
        }
        return door;
    }

    private static void PlaceButton(Scene scene, Transform layout, GameObject buttonPrefab, List<Vector3> cells, GameObject door, NavMeshSurface surface)
    {
        foreach (Vector3 position in cells)
        {
            GameObject button = (GameObject)PrefabUtility.InstantiatePrefab(buttonPrefab, scene);
            button.transform.SetParent(layout, false);
            button.transform.position = position;

            MyButton logic = button.GetComponent<MyButton>();
            if (logic == null) logic = button.AddComponent<MyButton>();
            logic.door = door;
            logic.surface = surface;
            logic.objectiveAfter = AfterButton;
            PrefabUtility.RecordPrefabInstancePropertyModifications(logic);
        }
    }

    private static void PlaceKeycard(Transform layout, List<Vector3> cells, Sprite sprite, int order, NavMeshSurface surface)
    {
        foreach (Vector3 position in cells)
        {
            GameObject keycard = new GameObject("Security Keycard");
            keycard.transform.SetParent(layout, false);
            keycard.transform.position = position;
            keycard.transform.localScale = new Vector3(0.5f, 0.35f, 1f);

            SpriteRenderer renderer = keycard.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = KeycardColor;
            renderer.sortingOrder = order + 1;

            // About one tile wide, so players do not have to stand exactly on it
            BoxCollider2D area = keycard.AddComponent<BoxCollider2D>();
            area.isTrigger = true;
            area.size = new Vector2(2f, 2.86f);

            Keycard logic = keycard.AddComponent<Keycard>();
            logic.surface = surface;
            logic.objectiveAfter = AfterKeycard;
        }
    }

    // A trigger one tile deeper than the door on each side, where players stand to use the keycard
    private static void PlaceKeycardDoor(Transform layout, List<Vector3> cells, GameObject door, NavMeshSurface surface)
    {
        if (cells.Count == 0) return;

        Bounds bounds = new Bounds(cells[0], Vector3.one);
        foreach (Vector3 position in cells) bounds.Encapsulate(new Bounds(position, Vector3.one));

        GameObject panel = new GameObject("Security Door Panel");
        panel.transform.SetParent(layout, false);
        panel.transform.position = bounds.center;

        BoxCollider2D area = panel.AddComponent<BoxCollider2D>();
        area.isTrigger = true;
        area.size = new Vector2(bounds.size.x + 2f, bounds.size.y + 2f);

        KeycardDoor logic = panel.AddComponent<KeycardDoor>();
        logic.door = door;
        logic.surface = surface;
        logic.objectiveAfter = AfterSecurityDoor;
    }

    private static void PlaceProps(Scene scene, Transform layout, GameObject prefab, List<Vector3> cells)
    {
        foreach (Vector3 position in cells)
        {
            GameObject prop = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            prop.transform.SetParent(layout, false);
            prop.transform.position = position;
        }
    }

    private static void PlaceExit(Transform layout, List<Vector3> cells, Sprite sprite, int order)
    {
        if (cells.Count == 0) throw new System.InvalidOperationException("The Lab map needs a G exit area");

        Bounds bounds = new Bounds(cells[0], Vector3.one);
        foreach (Vector3 position in cells) bounds.Encapsulate(new Bounds(position, Vector3.one));

        GameObject exit = new GameObject("Lab Exit");
        exit.transform.SetParent(layout, false);
        exit.transform.position = bounds.center;
        exit.transform.localScale = new Vector3(bounds.size.x, bounds.size.y, 1f);

        SpriteRenderer renderer = exit.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = ExitColor;
        renderer.sortingOrder = order - 1;

        exit.AddComponent<BoxCollider2D>().isTrigger = true;
        exit.AddComponent<LevelExit>();
    }

    // In-scene network objects carry an id made from their scene, which changed with the copy
    private static void RegenerateNetworkIds(Scene scene)
    {
        MethodInfo onValidate = typeof(NetworkObject).GetMethod("OnValidate", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        foreach (NetworkObject networkObject in FindAll<NetworkObject>(scene))
        {
            onValidate?.Invoke(networkObject, null);
            EditorUtility.SetDirty(networkObject);
            PrefabUtility.RecordPrefabInstancePropertyModifications(networkObject);
        }
    }

    // Saved next to the scene, the copy still points at GameScene's
    private static void BakeNavMesh(NavMeshSurface surface)
    {
        surface.BuildNavMesh();

        if (!AssetDatabase.IsValidFolder(LabFolder)) AssetDatabase.CreateFolder("Assets/Scenes", "Lab");
        string path = $"{LabFolder}/NavMesh-Navigation.asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(surface.navMeshData, path);
        EditorUtility.SetDirty(surface);
        PrefabUtility.RecordPrefabInstancePropertyModifications(surface);
    }

    private static void AddToBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();
        if (scenes.Any(s => s.path == LabPath)) return;

        scenes.Add(new EditorBuildSettingsScene(LabPath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
