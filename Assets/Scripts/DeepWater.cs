using UnityEngine;

// Nobody can cross it, also not with a jump, but shots fly over. A container dropped into it makes a bridge, see Crane.
public class DeepWater : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Collider2D>().excludeLayers = LayerMask.GetMask("Bullet");
    }
}
