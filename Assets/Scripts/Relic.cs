using UnityEngine;

// Something from another world, hidden well. Only there to be found.
public class Relic : InteractableObject
{
    private const float SECONDS = 7f;

    [TextArea(2, 5)] public string text;
    public Sprite frame;
    public Color textColor = Color.white;
    public int xp = 25;

    protected override void OnActivated()
    {
        Sounds.Play("secret", transform.position, 0.8f);
        ObjectiveDisplay.ShowMessage(text, SECONDS, frame, textColor);
        Achievements.Add(AchievementList.OfRelic(gameObject.scene.name));
        if (HasControl) NetworkGameManager.Instance.AwardXP(xp);
    }
}
