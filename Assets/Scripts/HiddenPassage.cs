using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// A hole in a wall that looks like a damaged piece of wall. Something to jump over stands in front of it.
// The picture goes away for good once a player climbs in.
public class HiddenPassage : MonoBehaviour
{
    private const float SECONDS_TO_FADE = 0.5f;
    // Already open to somebody on top of what stands in front of it
    private const float REACH = 0.7f;

    [Tooltip("In the world")]
    public Rect area;
    [Tooltip("What makes it look like a wall")]
    public SpriteRenderer[] cover = new SpriteRenderer[0];

    private Rect reach;

    private void Start()
    {
        reach = new Rect(area.x - REACH, area.y - REACH, area.width + REACH * 2f, area.height + REACH * 2f);
    }

    // Every peer looks for itself, players stand at the same place everywhere
    private void Update()
    {
        foreach (Health player in Health.Players)
        {
            if (player.IsDead || !reach.Contains((Vector2)player.transform.position)) continue;
            enabled = false;
            Sounds.Play("stone-door", area.center, 0.7f);
            StartCoroutine(Open());
            return;
        }
    }

    private IEnumerator Open()
    {
        if (TryGetComponent(out ShadowCaster2D shadow)) shadow.enabled = false;
        ObjectiveDisplay.ShowMessage("A way through the wall. You found a secret!", 3f);
        for (float time = 0f; time < SECONDS_TO_FADE; time += Time.deltaTime)
        {
            foreach (SpriteRenderer piece in cover) piece.color = new Color(1f, 1f, 1f, 1f - time / SECONDS_TO_FADE);
            yield return null;
        }
        foreach (SpriteRenderer piece in cover) piece.enabled = false;
    }
}
