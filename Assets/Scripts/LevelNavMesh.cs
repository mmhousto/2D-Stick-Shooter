using System.Collections;
using NavMeshPlus.Components;
using UnityEngine;

// Updates where enemies can walk after a door, crate or wall is gone.
// Lives on the surface, so it keeps running when the object that asked for it disables itself.
public class LevelNavMesh : MonoBehaviour
{
    private static LevelNavMesh instance;

    private NavMeshSurface surface;
    private bool requested;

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
        if (instance == null)
        {
            NavMeshSurface found = FindFirstObjectByType<NavMeshSurface>();
            if (found == null) return;
            instance = found.gameObject.AddComponent<LevelNavMesh>();
        }
        instance.requested = true;
    }

    // Several requests in one frame, a chain of barrels for example, become one update
    private IEnumerator Run()
    {
        while (true)
        {
            // A frame later, so objects destroyed this frame are gone
            yield return null;
            if (!requested) continue;
            requested = false;
            yield return null;

            yield return surface.UpdateNavMesh(surface.navMeshData);
        }
    }
}
