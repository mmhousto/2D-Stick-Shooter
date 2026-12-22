// The reward in hidden rooms
public class ResearchCache : InteractableObject
{
    public int xp = 50;

    protected override void OnActivated()
    {
        ObjectiveDisplay.ShowMessage($"Hidden research data found: +{xp} XP", 4f);
        gameObject.SetActive(false);
        if (HasControl) NetworkGameManager.Instance.AwardXP(xp);
    }
}
