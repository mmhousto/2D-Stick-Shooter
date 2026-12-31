using System.Collections.Generic;
using UnityEngine;

// Draws every LowShadow of the scene in one go. Above the floor and below everything that stands on it.
public class LowShadows : MonoBehaviour
{
    private const int ORDER = -1;
    // Rubble and footprints have the same order. A little closer to the camera, so it is always on top of them.
    private const float CLOSER = -0.01f;
    // Of all the light there is, when a flashlight points right at it
    private const float DARKEST = 0.9f;

    private static LowShadows instance;

    private readonly List<Vector3> points = new List<Vector3>();
    private readonly List<Color> colors = new List<Color>();
    private readonly List<int> triangles = new List<int>();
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

    // After everybody has moved
    private void LateUpdate()
    {
        points.Clear();
        colors.Clear();
        triangles.Clear();
        for (int i = 0; i < SurroundingLight.All.Count; i++)
            foreach (LowShadow low in LowShadow.All) low.AddTo(points, colors, triangles, SurroundingLight.All[i], i, DARKEST);

        mesh.Clear();
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
    }
}
