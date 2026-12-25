using System.Collections.Generic;
using NavMeshPlus.Components;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// A pillar in the arena of a boss. Good to hide behind until the boss comes through it.
public class BossCover : MonoBehaviour
{
    public static readonly List<BossCover> All = new List<BossCover>();

    [Tooltip("What is left of it on the floor")]
    public Sprite rubble;
    [Tooltip("Draws the rubble below everybody who walks over it")]
    public int rubbleOrder = -4;

    public Bounds Area { get; private set; }

    private void OnEnable()
    {
        Area = GetComponent<Collider2D>().bounds;
        All.Add(this);
    }

    private void OnDisable()
    {
        All.Remove(this);
    }

    // Runs on every peer
    public static void BreakAt(Vector2 position)
    {
        for (int i = All.Count - 1; i >= 0; i--)
            if (((Vector2)All[i].transform.position - position).sqrMagnitude < 0.01f) All[i].Break();
    }

    private void Break()
    {
        SpriteRenderer look = GetComponent<SpriteRenderer>();
        look.sprite = rubble;
        look.sortingOrder = rubbleOrder;
        Destroy(GetComponent<Collider2D>());
        Destroy(GetComponent<NavMeshModifier>());
        if (TryGetComponent(out ShadowCaster2D shadow)) Destroy(shadow);
        // Off the list
        enabled = false;
        LevelNavMesh.Rebuild();
    }
}
