using UnityEngine;

// Everything the rooms of Endless are put together from. Made by ZombSquare > Build Endless Rooms.
public class EndlessRooms : ScriptableObject
{
    [Tooltip("The order matters: it decides which rooms a run gets")]
    public EndlessRoom[] rooms = new EndlessRoom[0];
    public GameObject healthStation;
    public GameObject ammoPickup;
    public GameObject chest;
    public GameObject relic;
    [Tooltip("The first is the one everybody has")]
    public Weapon[] weapons = new Weapon[0];
}
