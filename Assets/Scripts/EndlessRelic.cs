// In some hidden rooms of Endless. Brings everybody a point for an upgrade.
public class EndlessRelic : InteractableObject
{
    protected override void OnActivated()
    {
        Sounds.Play("secret", transform.position, 0.8f);
        if (HasControl && EndlessDirector.Instance != null) EndlessDirector.Instance.FindRelic();
    }
}
