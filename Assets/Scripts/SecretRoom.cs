using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Pitch black from the outside, so nobody sees what is in there. Once a player steps in, the black goes away for good
// and everything useful glows. The room itself has no light, only flashlights help.
public class SecretRoom : MonoBehaviour
{
    private const float SECONDS_TO_FADE = 0.6f;

    private static readonly List<SecretRoom> all = new List<SecretRoom>();

    [Tooltip("In the world")]
    public Rect area;
    [Tooltip("Black, above everything")]
    public SpriteRenderer cover;
    [Tooltip("Of the things in there. They would shine through the walls and give it away.")]
    public Light2D[] glows = new Light2D[0];

    // Somebody was in there
    public bool IsRevealed { get; private set; }

    private void OnEnable()
    {
        all.Add(this);
    }

    private void OnDisable()
    {
        all.Remove(this);
    }

    private void Awake()
    {
        cover.enabled = true;
        foreach (Light2D glow in glows) glow.enabled = false;
    }

    // For what is only put in there while playing. Its light waits like the others.
    public void Hide(GameObject thing)
    {
        if (!thing.TryGetComponent(out Light2D glow)) return;
        glow.enabled = false;
        glows = glows.Append(glow).ToArray();
    }

    // Also after somebody found it
    public static bool IsIn(Vector2 position)
    {
        foreach (SecretRoom room in all)
            if (room.area.Contains(position)) return true;
        return false;
    }

    // Every peer looks for itself, players stand at the same place everywhere
    private void Update()
    {
        if (IsRevealed) return;
        foreach (Health player in Health.Players)
        {
            if (player.IsDead || !area.Contains((Vector2)player.transform.position)) continue;
            IsRevealed = true;
            StartCoroutine(Reveal());
            return;
        }
    }

    private IEnumerator Reveal()
    {
        foreach (Light2D glow in glows)
            if (glow != null) glow.enabled = true;
        for (float time = 0f; time < SECONDS_TO_FADE; time += Time.deltaTime)
        {
            cover.color = new Color(0f, 0f, 0f, 1f - time / SECONDS_TO_FADE);
            yield return null;
        }
        cover.enabled = false;
    }
}
