using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Draws every LowShadow of the scene in one go. Above the floor and below everything that stands on it.
public class LowShadows : MonoBehaviour
{
    private const int ORDER = -1;
    // Rubble and footprints have the same order. A little closer to the camera, so it is always on top of them.
    private const float CLOSER = -0.01f;
    // Lights of the level hardly ever change
    private const float SECONDS_TO_LOOK = 0.25f;

    // The lights one player carries
    public class Player
    {
        public Vector2 position;
        public readonly List<LightReach> lights = new List<LightReach>();

        public bool Reaches(Vector2 place, float around)
        {
            foreach (LightReach light in lights)
                if (light.Reaches(place, around)) return true;
            return false;
        }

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
    private float untilLook;
    private Mesh mesh;
    private Material material;

    public List<Player> Players => players;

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

    // Only the lights of the level that shine there count until the next call
    public void LookAround(Vector2 place, float radius)
    {
        near.Clear();
        foreach (LightReach light in level)
            if (light.Reaches(place, radius)) near.Add(light);
    }

    // A corner. How dark it is depends on how much of all the light there comes from this player: what others light up stays lit.
    public int Add(Vector2 place, int number, float strength)
    {
        float dark = 0f;
        if (strength > 0f)
        {
            float own = players[number].At(place), all = own;
            if (own > 0f)
            {
                foreach (LightReach light in near) all += light.At(place);
                for (int i = 0; i < players.Count; i++)
                    if (i != number) all += players[i].At(place);
                dark = strength * own / all;
            }
        }
        points.Add(place);
        colors.Add(new Color(0f, 0f, 0f, dark));
        return points.Count - 1;
    }

    public void Connect(int a, int b, int c, int d)
    {
        triangles.Add(a);
        triangles.Add(b);
        triangles.Add(c);
        triangles.Add(a);
        triangles.Add(c);
        triangles.Add(d);
    }

    private void LookForLights()
    {
        untilLook -= Time.unscaledDeltaTime;
        if (untilLook > 0f) return;
        untilLook = SECONDS_TO_LOOK;
        level.Clear();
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
        foreach (LowShadow low in LowShadow.All) low.AddTo(this);

        mesh.Clear();
        // More corners than Unity expects when many players stand between many objects
        mesh.indexFormat = points.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
    }
}
