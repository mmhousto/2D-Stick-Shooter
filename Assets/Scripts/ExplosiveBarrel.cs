using UnityEngine;

// Shoot it: hurts everything near it, sets off other barrels and breaks cracked walls.
// Health decides when it blows up.
[RequireComponent(typeof(Health))]
public class ExplosiveBarrel : MonoBehaviour
{
    private void Awake() => gameObject.AddComponent<JumpOver>();

    // Server in coop, local in solo
    public void Explode(ulong by)
    {
        NetworkGameManager.Instance.Explode(transform.position, by);
    }
}
