using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// One room of Endless, as a prefab. Made by the editor from a text map, see LabRooms. Its places are counted from its own middle.
public class EndlessRoom : MonoBehaviour
{
    [Serializable]
    public class Door
    {
        public RoomDoor place;
        [Tooltip("The wall that closes it when nothing is behind it")]
        public GameObject plug;
        [Tooltip("Optional: shuts and opens while playing")]
        public GameObject gate;
        [Tooltip("Only in safe rooms: the second door of the mantrap")]
        public GameObject inner;
    }

    // A hidden room and the way into it. Most runs have only a wall there.
    [Serializable]
    public class Secret
    {
        [Tooltip("Closes it when nothing is in there")]
        public GameObject wall;
        [Tooltip("The hidden or cracked piece of wall")]
        public GameObject way;
        public GameObject clue;
        [Tooltip("Optional: the barrel that opens it, never left out then")]
        public GameObject pile;
        public SecretRoom room;
        [Tooltip("Optional: behind furniture")]
        public HiddenPassage passage;
    }

    public string title;
    public RoomKind kind;
    public int width, height;
    [Tooltip("The middle of the tile in the top left corner")]
    public Vector2 corner;
    public Door[] doors = new Door[0];
    public Vector3[] enemies = new Vector3[0];
    public Vector3[] loot = new Vector3[0];
    public Vector3[] waveSpawns = new Vector3[0];
    public Vector3[] players = new Vector3[0];
    [Tooltip("Crates and barrels that touch. A run leaves some of them out.")]
    public GameObject[] piles = new GameObject[0];

    [Tooltip("Only in a safe room")]
    public Vector3[] chests = new Vector3[0];
    [Tooltip("Its way is empty in rooms without one")]
    public Secret secret = new Secret();

    private const float PILES_LEFT_OUT = 0.35f;
    // Lots of it in a hidden room
    private const int HIDDEN_AMMO = 3;
    private const float APART = 1.1f;
    // In each area. They decide which dice they get.
    private const int FOUND = 0, FOR_LOCKDOWN = 1, HIDDEN = 2;

    public RoomShape Shape() => new RoomShape
    {
        Name = title, Kind = kind, Width = width, Height = height, Loot = loot.Length, HasSecret = secret.way != null, Doors = doors.Select(d => d.place).ToArray()
    };

    // With the outer wall
    public Rect Area => new Rect(transform.position.x + corner.x - 0.5f, transform.position.y + corner.y + 0.5f - height, width, height);

    public Rect Inside
    {
        get
        {
            Rect area = Area;
            return new Rect(area.x + 1f, area.y + 1f, area.width - 2f, area.height - 2f);
        }
    }

    public Vector3 InWorld(Vector3 place) => transform.TransformPoint(place);

    // Where the plan wants it: a tile to the right is one to the right, a tile down is one down
    public void MoveTo(PlannedRoom plan)
    {
        transform.position = new Vector3(plan.X + 0.5f - corner.x, -plan.Y - 0.5f - corner.y, 0f);
    }

    // Runs on every machine with the same dice, so all of them get the same room
    public void SetUp(PlannedRoom plan, int area, EndlessRooms parts, Dice dice)
    {
        for (int i = 0; i < doors.Length; i++)
            if (plan.Open.Contains(i)) doors[i].plug.SetActive(false);

        foreach (GameObject pile in piles)
            if (dice.Value() < PILES_LEFT_OUT && (plan.Secret == null || pile != secret.pile)) pile.SetActive(false);

        List<Vector3> places = loot.ToList();
        dice.Shuffle(places);
        for (int i = 0; i < plan.Loot.Count && i < places.Count; i++) Place(plan.Loot[i], places[i], area, FOUND, parts);
        // For what the team did, so there is none where the run starts
        if (area > 0 && kind == RoomKind.Safe)
            foreach (Vector3 place in chests) Place(LootKind.Chest, place, area, FOR_LOCKDOWN, parts);
        if (secret.way != null) SetUpSecret(plan.Secret, area, parts);
    }

    private void SetUpSecret(LootKind? what, int area, EndlessRooms parts)
    {
        // These are places in the world, and the room was only put there now
        secret.room.area.position += (Vector2)transform.position;
        if (secret.passage != null) secret.passage.area.position += (Vector2)transform.position;

        secret.wall.SetActive(what == null);
        secret.way.SetActive(what != null);
        secret.clue.SetActive(what != null);
        if (what == null) return;

        Rect inside = secret.room.area;
        Vector3 along = inside.width > inside.height ? Vector3.right : Vector3.up;
        int count = what == LootKind.Ammo ? HIDDEN_AMMO : 1;
        for (int i = 0; i < count; i++)
        {
            Vector3 place = transform.InverseTransformPoint(inside.center) + along * ((i - (count - 1) / 2f) * APART);
            GameObject placed = Place(what.Value, new Vector3(place.x, place.y, 0f), area, HIDDEN, parts);
            if (placed != null) secret.room.Hide(placed);
        }
    }

    private GameObject Place(LootKind what, Vector3 place, int area, int number, EndlessRooms parts)
    {
        GameObject prefab = what == LootKind.Ammo ? parts.ammoPickup : what == LootKind.Health ? parts.healthStation
            : what == LootKind.Chest ? parts.chest : parts.relic;
        // Until the rooms are built again
        if (prefab == null) return null;
        GameObject placed = Instantiate(prefab, transform);
        placed.transform.localPosition = place;
        if (placed.TryGetComponent(out EndlessChest chest))
        {
            chest.area = area;
            chest.number = number;
            chest.better = number == HIDDEN ? 1 : 0;
            chest.isForLockdown = number == FOR_LOCKDOWN;
        }
        return placed;
    }

    // Only for doors that have one. True if it was the other way before.
    public bool SetGate(Side side, bool isShut) => Set(DoorOn(side)?.gate, isShut);
    public bool SetInnerGate(Side side, bool isShut) => Set(DoorOn(side)?.inner, isShut);

    private static bool Set(GameObject gate, bool isShut)
    {
        if (gate == null || gate.activeSelf == isShut) return false;
        gate.SetActive(isShut);
        return true;
    }

    private Door DoorOn(Side side) => doors.FirstOrDefault(d => d.place.side == side);

    // Rooms from before there were any have none
    public bool HasMantrap(Side side) => DoorOn(side)?.inner != null;
    public Vector3 InnerGateAt(Side side) => DoorOn(side).inner.transform.position;

    public Vector3 GateAt(Side side) => doors.First(d => d.place.side == side).plug.transform.position;
}
