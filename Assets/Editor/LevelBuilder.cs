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
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

// Turns a LevelDefinition into a graybox scene, using GameScene as the template.
// To change a level edit its definition (Assets/Editor/Levels) and run its menu item again.
public static partial class LevelBuilder
{
    private const string TemplatePath = "Assets/Scenes/GameScene.unity";
    private const string Environment = "Assets/Prefabs/Environment/";
    private const string WeaponPickupPath = "Assets/Prefabs/Weapon Pickup.prefab";
    private const string AmmoPickupPath = "Assets/Prefabs/Ammo Pickup.prefab";
    // Drawn in Tools/Art, see the readme there. A level can have a folder with its own look, what is not in it comes from the Lab.
    private const string Art = "Assets/Sprites/";
    private const string SharedArt = "Lab";
    private const string LampName = "Street Lamp";
    private const int NotWalkable = 1;
    private const int BreakableHealth = 75;
    private const int BarrelHealth = 25;
    private const int CarHealth = 150;
    private const int NestHealth = 400;
    private const int EmitterHealth = 50;
    // Floor around the walls, so the edge of the level never shows the empty background
    private const float FloorMargin = 15f;

    private static readonly Color ContainmentDoorColor = new Color(0.7f, 0.85f, 1f);
    private static readonly Color SecurityDoorColor = new Color(1f, 0.15f, 0.15f);
    private static readonly Color PowerDoorColor = new Color(1f, 0.85f, 0.1f);
    private static readonly Color LockdownDoorColor = new Color(1f, 0.45f, 0f);
    // The light each object gives off, so it can be told apart from far away
    private static readonly Color ButtonColor = new Color(1f, 0.3f, 0.2f);
    private static readonly Color UsedColor = new Color(0.2f, 0.9f, 0.4f);
    private static readonly Color AlarmColor = new Color(1f, 0.15f, 0.1f);
    private static readonly Color PodColor = new Color(0.25f, 0.9f, 0.6f);
    private static readonly Color NoteColor = new Color(1f, 0.9f, 0.65f);
    private static readonly Color NoteTextColor = new Color(0.17f, 0.2f, 0.28f);
    private static readonly Color ScreenTextColor = new Color(0.6f, 0.9f, 1f);
    private static readonly Color KeycardColor = new Color(1f, 0.85f, 0.1f);
    private static readonly Color SwitchColor = new Color(0.75f, 0.6f, 0.1f);
    private static readonly Color HealthStationColor = new Color(0.2f, 0.9f, 0.4f);
    private static readonly Color TerminalColor = new Color(0.2f, 0.7f, 1f);
    private static readonly Color ValveColor = new Color(0.8f, 0.9f, 0.3f);
    private static readonly Color LampColor = new Color(1f, 0.85f, 0.6f);
    private static readonly Color TrainColor = new Color(0.45f, 0.85f, 1f);
    private static readonly Color SteamColor = new Color(0.9f, 0.95f, 1f);
    private static readonly Color PlateDoorColor = new Color(0.3f, 1f, 0.55f);
    private static readonly Color LaserColor = new Color(1f, 0.15f, 0.15f);
    private static readonly Color HostileColor = new Color(1f, 0.25f, 0.15f);
    private static readonly Color FriendlyColor = new Color(0.2f, 0.9f, 0.4f);
    private static readonly Color CableColor = new Color(1f, 0.85f, 0.3f);
    private static readonly Color CraneColor = new Color(1f, 0.7f, 0.15f);
    private static readonly Color RelicColor = new Color(0.9f, 0.35f, 1f);
    private static readonly Color NestColor = new Color(1f, 0.2f, 0.25f);
    private static readonly Color SideDoorColor = new Color(0.45f, 0.9f, 1f);
    private static readonly Color CouplingColor = new Color(1f, 0.6f, 0.2f);
    // More than what they do to players, but they fire a lot
    private const int GunDamageToEnemies = 25;
    // Less than other turrets for each shot: they hit with most of them, and up to three fire at once
    private const int GunDamageToPlayers = 5;
    // They shoot across the whole field
    private const float GunSpeedOnAField = 26f;
    private static readonly Color ShelterColor = new Color(0.9f, 0.95f, 1f);
    private static readonly Color MineColor = new Color(1f, 0.15f, 0.1f);
    private static readonly Color CacheColor = new Color(0.7f, 0.4f, 1f);

    [MenuItem("ZombSquare/Build Government Lab Level")]
    private static void BuildGovernmentLab()
    {
        Build(GovernmentLabLevel.Create());
    }

    [MenuItem("ZombSquare/Build Blockade Level")]
    private static void BuildBlockade()
    {
        Build(BlockadeLevel.Create());
    }

    [MenuItem("ZombSquare/Build Exclusion Zone Level")]
    private static void BuildExclusionZone()
    {
        Build(ExclusionZoneLevel.Create());
    }

    [MenuItem("ZombSquare/Build Maglev Level")]
    private static void BuildMaglev()
    {
        Build(MaglevLevel.Create());
    }

    [MenuItem("ZombSquare/Build Harbor Level")]
    private static void BuildHarbor()
    {
        Build(HarborLevel.Create());
    }

    [MenuItem("ZombSquare/Build Cure Facility Level")]
    private static void BuildCureFacility()
    {
        Build(CureFacilityLevel.Create());
    }

    [MenuItem("ZombSquare/Build Subway Level")]
    private static void BuildSubway()
    {
        Build(SubwayLevel.Create());
    }

    [MenuItem("ZombSquare/Build Streets Level")]
    private static void BuildStreets()
    {
        Build(StreetsLevel.Create());
    }

    [MenuItem("ZombSquare/Build Quarantine Level")]
    private static void BuildQuarantine()
    {
        Build(QuarantineLevel.Create());
    }

    [MenuItem("ZombSquare/Build Lab Level")]
    private static void BuildLab()
    {
        Build(LabLevel.Create());
    }

    // After a change that every level needs
    [MenuItem("ZombSquare/Build All Story Levels")]
    private static void BuildAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!EditorUtility.DisplayDialog("Rebuild all story levels?", "This replaces the scenes of all story levels with fresh copies made from their maps. Changes made to them by hand will be lost.", "Rebuild all", "Cancel")) return;

        foreach (LevelDefinition level in new[] { LabLevel.Create(), QuarantineLevel.Create(), StreetsLevel.Create(), SubwayLevel.Create(), CureFacilityLevel.Create(), HarborLevel.Create(), MaglevLevel.Create(), ExclusionZoneLevel.Create(), BlockadeLevel.Create(), GovernmentLabLevel.Create() })
            Build(level, false);
    }

    private static void Build(LevelDefinition level, bool asks = true)
    {
        List<string> problems = level.Validate();
        if (!Mathf.Approximately(Explosion.RADIUS, LevelLayout.BlastRadius)) problems.Add("Explosion.RADIUS and LevelLayout.BlastRadius differ");
        if (Dumpster.ROLL != LevelLayout.DumpsterRoll) problems.Add("Dumpster.ROLL and LevelLayout.DumpsterRoll differ");
        if (BossSquare.PhasesOf(level.HasFinalBoss) != level.BossPhases) problems.Add("BossSquare and LevelDefinition.BossPhases differ");
        if (problems.Count > 0)
        {
            Debug.LogError($"{level.Name} was not built:\n{string.Join("\n", problems)}");
            return;
        }

        if (asks && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (asks && File.Exists(level.ScenePath) && !EditorUtility.DisplayDialog($"Rebuild {level.Name}?",
                $"This replaces {level.ScenePath} with a fresh copy of the template and the map of {level.Name}. Changes made to the scene by hand will be lost.",
                "Rebuild", "Cancel"))
            return;

        new Run(level).Build();
    }

    // One build, so the helpers can share the scene and the prefabs
    private partial class Run
    {
        private readonly LevelDefinition level;
        private readonly LevelLayout layout;
        private Scene scene;
        private Transform root;
        private Tilemap walls;
        private GameObject cratePrefab;
        private GameObject breakablePrefab;
        private Material lit;
        private Material unlit;
        private int order;
        private readonly Dictionary<string, Rect> solidParts = new Dictionary<string, Rect>();
        // In tiles
        private const float SHORTEST_SIDE = 0.3f;
        private readonly Dictionary<string, Vector2[]> outlines = new Dictionary<string, Vector2[]>();

        public Run(LevelDefinition level)
        {
            this.level = level;
            layout = level.Layout;
        }

        private void LoadShared()
        {
            cratePrefab = Load<GameObject>(Environment + "Crate.prefab");
            breakablePrefab = Load<GameObject>(Environment + "Crate Breakable.prefab");
            lit = cratePrefab.GetComponent<SpriteRenderer>().sharedMaterial;
            order = cratePrefab.GetComponent<SpriteRenderer>().sortingOrder;
            unlit = Load<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
        }

        public void Build()
        {
            LoadShared();
            GameObject buttonPrefab = Load<GameObject>(Environment + "Button.prefab");

            // Before replacing the scene, so a missing prefab cannot leave a half built level
            GameObject weaponPrefab = Load<GameObject>(WeaponPickupPath);
            GameObject ammoPrefab = Load<GameObject>(AmmoPickupPath);
            Weapon newWeapon = string.IsNullOrEmpty(level.NewWeapon) ? null : Load<Weapon>($"Assets/Weapons/{level.NewWeapon}.asset");
            Weapon[] hiddenWeapons = level.HiddenWeapons.Select(name => Load<Weapon>($"Assets/Weapons/{name}.asset")).ToArray();
            EnemyAI fast = Load<GameObject>("Assets/Prefabs/FastSquare.prefab").GetComponent<EnemyAI>();
            EnemyAI dupe = Load<GameObject>("Assets/Prefabs/DupeSquare.prefab").GetComponent<EnemyAI>();
            EnemyAI armor = Load<GameObject>("Assets/Prefabs/ArmorSquare.prefab").GetComponent<EnemyAI>();
            EnemyAI shielded = Load<GameObject>("Assets/Prefabs/ShieldedSquare.prefab").GetComponent<EnemyAI>();

            BossSquare boss = Load<GameObject>(level.HasFinalBoss ? "Assets/Prefabs/FinalBossSquare.prefab" : "Assets/Prefabs/BossSquare.prefab").GetComponent<BossSquare>();

            CopyTemplate();
            RemoveTemplateProps(cratePrefab, breakablePrefab, buttonPrefab,
                Load<GameObject>(Environment + "Door.prefab"),
                weaponPrefab,
                ammoPrefab,
                Load<GameObject>("Assets/Prefabs/Managers/SpawnPoints.prefab"));

            walls = FindAll<Tilemap>().First(t => t.GetComponent<TilemapCollider2D>() != null);
            root = new GameObject($"{level.Name} Layout").transform;
            SceneManager.MoveGameObjectToScene(root.gameObject, scene);

            PaintWalls();
            CastWallShadows();
            ResizeFloor();
            PaintFloors();
            PlaceDecorations();
            PlacePlayers();
            PlaceEncounters(fast, dupe, armor, shielded);

            PlaceLowObstacles();
            PlaceDesks();
            PlaceMachines();
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.BreakableCrate)) PlaceBreakable("Breakable Crate", cell, BreakableHealth, "CrateBreakable");
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Barrel)) PlaceBarrel(cell);
            foreach (List<LevelLayout.Cell> group in layout.Groups(LevelLayout.CrackedWall))
                BuildBarrier("Cracked Wall", group, Picture("CrackedWall"), Color.white).AddComponent<CrackedWall>();
            foreach (List<LevelLayout.Cell> group in layout.Groups(LevelLayout.Window)) PlaceWindow(group);
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.GasValve)) PlaceGasValve(cell);
            PlaceCars();
            PlaceNests();
            PlaceFuel();
            PlaceDumpsters();
            PlaceStreetLamps();
            PlaceTracks();
            PlaceSteamPipes();
            PlaceFuseBoxes();
            PlaceTurrets();
            PlaceLasers();
            PlacePlates();
            PlaceWater();
            PlaceCranes();
            PlaceContainers();
            PlaceHiddenPassages();
            PlaceSideDoors();
            PlaceWinds();
            PlaceMines();
            PlaceStorm();

            PlaceButton(buttonPrefab);
            PlaceKeycard();
            PlacePower();
            PlaceLockdown(armor, shielded, boss);
            PlaceRewardsAndTexts();
            PlaceWeapons(weaponPrefab, newWeapon, hiddenWeapons, ammoPrefab);
            PlaceExit();
            PlaceStory();
            PlaceLandscape();
            PlaceSecretRooms();
            // Last, it takes everything that stands behind it
            PlaceCouplings();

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
            // Not while the old version is open. The .meta file stays, so the scene keeps its id in the build list.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            File.Copy(TemplatePath, level.ScenePath, true);
            AssetDatabase.ImportAsset(level.ScenePath);

            // Before opening it: Netcode only treats objects as placed in a scene when that scene is in the build list
            List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.All(s => s.path != level.ScenePath))
            {
                scenes.Add(new EditorBuildSettingsScene(level.ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }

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
            walls.ClearAllTiles();
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Wall)) walls.SetTile(TileOf(cell), Load<TileBase>(ArtPath(level.PictureAt(cell, "Wall") + ".asset")));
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
            foreach (LevelLayout.Rect rect in ShadowRects())
            {
                Vector3 first = WorldOf(new LevelLayout.Cell(rect.X, rect.Y));
                Vector3 last = WorldOf(new LevelLayout.Cell(rect.X + rect.Width - 1, rect.Y + rect.Height - 1));

                GameObject wall = new GameObject("Wall Shadow");
                wall.transform.SetParent(parent, false);
                wall.transform.position = (first + last) / 2f;
                CastShadow(wall, new Vector2(rect.Width, rect.Height));
            }
        }

        // Low walls let light pass. What a coupling leaves behind has to have shadows of its own.
        private IEnumerable<LevelLayout.Rect> ShadowRects()
        {
            List<LevelLayout.Cell> cuts = layout.Find(LevelLayout.Coupling);
            return layout.Find(LevelLayout.Wall).Where(c => level.PictureAt(c, "Wall") == "Wall")
                .GroupBy(c => cuts.Count(cut => c.X >= cut.X)).SelectMany(part => LevelLayout.Cover(part.ToList()));
        }

        // For what nobody can see past: walls, doors, pillars, cabinets, cars, containers, generators and dumpsters. Everything behind it is dark.
        // Other things that are too high to jump over only make the floor dark, see LowShadow. What players can jump over or break has none,
        // and neither do nests and pipes. Never casts a shadow on the object itself, that would make its picture black.
        private static void CastShadow(GameObject target, Vector2 size)
        {
            Vector2 half = size / 2f;
            CastShadow(target, new[] { new Vector2(-half.x, -half.y), new Vector2(-half.x, half.y), new Vector2(half.x, half.y), new Vector2(half.x, -half.y) });
        }

        // Not wider than what is drawn, or the floor at its corners would stay lit
        private void CastFittingShadow(GameObject target)
        {
            List<Vector2> outline = OutlineOf(target.GetComponent<SpriteRenderer>().sprite).ToList();
            // Unity moves the sides in a bit, very short ones would not survive that
            while (outline.Count > 4)
            {
                int count = outline.Count;
                List<int> shorts = Enumerable.Range(0, count).Where(i => Vector2.Distance(outline[i], outline[(i + 1) % count]) < SHORTEST_SIDE).ToList();
                if (shorts.Count == 0) break;
                // The corner that takes the least with it
                outline.RemoveAt(shorts.SelectMany(i => new[] { i, (i + 1) % count }).OrderBy(i => CornerSize(outline, i)).First());
            }
            // The other way around, like the ones of the walls
            outline.Reverse();
            CastShadow(target, outline.ToArray());
        }

        private static float CornerSize(List<Vector2> outline, int corner)
        {
            Vector2 before = outline[(corner + outline.Count - 1) % outline.Count] - outline[corner], after = outline[(corner + 1) % outline.Count] - outline[corner];
            return Mathf.Abs(before.x * after.y - before.y * after.x);
        }

        private static void CastShadow(GameObject target, Vector2[] corners)
        {
            ShadowCaster2D caster = target.GetComponent<ShadowCaster2D>();
            if (caster == null) caster = target.AddComponent<ShadowCaster2D>();
            caster.castingOption = ShadowCaster2D.ShadowCastingOptions.CastShadow;

            // The outline has no public setter
            SerializedObject data = new SerializedObject(caster);
            Property(data, "m_ShadowCastingSource").intValue = 1; // Shape Editor
            SerializedProperty path = Property(data, "m_ShapePath");
            path.arraySize = corners.Length;
            for (int i = 0; i < corners.Length; i++) path.GetArrayElementAtIndex(i).vector3Value = corners[i];
            // Any new value makes the caster rebuild its mesh
            Property(data, "m_ShapePathHash").intValue = corners.Aggregate(corners.Length, (hash, corner) => hash * 31 + corner.GetHashCode()) ^ target.transform.position.GetHashCode();
            data.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.RecordPrefabInstancePropertyModifications(caster);
        }

        // As wide as what is drawn there
        private void CastLowShadow(GameObject target, GameObject drawn = null)
        {
            target.AddComponent<LowShadow>().outline = OutlineOf((drawn != null ? drawn : target).GetComponent<SpriteRenderer>().sprite);
        }

        // The farthest points of a picture in 16 directions, in tiles from its middle. The soft shadow around it does not count.
        private Vector2[] OutlineOf(Sprite picture)
        {
            string path = AssetDatabase.GetAssetPath(picture);
            if (outlines.TryGetValue(path, out Vector2[] known)) return known;

            // The imported one cannot be read
            Texture2D pixels = new Texture2D(2, 2);
            pixels.LoadImage(File.ReadAllBytes(path));
            Color32[] colors = pixels.GetPixels32();
            Vector2 tile = new Vector2(pixels.width / picture.bounds.size.x, pixels.height / picture.bounds.size.y);
            Vector2 middle = new Vector2(pixels.width, pixels.height) / 2f;
            List<Vector2> ends = new List<Vector2>();
            for (int y = 0; y < pixels.height; y++)
            {
                int first = 0, last = pixels.width - 1;
                while (first < pixels.width && colors[y * pixels.width + first].a < 128) first++;
                if (first == pixels.width) continue;
                while (colors[y * pixels.width + last].a < 128) last--;
                ends.Add((new Vector2(first + 0.5f, y + 0.5f) - middle) / tile);
                ends.Add((new Vector2(last + 0.5f, y + 0.5f) - middle) / tile);
            }
            Object.DestroyImmediate(pixels);

            Vector2[] outline = Enumerable.Range(0, 16).Select(i => i * Mathf.PI / 8f).Select(angle => new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)))
                .Select(way => ends.OrderByDescending(end => Vector2.Dot(end, way)).First()).Distinct().ToArray();
            outlines.Add(path, outline);
            return outline;
        }

        private static SerializedProperty Property(SerializedObject data, string name)
        {
            return data.FindProperty(name) ?? throw new MissingFieldException($"ShadowCaster2D no longer has {name}, LevelBuilder.CastShadow needs an update");
        }

        // Enemies can walk where there is floor. Black, because the rooms get their own. The template's covers a whole kilometre, which makes every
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

            SpriteRenderer background = floor.GetComponent<SpriteRenderer>();
            background.color = Color.black;
            background.sortingOrder = order - 10;
            PrefabUtility.RecordPrefabInstancePropertyModifications(background);
        }

        // Only pictures, every room gets one that fits it exactly
        private void PaintFloors()
        {
            Transform parent = Child("Floors").transform;
            foreach (LevelDefinition.Floor floor in level.Floors)
            {
                Vector2 size = new Vector2(floor.Area.Width, floor.Area.Height);
                Vector3 first = WorldOf(new LevelLayout.Cell(floor.Area.X, floor.Area.Y));
                Vector3 last = WorldOf(new LevelLayout.Cell(floor.Area.X + floor.Area.Width - 1, floor.Area.Y + floor.Area.Height - 1));

                // Parts of it can have a floor of their own
                int below = floor.HasWalls ? 2 : 0;
                GameObject room = Stretched("Floor", (first + last) / 2f, floor.Picture, SpriteDrawMode.Tiled, size, -5 - below);
                room.transform.SetParent(parent, true);
                Stretched("Edge", room.transform.position, "RoomEdge", SpriteDrawMode.Sliced, size, -4 - below).transform.SetParent(room.transform, true);
            }
            foreach (LevelLayout.Cell cell in level.Thresholds())
                Picture("Threshold", WorldOf(cell), Picture("Threshold"), -5).transform.SetParent(parent, true);
        }

        private void PlaceDecorations()
        {
            if (level.Decorations.Length == 0) return;

            Transform parent = Child("Decorations").transform;
            foreach (LevelDefinition.Decoration decoration in level.Decorations)
            {
                Vector3 position = WorldOf(new LevelLayout.Cell(0, 0)) + new Vector3(decoration.X, -decoration.Y);
                GameObject look = Picture(decoration.Picture, position, Picture(decoration.Picture), -1);
                if (decoration.Upright) look.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                look.transform.SetParent(parent, true);
            }
        }

        // Tiled repeats the picture, Sliced only stretches its middle
        private GameObject Stretched(string name, Vector3 position, string picture, SpriteDrawMode mode, Vector2 size, int above)
        {
            GameObject stretched = Picture(name, position, Picture(picture), above);
            SpriteRenderer sprite = stretched.GetComponent<SpriteRenderer>();
            sprite.drawMode = mode;
            sprite.size = size;
            return stretched;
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

        private static EnemyAI EnemyPrefab(string name) => Load<GameObject>($"Assets/Prefabs/{name}.prefab").GetComponent<EnemyAI>();

        private void PlaceEncounters(EnemyAI fast, EnemyAI dupe, EnemyAI armor, EnemyAI shielded)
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
                Add(LevelLayout.ArmorEnemy, armor);
                Add(LevelLayout.ShieldedEnemy, shielded);
                Add(LevelLayout.BlastEnemy, EnemyPrefab("BlastSquare"));
                Add(LevelLayout.FastArmorEnemy, EnemyPrefab("FastArmorSquare"));
                Add(LevelLayout.DupeArmorEnemy, EnemyPrefab("DupeArmorSquare"));
                Add(LevelLayout.ShieldedArmorEnemy, EnemyPrefab("ShieldedArmorSquare"));

                Encounter encounter = new GameObject(room.Name).AddComponent<Encounter>();
                encounter.transform.SetParent(parent, false);
                encounter.spawns = spawns.ToArray();

                Vector2 bottomLeft = WorldOf(new LevelLayout.Cell(room.Area.X, room.Area.Y + room.Area.Height - 1));
                encounter.room = new Rect(bottomLeft - Vector2.one * 0.5f, new Vector2(room.Area.Width, room.Area.Height));
                // Only to know where it belongs, see PlaceCouplings
                encounter.transform.position = encounter.room.center;
            }
        }

        // Cover you can shoot over and jump across. Enemies climb over them too.
        private void PlaceLowObstacles()
        {
            PlaceLow("Low Crate", LevelLayout.LowCrate, 1, "CrateLow");
            PlaceLow("Barrier", LevelLayout.Barrier, 1, "Barrier");
            PlaceLow("Shelf", LevelLayout.Shelf, 2, "ShelfBoxes", "ShelfChemicals");
            PlaceBeds();
        }

        private void PlaceBeds()
        {
            int next = 0;
            foreach (List<LevelLayout.Cell> cells in layout.Pieces(LevelLayout.BedParts, 2))
            {
                GameObject bed = PlaceFurniture("Bed", cells, LevelLayout.BedParts, next++ % 2 == 0 ? "Bed" : "BedStained");
                if (cells.All(c => layout.At(c) != LevelLayout.Sleeper)) continue;

                // Lies the way the bed does, and moves along with it
                GameObject zombie = Picture("Sleeping Zombie", bed.transform.position, Picture("ZombieAsleep"), 1);
                zombie.transform.rotation = bed.transform.rotation;
                zombie.transform.SetParent(bed.transform, true);
                zombie.AddComponent<SleepingZombie>().usedSprite = Picture("ZombieAwake");
            }
        }

        private void PlaceLow(string name, char letter, int length, params string[] pictures)
        {
            int next = 0;
            foreach (List<LevelLayout.Cell> cells in layout.Pieces(letter.ToString(), length))
                PlaceFurniture(name, cells, letter.ToString(), pictures[next++ % pictures.Length]);
        }

        // Computers go on a desk with a computer, notes on a desk with papers. Other desks take turns.
        private void PlaceDesks()
        {
            List<LevelLayout.Cell> logs = layout.Find(LevelLayout.StoryTerminal);
            int next = 0;
            foreach (List<LevelLayout.Cell> cells in layout.Pieces(LevelLayout.DeskParts, 2))
            {
                bool papers = next++ % 2 == 1;
                int index = logs.FindIndex(cells.Contains);
                if (index >= 0) papers = level.Logs[index].OnPaper;
                GameObject desk = PlaceFurniture("Desk", cells, LevelLayout.Desk.ToString(), papers ? "DeskPapers" : "DeskComputer");
                if (index >= 0) PlaceLog(level.Logs[index], desk);
            }
        }

        private void PlaceLog(LevelDefinition.Log log, GameObject desk)
        {
            StoryTerminal terminal = log.OnPaper
                ? Usable<StoryTerminal>("Note", desk.transform.position + new Vector3(0.2f, 0.03f), "Note", NoteColor, "NoteRead")
                : Usable<StoryTerminal>("Story Terminal", desk.transform.position + new Vector3(-0.04f, 0.15f), "Terminal", TerminalColor, "TerminalRead");
            terminal.log = log.Text;
            terminal.isNote = log.OnPaper;
            terminal.frame = Picture(log.OnPaper ? "NoteFrame" : "ScreenFrame");
            terminal.textColor = log.OnPaper ? NoteTextColor : ScreenTextColor;
            terminal.transform.SetParent(desk.transform, true);
        }

        // One object, so moving it in the scene moves everything. The crates inside do the work, one per tile.
        private GameObject PlaceFurniture(string name, List<LevelLayout.Cell> cells, string letters, string picture)
        {
            Sprite look = Picture(level.PictureAt(cells[0], picture));
            GameObject furniture = Picture(name, Center(cells), look, 0);
            // Side by side the way it is drawn, and no bigger than that. They turn together with it.
            Rect solid = SolidPart(look);
            int part = 0;
            foreach (LevelLayout.Cell cell in cells)
            {
                GameObject crate = Place(cratePrefab, "Collider", cell);
                HidePictures(crate);
                crate.transform.SetParent(furniture.transform, false);
                crate.transform.localPosition = new Vector3(solid.xMin + solid.width * (part + 0.5f) / cells.Count, solid.center.y);
                crate.transform.localScale = new Vector3(solid.width / cells.Count, solid.height, 1f);
                PrefabUtility.RecordPrefabInstancePropertyModifications(crate.transform);
                part++;
            }

            // In a column they are turned, so the arrows on low crates point forward, to the right
            LevelLayout.Cell first = cells[0];
            bool vertical = letters.IndexOf(layout.At(first.X, first.Y - 1)) >= 0 || letters.IndexOf(layout.At(first.X, first.Y + 1)) >= 0;
            LevelDefinition.Placement placement = level.PlacementOf(first);
            furniture.transform.position += Offset(placement);
            furniture.transform.rotation = Quaternion.Euler(0f, 0f, (vertical ? -90f : 0f) + (placement.Turned ? 180f : 0f));
            return furniture;
        }

        // What there is to bump into, in tiles from the middle of the picture. The soft shadow around it does not count.
        private Rect SolidPart(Sprite picture)
        {
            string path = AssetDatabase.GetAssetPath(picture);
            if (solidParts.TryGetValue(path, out Rect known)) return known;

            // The imported one cannot be read
            Texture2D pixels = new Texture2D(2, 2);
            pixels.LoadImage(File.ReadAllBytes(path));
            Color32[] colors = pixels.GetPixels32();
            int left = pixels.width, right = -1, bottom = pixels.height, top = -1;
            for (int i = 0; i < colors.Length; i++)
            {
                if (colors[i].a < 128) continue;
                int x = i % pixels.width, y = i / pixels.width;
                left = Mathf.Min(left, x);
                right = Mathf.Max(right, x);
                bottom = Mathf.Min(bottom, y);
                top = Mathf.Max(top, y);
            }
            Vector2 tile = new Vector2(pixels.width / picture.bounds.size.x, pixels.height / picture.bounds.size.y);
            Vector2 middle = new Vector2(pixels.width, pixels.height) / 2f;
            Rect solid = right < 0 ? new Rect(picture.bounds.min, picture.bounds.size)
                : Rect.MinMaxRect((left - middle.x) / tile.x, (bottom - middle.y) / tile.y, (right + 1 - middle.x) / tile.x, (top + 1 - middle.y) / tile.y);
            Object.DestroyImmediate(pixels);
            solidParts.Add(path, solid);
            return solid;
        }

        private static Vector3 Offset(LevelDefinition.Placement placement)
        {
            return new Vector3(placement.Right, placement.Up);
        }

        private void PlaceMachines()
        {
            string[] pods = { "PodBroken", "PodCracked", "PodBroken", "PodSealed", "PodBroken", "PodCracked" };
            int next = 0;
            foreach (List<LevelLayout.Cell> group in layout.Groups(LevelLayout.Pod))
                Glow(PlaceLow("Containment Pod", group, pods[next++ % pods.Length]), PodColor, 2.5f);
            foreach (List<LevelLayout.Cell> group in layout.Groups(LevelLayout.Generator))
            {
                GameObject generator = PlaceMachine("Generator", group, "Generator");
                CastFittingShadow(generator);
                Glow(generator, SwitchColor, 3f);
            }

            foreach (List<LevelLayout.Cell> group in layout.Groups(LevelLayout.MedicalCabinet)) CastFittingShadow(PlaceMachine("MedicalCabinet", group, "MedicalCabinet"));
            foreach (List<LevelLayout.Cell> group in layout.Groups(LevelLayout.FuseCabinet)) CastFittingShadow(PlaceMachine("FuseCabinet", group, "FuseCabinet"));
            // As high as a wall
            foreach (List<LevelLayout.Cell> group in layout.Groups(LevelLayout.Pillar)) CastFittingShadow(PlaceMachine("Pillar", group, "Pillar"));
        }

        // Nobody can jump over it, but there is room above it
        private GameObject PlaceLow(string name, List<LevelLayout.Cell> cells, string picture)
        {
            GameObject machine = PlaceMachine(name, cells, picture);
            CastLowShadow(machine);
            return machine;
        }

        private GameObject PlaceMachine(string name, List<LevelLayout.Cell> cells, string picture)
        {
            GameObject machine = Picture(name, Center(cells) + Offset(level.PlacementOf(cells[0])), Picture(picture), 0);
            BoxCollider2D box = machine.AddComponent<BoxCollider2D>();
            Rect solid = SolidPart(machine.GetComponent<SpriteRenderer>().sprite);
            box.size = solid.size;
            box.offset = solid.center;
            BlockEnemies(machine);
            return machine;
        }

        private static void BlockEnemies(GameObject target)
        {
            NavMeshModifier area = target.AddComponent<NavMeshModifier>();
            area.overrideArea = true;
            area.area = NotWalkable;
        }

        private GameObject PlaceBreakable(string name, LevelLayout.Cell cell, int health, string picture)
        {
            GameObject crate = Place(breakablePrefab, name, cell);
            Health durability = crate.GetComponent<Health>();
            durability.maxHealth = health;
            PrefabUtility.RecordPrefabInstancePropertyModifications(durability);

            HidePictures(crate);
            SpriteRenderer sprite = crate.GetComponent<SpriteRenderer>();
            sprite.enabled = true;
            sprite.sprite = Picture(picture);
            sprite.color = Color.white;
            PrefabUtility.RecordPrefabInstancePropertyModifications(sprite);

            // They stop enemies until somebody shoots them
            NavMeshModifier area = crate.GetComponent<NavMeshModifier>();
            area.area = NotWalkable;
            PrefabUtility.RecordPrefabInstancePropertyModifications(area);
            return crate;
        }

        private void PlaceBarrel(LevelLayout.Cell cell)
        {
            GameObject barrel = PlaceBreakable("Explosive Barrel", cell, BarrelHealth, "Barrel");
            barrel.AddComponent<ExplosiveBarrel>();

            BoxCollider2D box = barrel.GetComponent<BoxCollider2D>();
            box.enabled = false;
            PrefabUtility.RecordPrefabInstancePropertyModifications(box);
            barrel.AddComponent<CircleCollider2D>().radius = 0.5f;
        }

        private void PlaceCars()
        {
            string[] looks = { "CarBlue", "CarTaxi", "CarWhite", "CarPolice" };
            int next = 0;
            foreach (List<LevelLayout.Cell> cells in layout.Groups(LevelLayout.Car))
            {
                string look = level.PictureAt(cells[0], "Car");
                if (look == "Car") look = looks[next++ % looks.Length];
                GameObject car = PlaceBreakable("Car", cells[0], CarHealth, look);
                car.transform.position = Center(cells) + Offset(level.PlacementOf(cells[0]));

                // Drawn driving to the right
                BoxCollider2D box = car.GetComponent<BoxCollider2D>();
                box.size = new Vector2(4f, 2f);
                CastFittingShadow(car);
                PrefabUtility.RecordPrefabInstancePropertyModifications(box);
                Vector2 size = Size(cells);
                if (size.y > size.x) car.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                Transform bar = car.GetComponentInChildren<Canvas>(true).transform;
                bar.SetPositionAndRotation(car.transform.position + Vector3.up * (size.y / 2f + 0.1f), Quaternion.identity);
                PrefabUtility.RecordPrefabInstancePropertyModifications(bar);
                PrefabUtility.RecordPrefabInstancePropertyModifications(car.transform);

                Car logic = car.AddComponent<Car>();
                logic.wreck = Picture("CarWreck");
                logic.flame = Picture("Fire");
            }
        }

        private void PlaceNests()
        {
            foreach (List<LevelLayout.Cell> cells in layout.Groups(LevelLayout.Nest))
            {
                Vector3 center = Center(cells);
                // Below it, so it is there once the nest is gone
                Picture("Nest Remains", center, Picture("NestDead"), -2);

                GameObject nest = PlaceBreakable("Nest", cells[0], NestHealth, "Nest");
                nest.transform.position = center;
                PrefabUtility.RecordPrefabInstancePropertyModifications(nest.transform);
                BoxCollider2D box = nest.GetComponent<BoxCollider2D>();
                box.size = Size(cells);
                PrefabUtility.RecordPrefabInstancePropertyModifications(box);
                Transform bar = nest.GetComponentInChildren<Canvas>(true).transform;
                bar.position = center + Vector3.up * 1.2f;
                PrefabUtility.RecordPrefabInstancePropertyModifications(bar);
                Glow(nest, NestColor, 4f);

                // The part that moves is apart from the collider
                HidePictures(nest);
                GameObject body = Picture("Body", center, Picture("Nest"), 1);
                body.transform.SetParent(nest.transform, true);

                Nest logic = nest.AddComponent<Nest>();
                logic.body = body.transform;
                logic.room = InWorld(layout.Rooms.First(r => r.Area.Contains(cells[0])).Area);
                logic.exits = layout.NestExits(cells).Select(WorldOf).ToArray();
            }
        }

        private void PlaceFuel()
        {
            foreach (List<LevelLayout.Cell> cells in layout.Groups(LevelLayout.Fuel))
            {
                FuelTrail trail = Child("Fuel Trail").AddComponent<FuelTrail>();
                trail.transform.position = Center(cells);
                trail.flame = Picture("Fire");
                trail.burnt = Picture("FuelBurnt");
                foreach (LevelLayout.Cell cell in cells)
                    Picture("Puddle", WorldOf(cell), Picture("Fuel"), -2).transform.SetParent(trail.transform, true);
            }
        }

        private void PlaceDumpsters()
        {
            foreach (List<LevelLayout.Cell> cells in layout.Groups(LevelLayout.Dumpster))
            {
                Vector2 size = Size(cells);
                Dumpster logic = Child("Dumpster").AddComponent<Dumpster>();
                logic.transform.position = Center(cells);
                logic.rollsLeft = level.DumpstersRollLeft;
                // Can only be shoved from the other side
                BoxCollider2D reach = logic.gameObject.AddComponent<BoxCollider2D>();
                reach.isTrigger = true;
                reach.offset = new Vector2((size.x / 2f + 0.5f) * (logic.rollsLeft ? 1f : -1f), 0f);
                reach.size = new Vector2(1.4f, size.y);

                // Apart from the logic, which has to stay where it is: coop finds interactables by their position
                GameObject body = Picture("Body", logic.transform.position, Picture("Dumpster"), 0);
                body.transform.SetParent(logic.transform, true);
                body.AddComponent<BoxCollider2D>().size = size;
                CastFittingShadow(body);
                BlockEnemies(body);
                logic.body = body.AddComponent<Rigidbody2D>();
                logic.body.bodyType = RigidbodyType2D.Kinematic;
            }
        }

        private void PlaceStreetLamps()
        {
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.StreetLamp))
            {
                GameObject lamp = Picture(LampName, PlaceOf(cell), Picture("StreetLamp"), 0);
                lamp.AddComponent<BoxCollider2D>().size = Vector2.one * 0.6f;
                CastLowShadow(lamp);
                BlockEnemies(lamp);
                Glow(lamp, LampColor, 8f);
            }
        }

        // Every second one runs to the left, and they take turns
        private void PlaceTracks()
        {
            int next = 0;
            foreach (List<LevelLayout.Cell> cells in layout.Groups(LevelLayout.Track))
            {
                int number = next++;
                Vector2 size = Size(cells);
                Train train = Child("Track").AddComponent<Train>();
                Vector3 center = Center(cells);
                train.transform.position = center;
                train.track = new Rect((Vector2)center - size / 2f, size);
                train.toLeft = number % 2 == 1;
                train.firstAfter = 8f + 5f * number;

                Stretched("Rails", center, "Track", SpriteDrawMode.Tiled, size, -3).transform.SetParent(train.transform, true);
                foreach (int side in new[] { -1, 1 })
                {
                    GameObject tunnel = Picture("Tunnel", center + Vector3.right * side * (size.x / 2f - 1f), Picture("TrackTunnel"), -2);
                    tunnel.GetComponent<SpriteRenderer>().flipX = side > 0;
                    tunnel.transform.SetParent(train.transform, true);
                }
                train.edges = new[] { -1, 1 }.Select(side =>
                {
                    GameObject edge = Stretched("Edge", center + Vector3.up * side * (size.y / 2f - 0.125f), "TrackEdge", SpriteDrawMode.Tiled, new Vector2(size.x, 0.25f), -1);
                    edge.transform.SetParent(train.transform, true);
                    SpriteRenderer look = edge.GetComponent<SpriteRenderer>();
                    look.sharedMaterial = unlit;
                    return look;
                }).ToArray();

                // Only shows on its track, so it comes out of one wall and disappears into the other
                SpriteMask mask = Child("Mask").AddComponent<SpriteMask>();
                mask.sprite = Load<Sprite>("Assets/Sprites/Square.png");
                mask.transform.position = center;
                Vector2 maskSize = mask.sprite.bounds.size;
                mask.transform.localScale = new Vector3(size.x / maskSize.x, size.y / maskSize.y, 1f);
                mask.transform.SetParent(train.transform, true);

                PlaceTrain(train);
                // Or it would also show on another track in the same rows, like in the next room of Endless
                SortingGroup own = Child("Only This Track").AddComponent<SortingGroup>();
                own.transform.position = center;
                own.sortingOrder = order + 4;
                own.transform.SetParent(train.transform, true);
                mask.transform.SetParent(own.transform, true);
                train.body.SetParent(own.transform, true);
            }
        }

        // Three cars, with the front of the first one at the origin
        private void PlaceTrain(Train train)
        {
            const int cars = 3;
            float behind = train.toLeft ? 1f : -1f;
            train.body = Child("Train").transform;
            train.body.position = train.transform.position;
            train.body.SetParent(train.transform, true);
            for (int i = 0; i < cars; i++)
            {
                Sprite picture = Picture(i == 0 ? "TrainFront" : "TrainCar");
                float width = picture.bounds.size.x;
                train.length = cars * width;
                GameObject car = Picture("Car", train.body.position + Vector3.right * behind * width * (i + 0.5f), picture, 4);
                SpriteRenderer look = car.GetComponent<SpriteRenderer>();
                look.flipX = train.toLeft;
                look.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                Glow(car, TrainColor, 5f);
                car.transform.SetParent(train.body, true);
            }
            GameObject headlight = Child("Headlight");
            headlight.transform.position = train.body.position;
            Glow(headlight, LampColor, 12f);
            headlight.transform.SetParent(train.body, true);
        }

        private void PlaceSteamPipes()
        {
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.SteamPipe))
            {
                GameObject pipe = Picture("Steam Pipe", WorldOf(cell), Picture("SteamPipe"), 0);
                pipe.AddComponent<BoxCollider2D>().size = Vector2.one;
                BlockEnemies(pipe);
                Glow(pipe, SteamColor);

                LevelLayout.Rect area = layout.SteamFrom(cell).Value;
                Vector3 first = WorldOf(new LevelLayout.Cell(area.X, area.Y));
                Vector3 last = WorldOf(new LevelLayout.Cell(area.X + area.Width - 1, area.Y + area.Height - 1));
                Vector3 middle = (first + last) / 2f;
                // Drawn blowing down
                Vector3 direction = middle - pipe.transform.position;
                pipe.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Round(Vector2.SignedAngle(Vector2.down, direction) / 90f) * 90f);

                // Above everybody, so they are in the steam and not on it
                GameObject steam = Stretched("Steam", middle, "Steam", SpriteDrawMode.Tiled, new Vector2(area.Width, area.Height), 5);
                SteamPipe logic = pipe.AddComponent<SteamPipe>();
                logic.usedSprite = Picture("SteamPipeBurst");
                logic.steam = steam.GetComponent<SpriteRenderer>();
            }
        }

        private void PlaceFuseBoxes()
        {
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.FuseBox))
            {
                FuseBox logic = Usable<FuseBox>("Fuse Box", PlaceOf(cell), "FuseBoxOff", SwitchColor, "FuseBoxOn", UsedColor);
                logic.room = InWorld(level.FloorAt(cell).Area);
                logic.lamps = root.GetComponentsInChildren<Light2D>(true)
                    .Where(l => l.name == LampName && logic.room.Contains((Vector2)l.transform.position)).ToArray();
            }
        }

        // Doors and cracked walls. Not made from the crate prefab: players can jump over that one,
        // enemies climb it and bullets pass it.
        private GameObject BuildBarrier(string name, List<LevelLayout.Cell> cells, Sprite picture, Color color, bool castsShadow = true)
        {
            GameObject barrier = Child(name);
            barrier.transform.position = Center(cells);
            foreach (LevelLayout.Cell cell in cells)
            {
                GameObject piece = Picture("Piece", WorldOf(cell), picture, 0);
                piece.GetComponent<SpriteRenderer>().color = color;
                piece.transform.SetParent(barrier.transform, true);
                piece.AddComponent<BoxCollider2D>().size = Vector2.one;
                BlockEnemies(piece);
            }
            if (castsShadow) CastShadow(barrier, Size(cells));
            return barrier;
        }

        // Light passes, so both sides see each other
        private void PlaceWindow(List<LevelLayout.Cell> cells)
        {
            GameObject window = BuildBarrier("Glass Window", cells, Picture("Window"), Color.white, false);
            Vector2 size = Size(cells);
            if (size.y > size.x)
                foreach (SpriteRenderer pane in window.GetComponentsInChildren<SpriteRenderer>())
                    pane.transform.rotation = Quaternion.Euler(0f, 0f, 90f);

            GlassWindow glass = window.AddComponent<GlassWindow>();
            glass.shards = Picture("WindowBroken");
            glass.shardsOrder = order - 4;
        }

        // Fills the whole room it is in. Above everybody, so they are in the gas and not on it.
        private void PlaceGasValve(LevelLayout.Cell cell)
        {
            LevelLayout.Rect area = level.FloorAt(cell).Area;
            Vector3 first = WorldOf(new LevelLayout.Cell(area.X, area.Y));
            Vector3 last = WorldOf(new LevelLayout.Cell(area.X + area.Width - 1, area.Y + area.Height - 1));
            GameObject gas = Stretched("Gas", (first + last) / 2f, "Gas", SpriteDrawMode.Tiled, new Vector2(area.Width, area.Height), 5);

            GasValve valve = Usable<GasValve>("Gas Valve", PlaceOf(cell), "GasValveOpen", ValveColor, "GasValveClosed");
            valve.gas = gas.GetComponent<SpriteRenderer>();
            // Has to be found in there
            valve.GetComponent<SpriteRenderer>().sortingOrder = order + 6;
        }

        private GameObject BuildDoor(string name, char letter, Color color)
        {
            return BuildDoor(name, layout.Find(letter), color);
        }

        private GameObject BuildDoor(string name, List<LevelLayout.Cell> cells, Color color)
        {
            if (cells.Count == 0) return null;

            // Bright, striped and not affected by light, so it never looks like a piece of wall
            GameObject door = BuildBarrier(name, cells, Picture("Door"), color);
            Vector2 size = Size(cells);
            foreach (SpriteRenderer piece in door.GetComponentsInChildren<SpriteRenderer>())
            {
                piece.sharedMaterial = unlit;
                if (size.y > size.x) piece.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            }
            return door;
        }

        private void PlaceButton(GameObject prefab)
        {
            GameObject door = BuildDoor("Containment Door", LevelLayout.ButtonDoor, ContainmentDoorColor);
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Button))
            {
                GameObject button = Place(prefab, "Button", cell);
                HidePictures(button);
                SpriteRenderer sprite = button.GetComponent<SpriteRenderer>();
                sprite.enabled = true;
                sprite.sprite = Picture("Button");
                sprite.sharedMaterial = lit;
                sprite.color = Color.white;
                PrefabUtility.RecordPrefabInstancePropertyModifications(sprite);
                Glow(button, ButtonColor);

                MyButton logic = button.GetComponent<MyButton>();
                if (logic == null) logic = button.AddComponent<MyButton>();
                logic.door = door;
                logic.objectiveAfter = level.AfterButton;
                logic.usedSprite = Picture("ButtonPressed");
                logic.usedGlow = UsedColor;
                PrefabUtility.RecordPrefabInstancePropertyModifications(logic);
            }
        }

        private void PlaceKeycard()
        {
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Keycard))
                Usable<Keycard>("Security Keycard", PlaceOf(cell), "Keycard", KeycardColor).objectiveAfter = level.AfterKeycard;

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
                PowerSwitch logic = Usable<PowerSwitch>("Power Switch", PlaceOf(cell), "PowerSwitchOff", SwitchColor, "PowerSwitchOn", UsedColor);
                logic.door = door;
                logic.objectiveWhenPowered = level.AfterPower;
            }
        }

        private void PlaceLockdown(EnemyAI armor, EnemyAI shielded, BossSquare boss)
        {
            GameObject door = BuildDoor("Lockdown Door", LevelLayout.LockdownDoor, LockdownDoorColor);
            if (door == null) return;

            // Apart from the terminal: coop finds interactables by their position
            RemoteDoor exit = Child("Lockdown Exit").AddComponent<RemoteDoor>();
            exit.transform.position = door.transform.position;
            exit.door = door;
            exit.objectiveAfter = level.AfterLockdown;

            GameObject entrance = BuildDoor("Lockdown Entrance", level.LockdownEntrance(), LockdownDoorColor);
            entrance.SetActive(false);
            exit.otherDoor = entrance;

            Transform parent = Child("Lockdown Spawns").transform;
            List<Transform> spawnPoints = new List<Transform>();
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.LockdownSpawn))
            {
                Transform point = new GameObject("Spawn").transform;
                point.SetParent(parent, false);
                point.position = WorldOf(cell);
                spawnPoints.Add(point);
            }

            LockdownTerminal terminal = Usable<LockdownTerminal>("Lockdown Terminal", PlaceOf(layout.Find(LevelLayout.LockdownTerminal)[0]), "LockdownTerminal", LockdownDoorColor, "LockdownTerminalAlarm", AlarmColor);
            terminal.exit = exit;
            terminal.entrance = entrance;
            terminal.room = InWorld(level.LockdownRoom().Area);
            terminal.spawnPoints = spawnPoints.ToArray();
            terminal.waves = level.LockdownWaves;
            // The newest one, and only where players already met it
            if (layout.Find(LevelLayout.ShieldedEnemy).Count > 0) terminal.specialEnemy = shielded;
            else if (layout.Find(LevelLayout.ArmorEnemy).Count > 0) terminal.specialEnemy = armor;
            terminal.objectiveAfter = level.DuringLockdown;
            PlaceBoss(terminal, boss);
        }

        private void PlaceBoss(LockdownTerminal terminal, BossSquare boss)
        {
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Boss))
            {
                terminal.boss = boss;
                terminal.bossSpawn = Child("Boss Spawn").transform;
                terminal.bossSpawn.position = PlaceOf(cell);
            }
            if (terminal.boss == null) return;

            MakePillarsBreakable(terminal.room);
        }

        // A boss comes through the pillars of its room
        private void MakePillarsBreakable(Rect room)
        {
            foreach (GameObject pillar in FindAll<BoxCollider2D>().Select(c => c.gameObject).Where(g => g.name == "Pillar"))
            {
                if (!room.Contains((Vector2)pillar.transform.position)) continue;
                BossCover cover = pillar.AddComponent<BossCover>();
                cover.rubble = Picture("PillarBroken");
                cover.rubbleOrder = order - 1;
            }
        }

        private void PlaceTurrets()
        {
            List<Turret> turrets = new List<Turret>();
            foreach (List<LevelLayout.Cell> cells in layout.Groups(LevelLayout.Turret))
            {
                GameObject turret = PlaceLow("Turret", cells, "TurretBase");
                Glow(turret, HostileColor, 3f);
                Turret logic = turret.AddComponent<Turret>();
                logic.eye = turret.GetComponent<Light2D>();
                logic.ownColor = FriendlyColor;
                GameObject barrel = Picture("Barrel", turret.transform.position, Picture("TurretBarrel"), 4);
                barrel.transform.SetParent(turret.transform, true);
                logic.barrel = barrel.GetComponent<SpriteRenderer>();
                logic.ownBarrel = Picture("TurretBarrelOurs");
                // Leaves from below the barrel
                Sprite picture = Load<Sprite>("Assets/Sprites/Enemies/Shot.png");
                logic.shot = new Shot.Look { picture = picture, material = unlit, color = HostileColor, damage = 8, speed = 11f, order = order + 3 };
                logic.ownShot = new Shot.Look { picture = picture, material = unlit, color = FriendlyColor, damage = 25, speed = 16f, order = order + 3 };
                turrets.Add(logic);
            }
            Searchlight[] lights = level.Searchlights.Select(PlaceSearchlight).ToArray();
            foreach (Turret turret in turrets)
            {
                Rect field = level.Floors.Select(f => InWorld(f.Area)).First(area => area.Contains((Vector2)turret.transform.position));
                turret.lights = lights.Where(l => field.Contains((Vector2)l.transform.position)).ToArray();
                if (turret.lights.Length == 0) continue;
                turret.shot.damage = GunDamageToPlayers;
                turret.shot.enemyDamage = GunDamageToEnemies;
                turret.shot.speed = GunSpeedOnAField;
            }
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.TurretTerminal))
            {
                TurretTerminal terminal = Usable<TurretTerminal>("Turret Terminal", PlaceOf(cell), "TurretTerminal", HostileColor, "TurretTerminalOurs", FriendlyColor);
                Rect room = InWorld(level.FloorAt(cell).Area);
                terminal.turrets = turrets.Where(t => room.Contains((Vector2)t.transform.position)).ToArray();
            }
        }

        private Searchlight PlaceSearchlight(LevelDefinition.Searchlight light)
        {
            GameObject lamp = Picture("Searchlight", PlaceOf(light.Lamp), Picture("SearchLamp"), 0);
            lamp.AddComponent<BoxCollider2D>().size = Vector2.one;
            CastLowShadow(lamp);
            BlockEnemies(lamp);

            // Over the floor and what stands on it, below nobody
            GameObject spot = Picture("Spot", WorldOf(light.Way[0]), Picture("SearchSpot"), 1);
            spot.transform.SetParent(lamp.transform, true);
            Glow(spot, Color.white, Searchlight.RADIUS * 1.4f);
            GameObject beam = Picture("Beam", lamp.transform.position, Picture("SearchBeam"), 5);
            beam.transform.SetParent(lamp.transform, true);
            // Over its beam, and turns with it
            GameObject head = Picture("Head", lamp.transform.position, Picture("SearchHead"), 6);
            head.transform.SetParent(lamp.transform, true);

            Searchlight logic = lamp.AddComponent<Searchlight>();
            logic.way = light.Way.Select(cell => (Vector2)WorldOf(cell)).ToArray();
            logic.spot = spot.GetComponent<SpriteRenderer>();
            logic.glow = spot.GetComponent<Light2D>();
            logic.glow.intensity = 1.2f;
            logic.beam = beam.GetComponent<SpriteRenderer>();
            logic.head = head.transform;
            logic.spot.sharedMaterial = unlit;
            logic.beam.sharedMaterial = unlit;
            // Until the first frame
            logic.spot.color = Color.clear;
            logic.beam.color = Color.clear;
            return logic;
        }

        private void PlaceLasers()
        {
            foreach (List<LevelLayout.Cell> cells in layout.Groups(LevelLayout.Laser))
            {
                Vector2 size = Size(cells);
                bool upright = size.y > size.x;
                // Solid for players only, see LaserGrid
                LaserGrid grid = Child("Laser Grid").AddComponent<LaserGrid>();
                grid.transform.position = Center(cells);
                grid.gameObject.AddComponent<BoxCollider2D>().size = upright ? new Vector2(0.5f, size.y) : new Vector2(size.x, 0.5f);
                BlockEnemies(grid.gameObject);
                foreach (LevelLayout.Cell cell in cells)
                {
                    GameObject beam = Picture("Beam", WorldOf(cell), Picture("Laser"), 2);
                    beam.GetComponent<SpriteRenderer>().sharedMaterial = unlit;
                    if (upright) beam.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                    beam.transform.SetParent(grid.transform, true);
                }
                Glow(grid.gameObject, LaserColor, Mathf.Max(size.x, size.y) * 0.7f);

                grid.emitters = layout.EmittersOf(cells).Select(cell =>
                {
                    GameObject emitter = PlaceBreakable("Laser Emitter", cell, EmitterHealth, "LaserEmitter");
                    Glow(emitter, LaserColor, 2.5f);
                    return emitter;
                }).ToArray();
            }
        }

        private void PlacePlates()
        {
            GameObject door = BuildDoor("Plate Door", LevelLayout.PlateDoor, PlateDoorColor);
            if (door == null) return;

            // Apart from the door, which is gone once it opens
            PlateDoor logic = Child("Plate Door Logic").AddComponent<PlateDoor>();
            logic.transform.position = door.transform.position;
            logic.door = door;
            logic.objectiveAfter = level.AfterPlates;
            logic.plates = layout.Groups(LevelLayout.Plate).Select(cells =>
            {
                GameObject look = Picture("Pressure Plate", Center(cells), Picture("PlateUp"), -2);
                PressurePlate plate = look.AddComponent<PressurePlate>();
                plate.picture = look.GetComponent<SpriteRenderer>();
                plate.up = Picture("PlateUp");
                plate.down = Picture("PlateDown");
                plate.area = new Rect((Vector2)Center(cells) - Size(cells) / 2f, Size(cells));
                plate.weights = root.GetComponentsInChildren<Dumpster>();
                return plate;
            }).ToArray();
        }

        private void PlaceWater()
        {
            foreach (List<LevelLayout.Cell> cells in layout.Pools()) PlacePool("Shallow Water", cells, "WaterShallow", false);
            foreach (List<LevelLayout.Cell> cells in layout.Groups(LevelLayout.DeepWater)) KeepOut(PlacePool("Deep Water", cells, "WaterDeep", true).gameObject, cells);

            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.TornCable))
            {
                GameObject post = Picture("Torn Cable", PlaceOf(cell), Picture("TornCable"), 1);
                post.AddComponent<BoxCollider2D>().size = Vector2.one * 0.9f;
                CastLowShadow(post);
                BlockEnemies(post);
                Glow(post, CableColor, 2.5f);
                TornCable cable = post.AddComponent<TornCable>();
                cable.usedGlow = CableColor;
                List<LevelLayout.Cell> pool = layout.PoolsNextTo(cell)[0];
                Vector2 middle = WorldOf(pool[0]);
                cable.pool = root.GetComponentsInChildren<Water>().First(w => !w.isDeep && w.Contains(middle));
                // Above everybody, so they are in it
                cable.sparks = LevelLayout.Cover(pool).Select(area =>
                {
                    GameObject spark = Stretched("Sparks", InWorld(area).center, "Sparks", SpriteDrawMode.Tiled, new Vector2(area.Width, area.Height), 5);
                    spark.transform.SetParent(cable.pool.transform, true);
                    SpriteRenderer look = spark.GetComponent<SpriteRenderer>();
                    look.sharedMaterial = unlit;
                    look.enabled = false;
                    return look;
                }).ToArray();
            }
        }

        private Water PlacePool(string name, List<LevelLayout.Cell> cells, string picture, bool isDeep)
        {
            Water water = Child(name).AddComponent<Water>();
            water.transform.position = Center(cells);
            water.isDeep = isDeep;
            water.ripple = Picture("Ripple");
            water.material = lit;
            water.rippleOrder = order - 2;
            List<LevelLayout.Rect> parts = LevelLayout.Cover(cells);
            water.areas = parts.Select(InWorld).ToArray();
            foreach (LevelLayout.Rect part in parts)
                Stretched("Surface", InWorld(part).center, picture, SpriteDrawMode.Tiled, new Vector2(part.Width, part.Height), -4).transform.SetParent(water.transform, true);

            // Foam wherever it ends. Drawn along the top of its tile.
            HashSet<LevelLayout.Cell> wet = new HashSet<LevelLayout.Cell>(cells);
            foreach ((int x, int y, float angle) in new[] { (0, -1, 0f), (-1, 0, 90f), (0, 1, 180f), (1, 0, -90f) })
            {
                List<LevelLayout.Cell> shore = cells.Where(c => !wet.Contains(new LevelLayout.Cell(c.X + x, c.Y + y)) && !IsWater(layout.At(c.X + x, c.Y + y))).ToList();
                foreach (LevelLayout.Rect strip in LevelLayout.Cover(shore))
                    // One row or one column each, a shore two tiles deep does not exist
                    foreach (LevelLayout.Rect line in Lines(strip, y != 0))
                    {
                        GameObject foam = Stretched("Shore", InWorld(line).center, "WaterEdge", SpriteDrawMode.Tiled, new Vector2(Mathf.Max(line.Width, line.Height), 1f), -3);
                        foam.transform.rotation = Quaternion.Euler(0f, 0f, angle);
                        foam.transform.SetParent(water.transform, true);
                    }
            }
            return water;
        }

        private static bool IsWater(char letter) => letter == LevelLayout.ShallowWater || letter == LevelLayout.DeepWater || letter == LevelLayout.Bridge;

        private static IEnumerable<LevelLayout.Rect> Lines(LevelLayout.Rect area, bool alongRows)
        {
            if (alongRows)
                for (int y = 0; y < area.Height; y++) yield return new LevelLayout.Rect(area.X, area.Y + y, area.Width, 1);
            else
                for (int x = 0; x < area.Width; x++) yield return new LevelLayout.Rect(area.X + x, area.Y, 1, area.Height);
        }

        // Solid for people only, see DeepWater. One object for each part, enemies are kept out by the same shape.
        private void KeepOut(GameObject water, List<LevelLayout.Cell> cells)
        {
            foreach (LevelLayout.Rect part in LevelLayout.Cover(cells))
            {
                GameObject edge = Child("Too Deep");
                edge.transform.position = InWorld(part).center;
                edge.AddComponent<BoxCollider2D>().size = new Vector2(part.Width, part.Height);
                edge.AddComponent<DeepWater>();
                BlockEnemies(edge);
                edge.transform.SetParent(water.transform, true);
            }
        }

        private void PlaceCranes()
        {
            foreach (List<LevelLayout.Cell> cells in layout.DropZones())
            {
                Vector2 size = Size(cells);
                Quaternion turn = Quaternion.Euler(0f, 0f, size.y > size.x ? 90f : 0f);
                Vector3 center = Center(cells);
                bool isBridge = layout.At(cells[0]) == LevelLayout.Bridge;

                Crane crane = Usable<Crane>("Crane Console", PlaceOf(layout.CranesOf(cells)[0]), "CraneConsole", CraneColor, "CraneConsoleUsed", AlarmColor);
                // The part to bump into, the bigger trigger around it is for using it
                GameObject body = Child("Body");
                body.transform.position = crane.transform.position;
                body.transform.SetParent(crane.transform, true);
                body.AddComponent<BoxCollider2D>().size = Vector2.one * 0.9f;
                CastLowShadow(body, crane.gameObject);
                BlockEnemies(body);

                GameObject mark = Picture("Drop Zone", center, Picture("DropZone"), -2);
                mark.transform.rotation = turn;
                GameObject container = Picture("Crane Container", center, Picture("CraneContainer"), 6);
                container.transform.rotation = turn;
                BoxCollider2D box = container.AddComponent<BoxCollider2D>();
                box.size = new Vector2(LevelLayout.DropLength, LevelLayout.DropWidth);
                // Not part of where enemies can walk
                box.enabled = false;

                crane.area = new Rect((Vector2)center - size / 2f, size);
                crane.mark = mark.GetComponent<SpriteRenderer>();
                crane.mark.sharedMaterial = unlit;
                crane.container = container.GetComponent<SpriteRenderer>();
                crane.containerCollider = box;
                crane.bridgeOrder = order - 1;
                if (!isBridge) continue;

                // Its own water, which is gone once the container lies in it
                GameObject water = PlacePool("Deep Water", cells, "WaterDeep", true).gameObject;
                KeepOut(water, cells);
                crane.water = water;
            }
        }

        private void PlaceContainers()
        {
            string[] looks = { "ContainerBlue", "ContainerOrange", "ContainerGray" };
            int next = 0;
            foreach (List<LevelLayout.Cell> cells in layout.Groups(LevelLayout.Container))
            {
                GameObject container = PlaceMachine("Container", cells, looks[next++ % looks.Length]);
                Vector2 size = Size(cells);
                container.GetComponent<BoxCollider2D>().size = new Vector2(4f, 2f);
                CastFittingShadow(container);
                if (size.y > size.x) container.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            }
        }

        private void PlaceHiddenPassages()
        {
            foreach (List<LevelLayout.Cell> cells in layout.Groups(LevelLayout.HiddenPassage)) PlaceHiddenPassage(cells);
        }

        private HiddenPassage PlaceHiddenPassage(List<LevelLayout.Cell> cells)
        {
            HiddenPassage passage = Child("Hidden Passage").AddComponent<HiddenPassage>();
            passage.transform.position = Center(cells);
            passage.area = new Rect((Vector2)Center(cells) - Size(cells) / 2f, Size(cells));
            // Above everybody. Off once a player is close enough to be seen in there.
            passage.cover = cells.Select(cell =>
            {
                GameObject piece = Picture("Cover", WorldOf(cell), Picture("BrokenWall"), 6);
                piece.transform.SetParent(passage.transform, true);
                return piece.GetComponent<SpriteRenderer>();
            }).ToArray();
            CastShadow(passage.gameObject, Size(cells));
            return passage;
        }

        // After everything that shines
        private void PlaceSecretRooms()
        {
            foreach (LevelLayout.Rect area in level.SecretRooms) PlaceSecretRoom(area);
        }

        private SecretRoom PlaceSecretRoom(LevelLayout.Rect area)
        {
            SecretRoom room = Child("Secret Room").AddComponent<SecretRoom>();
            room.area = InWorld(area);
            room.transform.position = room.area.center;

            // One tile big
            GameObject cover = Picture("Darkness", room.area.center, Load<Sprite>("Assets/Sprites/Square.png"), 7);
            cover.transform.localScale = new Vector3(area.Width, area.Height, 1f);
            cover.transform.SetParent(room.transform, true);
            room.cover = cover.GetComponent<SpriteRenderer>();
            room.cover.sharedMaterial = unlit;
            room.cover.color = Color.black;

            List<Light2D> lights = root.GetComponentsInChildren<Light2D>(true).Where(l => room.area.Contains((Vector2)l.transform.position)).ToList();
            // Its lamps are broken
            foreach (Light2D lamp in lights.Where(l => l.name == LampName)) lamp.enabled = false;
            room.glows = lights.Where(l => l.name != LampName).ToArray();
            return room;
        }

        private void PlaceSideDoors()
        {
            foreach (List<LevelLayout.Cell> cells in layout.Groups(LevelLayout.SideDoor))
            {
                LevelLayout.Cell place = layout.LeversOf(cells)[0];
                SideDoor lever = Usable<SideDoor>("Side Door Lever", PlaceOf(place), "SideLever", SideDoorColor, "SideLeverUsed", AlarmColor);
                Vector2 size = Size(cells);
                Vector3 center = Center(cells);
                bool isAbove = layout.At(cells[0].X, cells[0].Y - 1) == LevelLayout.Nothing;
                float inside = isAbove ? -1f : 1f;

                // Seen once the door is open. Below it, and it stays where it is.
                GameObject net = Stretched("Safety Net", center, "SafetyNet", SpriteDrawMode.Tiled, size, -1);
                net.transform.SetParent(lever.transform, true);
                lever.door = BuildDoor("Side Door", cells, SideDoorColor);

                Vector2 middle = (Vector2)center + Vector2.up * (inside * (0.5f + SideDoor.EdgeDepth / 2f));
                Vector2 edgeSize = new Vector2(size.x, SideDoor.EdgeDepth);
                lever.edge = new Rect(middle - edgeSize / 2f, edgeSize);
                GameObject warning = Stretched("Edge", middle, "SideDoorEdge", SpriteDrawMode.Tiled, edgeSize, -2);
                warning.transform.SetParent(lever.transform, true);
                lever.warning = warning.GetComponent<SpriteRenderer>();
                lever.warning.sharedMaterial = unlit;

                lever.draft = CreateDraft("Draft");
                lever.draft.transform.position = center;
                lever.draft.transform.SetParent(lever.transform, true);
                lever.draft.area = InWorld(level.FloorAt(place).Area);
                lever.draft.opening = new Rect((Vector2)center - size / 2f, size);
                // It would blow until the first frame
                lever.draft.enabled = false;
            }
        }

        private Draft CreateDraft(string name)
        {
            Draft draft = Child(name).AddComponent<Draft>();
            draft.streak = Load<Sprite>("Assets/Sprites/Square.png");
            draft.material = unlit;
            draft.streakOrder = order + 5;
            return draft;
        }

        private void PlaceWinds()
        {
            foreach (LevelDefinition.Wind wind in level.Winds)
            {
                Draft draft = CreateDraft("Wind");
                draft.area = InWorld(wind.Area);
                draft.transform.position = draft.area.center;
                draft.wind = new Vector2(wind.Right, wind.Up);
            }
        }

        private void PlaceMines()
        {
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Mine))
            {
                Mine mine = Usable<Mine>("Mine", PlaceOf(cell), "Mine", MineColor, null, MineColor);
                // Below everybody, and only as big as its picture
                mine.GetComponent<SpriteRenderer>().sortingOrder = order - 1;
                mine.GetComponent<BoxCollider2D>().size = Vector2.one * 0.6f;
                mine.beep = Load<AudioClip>("Assets/Audio/blast-beep.wav");
                mine.hole = Picture("MineHole");
            }
        }

        private void PlaceStorm()
        {
            if (level.StormAreas.Length == 0) return;

            AshStorm storm = Child("Ash Storm").AddComponent<AshStorm>();
            storm.open = level.Storm().Select(InWorld).ToArray();
            storm.ash = Picture("Ash");
            storm.material = unlit;
            storm.ashOrder = order + 6;
            storm.haze = storm.open.Select(area =>
            {
                GameObject haze = Picture("Haze", area.center, Load<Sprite>("Assets/Sprites/Square.png"), 5);
                haze.transform.localScale = new Vector3(area.width, area.height, 1f);
                haze.transform.SetParent(storm.transform, true);
                SpriteRenderer look = haze.GetComponent<SpriteRenderer>();
                look.sharedMaterial = unlit;
                look.enabled = false;
                return look;
            }).ToArray();

            storm.lights = level.Shelters.Select(shelter =>
            {
                Rect area = InWorld(shelter);
                GameObject floor = Picture("Shelter", area.center, Picture("Shelter"), -3);
                floor.transform.SetParent(storm.transform, true);
                Glow(floor, ShelterColor, 9f);
                return floor.GetComponent<Light2D>();
            }).ToArray();
        }

        // Around the whole level, below its floors
        private void PlaceLandscape()
        {
            if (level.Landscape == null) return;

            Landscape landscape = Child("Landscape").AddComponent<Landscape>();
            Sprite picture = Picture(level.Landscape);
            Vector2 size = picture.bounds.size;
            // Wide enough for a wide screen on both sides, however far the picture has moved
            GameObject look = Stretched("Outside", Vector3.up * Center(new List<LevelLayout.Cell> { new LevelLayout.Cell(0, 0), new LevelLayout.Cell(0, layout.Height - 1) }).y,
                level.Landscape, SpriteDrawMode.Tiled, new Vector2(size.x * 10f, size.y * 5f), -9);
            look.transform.SetParent(landscape.transform, true);
            landscape.picture = look.GetComponent<SpriteRenderer>();
            landscape.picture.sharedMaterial = unlit;
            landscape.period = size.x;
            landscape.brakes = root.GetComponentInChildren<LockdownTerminal>();
        }

        private void PlaceCouplings()
        {
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Coupling).OrderBy(c => c.X))
            {
                float cut = WorldOf(cell).x - 0.5f;
                Transform behind = Child("Left Behind").transform;
                TakeBehind(root, behind, cut);

                GameObject body = Picture("Coupling", WorldOf(cell), Picture("Coupling"), 0);
                body.AddComponent<BoxCollider2D>().size = Vector2.one;
                CastLowShadow(body);
                BlockEnemies(body);
                Glow(body, CouplingColor, 2.5f);

                Coupling logic = body.AddComponent<Coupling>();
                logic.usedSprite = Picture("CouplingBroken");
                logic.cut = cut;
                logic.behind = behind;
                logic.walls = walls;
                logic.objectiveAfter = level.AfterCoupling;
                List<LevelLayout.Cell> shutter = layout.ShutterOf(cell);
                logic.shutter = BuildDoor("Shutter", shutter, CouplingColor);
                logic.shutter.SetActive(false);
                logic.door = BuildDoor("Coupling Door", layout.DoorOf(cell), CouplingColor);
                logic.ahead = InWorld(level.FloorAt(new LevelLayout.Cell(cell.X + 1, shutter[0].Y)).Area);
            }
        }

        private static void TakeBehind(Transform parent, Transform behind, float cut)
        {
            foreach (Transform child in parent.Cast<Transform>().ToList())
            {
                if (child == behind || child.name == behind.name || child.GetComponent<Landscape>() != null) continue;
                // Those that only hold others together were never moved
                if (child.position == Vector3.zero)
                    TakeBehind(child, behind, cut);
                else if (child.position.x < cut)
                    child.SetParent(behind, true);
            }
        }

        private Rect InWorld(LevelLayout.Rect area)
        {
            Vector3 bottomLeft = WorldOf(new LevelLayout.Cell(area.X, area.Y + area.Height - 1));
            return new Rect(bottomLeft.x - 0.5f, bottomLeft.y - 0.5f, area.Width, area.Height);
        }

        private void PlaceRewardsAndTexts()
        {
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.HealthStation))
                Usable<HealthStation>("Health Station", PlaceOf(cell), "HealthStation", HealthStationColor, "HealthStationEmpty");
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Cache))
                Usable<ResearchCache>("Research Cache", PlaceOf(cell), "ResearchCache", CacheColor, "ResearchCacheOpen");

            List<LevelLayout.Cell> relics = layout.Find(LevelLayout.Relic);
            for (int i = 0; i < relics.Count; i++)
            {
                Relic relic = Usable<Relic>("Relic", PlaceOf(relics[i]), "Relic", RelicColor, "RelicFound", RelicColor);
                relic.text = level.Relics[i];
                relic.frame = Picture("ScreenFrame");
                relic.textColor = ScreenTextColor;
            }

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

        private void PlaceWeapons(GameObject weaponPrefab, Weapon newWeapon, Weapon[] hiddenWeapons, GameObject ammoPrefab)
        {
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.WeaponPickup)) PlaceWeapon(weaponPrefab, newWeapon, cell);
            List<LevelLayout.Cell> hidden = layout.Find(LevelLayout.HiddenWeapon);
            for (int i = 0; i < hidden.Count; i++) PlaceWeapon(weaponPrefab, hiddenWeapons[i], hidden[i]);
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.AmmoBox)) Place(ammoPrefab, "Ammo", cell);
        }

        private void PlaceWeapon(GameObject prefab, Weapon weapon, LevelLayout.Cell cell)
        {
            GameObject pickup = Place(prefab, weapon.displayName, cell);
            WeaponPickup logic = pickup.GetComponent<WeaponPickup>();
            logic.weapon = weapon;
            PrefabUtility.RecordPrefabInstancePropertyModifications(logic);
            SpriteRenderer sprite = pickup.GetComponent<SpriteRenderer>();
            sprite.sprite = weapon.icon;
            PrefabUtility.RecordPrefabInstancePropertyModifications(sprite);
        }

        private void PlaceExit()
        {
            List<LevelLayout.Cell> cells = layout.Find(LevelLayout.Exit);
            GameObject exit = Child($"{level.Name} Exit");
            exit.transform.position = Center(cells);
            BoxCollider2D area = exit.AddComponent<BoxCollider2D>();
            area.isTrigger = true;
            area.size = Size(cells);

            // Stretched when the area is not the 6x3 tiles it was drawn for
            Sprite sprite = Picture("Exit");
            GameObject look = Picture("Picture", exit.transform.position, sprite, -1);
            look.transform.SetParent(exit.transform, true);
            look.transform.localScale = new Vector3(area.size.x / sprite.bounds.size.x, area.size.y / sprite.bounds.size.y, 1f);

            LevelExit logic = exit.AddComponent<LevelExit>();
            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.Cure))
            {
                Cure cure = Usable<Cure>("Cure", PlaceOf(cell), "Cure", UsedColor, "CureTaken");
                cure.objectiveAfter = level.AfterCure;
                if (!string.IsNullOrEmpty(level.CureMessage)) cure.message = level.CureMessage;
                logic.needs = cure;
            }
        }

        private void PlaceStory()
        {
            ObjectiveDisplay story = Child("Level Story").AddComponent<ObjectiveDisplay>();
            story.intro = level.Intro;
            story.firstObjective = level.FirstObjective;
        }

        // Something to use, with a trigger of about two tiles, so players do not have to stand exactly on it.
        // Leave the used color out to have its light go off.
        private T Usable<T>(string name, Vector3 position, string picture, Color glow, string usedPicture = null, Color? usedGlow = null) where T : InteractableObject
        {
            GameObject usable = Picture(name, position, Picture(picture), 1);
            Glow(usable, glow);
            BoxCollider2D reach = usable.AddComponent<BoxCollider2D>();
            reach.isTrigger = true;
            reach.size = Vector2.one * 1.8f;

            T logic = usable.AddComponent<T>();
            if (usedPicture != null) logic.usedSprite = Picture(usedPicture);
            logic.usedGlow = usedGlow ?? Color.black;
            return logic;
        }

        // A small light of its own. No shadows: those are costly, and it barely reaches past the object.
        private static void Glow(GameObject target, Color color, float radius = 1.8f)
        {
            Light2D glow = target.AddComponent<Light2D>();
            glow.lightType = Light2D.LightType.Point;
            glow.color = color;
            glow.intensity = 0.7f;
            glow.pointLightOuterRadius = radius;
            glow.shadowsEnabled = false;
            glow.targetSortingLayers = SortingLayer.layers.Select(layer => layer.id).ToArray();
        }

        private Sprite Picture(string name)
        {
            return Load<Sprite>(ArtPath($"{name}.png"));
        }

        private string ArtPath(string file)
        {
            string own = $"{Art}{level.Name}/{file}";
            return AssetDatabase.AssetPathExists(own) ? own : $"{Art}{SharedArt}/{file}";
        }

        // Pictures are drawn at their real size, 128 pixels per tile
        private GameObject Picture(string name, Vector3 position, Sprite picture, int above)
        {
            GameObject shape = Child(name);
            shape.transform.position = position;
            SpriteRenderer sprite = shape.AddComponent<SpriteRenderer>();
            sprite.sprite = picture;
            sprite.sharedMaterial = lit;
            sprite.sortingOrder = order + above;
            return shape;
        }

        // The look a prefab came with. It keeps working, only the picture is replaced.
        private static void HidePictures(GameObject target)
        {
            foreach (SpriteRenderer sprite in target.GetComponentsInChildren<SpriteRenderer>())
            {
                sprite.enabled = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(sprite);
            }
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
            instance.transform.position = PlaceOf(cell);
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

        // The tile, plus what the level says about not standing exactly on it
        private Vector3 PlaceOf(LevelLayout.Cell cell)
        {
            return WorldOf(cell) + Offset(level.PlacementOf(cell));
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
