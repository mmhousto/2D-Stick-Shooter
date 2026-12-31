using System.Collections.Generic;
using UnityEngine;

// Small squares that fly out of what is hit or destroyed: what enemies are made of, or splinters of a wall. Only pictures.
// All of them belong to one object in the scene and are used again.
public class Bits : MonoBehaviour
{
    private const int PICTURES = 3;
    // In a crowd the oldest ones make room
    private const int MOST = 160;
    private const float BRAKES = 5f;
    // Above the floor and the dead, below what still stands
    private const int ORDER = 9;
    private static readonly Color RED = new Color(0.76f, 0.15f, 0.12f), GREEN = new Color(0.15f, 0.6f, 0.23f);
    public static readonly Color YELLOW = new Color(1f, 0.72f, 0.2f), DUST = new Color(0.55f, 0.57f, 0.6f);

    private class Bit
    {
        public SpriteRenderer Look;
        public Vector2 Velocity;
        public float Age, Seconds, Size, Spin;
    }

    private static Bits instance;
    private static Sprite[] pictures;

    private readonly List<Bit> bits = new List<Bit>();
    private int next;
    private Material standard;

    // What it is made of, from its picture
    public static Color ColorOf(EnemyAI enemy)
    {
        SpriteRenderer look = enemy.GetComponent<SpriteRenderer>();
        return look != null && look.sprite != null && look.sprite.name.StartsWith("Fast") ? GREEN : RED;
    }

    // Lit ones stay dark in the dark. Without a material they glow a little.
    public static void Burst(Vector2 position, Color color, int count, float speed, float size, Material material = null)
    {
        if (pictures == null)
        {
            pictures = new Sprite[PICTURES];
            for (int i = 0; i < PICTURES; i++) pictures[i] = Resources.Load<Sprite>($"Effects/Bit{i + 1}");
        }
        // Goes with the level
        if (instance == null) instance = new GameObject("Bits").AddComponent<Bits>();
        for (int i = 0; i < count; i++) instance.Throw(position, color, speed, size, material);
    }

    private void Throw(Vector2 position, Color color, float speed, float size, Material material)
    {
        Bit bit = bits.Find(done => !done.Look.enabled);
        if (bit == null && bits.Count < MOST)
        {
            SpriteRenderer look = new GameObject("Bit").AddComponent<SpriteRenderer>();
            look.transform.SetParent(transform, false);
            look.sortingOrder = ORDER;
            standard = look.sharedMaterial;
            bits.Add(bit = new Bit { Look = look });
        }
        if (bit == null) bit = bits[next++ % MOST];

        float shade = Random.Range(0.8f, 1.1f);
        bit.Look.enabled = true;
        bit.Look.sprite = pictures[Random.Range(0, PICTURES)];
        bit.Look.sharedMaterial = material != null ? material : standard;
        bit.Look.color = new Color(color.r * shade, color.g * shade, color.b * shade);
        bit.Look.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, Random.value * 360f));
        bit.Velocity = Random.insideUnitCircle.normalized * (speed * Random.Range(0.4f, 1f));
        bit.Age = 0f;
        bit.Seconds = Random.Range(0.35f, 0.75f);
        bit.Size = size * Random.Range(0.6f, 1.2f);
        bit.Spin = Random.Range(-500f, 500f);
    }

    private void Update()
    {
        float slower = Mathf.Exp(-BRAKES * Time.deltaTime);
        foreach (Bit bit in bits)
        {
            if (!bit.Look.enabled) continue;
            bit.Age += Time.deltaTime;
            float left = 1f - bit.Age / bit.Seconds;
            if (left <= 0f)
            {
                bit.Look.enabled = false;
                continue;
            }
            bit.Velocity *= slower;
            bit.Look.transform.position += (Vector3)(bit.Velocity * Time.deltaTime);
            bit.Look.transform.Rotate(0f, 0f, bit.Spin * left * Time.deltaTime);
            // Whole until it is almost over, then it shrinks. Never see-through, that would show its outline.
            bit.Look.transform.localScale = Vector3.one * (bit.Size * Mathf.Clamp01(left * 2.5f));
        }
    }
}
