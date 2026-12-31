using UnityEngine;

// Lets a player in a jump over a barrel. For everybody else it stays solid, so it can still be shot with somebody above it.
// Added by ExplosiveBarrel and RoomProp. The low crates have their own, see Jumpable.
public class JumpOver : MonoBehaviour
{
    // Of the player who is over it, only the one of this machine bumps into it
    private Collider2D above;
    private Collider2D own;
    private PlayerMovement jumper;

    private void OnCollisionEnter2D(Collision2D collision) => LetOver(collision);
    private void OnCollisionStay2D(Collision2D collision) => LetOver(collision);

    private void LetOver(Collision2D collision)
    {
        if (above != null || !collision.transform.TryGetComponent(out PlayerMovement player) || !player.IsInTheAir) return;
        jumper = player;
        above = collision.collider;
        own = collision.otherCollider;
        Physics2D.IgnoreCollision(own, above);
    }

    // Who lands on it can walk off, and only then it is solid again
    private void FixedUpdate()
    {
        if (above == null || jumper.IsInTheAir || own.Distance(above).isOverlapped) return;
        Physics2D.IgnoreCollision(own, above, false);
        above = null;
    }
}
