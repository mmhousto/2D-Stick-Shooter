using UnityEngine;

// A log left behind by the staff
public class StoryTerminal : InteractableObject
{
    private const float SECONDS = 7f;

    [TextArea(2, 5)] public string log;

    protected override void OnActivated()
    {
        Tint(Color.gray);
        ObjectiveDisplay.ShowMessage(log, SECONDS);
    }
}
