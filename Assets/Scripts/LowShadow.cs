using System.Collections.Generic;
using UnityEngine;

// A short shadow for what does not reach the ceiling: cars, machines, cabinets, lamps. It points away from the players and fades out soon.
// The shadows of Unity go on until the light ends, so they are only for walls, doors and pillars.
public class LowShadow : MonoBehaviour
{
    private const float SHORTEST = 0.6f, LONGEST = 1.8f;
    private const float FADES_PER_SECOND = 6f;

    [Tooltip("Around the picture, one corner after the other. ZombSquare > Build makes it from what is drawn.")]
    public Vector2[] outline = new Vector2[0];

    public static readonly List<LowShadow> All = new List<LowShadow>();

    private static readonly RaycastHit2D[] hits = new RaycastHit2D[16];
    private Vector2[] corners;
    private Vector2 center;
    private float length;
    // How much each player shines on it. Comes and goes softly at the corner of a wall.
    private readonly float[] lit = new float[4];

    private void Awake()
    {
        corners = new Vector2[outline.Length];
        if (outline.Length == 0) return;
        Vector2 least = outline[0], most = outline[0];
        foreach (Vector2 corner in outline)
        {
            center += corner / outline.Length;
            least = Vector2.Min(least, corner);
            most = Vector2.Max(most, corner);
        }
        length = Mathf.Clamp(0.3f + 0.75f * Mathf.Min(most.x - least.x, most.y - least.y), SHORTEST, LONGEST);
    }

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

    // Adds the shadow this light makes. For each side that faces away: from the side to where it ends, and the part below the object,
    // so there is no light where the picture has a hole or a round corner.
    public void AddTo(List<Vector3> points, List<Color> colors, List<int> triangles, SurroundingLight player, int number, float darkest)
    {
        if (number >= lit.Length) return;
        Vector2 from = player.transform.position, middle = transform.TransformPoint(center);
        float light = player.LightAt(middle);
        lit[number] = Mathf.MoveTowards(lit[number], light > 0f && !IsWallBetween(from, middle) ? 1f : 0f, FADES_PER_SECOND * Time.deltaTime);
        float dark = darkest * light * lit[number];
        if (dark < 0.01f) return;

        for (int i = 0; i < corners.Length; i++) corners[i] = transform.TransformPoint(outline[i]);
        Color start = new Color(0f, 0f, 0f, dark), end = Color.clear;
        for (int i = 0; i < corners.Length; i++)
        {
            Vector2 a = corners[i], b = corners[(i + 1) % corners.Length];
            Vector2 outward = Vector2.Perpendicular(b - a);
            if (Vector2.Dot(outward, a - middle) < 0f) outward = -outward;
            if (Vector2.Dot(outward, a - from) <= 0f) continue;

            int first = points.Count;
            points.Add(a);
            points.Add(b);
            points.Add(b + (b - from).normalized * length);
            points.Add(a + (a - from).normalized * length);
            points.Add(middle);
            colors.Add(start);
            colors.Add(start);
            colors.Add(end);
            colors.Add(end);
            colors.Add(start);
            triangles.Add(first);
            triangles.Add(first + 1);
            triangles.Add(first + 2);
            triangles.Add(first);
            triangles.Add(first + 2);
            triangles.Add(first + 3);
            triangles.Add(first + 4);
            triangles.Add(first + 1);
            triangles.Add(first);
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
