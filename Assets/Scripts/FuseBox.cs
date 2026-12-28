using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// The room it belongs to is dark until somebody switches the lights on. In the dark players only see what their
// flashlight points at, and zombies only notice who comes close or makes noise. With the lights on everybody sees everybody.
public class FuseBox : InteractableObject
{
    // In tiles
    public const float NOTICED_WITHIN = 4.5f;
    public const float LOST_BEYOND = 8f;
    private const float GUNFIRE = 8f;

    private static readonly List<FuseBox> dark = new List<FuseBox>(), lit = new List<FuseBox>();

    public Rect room;
    [Tooltip("Off until this is used")]
    public Light2D[] lamps = new Light2D[0];

    private void OnEnable()
    {
        dark.Add(this);
        foreach (Light2D lamp in lamps) lamp.enabled = false;
    }

    private void OnDisable()
    {
        dark.Remove(this);
        lit.Remove(this);
    }

    public static bool IsDark(Vector2 position)
    {
        foreach (FuseBox box in dark)
            if (box.room.Contains(position)) return true;
        if (SecretRoom.IsIn(position)) return true;
        // Also helps when the whole area has no light
        foreach (FuseBox box in lit)
            if (box.room.Contains(position)) return false;
        return EndlessDirector.IsDark(position);
    }

    // Server in coop, local in solo. Shots in the dark give away where they came from.
    public static void Hear(Vector2 noise)
    {
        if (!IsDark(noise)) return;
        foreach (EnemyAI enemy in EnemyPool.instance.Active)
            if (((Vector2)enemy.transform.position - noise).sqrMagnitude <= GUNFIRE * GUNFIRE) enemy.Alert();
    }

    protected override void OnActivated()
    {
        Sounds.Play("lever", transform.position, 0.6f);
        Sounds.Play("spark", transform.position, 0.4f);
        dark.Remove(this);
        lit.Add(this);
        foreach (Light2D lamp in lamps) lamp.enabled = true;
        ObjectiveDisplay.ShowMessage("The lights are on.\nNow they see you too.", 4f);
        if (!HasControl) return;
        foreach (EnemyAI enemy in EnemyPool.instance.Active)
            if (room.Contains((Vector2)enemy.transform.position)) enemy.Chase();
    }
}
