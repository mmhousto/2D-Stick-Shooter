using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Draws what is dark behind every LowShadow of the scene in one go. Above the floor and below everything that stands on it.
public class LowShadows : MonoBehaviour
{
    private const int ORDER = -1;
    // Rubble and footprints have the same order. A little closer to the camera, so it is always on top of them.
    private const float CLOSER = -0.01f;
    // Lights of the level hardly ever change
    private const float SECONDS_TO_LOOK = 0.25f;

    // Between two rays. The edges of the objects have rays of their own.
    private const float DEGREES = 1.5f, EDGE = 0.02f;
    // Points on each ray, the light gets weaker on the way
    private const int STEPS = 12;
    // Nobody sees what a player does that far from the middle of the screen
    private const float TOO_FAR = 45f;

    // The lights one player carries
    public class Player
    {
        public Vector2 position;
        public readonly List<LightReach> lights = new List<LightReach>();

        public float At(Vector2 place)
        {
            float sum = 0f;
            foreach (LightReach light in lights) sum += light.At(place);
            return sum;
        }
    }

    private static LowShadows instance;

    private readonly List<Vector3> points = new List<Vector3>();
    private readonly List<Color> colors = new List<Color>();
    private readonly List<int> triangles = new List<int>();
    private readonly List<Player> players = new List<Player>();
    private readonly List<LightReach> level = new List<LightReach>(), near = new List<LightReach>();
    private readonly List<LowShadow> blockers = new List<LowShadow>();
    private readonly List<float> angles = new List<float>();
    private readonly Dictionary<Collider2D, bool> walls = new Dictionary<Collider2D, bool>();
    private readonly RaycastHit2D[] hits = new RaycastHit2D[32];
    private float untilLook;
    private Mesh mesh;
    private Material material;

    public static void Begin()
    {
        if (instance == null) instance = new GameObject("Low Shadows").AddComponent<LowShadows>();
    }

    private void Awake()
    {
        transform.position = new Vector3(0f, 0f, CLOSER);
        // Every sprite can use it, so it is always there. Shows the colors of the corners.
        material = new Material(Shader.Find("Sprites/Default"));
        mesh = new Mesh();
        mesh.MarkDynamic();
        gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer picture = gameObject.AddComponent<MeshRenderer>();
        picture.sharedMaterial = material;
        picture.sortingOrder = ORDER;
    }

    private void OnDestroy()
    {
        Destroy(mesh);
        Destroy(material);
    }

    // Everything one player's light cannot reach because something low is in the way: rays all around the player, dark from the first
    // low object to the next wall. Behind that Unity makes it dark already.
    private void AddShadowsOf(int number)
    {
        Player player = players[number];
        float reach = 0f;
        foreach (LightReach light in player.lights) reach = Mathf.Max(reach, light.FarFrom(player.position));
        if (reach == 0f) return;

        blockers.Clear();
        foreach (LowShadow low in LowShadow.All)
            if (low.LookFrom(player.position, reach)) blockers.Add(low);
        if (blockers.Count == 0) return;

        near.Clear();
        foreach (LightReach light in level)
            if (light.Reaches(player.position, reach)) near.Add(light);

        angles.Clear();
        for (float angle = 0f; angle < 360f; angle += DEGREES) angles.Add(angle);
        foreach (LowShadow low in blockers)
        {
            // Right before and right after it, so it has straight edges
            angles.Add(Mathf.Repeat(low.Left - EDGE, 360f));
            angles.Add(Mathf.Repeat(low.Left + EDGE, 360f));
            angles.Add(Mathf.Repeat(low.Right - EDGE, 360f));
            angles.Add(Mathf.Repeat(low.Right + EDGE, 360f));
        }
        angles.Sort();

        int first = -1, before = -1;
        for (int i = 0; i < angles.Count; i++)
        {
            int ray = AddRay(number, angles[i]);
            if (i == 0) first = ray;
            if (before >= 0 && ray >= 0) Connect(before, ray);
            before = ray;
        }
        // Once around
        if (first >= 0 && before >= 0) Connect(before, first);
    }

    // The first of its points, or -1 if nothing low is in the way
    private int AddRay(int number, float angle)
    {
        Player player = players[number];
        Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
        float start = float.MaxValue;
        foreach (LowShadow low in blockers)
            if (low.IsAt(angle)) start = Mathf.Min(start, low.DistanceTo(player.position, direction));
        if (start == float.MaxValue) return -1;

        float end = 0f;
        foreach (LightReach light in player.lights) end = Mathf.Max(end, light.FarFrom(player.position, angle));
        if (start < end) end = Mathf.Min(end, DistanceToWall(player.position, direction, end));
        if (start >= end) return -1;

        int first = points.Count;
        for (int i = 0; i < STEPS; i++)
        {
            Vector2 place = player.position + direction * Mathf.Lerp(start, end, (float)i / (STEPS - 1));
            points.Add(place);
            colors.Add(new Color(0f, 0f, 0f, PartOf(number, place)));
        }
        return first;
    }

    // How much of all the light there would come from this player. What others light up stays lit.
    private float PartOf(int number, Vector2 place)
    {
        float own = players[number].At(place), all = own;
        if (own <= 0f) return 0f;
        foreach (LightReach light in near) all += light.At(place);
        for (int i = 0; i < players.Count; i++)
            if (i != number) all += players[i].At(place);
        return own / all;
    }

    private void Connect(int before, int ray)
    {
        for (int i = 0; i < STEPS - 1; i++)
        {
            triangles.Add(before + i);
            triangles.Add(before + i + 1);
            triangles.Add(ray + i + 1);
            triangles.Add(before + i);
            triangles.Add(ray + i + 1);
            triangles.Add(ray + i);
        }
    }

    private float DistanceToWall(Vector2 from, Vector2 direction, float distance)
    {
        ContactFilter2D filter = new ContactFilter2D { useTriggers = false };
        // A crowd would not leave room for the wall behind it
        filter.SetLayerMask(~LayerMask.GetMask("Crate", "Floor", "Bullet", "Player", "Enemy"));
        int count = Physics2D.Raycast(from, direction, filter, hits, distance);
        for (int i = 0; i < count; i++)
            if (hits[i].distance < distance && IsWall(hits[i].collider)) distance = hits[i].distance;
        return distance;
    }

    // Walls are one big tilemap, everything else nobody can see past has a shadow of Unity
    private bool IsWall(Collider2D found)
    {
        if (walls.TryGetValue(found, out bool isWall)) return isWall;
        isWall = found.TryGetComponent(out UnityEngine.Tilemaps.Tilemap _) || found.GetComponentInParent<ShadowCaster2D>() != null;
        walls.Add(found, isWall);
        return isWall;
    }

    private void LookForLights()
    {
        untilLook -= Time.unscaledDeltaTime;
        if (untilLook > 0f) return;
        untilLook = SECONDS_TO_LOOK;
        level.Clear();
        walls.Clear();
        foreach (Light2D light in FindObjectsByType<Light2D>(FindObjectsSortMode.None))
        {
            if (!light.isActiveAndEnabled) continue;
            bool isCarried = false;
            foreach (SurroundingLight player in SurroundingLight.All) isCarried |= player.Owns(light);
            if (!isCarried) level.Add(new LightReach(light));
        }
    }

    // After everybody has moved
    private void LateUpdate()
    {
        LookForLights();
        while (players.Count < SurroundingLight.All.Count) players.Add(new Player());
        while (players.Count > SurroundingLight.All.Count) players.RemoveAt(players.Count - 1);
        for (int i = 0; i < players.Count; i++)
        {
            players[i].position = SurroundingLight.All[i].transform.position;
            players[i].lights.Clear();
            SurroundingLight.All[i].AddTo(players[i].lights);
        }

        points.Clear();
        colors.Clear();
        triangles.Clear();
        Camera view = Camera.main;
        for (int i = 0; i < players.Count; i++)
            if (view == null || Vector2.Distance(view.transform.position, players[i].position) < TOO_FAR) AddShadowsOf(i);

        mesh.Clear();
        // More corners than Unity expects when many players stand between many objects
        mesh.indexFormat = points.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
    }
}
