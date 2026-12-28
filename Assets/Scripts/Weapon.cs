using UnityEngine;

// What a weapon does and looks like. The numbers can be changed in the Inspector (Assets/Weapons).
[CreateAssetMenu(menuName = "ZombSquare/Weapon")]
public class Weapon : ScriptableObject
{
    public string displayName;
    public Sprite icon;
    public RuntimeAnimatorController animations;
    [Tooltip("Per pellet. The standard enemy has 100 health.")]
    public int damage = 25;
    [Tooltip("Seconds between shots, before upgrades")]
    public float fireInterval = 0.35f;
    [Tooltip("Seconds from pulling the trigger to the shot, when the flash shows in the animation")]
    public float shotDelay = 0.1f;
    public int pellets = 1;
    [Tooltip("In degrees. Several pellets are spread evenly over it, a single one goes anywhere in it.")]
    public float spread;
    [Tooltip("Where the barrel ends, on the picture of the weapon")]
    public float muzzle = 0.48f;

    [Tooltip("How many enemies a shot goes through before it stops in the next one")]
    public int pierces;

    [Tooltip("What only a legendary one can do, in Endless")]
    public WeaponSpecial special;

    [Header("Sound")]
    [Tooltip("Empty: the one on the player")]
    public AudioClip shotSound;
    [Range(0f, 1f)] public float shotVolume = 0.4f;

    [Header("Ammo")]
    [Tooltip("The most one weapon can hold, in shots. Two of a kind share their ammo and hold twice as much. 0: never runs out.")]
    public int maxAmmo;
    [Tooltip("What is in it when it is found")]
    public int foundAmmo;
    [Tooltip("What an ammo box adds")]
    public int boxAmmo;

    [Header("Heat")]
    [Tooltip("How much closer a shot brings it to overheating, which is at 1. 0: never gets hot.")]
    public float heatPerShot;
}
