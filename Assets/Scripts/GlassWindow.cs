using NavMeshPlus.Components;
using UnityEngine;

// Both sides see each other, nobody gets through. One shot or an explosion breaks all of it, then it is a doorway.
// Its children are the panes.
public class GlassWindow : InteractableObject
{
    [Tooltip("What is left of a pane on the floor")]
    public Sprite shards;
    [Tooltip("Draws the shards below everybody who walks over them")]
    public int shardsOrder = -4;

    private bool wasHit;

    // Shot at, not used with Interact
    protected override bool CanInteract() => false;

    // Call on the machine that detected the hit. Several pellets hit at once, once is enough.
    public void Shatter()
    {
        if (wasHit) return;
        wasHit = true;
        ActivateForEveryone();
    }

    protected override void OnActivated()
    {
        Sounds.Play("glass", Sounds.MiddleOf(gameObject), 0.8f);
        foreach (SpriteRenderer pane in GetComponentsInChildren<SpriteRenderer>())
        {
            pane.sprite = shards;
            pane.sortingOrder = shardsOrder;
            Destroy(pane.GetComponent<Collider2D>());
            Destroy(pane.GetComponent<NavMeshModifier>());
        }
        LevelNavMesh.Rebuild();
    }
}
