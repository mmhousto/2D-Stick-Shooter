using UnityEngine;

// Shoot it: hurts everything near it, sets off other barrels and breaks cracked walls.
// Health decides when it blows up.
[RequireComponent(typeof(Health))]
public class ExplosiveBarrel : MonoBehaviour
{
    // The round sprite, reused for the blast
    public static Sprite Circle { get; private set; }

    private void Awake()
    {
        Circle = GetComponent<SpriteRenderer>().sprite;
    }

    // Server in coop, local in solo
    public void Explode()
    {
        NetworkGameManager.Instance.Explode(transform.position);
    }
}
