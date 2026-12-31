using UnityEngine;

// Enemies swell for a moment when they are hit. Only their picture: a copy of it grows, and the enemy itself stays the same
// square for walls, shots and the navigation. Added by EnemyAI on every machine.
public class HitSwell : MonoBehaviour
{
    private const float SECONDS = 0.14f, SIZE = 0.16f;

    private SpriteRenderer source, look;
    private Transform body;
    // For what it wears
    public Transform Body => body;
    private float hit;

    private void Awake()
    {
        source = GetComponent<SpriteRenderer>();
        body = new GameObject("Look").transform;
        body.SetParent(transform, false);
        look = body.gameObject.AddComponent<SpriteRenderer>();
        look.gameObject.layer = gameObject.layer;
        // Everybody else still uses the one of the enemy: its color, its picture and whether it is on
        source.forceRenderingOff = true;
        Copy();
    }

    private void Start()
    {
        // The plates belong to the picture
        if (TryGetComponent(out Armor armor)) armor.WearOn(body);
    }

    private void OnEnable()
    {
        hit = 0f;
        body.localScale = Vector3.one;
    }

    public void Hit() => hit = 1f;

    private void LateUpdate()
    {
        if (hit > 0f)
        {
            hit = Mathf.Max(0f, hit - Time.deltaTime / SECONDS);
            float swell = 1f + SIZE * hit;
            body.localScale = new Vector3(swell, swell, 1f);
        }
        Copy();
    }

    private void Copy()
    {
        look.enabled = source.enabled;
        look.sprite = source.sprite;
        look.color = source.color;
        look.flipX = source.flipX;
        look.sharedMaterial = source.sharedMaterial;
        look.sortingLayerID = source.sortingLayerID;
        look.sortingOrder = source.sortingOrder;
    }
}
