// The reward in hidden rooms
public class ResearchCache : InteractableObject
{
    public int xp = 50;

    protected override void OnActivated()
    {
        Sounds.Play("secret", transform.position, 0.8f);
        ObjectiveDisplay.ShowMessage($"Hidden research data found: +{xp} XP", 4f);
        if (HasControl) NetworkGameManager.Instance.AwardXP(xp);
    }
}
