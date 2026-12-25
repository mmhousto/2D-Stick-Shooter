using UnityEngine;

// A piece of armor that was shot off: flies away from the enemy, spins and fades. Only a picture.
public class FallingPlate : MonoBehaviour
{
    private const float SECONDS = 0.6f;
    private const float SPEED = 2.5f;
    private const float SPIN = 240f;

    private SpriteRenderer sprite;
    private Vector3 direction;
    private float age;

    public static void Drop(SpriteRenderer plate, Vector3 center)
    {
        SpriteRenderer copy = new GameObject("Falling Plate").AddComponent<SpriteRenderer>();
        copy.transform.SetPositionAndRotation(plate.transform.position, plate.transform.rotation);
        copy.transform.localScale = plate.transform.lossyScale;
        copy.sprite = plate.sprite;
        copy.color = plate.color;
        copy.flipY = plate.flipY;
        copy.sharedMaterial = plate.sharedMaterial;
        copy.sortingLayerID = plate.sortingLayerID;
        copy.sortingOrder = plate.sortingOrder;

        FallingPlate falling = copy.gameObject.AddComponent<FallingPlate>();
        falling.sprite = copy;
        falling.direction = (plate.transform.position - center).normalized;
    }

    private void Update()
    {
        age += Time.deltaTime;
        if (age >= SECONDS)
        {
            Destroy(gameObject);
            return;
        }

        float left = 1f - age / SECONDS;
        transform.position += direction * (SPEED * left * Time.deltaTime);
        transform.Rotate(0f, 0f, SPIN * left * Time.deltaTime);
        Color color = sprite.color;
        color.a = left;
        sprite.color = color;
    }
}
