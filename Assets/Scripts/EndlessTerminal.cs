// Starts the lockdown of an area. What happens then is up to the EndlessDirector.
public class EndlessTerminal : InteractableObject
{
    protected override bool CanInteract() => EndlessDirector.Instance != null && EndlessDirector.Instance.CanStartLockdown(this);

    protected override void OnActivated()
    {
        Sounds.Play("beep", transform.position, 0.6f);
        if (HasControl && EndlessDirector.Instance != null) EndlessDirector.Instance.StartLockdown(this);
    }
}
