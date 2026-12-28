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

    private const float PILES_LEFT_OUT = 0.35f;

    public RoomShape Shape() => new RoomShape
    {
        Name = title, Kind = kind, Width = width, Height = height, Loot = loot.Length, Doors = doors.Select(d => d.place).ToArray()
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
    public void SetUp(PlannedRoom plan, EndlessRooms parts, Dice dice)
    {
        for (int i = 0; i < doors.Length; i++)
            if (plan.Open.Contains(i)) doors[i].plug.SetActive(false);

        foreach (GameObject pile in piles)
            if (dice.Value() < PILES_LEFT_OUT) pile.SetActive(false);

        List<Vector3> places = loot.ToList();
        dice.Shuffle(places);
        for (int i = 0; i < plan.Loot.Count && i < places.Count; i++) Place(plan.Loot[i], places[i], parts);
    }

    private void Place(PlannedLoot what, Vector3 place, EndlessRooms parts)
    {
        GameObject prefab = what.Kind == LootKind.Ammo ? parts.ammoPickup : what.Kind == LootKind.Health ? parts.healthStation : parts.weaponPickup;
        GameObject placed = Instantiate(prefab, transform);
        placed.transform.localPosition = place;
        if (what.Kind != LootKind.Weapon) return;

        Weapon weapon = parts.weapons[what.Weapon];
        placed.GetComponent<WeaponPickup>().weapon = weapon;
        placed.GetComponent<SpriteRenderer>().sprite = weapon.icon;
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
