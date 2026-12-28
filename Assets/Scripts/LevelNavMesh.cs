using System.Collections;
using NavMeshPlus.Components;
using UnityEngine;

// Updates where enemies can walk after a door, crate or wall is gone.
// Lives on the surface, so it keeps running when the object that asked for it disables itself.
public class LevelNavMesh : MonoBehaviour
{
    private const float DEPTH = 10f;
    private static LevelNavMesh instance;

    private NavMeshSurface surface;
    private bool requested;
    private bool isUpdating;

    // Swaps the baked asset for a copy that can be changed. LevelBuilder puts this in the scene, so that happens
    // before any enemy stands on it.
    private void Awake()
    {
        surface = GetComponent<NavMeshSurface>();
        instance = this;
        surface.BuildNavMesh();
    }

    private void Start()
    {
        StartCoroutine(Run());
    }

    public static void Rebuild()
    {
        if (Find()) instance.requested = true;
    }

    // False while an update is still on its way
    public static bool IsReady => instance != null && !instance.requested && !instance.isUpdating;

    // Endless moves on forever. Without this the surface covers everything from the middle of the world to where the players are.
    public static void Cover(Rect area)
    {
        if (!Find()) return;
        NavMeshSurface surface = instance.surface;
        surface.collectObjects = CollectObjects.Volume;
        surface.center = surface.transform.InverseTransformPoint(new Vector3(area.center.x, area.center.y, 0f));
        // It lies on its back, so its own up is towards the camera
        surface.size = new Vector3(area.width, DEPTH, area.height);
        instance.requested = true;
    }

    private static bool Find()
    {
        if (instance != null) return true;
        NavMeshSurface found = FindFirstObjectByType<NavMeshSurface>();
        if (found == null) return false;
        instance = found.TryGetComponent(out LevelNavMesh own) ? own : found.gameObject.AddComponent<LevelNavMesh>();
        return true;
    }

    // Several requests in one frame, a chain of barrels for example, become one update
    private IEnumerator Run()
    {
        while (true)
        {
            // A frame later, so objects destroyed this frame are gone
            yield return null;
            if (!requested) continue;
            isUpdating = true;
            requested = false;
            yield return null;

            // None yet when there was nothing to walk on at the start
            if (surface.navMeshData == null) surface.BuildNavMesh();
            else yield return surface.UpdateNavMesh(surface.navMeshData);
            isUpdating = false;
        }
    }
}
