using System.Collections.Generic;
using NavMeshPlus.Components;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// A pillar in the arena of a boss. Good to hide behind until the boss comes through it.
public class BossCover : MonoBehaviour
{
    public static readonly List<BossCover> All = new List<BossCover>();
    private static readonly List<BossCover> broken = new List<BossCover>();

    [Tooltip("What is left of it on the floor")]
    public Sprite rubble;
    [Tooltip("Draws the rubble below everybody who walks over it")]
    public int rubbleOrder = -4;

    // In Endless a room is only moved to its place once it is there, so not in the world
    private Vector3 middle, size;

    public Bounds Area => new Bounds(transform.position + middle, size);

    private Sprite whole;
    private int wholeOrder;

    private void OnEnable()
    {
        Bounds area = GetComponent<Collider2D>().bounds;
        middle = area.center - transform.position;
        size = area.size;
        All.Add(this);
    }

    private void OnDisable()
    {
        All.Remove(this);
    }

    private void OnDestroy()
    {
        broken.Remove(this);
    }

    // Runs on every peer. The final arena can put up new ones, but not into the boss.
    public static void RiseAll(Vector2 boss, float half)
    {
        for (int i = broken.Count - 1; i >= 0; i--)
        {
            Vector2 apart = (Vector2)broken[i].Area.center - boss;
            Vector3 size = broken[i].Area.size;
            if (Mathf.Abs(apart.x) < half + size.x / 2f && Mathf.Abs(apart.y) < half + size.y / 2f) continue;
            broken[i].Rise();
        }
        LevelNavMesh.Rebuild();
    }

    private void Rise()
    {
        broken.Remove(this);
        SpriteRenderer look = GetComponent<SpriteRenderer>();
        look.sprite = whole;
        look.sortingOrder = wholeOrder;
        SetSolid(true);
        // Back on the list
        enabled = true;
    }

    private void SetSolid(bool isSolid)
    {
        GetComponent<Collider2D>().enabled = isSolid;
        if (TryGetComponent(out NavMeshModifier modifier)) modifier.enabled = isSolid;
        if (TryGetComponent(out ShadowCaster2D shadow)) shadow.enabled = isSolid;
    }

    // Runs on every peer
    public static void BreakAt(Vector2 position)
    {
        for (int i = All.Count - 1; i >= 0; i--)
            if (((Vector2)All[i].transform.position - position).sqrMagnitude < 0.01f) All[i].Break();
    }

    private void Break()
    {
        Sounds.Play("pillar", transform.position);
        Juice.ShakeAt(transform.position, 0.5f);
        SpriteRenderer look = GetComponent<SpriteRenderer>();
        whole = look.sprite;
        wholeOrder = look.sortingOrder;
        look.sprite = rubble;
        look.sortingOrder = rubbleOrder;
        SetSolid(false);
        broken.Add(this);
        // Off the list
        enabled = false;
        LevelNavMesh.Rebuild();
    }
}
