using System.Collections.Generic;
using UnityEngine;

// Stops the light of the players, but is low or narrow enough to see past: pods, cabinets, lamps, turrets. The floor behind it is dark, but
// whoever stands there can be seen over it. LowShadows draws that.
// Behind the shadows of Unity everything is dark. Walls, doors, pillars, cars, containers, generators and dumpsters have those.
public class LowShadow : MonoBehaviour
{
    [Tooltip("Around the picture, one corner after the other. ZombSquare > Build makes it from what is drawn.")]
    public Vector2[] outline = new Vector2[0];

    public static readonly List<LowShadow> All = new List<LowShadow>();

    private Vector2[] corners;
    private float radius;
    // Seen from the player it was asked about last, in degrees
    private float middle, left, right;

    private void Awake()
    {
        corners = new Vector2[outline.Length];
        foreach (Vector2 corner in outline) radius = Mathf.Max(radius, corner.magnitude);
    }

    private void OnEnable()
    {
        All.Add(this);
        LowShadows.Begin();
    }

    private void OnDisable()
    {
        All.Remove(this);
    }

    // Call this before the others, once for each player. False when it is too far away to matter.
    public bool LookFrom(Vector2 from, float reach)
    {
        Vector2 way = (Vector2)transform.position - from;
        if (corners.Length < 3 || way.sqrMagnitude > (reach + radius) * (reach + radius)) return false;

        middle = Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg;
        left = right = 0f;
        for (int i = 0; i < corners.Length; i++)
        {
            corners[i] = transform.TransformPoint(outline[i]);
            Vector2 toCorner = corners[i] - from;
            float apart = Mathf.DeltaAngle(middle, Mathf.Atan2(toCorner.y, toCorner.x) * Mathf.Rad2Deg);
            left = Mathf.Max(left, apart);
            right = Mathf.Min(right, apart);
        }
        // Somebody is on top of it
        return left - right < 180f;
    }

    public float Left => middle + left;
    public float Right => middle + right;

    public bool IsAt(float angle)
    {
        float apart = Mathf.DeltaAngle(middle, angle);
        return apart <= left && apart >= right;
    }

    // How far the light gets that way before it is stopped
    public float DistanceTo(Vector2 from, Vector2 direction)
    {
        float nearest = float.MaxValue;
        for (int i = 0; i < corners.Length; i++)
        {
            Vector2 start = corners[i] - from, side = corners[(i + 1) % corners.Length] - corners[i];
            float across = direction.x * side.y - direction.y * side.x;
            if (Mathf.Abs(across) < 0.00001f) continue;
            float distance = (start.x * side.y - start.y * side.x) / across;
            float along = (start.x * direction.y - start.y * direction.x) / across;
            if (along >= 0f && along <= 1f && distance >= 0f) nearest = Mathf.Min(nearest, distance);
        }
        return nearest;
    }
}
