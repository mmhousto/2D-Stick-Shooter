using UnityEngine;

// A log left behind by the staff
public class StoryTerminal : InteractableObject
{
    private const float SECONDS = 7f;

    [TextArea(2, 5)] public string log;
    [Tooltip("What the text is shown on: a screen or a sheet of paper")]
    public Sprite frame;
    public Color textColor = Color.white;
    [Tooltip("A note, not a terminal. The results count them apart.")]
    public bool isNote;

    protected override void OnActivated()
    {
        Sounds.Play(isNote ? "paper" : "beep", transform.position, 0.5f);
        Achievements.Add("bookworm");
        ObjectiveDisplay.ShowMessage(log, SECONDS, frame, textColor);
    }
}
