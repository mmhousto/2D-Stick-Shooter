using System.Collections.Generic;
using UnityEngine;

// A short shadow for what does not reach the ceiling: cars, machines, cabinets, lamps. It points away from the players and takes away all of
// their light, and ends soon.
// The shadows of Unity go on until the light ends, so they are only for walls, doors and pillars.
public class LowShadow : MonoBehaviour
{
    private const float SHORTEST = 1f, LONGEST = 2.6f;
    // All of the light is gone up to this part of it, then it comes back
    private const float SOLID = 0.6f;
    // In tiles. Shadows follow the edge of a flashlight in steps of this.
    private const float STEP = 0.35f;
    private const float FADES_PER_SECOND = 6f;

    [Tooltip("Around the picture, one corner after the other. ZombSquare > Build makes it from what is drawn.")]
    public Vector2[] outline = new Vector2[0];

    public static readonly List<LowShadow> All = new List<LowShadow>();

    private static readonly RaycastHit2D[] hits = new RaycastHit2D[16];
    private Vector2[] corners;
    private Vector2 center;
    private float length, radius;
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
        length = Mathf.Clamp(0.6f + Mathf.Min(most.x - least.x, most.y - least.y), SHORTEST, LONGEST);
        radius = (most - least).magnitude / 2f + length;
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

    // Adds the shadow of each player's light. For each side that faces away: from the side to where it ends, and the part below the
    // object, so there is no light where the picture has a hole or a round corner.
    public void AddTo(LowShadows picture)
    {
        Vector2 middle = transform.TransformPoint(center);
        bool isReady = false;
        for (int number = 0; number < picture.Players.Count && number < lit.Length; number++)
        {
            Vector2 from = picture.Players[number].position;
            bool isNear = picture.Players[number].Reaches(middle, radius);
            lit[number] = Mathf.MoveTowards(lit[number], isNear && !IsWallBetween(from, middle) ? 1f : 0f, FADES_PER_SECOND * Time.deltaTime);
            if (!isNear || lit[number] <= 0f) continue;

            if (!isReady)
            {
                for (int i = 0; i < corners.Length; i++) corners[i] = transform.TransformPoint(outline[i]);
                picture.LookAround(middle, radius);
                isReady = true;
            }
            for (int i = 0; i < corners.Length; i++) AddSide(picture, number, from, middle, corners[i], corners[(i + 1) % corners.Length]);
        }
    }

    private void AddSide(LowShadows picture, int number, Vector2 from, Vector2 middle, Vector2 a, Vector2 b)
    {
        Vector2 outward = Vector2.Perpendicular(b - a);
        if (Vector2.Dot(outward, a - middle) < 0f) outward = -outward;
        if (Vector2.Dot(outward, a - from) <= 0f) return;

        int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / STEP));
        for (int i = 0; i <= steps; i++)
        {
            Vector2 edge = Vector2.Lerp(a, b, (float)i / steps), way = (edge - from).normalized * length;
            int first = picture.Add(middle, number, lit[number]);
            picture.Add(edge, number, lit[number]);
            picture.Add(edge + way * SOLID, number, lit[number]);
            picture.Add(edge + way, number, 0f);
            // To the four of the step before
            if (i == 0) continue;
            for (int row = 0; row < 3; row++) picture.Connect(first - 4 + row, first - 3 + row, first + 1 + row, first + row);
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
