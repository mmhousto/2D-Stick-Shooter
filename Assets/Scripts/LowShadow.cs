using System.Collections.Generic;
using UnityEngine;

// A short shadow for what does not reach the ceiling: cars, machines, lamps. It points away from the players and fades out soon.
// The shadows of Unity go on until the light ends, so they are only for walls, doors, pillars and cabinets.
public class LowShadow : MonoBehaviour
{
    private const float SHORTEST = 0.6f, LONGEST = 1.8f;
    // It begins below the picture, so there is no bright line between them
    private const float BELOW = 0.85f;
    private const float FADES_PER_SECOND = 6f;

    [Tooltip("In tiles, around the middle of the object")]
    public Vector2 size = Vector2.one;

    public static readonly List<LowShadow> All = new List<LowShadow>();

    private static readonly RaycastHit2D[] hits = new RaycastHit2D[16];
    private readonly Vector2[] corners = new Vector2[4];
    // How much each player shines on it. Comes and goes softly at the corner of a wall.
    private readonly float[] lit = new float[4];

    private void OnEnable()
    {
        All.Add(this);
        LowShadows.Begin();
    }

    private void OnDisable()
    {
        All.Remove(this);
        System.Array.Clear(lit, 0, lit.Length);
    }

    // Adds the shadow this light makes, two corners at the object and two where it ends for each side that faces away
    public void AddTo(List<Vector3> points, List<Color> colors, List<int> triangles, SurroundingLight player, int number, float darkest)
    {
        if (number >= lit.Length) return;
        Vector2 from = player.transform.position, middle = transform.position;
        float light = player.LightAt(middle);
        lit[number] = Mathf.MoveTowards(lit[number], light > 0f && !IsWallBetween(from, middle) ? 1f : 0f, FADES_PER_SECOND * Time.deltaTime);
        float dark = darkest * light * lit[number];
        if (dark < 0.01f) return;

        Vector2 half = size * (0.5f * BELOW);
        corners[0] = transform.TransformPoint(new Vector3(-half.x, -half.y));
        corners[1] = transform.TransformPoint(new Vector3(half.x, -half.y));
        corners[2] = transform.TransformPoint(new Vector3(half.x, half.y));
        corners[3] = transform.TransformPoint(new Vector3(-half.x, half.y));
        float length = Mathf.Clamp(0.3f + 0.75f * Mathf.Min(size.x, size.y), SHORTEST, LONGEST) + (1f - BELOW) * Mathf.Min(size.x, size.y);

        Color start = new Color(0f, 0f, 0f, dark), end = Color.clear;
        for (int i = 0; i < corners.Length; i++)
        {
            Vector2 a = corners[i], b = corners[(i + 1) % corners.Length];
            if (Vector2.Dot((a + b) / 2f - middle, a - from) <= 0f) continue;

            int first = points.Count;
            points.Add(a);
            points.Add(b);
            points.Add(b + (b - from).normalized * length);
            points.Add(a + (a - from).normalized * length);
            colors.Add(start);
            colors.Add(start);
            colors.Add(end);
            colors.Add(end);
            triangles.Add(first);
            triangles.Add(first + 1);
            triangles.Add(first + 2);
            triangles.Add(first);
            triangles.Add(first + 2);
            triangles.Add(first + 3);
        }
    }

    // Walls are one big tilemap, doors and pillars have a shadow of Unity
    private static bool IsWallBetween(Vector2 from, Vector2 to)
    {
        int count = Physics2D.Linecast(from, to, new ContactFilter2D { useTriggers = false }, hits);
        for (int i = 0; i < count; i++)
        {
            Collider2D found = hits[i].collider;
            if (found.TryGetComponent(out UnityEngine.Tilemaps.Tilemap _)) return true;
            if (found.GetComponentInParent<UnityEngine.Rendering.Universal.ShadowCaster2D>() != null) return true;
        }
        return false;
    }
}
