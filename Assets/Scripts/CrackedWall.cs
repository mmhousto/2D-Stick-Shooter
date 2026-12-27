using System.Collections.Generic;
using UnityEngine;

// Bullets do nothing to it, only an explosion opens it. Its children are the wall pieces.
public class CrackedWall : MonoBehaviour
{
    public static readonly List<CrackedWall> All = new List<CrackedWall>();

    private void OnEnable()
    {
        All.Add(this);
    }

    private void OnDisable()
    {
        All.Remove(this);
    }

    public bool IsWithin(Vector3 position, float radius)
    {
        foreach (Transform piece in transform)
            if (((Vector2)(piece.position - position)).magnitude <= radius) return true;
        return false;
    }

    // Runs on every peer
    public void Break()
    {
        Sounds.Play("pillar", Sounds.MiddleOf(gameObject), 0.8f);
        gameObject.SetActive(false);
        Destroy(gameObject);
        LevelNavMesh.Rebuild();
    }
}
