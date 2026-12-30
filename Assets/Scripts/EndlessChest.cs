using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// A chest in Endless. It opens for the whole team, and everybody gets a weapon of their own. Which one is up to the server.
public class EndlessChest : InteractableObject
{
    // Set on every machine when the room is built, so nothing about it has to be sent
    [NonSerialized] public int area;
    // Which one of its area
    [NonSerialized] public int number;
    // That many tiers more than usual
    [NonSerialized] public int better;
    // Shut until the lockdown of its area is over
    [NonSerialized] public bool isForLockdown;

    private Light2D glow;

    public bool IsLocked => isForLockdown && (EndlessDirector.Instance == null || !EndlessDirector.Instance.IsOver(area));

    protected override bool CanInteract() => EndlessDirector.Instance != null && !IsLocked;

    public void ShowOpened() => ShowAsUsed();

    private void Awake()
    {
        glow = GetComponent<Light2D>();
    }

    // Lights up when it can be opened. The others do not care, and hidden ones are kept dark by their room.
    private void Update()
    {
        if (isForLockdown && glow != null && glow.enabled == IsLocked) glow.enabled = !IsLocked;
    }

    protected override void OnActivated()
    {
        Sounds.Play("new-weapon", transform.position, 0.6f);
        if (HasControl && EndlessDirector.Instance != null) EndlessDirector.Instance.OpenChest(this);
    }
}
