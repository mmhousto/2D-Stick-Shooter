using System.Collections.Generic;
using System.IO;
using System.Linq;
using NavMeshPlus.Components;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

// Turns the maps of Endless rooms into prefabs, with the same parts the levels are made of, and gives them to the Endless scene.
// To change a room edit its map (Assets/Editor/Levels/LabRooms.cs) and run the menu item again.
public static partial class LevelBuilder
{
    private const string EndlessScene = "Assets/Scenes/Endless.unity";
    private const string EndlessFolder = "Assets/Endless";
    private const string RoomList = EndlessFolder + "/EndlessRooms.asset";
    private const string HealthStationPath = EndlessFolder + "/Health Station.prefab";

    [MenuItem("ZombSquare/Build Endless Rooms")]
    private static void BuildEndlessRooms()
    {
        EndlessRoomMap[] maps = LabRooms.Create();
        List<string> problems = maps.SelectMany(map => map.Validate().Concat(map.Mirrored().Validate())).Distinct().ToList();
        if (problems.Count > 0)
        {
            Debug.LogError($"The Endless rooms were not built:\n{string.Join("\n", problems)}");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!EditorUtility.DisplayDialog("Build the Endless rooms?",
                $"This replaces the prefabs in {EndlessFolder}/Rooms with fresh ones made from their maps, and takes the old arena out of {EndlessScene}. Changes made to the rooms by hand will be lost.",
                "Build", "Cancel"))
            return;

        string folder = MakeFolder(MakeFolder(EndlessFolder, "Rooms"), LabRooms.Look);
        Scene workshop = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        List<EndlessRoom> rooms = new List<EndlessRoom>();
        foreach (EndlessRoomMap map in maps)
        {
            rooms.Add(new Run(map.AsLevel(LabRooms.Look)).BuildRoom(map, workshop, $"{folder}/{map.Name}.prefab"));
            EndlessRoomMap mirrored = map.Mirrored();
            rooms.Add(new Run(mirrored.AsLevel(LabRooms.Look)).BuildRoom(mirrored, workshop, $"{folder}/{map.Name} Mirrored.prefab"));
        }
        GameObject station = new Run(maps[0].AsLevel(LabRooms.Look)).BuildHealthStation(workshop, HealthStationPath);

        SaveRoomList(rooms, station);
        AssetDatabase.SaveAssets();
        SetUpEndlessScene();
        Debug.Log($"Built {rooms.Count} rooms in {folder} and put them into {EndlessScene}.");
    }

    private static string MakeFolder(string parent, string name)
    {
        string folder = $"{parent}/{name}";
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(parent, name);
        return folder;
    }

    private static void SaveRoomList(List<EndlessRoom> rooms, GameObject station)
    {
        // Keeps its id when it is there already
        EndlessRooms list = AssetDatabase.LoadAssetAtPath<EndlessRooms>(RoomList);
        if (list == null)
        {
            list = ScriptableObject.CreateInstance<EndlessRooms>();
            AssetDatabase.CreateAsset(list, RoomList);
        }
        list.rooms = rooms.ToArray();
        list.healthStation = station;
        list.ammoPickup = Load<GameObject>(AmmoPickupPath);
        list.weaponPickup = Load<GameObject>(WeaponPickupPath);
        list.weapons = new[] { "Blaster", "Shotblaster", "SubmachineBlaster", "AssaultBlaster", "SniperBlaster" }
            .Select(name => Load<Weapon>($"Assets/Weapons/{name}.asset")).ToArray();
        EditorUtility.SetDirty(list);
    }

    // The rooms are only put into it while playing
    private static void SetUpEndlessScene()
    {
        Scene scene = EditorSceneManager.OpenScene(EndlessScene, OpenSceneMode.Single);
        GameObject[] arena = { Load<GameObject>(Environment + "Grid.prefab"), Load<GameObject>(Environment + "Floor.prefab") };
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.name == "Layout" || arena.Contains(PrefabUtility.GetCorrespondingObjectFromSource(root))) Object.DestroyImmediate(root);

        List<GameObject> roots = scene.GetRootGameObjects().ToList();
        NavMeshSurface surface = roots.SelectMany(root => root.GetComponentsInChildren<NavMeshSurface>(true)).First();
        if (surface.GetComponent<LevelNavMesh>() == null) surface.gameObject.AddComponent<LevelNavMesh>();
        // Nothing to walk on until the first rooms are there, see LevelNavMesh.Cover
        surface.collectObjects = CollectObjects.Volume;
        surface.size = Vector3.one;
        PrefabUtility.RecordPrefabInstancePropertyModifications(surface);

        EndlessDirector director = roots.SelectMany(root => root.GetComponentsInChildren<EndlessDirector>(true)).First();
        director.rooms = Load<EndlessRooms>(RoomList);
        EditorUtility.SetDirty(director);
        PrefabUtility.RecordPrefabInstancePropertyModifications(director);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private partial class Run
    {
        public EndlessRoom BuildRoom(EndlessRoomMap map, Scene workshop, string path)
        {
            scene = workshop;
            LoadShared();
            root = new GameObject(Path.GetFileNameWithoutExtension(path)).transform;
            SceneManager.MoveGameObjectToScene(root.gameObject, scene);

            AddGrid();
            PaintWalls();
            CastWallShadows();
            AddGrounds(map);
            PaintFloors();
            PlaceLowObstacles();
            PlaceDesks();
            PlaceMachines();

            EndlessRoom room = root.gameObject.AddComponent<EndlessRoom>();
            room.title = map.Name;
            room.kind = map.Kind;
            room.width = layout.Width;
            room.height = layout.Height;
            room.corner = WorldOf(new LevelLayout.Cell(0, 0));
            room.doors = map.Doors().Select(d => AddDoor(map, d.door, d.cells)).ToArray();
            room.piles = layout.GroupsOfAny(EndlessRoomMap.Piles).Select(AddPile).ToArray();
            room.enemies = PlacesOf(LevelLayout.Enemy);
            room.loot = PlacesOf(EndlessRoomMap.Loot);
            room.waveSpawns = PlacesOf(LevelLayout.LockdownSpawn);
            room.players = PlacesOf(LevelLayout.PlayerSpawn);

            foreach (LevelLayout.Cell cell in layout.Find(LevelLayout.LockdownTerminal))
                Usable<EndlessTerminal>("Lockdown Terminal", WorldOf(cell), "LockdownTerminal", LockdownDoorColor, "LockdownTerminalAlarm", AlarmColor);
            foreach (LevelLayout.Cell cell in layout.Find(EndlessRoomMap.Upgrades)) AddUpgrades(cell);
            return Save(path).GetComponent<EndlessRoom>();
        }

        public GameObject BuildHealthStation(Scene workshop, string path)
        {
            scene = workshop;
            LoadShared();
            root = new GameObject("Workbench").transform;
            root = Usable<HealthStation>("Health Station", Vector3.zero, "HealthStation", HealthStationColor, "HealthStationEmpty").transform;
            root.SetParent(null, true);
            return Save(path);
        }

        // Over the old one if there is one, so whatever points to it still does
        private GameObject Save(string path)
        {
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root.gameObject, path);
            Object.DestroyImmediate(root.gameObject);
            return saved;
        }

        private Vector3[] PlacesOf(char letter) => layout.Find(letter).Select(WorldOf).ToArray();

        // Of its own, or each room would bring the tiles of the arena along
        private void AddGrid()
        {
            GameObject grid = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Environment + "Grid.prefab"), scene);
            PrefabUtility.UnpackPrefabInstance(grid, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            grid.transform.SetParent(root, false);
            foreach (ShadowCaster2D old in grid.GetComponentsInChildren<ShadowCaster2D>(true)) Object.DestroyImmediate(old);
            walls = grid.GetComponentsInChildren<Tilemap>(true).First(map => map.GetComponent<TilemapCollider2D>() != null);
        }

        // Enemies can walk where these are. Nowhere in a safe room, but in its mantraps: those are no place to shoot from in peace.
        private void AddGrounds(EndlessRoomMap map)
        {
            int left = 0, right = layout.Width;
            if (map.Kind == RoomKind.Safe)
            {
                List<int> inner = layout.Find(EndlessRoomMap.InnerDoor).Select(cell => cell.X).ToList();
                left = inner.Min();
                right = inner.Max() + 1;
                AddGround(new LevelLayout.Rect(0, 0, left, layout.Height), true);
                AddGround(new LevelLayout.Rect(right, 0, layout.Width - right, layout.Height), true);
            }
            AddGround(new LevelLayout.Rect(left, 0, right - left, layout.Height), map.Kind != RoomKind.Safe);
        }

        private void AddGround(LevelLayout.Rect part, bool isWalkable)
        {
            GameObject ground = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Environment + "Floor.prefab"), scene);
            PrefabUtility.UnpackPrefabInstance(ground, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            ground.transform.SetParent(root, false);
            Vector3 center = (WorldOf(new LevelLayout.Cell(part.X, part.Y)) + WorldOf(new LevelLayout.Cell(part.X + part.Width - 1, part.Y + part.Height - 1))) / 2f;
            // As high as the walls where nobody may walk, that is what counts then
            ground.transform.position = new Vector3(center.x, center.y, isWalkable ? ground.transform.position.z : center.z);
            ground.transform.localScale = new Vector3(part.Width, part.Height, 1f);

            SpriteRenderer background = ground.GetComponent<SpriteRenderer>();
            background.color = Color.black;
            background.sortingOrder = order - 10;
            if (isWalkable) return;
            NavMeshModifier area = ground.GetComponent<NavMeshModifier>();
            area.overrideArea = true;
            area.area = NotWalkable;
        }

        private EndlessRoom.Door AddDoor(EndlessRoomMap map, RoomDoor place, List<LevelLayout.Cell> cells)
        {
            // Looks like the rest of the wall
            EndlessRoom.Door door = new EndlessRoom.Door { place = place, plug = BuildBarrier($"Wall {place.side}", cells, Picture("Wall"), Color.white) };
            if (map.Kind == RoomKind.Explore) return door;

            door.gate = BuildDoor($"Gate {place.side}", cells, LockdownDoorColor);
            // The way into a lockdown is open at first
            if (map.Kind == RoomKind.Lockdown && place.side == Side.West) door.gate.SetActive(false);
            if (map.Kind == RoomKind.Safe) door.inner = BuildDoor($"Inner Gate {place.side}", map.InnerDoorOf(place), LockdownDoorColor);
            return door;
        }

        private GameObject AddPile(List<LevelLayout.Cell> cells)
        {
            Transform pile = Child("Pile").transform;
            foreach (LevelLayout.Cell cell in cells)
            {
                bool isBarrel = layout.At(cell) == LevelLayout.Barrel;
                if (isBarrel) PlaceBarrel(cell);
                else PlaceBreakable("Breakable Crate", cell, BreakableHealth, "CrateBreakable");
                // Whatever was placed last
                AddProp(root.GetChild(root.childCount - 1).gameObject, isBarrel).SetParent(pile, true);
            }
            return pile.gameObject;
        }

        // Without what makes it a network object, see RoomProp
        private static Transform AddProp(GameObject placed, bool isBarrel)
        {
            PrefabUtility.UnpackPrefabInstance(placed, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            // In this order, they need each other
            foreach (ExplosiveBarrel barrel in placed.GetComponents<ExplosiveBarrel>()) Object.DestroyImmediate(barrel);
            foreach (NetworkBehaviour part in placed.GetComponentsInChildren<NetworkBehaviour>(true)) Object.DestroyImmediate(part);
            foreach (NetworkObject part in placed.GetComponentsInChildren<NetworkObject>(true)) Object.DestroyImmediate(part);

            RoomProp prop = placed.AddComponent<RoomProp>();
            prop.isBarrel = isBarrel;
            prop.maxHealth = isBarrel ? BarrelHealth : BreakableHealth;
            return placed.transform;
        }

        private void AddUpgrades(LevelLayout.Cell cell)
        {
            GameObject terminal = Picture("Upgrade Terminal", WorldOf(cell), Picture("UpgradeTerminal"), 1);
            Glow(terminal, PowerDoorColor);
            BoxCollider2D reach = terminal.AddComponent<BoxCollider2D>();
            reach.isTrigger = true;
            reach.size = Vector2.one * 1.8f;
            terminal.AddComponent<UpgradeTerminal>();
        }
    }
}
