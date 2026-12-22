using UnityEngine;

// Shoot it: hurts everything near it, sets off other barrels and breaks cracked walls.
// Health decides when it blows up.
[RequireComponent(typeof(Health))]
public class ExplosiveBarrel : MonoBehaviour
{
    // The plain sprite, reused for the blast
    public static Sprite Square { get; private set; }

    private void Awake()
    {
        Square = GetComponent<SpriteRenderer>().sprite;
    }

    // Server in coop, local in solo
    public void Explode()
    {
        NetworkGameManager.Instance.Explode(transform.position);
    }
}
