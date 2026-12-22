using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NavMeshPlus.Components;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

// Turns a LevelDefinition into a graybox scene, using GameScene as the template.
// To change a level edit its definition (Assets/Editor/Levels) and run its menu item again.
public static class LevelBuilder
{
    private const string TemplatePath = "Assets/Scenes/GameScene.unity";
    private const string Environment = "Assets/Prefabs/Environment/";
    private const int NotWalkable = 1;
    private const int BreakableHealth = 75;
    private const int BarrelHealth = 25;
    // Floor around the walls, so the edge of the level never shows the empty background
    private const float FloorMargin = 15f;

    private static readonly Color ContainmentDoorColor = new Color(0.7f, 0.85f, 1f);
    private static readonly Color SecurityDoorColor = new Color(1f, 0.15f, 0.15f);
    private static readonly Color PowerDoorColor = new Color(1f, 0.85f, 0.1f);
    private static readonly Color LockdownDoorColor = new Color(1f, 0.45f, 0f);
    private static readonly Color DoorStripeColor = new Color(0.05f, 0.05f, 0.05f);
    private static readonly Color KeycardColor = new Color(1f, 0.85f, 0.1f);
    private static readonly Color ExitColor = new Color(0.1f, 0.8f, 0.3f, 0.35f);
    private static readonly Color BarrelColor = new Color(0.9f, 0.25f, 0.1f);
    private static readonly Color BarrelRimColor = new Color(0.35f, 0.07f, 0.03f);
    private static readonly Color CrackedWallColor = new Color(0.55f, 0.5f, 0.45f);
    private static readonly Color SwitchColor = new Color(0.75f, 0.6f, 0.1f);
    private static readonly Color HealthStationColor = new Color(0.2f, 0.9f, 0.4f);
    private static readonly Color TerminalColor = new Color(0.2f, 0.7f, 1f);
    private static readonly Color CacheColor = new Color(0.7f, 0.4f, 1f);

    [MenuItem("ZombSquare/Build Lab Level")]
    private static void BuildLab()
    {
        Build(LabLevel.Create());
    }

    private static void Build(LevelDefinition level)
    {
        List<string> problems = level.Validate();
        if (!Mathf.Approximately(Explosion.RADIUS, LevelLayout.BlastRadius)) problems.Add("Explosion.RADIUS and LevelLayout.BlastRadius differ");
        if (problems.Count > 0)
        {
            Debug.LogError($"{level.Name} was not built:\n{string.Join("\n", problems)}");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (File.Exists(level.ScenePath) && !EditorUtility.DisplayDialog($"Rebuild {level.Name}?",
                $"This replaces {level.ScenePath} with a fresh copy of the template and the map of {level.Name}. Changes made to the scene by hand will be lost.",
                "Rebuild", "Cancel"))
            return;

        new Run(level).Build();
    }

    // One build, so the helpers can share the scene and the prefabs
    private class Run
    {
        private readonly LevelDefinition level;
        private readonly LevelLayout layout;
        private Scene scene;
        private Transform root;
        private Tilemap walls;
        private GameObject cratePrefab;
        private GameObject breakablePrefab;
        private Sprite square;
        private Sprite circle;
        private Material unlit;
        private int order;

        public Run(LevelDefinition level)
        {
            this.level = level;
            layout = level.Layout;
        }

        public void Build()
        {
            cratePrefab = Load<GameObject>(Environment + "Crate.prefab");
            breakablePrefab = Load<GameObject>(Environment + "Crate Breakable.prefab");
            GameObject buttonPrefab = Load<GameObject>(Environment + "Button.prefab");
            square = cratePrefab.GetComponent<SpriteRenderer>().sprite;
            order = cratePrefab.GetComponent<SpriteRenderer>().sortingOrder;

            circle = Load<Sprite>("Assets/Sprites/Circle.png");
            unlit = Load<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");

            // Before replacing the scene, so a missing prefab cannot leave a half built level
            EnemyAI fast = Load<GameObject>("Assets/Prefabs/FastSquare.prefab").GetComponent<EnemyAI>();
            EnemyAI dupe = Load<GameObject>("Assets/Prefabs/DupeSquare.prefab").GetComponent<EnemyAI>();

            CopyTemplate();
            RemoveTemplateProps(cratePrefab, breakablePrefab, buttonPrefab,
                Load<GameObject>(Environment + "Door.prefab"),
                Load<GameObject>("Assets/Prefabs/Managers/SpawnPoints.prefab"));

            walls = FindAll<Tilemap>().First(t => t.GetComponent<TilemapCollider2D>() != null);
            root = new GameObject($"{level.Name} Layout").transform;
            SceneManager.MoveGameObjectToScene(root.gameObject, scene);

            PaintWalls();
            CastWallShadows();
            ResizeFloor();
            PlacePlayers();
            PlaceEncounters(fast, dupe);

            PlaceLowCrates();
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.BreakableCrate)) PlaceBreakable("Breakable Crate", cell, BreakableHealth);
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Barrel)) PlaceBarrel(cell);
            foreach (List<LevelLayout.Cell> group in layout.Groups(LevelLayout.CrackedWall))
                BuildBarrier("Cracked Wall", group, CrackedWallColor).AddComponent<CrackedWall>();

            PlaceButton(buttonPrefab);
            PlaceKeycard();
            PlacePower();
            PlaceLockdown();
            PlaceRewardsAndTexts();
            PlaceExit();
            PlaceStory();

            NavMeshSurface surface = FindAll<NavMeshSurface>().First();
            if (surface.GetComponent<LevelNavMesh>() == null) surface.gameObject.AddComponent<LevelNavMesh>();
            RegenerateNetworkIds();
            BakeNavMesh(surface);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"Built {level.ScenePath}: {layout.Width}x{layout.Height} tiles, {layout.Rooms.Length} rooms with enemies.");
        }

        private void CopyTemplate()
        {
            AssetDatabase.DeleteAsset(level.ScenePath);
            if (!AssetDatabase.CopyAsset(TemplatePath, level.ScenePath))
                throw new IOException($"Could not copy {TemplatePath} to {level.ScenePath}");

            // Before opening it: Netcode only treats objects as placed in a scene when that scene is in the build list
            List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();
            scenes.RemoveAll(s => s.path == level.ScenePath);
            scenes.Add(new EditorBuildSettingsScene(level.ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();

            scene = EditorSceneManager.OpenScene(level.ScenePath, OpenSceneMode.Single);
        }

        // The template's test props, so the level starts as an empty room
        private void RemoveTemplateProps(params GameObject[] prefabs)
        {
            foreach (Transform candidate in FindAll<Transform>())
            {
                if (candidate == null || !PrefabUtility.IsOutermostPrefabInstanceRoot(candidate.gameObject)) continue;
                if (prefabs.Contains(PrefabUtility.GetCorrespondingObjectFromSource(candidate.gameObject)))
                    Object.DestroyImmediate(candidate.gameObject);
            }
        }

        private void PaintWalls()
        {
            TileBase wallTile = Load<TileBase>("Assets/Sprites/Square.asset");
            walls.ClearAllTiles();
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Wall)) walls.SetTile(TileOf(cell), wallTile);
            walls.CompressBounds();
            PrefabUtility.RecordPrefabInstancePropertyModifications(walls);
        }

        // The casters in the template are hand drawn around the template's walls, which left shadows
        // where this level has no walls. Every wall gets its own instead.
        private void CastWallShadows()
        {
            foreach (ShadowCaster2D old in FindAll<ShadowCaster2D>())
            {
                old.enabled = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(old);
            }

            Transform parent = Child("Wall Shadows").transform;
            foreach (LevelLayout.Rect rect in layout.WallRects())
            {
                Vector3 first = WorldOf(new LevelLayout.Cell(rect.X, rect.Y));
                Vector3 last = WorldOf(new LevelLayout.Cell(rect.X + rect.Width - 1, rect.Y + rect.Height - 1));

                GameObject wall = new GameObject("Wall Shadow");
                wall.transform.SetParent(parent, false);
                wall.transform.position = (first + last) / 2f;
                // Walls are dark themselves, so light never gives away what is behind them
                CastShadow(wall, new Vector2(rect.Width, rect.Height), ShadowCaster2D.ShadowCastingOptions.CastAndSelfShadow);
            }
        }

        // Walls and doors block light. Crates and barrels never do, so they do not hide what is behind them.
        private static void CastShadow(GameObject target, Vector2 size, ShadowCaster2D.ShadowCastingOptions option)
        {
            ShadowCaster2D caster = target.GetComponent<ShadowCaster2D>();
            if (caster == null) caster = target.AddComponent<ShadowCaster2D>();
            caster.castingOption = option;

            // The outline has no public setter
            SerializedObject data = new SerializedObject(caster);
            Property(data, "m_ShadowCastingSource").intValue = 1; // Shape Editor
            SerializedProperty path = Property(data, "m_ShapePath");
            Vector2 half = size / 2f;
            Vector3[] corners = { new Vector3(-half.x, -half.y), new Vector3(-half.x, half.y), new Vector3(half.x, half.y), new Vector3(half.x, -half.y) };
            path.arraySize = corners.Length;
            for (int i = 0; i < corners.Length; i++) path.GetArrayElementAtIndex(i).vector3Value = corners[i];
            // Any new value makes the caster rebuild its mesh
            Property(data, "m_ShapePathHash").intValue = size.GetHashCode() ^ target.transform.position.GetHashCode();
            data.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.RecordPrefabInstancePropertyModifications(caster);
        }

        private static SerializedProperty Property(SerializedObject data, string name)
        {
            return data.FindProperty(name) ?? throw new MissingFieldException($"ShadowCaster2D no longer has {name}, LevelBuilder.CastShadow needs an update");
        }

        // Enemies can walk where there is floor. The template's covers a whole kilometre, which makes every
        // update of the navigation slow.
        private void ResizeFloor()
        {
            GameObject floorPrefab = Load<GameObject>(Environment + "Floor.prefab");
            Transform floor = FindAll<Transform>().First(t => PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject)
                && PrefabUtility.GetCorrespondingObjectFromSource(t.gameObject) == floorPrefab);

            Vector3 topLeft = WorldOf(new LevelLayout.Cell(0, 0));
            Vector3 bottomRight = WorldOf(new LevelLayout.Cell(layout.Width - 1, layout.Height - 1));
            Vector3 center = (topLeft + bottomRight) / 2f;
            floor.position = new Vector3(center.x, center.y, floor.position.z);
            floor.localScale = new Vector3(layout.Width + FloorMargin * 2f, layout.Height + FloorMargin * 2f, 1f);
            PrefabUtility.RecordPrefabInstancePropertyModifications(floor);
        }

        private void PlacePlayers()
        {
            List<LevelLayout.Cell> spawns = layout.Find(LevelLayout.PlayerSpawn);
            Transform[] spawnPoints = FindAll<NetworkGameManager>().First().spawnPoints;
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                spawnPoints[i].position = WorldOf(spawns[i % spawns.Count]);
                PrefabUtility.RecordPrefabInstancePropertyModifications(spawnPoints[i]);
            }
        }

        private void PlaceEncounters(EnemyAI fast, EnemyAI dupe)
        {
            Transform parent = Child("Encounters").transform;
            foreach (LevelLayout.Room room in layout.Rooms)
            {
                List<Encounter.Spawn> spawns = new List<Encounter.Spawn>();
                void Add(char letter, EnemyAI enemy)
                {
                    foreach (LevelLayout.Cell cell in layout.Find(letter).Where(room.Area.Contains))
                        spawns.Add(new Encounter.Spawn { position = WorldOf(cell), enemy = enemy });
                }
                Add(LevelLayout.Enemy, null);
                Add(LevelLayout.FastEnemy, fast);
                Add(LevelLayout.DupeEnemy, dupe);

                Encounter encounter = new GameObject(room.Name).AddComponent<Encounter>();
                encounter.transform.SetParent(parent, false);
                encounter.spawns = spawns.ToArray();

                Vector2 bottomLeft = WorldOf(new LevelLayout.Cell(room.Area.X, room.Area.Y + room.Area.Height - 1));
                encounter.room = new Rect(bottomLeft - Vector2.one * 0.5f, new Vector2(room.Area.Width, room.Area.Height));
            }
        }

        // Cover you can shoot over and jump across. Enemies climb over them too.
        private void PlaceLowCrates()
        {
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.LowCrate)) Place(cratePrefab, "Low Crate", cell);
        }

        private GameObject PlaceBreakable(string name, LevelLayout.Cell cell, int health)
        {
            GameObject crate = Place(breakablePrefab, name, cell);
            Health durability = crate.GetComponent<Health>();
            durability.maxHealth = health;
            PrefabUtility.RecordPrefabInstancePropertyModifications(durability);

            // They stop enemies until somebody shoots them
            NavMeshModifier area = crate.GetComponent<NavMeshModifier>();
            area.area = NotWalkable;
            PrefabUtility.RecordPrefabInstancePropertyModifications(area);
            return crate;
        }

        private void PlaceBarrel(LevelLayout.Cell cell)
        {
            GameObject barrel = PlaceBreakable("Explosive Barrel", cell, BarrelHealth);
            barrel.AddComponent<ExplosiveBarrel>();

            // The crate's cross
            foreach (SpriteRenderer mark in barrel.GetComponentsInChildren<SpriteRenderer>())
            {
                if (mark.gameObject == barrel) continue;
                mark.enabled = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(mark);
            }

            SpriteRenderer sprite = barrel.GetComponent<SpriteRenderer>();
            sprite.sprite = circle;
            sprite.color = BarrelRimColor;
            PrefabUtility.RecordPrefabInstancePropertyModifications(sprite);

            BoxCollider2D box = barrel.GetComponent<BoxCollider2D>();
            box.enabled = false;
            PrefabUtility.RecordPrefabInstancePropertyModifications(box);
            barrel.AddComponent<CircleCollider2D>().radius = 0.5f;

            // Seen from above: a rim, the lid and its cap
            Decorate(barrel, circle, BarrelColor, Vector2.zero, Vector2.one * 0.8f, 1);
            Decorate(barrel, circle, BarrelRimColor, new Vector2(0.18f, 0.18f), Vector2.one * 0.2f, 2);
        }

        // Doors and cracked walls. Not made from the crate prefab: players can jump over that one,
        // enemies climb it and bullets pass it.
        private GameObject BuildBarrier(string name, List<LevelLayout.Cell> cells, Color color)
        {
            GameObject barrier = Child(name);
            barrier.transform.position = Center(cells);
            foreach (LevelLayout.Cell cell in cells)
            {
                GameObject piece = Shape("Piece", cell, color, Vector2.one, 0);
                piece.transform.SetParent(barrier.transform, true);
                piece.AddComponent<BoxCollider2D>().size = Vector2.one;
                NavMeshModifier area = piece.AddComponent<NavMeshModifier>();
                area.overrideArea = true;
                area.area = NotWalkable;
            }
            CastShadow(barrier, Size(cells), ShadowCaster2D.ShadowCastingOptions.CastShadow);
            return barrier;
        }

        private GameObject BuildDoor(string name, char letter, Color color)
        {
            List<LevelLayout.Cell> cells = layout.Find(letter);
            if (cells.Count == 0) return null;

            // Bright, striped and not affected by light, so it never looks like a piece of wall
            GameObject door = BuildBarrier(name, cells, color);
            Vector2 size = Size(cells);
            bool sideways = size.x >= size.y;
            foreach (SpriteRenderer piece in door.GetComponentsInChildren<SpriteRenderer>())
            {
                piece.sharedMaterial = unlit;
                SpriteRenderer stripe = Decorate(piece.gameObject, square, DoorStripeColor, Vector2.zero, sideways ? new Vector2(0.35f, 1f) : new Vector2(1f, 0.35f), 1);
                stripe.sharedMaterial = unlit;
            }
            return door;
        }

        // A part of the picture only, without a collider
        private SpriteRenderer Decorate(GameObject target, Sprite shape, Color color, Vector2 offset, Vector2 size, int above)
        {
            SpriteRenderer part = new GameObject("Decoration").AddComponent<SpriteRenderer>();
            part.transform.SetParent(target.transform, false);
            part.transform.localPosition = offset;
            part.transform.localScale = new Vector3(size.x, size.y, 1f);
            part.sprite = shape;
            part.sharedMaterial = cratePrefab.GetComponent<SpriteRenderer>().sharedMaterial;
            part.color = color;
            part.sortingOrder = order + above;
            return part;
        }

        private void PlaceButton(GameObject prefab)
        {
            GameObject door = BuildDoor("Containment Door", LevelLayout.ButtonDoor, ContainmentDoorColor);
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Button))
            {
                GameObject button = Place(prefab, "Button", cell);
                MyButton logic = button.GetComponent<MyButton>();
                if (logic == null) logic = button.AddComponent<MyButton>();
                logic.door = door;
                logic.objectiveAfter = level.AfterButton;
                PrefabUtility.RecordPrefabInstancePropertyModifications(logic);
            }
        }

        private void PlaceKeycard()
        {
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Keycard))
                Usable<Keycard>("Security Keycard", cell, KeycardColor, new Vector2(0.5f, 0.35f)).objectiveAfter = level.AfterKeycard;

            GameObject door = BuildDoor("Security Door", LevelLayout.KeycardDoor, SecurityDoorColor);
            if (door == null) return;

            // Reaches one tile past the door on each side, where players stand to use the keycard
            List<LevelLayout.Cell> cells = layout.Find(LevelLayout.KeycardDoor);
            GameObject panel = Child("Security Door Panel");
            panel.transform.position = Center(cells);
            BoxCollider2D reach = panel.AddComponent<BoxCollider2D>();
            reach.isTrigger = true;
            reach.size = Size(cells) + Vector2.one * 2f;

            KeycardDoor logic = panel.AddComponent<KeycardDoor>();
            logic.door = door;
            logic.objectiveAfter = level.AfterKeycardDoor;
        }

        private void PlacePower()
        {
            GameObject door = BuildDoor("Power Door", LevelLayout.PowerDoor, PowerDoorColor);
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.PowerSwitch))
            {
                PowerSwitch logic = Usable<PowerSwitch>("Power Switch", cell, SwitchColor, new Vector2(0.6f, 0.8f));
                logic.door = door;
                logic.objectiveWhenPowered = level.AfterPower;
            }
        }

        private void PlaceLockdown()
        {
            GameObject door = BuildDoor("Lockdown Door", LevelLayout.LockdownDoor, LockdownDoorColor);
            if (door == null) return;

            // Apart from the terminal: coop finds interactables by their position
            RemoteDoor exit = Child("Lockdown Exit").AddComponent<RemoteDoor>();
            exit.transform.position = door.transform.position;
            exit.door = door;
            exit.objectiveAfter = level.AfterLockdown;

            Transform parent = Child("Lockdown Spawns").transform;
            List<Transform> spawnPoints = new List<Transform>();
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.LockdownSpawn))
            {
                Transform point = new GameObject("Spawn").transform;
                point.SetParent(parent, false);
                point.position = WorldOf(cell);
                spawnPoints.Add(point);
            }

            LockdownTerminal terminal = Usable<LockdownTerminal>("Lockdown Terminal", layout.Find(LevelLayout.LockdownTerminal)[0], LockdownDoorColor, new Vector2(0.9f, 0.7f));
            terminal.exit = exit;
            terminal.spawnPoints = spawnPoints.ToArray();
            terminal.waves = level.LockdownWaves;
            terminal.objectiveAfter = level.DuringLockdown;
        }

        private void PlaceRewardsAndTexts()
        {
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.HealthStation))
                Usable<HealthStation>("Health Station", cell, HealthStationColor, new Vector2(0.8f, 0.8f));
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Cache))
                Usable<ResearchCache>("Research Cache", cell, CacheColor, new Vector2(0.6f, 0.6f));

            List<LevelLayout.Cell> terminals = layout.Find(LevelLayout.StoryTerminal);
            for (int i = 0; i < terminals.Count; i++)
                Usable<StoryTerminal>("Story Terminal", terminals[i], TerminalColor, new Vector2(0.8f, 0.6f)).log = level.Logs[i];

            List<LevelLayout.Cell> hints = layout.Find(LevelLayout.Hint);
            for (int i = 0; i < hints.Count; i++)
            {
                GameObject area = Child("Hint");
                area.transform.position = WorldOf(hints[i]);
                BoxCollider2D trigger = area.AddComponent<BoxCollider2D>();
                trigger.isTrigger = true;
                trigger.size = new Vector2(5f, 5f);
                area.AddComponent<HintArea>().hint = level.Hints[i];
            }
        }

        private void PlaceExit()
        {
            List<LevelLayout.Cell> cells = layout.Find(LevelLayout.Exit);
            GameObject exit = Child($"{level.Name} Exit");
            exit.transform.position = Center(cells);
            Vector2 size = Size(cells);
            exit.transform.localScale = new Vector3(size.x, size.y, 1f);

            SpriteRenderer sprite = exit.AddComponent<SpriteRenderer>();
            sprite.sprite = square;
            sprite.color = ExitColor;
            sprite.sortingOrder = order - 1;

            exit.AddComponent<BoxCollider2D>().isTrigger = true;
            exit.AddComponent<LevelExit>();
        }

        private void PlaceStory()
        {
            ObjectiveDisplay story = Child("Level Story").AddComponent<ObjectiveDisplay>();
            story.intro = level.Intro;
            story.firstObjective = level.FirstObjective;
        }

        // Something to use: a colored shape with a trigger of about two tiles, so players do not have to stand exactly on it
        private T Usable<T>(string name, LevelLayout.Cell cell, Color color, Vector2 size) where T : InteractableObject
        {
            GameObject usable = Shape(name, cell, color, size, 1);
            BoxCollider2D reach = usable.AddComponent<BoxCollider2D>();
            reach.isTrigger = true;
            reach.size = new Vector2(1.8f / size.x, 1.8f / size.y);
            return usable.AddComponent<T>();
        }

        private GameObject Shape(string name, LevelLayout.Cell cell, Color color, Vector2 size, int above)
        {
            GameObject shape = Child(name);
            shape.transform.position = WorldOf(cell);
            shape.transform.localScale = new Vector3(size.x, size.y, 1f);
            SpriteRenderer sprite = shape.AddComponent<SpriteRenderer>();
            sprite.sprite = square;
            sprite.sharedMaterial = cratePrefab.GetComponent<SpriteRenderer>().sharedMaterial;
            sprite.color = color;
            sprite.sortingOrder = order + above;
            return shape;
        }

        private GameObject Child(string name)
        {
            GameObject child = new GameObject(name);
            child.transform.SetParent(root, false);
            return child;
        }

        private GameObject Place(GameObject prefab, string name, LevelLayout.Cell cell)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            instance.name = name;
            instance.transform.SetParent(root, false);
            instance.transform.position = WorldOf(cell);
            return instance;
        }

        // Map rows go down, the world goes up
        private Vector3Int TileOf(LevelLayout.Cell cell)
        {
            return new Vector3Int(cell.X - layout.Width / 2, layout.Height - 1 - cell.Y - layout.Height / 2, 0);
        }

        private Vector3 WorldOf(LevelLayout.Cell cell)
        {
            return walls.GetCellCenterWorld(TileOf(cell));
        }

        private Vector3 Center(List<LevelLayout.Cell> cells)
        {
            return BoundsOf(cells).center;
        }

        private Vector2 Size(List<LevelLayout.Cell> cells)
        {
            return BoundsOf(cells).size;
        }

        private Bounds BoundsOf(List<LevelLayout.Cell> cells)
        {
            Bounds bounds = new Bounds(WorldOf(cells[0]), Vector3.one);
            foreach (LevelLayout.Cell cell in cells) bounds.Encapsulate(new Bounds(WorldOf(cell), Vector3.one));
            return bounds;
        }

        private List<T> FindAll<T>() where T : Component
        {
            return scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<T>(true)).ToList();
        }

        // In-scene network objects carry an id made from their scene, which changed with the copy
        private void RegenerateNetworkIds()
        {
            MethodInfo onValidate = typeof(NetworkObject).GetMethod("OnValidate", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (NetworkObject networkObject in FindAll<NetworkObject>())
            {
                onValidate?.Invoke(networkObject, null);
                EditorUtility.SetDirty(networkObject);
                PrefabUtility.RecordPrefabInstancePropertyModifications(networkObject);
            }
        }

        // Saved next to the scene, the copy still points at the template's
        private void BakeNavMesh(NavMeshSurface surface)
        {
            surface.BuildNavMesh();

            string scenes = Path.GetDirectoryName(level.ScenePath).Replace('\\', '/');
            string folder = $"{scenes}/{level.Name}";
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(scenes, level.Name);
            string path = $"{folder}/NavMesh-Navigation.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(surface.navMeshData, path);
            EditorUtility.SetDirty(surface);
            PrefabUtility.RecordPrefabInstancePropertyModifications(surface);
        }
    }

    private static T Load<T>(string path) where T : Object
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null) throw new FileNotFoundException($"The level builder needs {path}");
        return asset;
    }
}
