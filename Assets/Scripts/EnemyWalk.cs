using UnityEngine;

// Enemies hop and tilt while they walk, and swell for a moment when they are hit. Only their picture: a copy of it moves, and
// the enemy itself stays the same square for walls, shots and the navigation. Added by EnemyAI on every machine.
public class EnemyWalk : MonoBehaviour
{
    private const float HOP = 0.07f, TILT = 5f, SQUASH = 0.06f;
    // Two hops, one to each side
    private const float TILES_PER_STEP = 0.75f;
    // Faster than anybody walks: it was put somewhere else
    private const float FARTHEST = 1f;
    private const float SECONDS_OF_HIT = 0.14f, HIT_SIZE = 0.16f;

    private SpriteRenderer source, look;
    private Transform body;
    // For what it wears
    public Transform Body => body;
    private Vector2 last;
    private float steps, strength, hit;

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
        last = transform.position;
        strength = hit = 0f;
        // Not all in step
        steps = Random.value * 2f;
    }

    public void Hit() => hit = 1f;

    private void LateUpdate()
    {
        Vector2 now = transform.position;
        float way = Vector2.Distance(now, last);
        last = now;
        if (Time.deltaTime <= 0f) return;

        bool isWalking = way > 0.2f * Time.deltaTime && way < FARTHEST;
        if (isWalking) steps += way / TILES_PER_STEP;
        // Fades in and out, on other machines it moves a little unevenly
        strength = Mathf.MoveTowards(strength, isWalking ? 1f : 0f, 6f * Time.deltaTime);
        hit = Mathf.Max(0f, hit - Time.deltaTime / SECONDS_OF_HIT);

        float side = Mathf.Sin(steps * Mathf.PI), up = Mathf.Abs(side) * strength;
        float swell = 1f + HIT_SIZE * hit;
        body.localPosition = new Vector3(0f, HOP * up, 0f);
        body.localRotation = Quaternion.Euler(0f, 0f, TILT * side * strength);
        // Flat when it lands, long in the air
        float squash = SQUASH * (up - 0.5f) * strength;
        body.localScale = new Vector3((1f - squash) * swell, (1f + squash) * swell, 1f);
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
