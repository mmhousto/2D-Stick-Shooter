using UnityEngine;

// How strong an enemy is. Change the numbers in the Inspector (Assets/Enemies). The Blaster does 25 damage.
[CreateAssetMenu(menuName = "ZombSquare/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public int health = 100;
    [Tooltip("Part of its health added for each player after the first")]
    public float healthPerExtraPlayer = 0.2f;
    [Tooltip("Times the speed of the mode's standard enemy")]
    public float speed = 1f;
    public int contactDamage = 5;
    public int xp = 10;
    [Tooltip("Only for enemies with plates, see Armor")]
    public int armor;
    [Tooltip("Only for enemies with a small one on top, see Shield")]
    public int shield;
}
