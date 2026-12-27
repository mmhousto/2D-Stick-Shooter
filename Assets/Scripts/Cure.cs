// What the story is about: taken in level 5, handed over in level 10. The way out only works after that, see LevelExit.
public class Cure : InteractableObject
{
    [UnityEngine.TextArea] public string message = "One vial. It is still cold.\nYou have the cure.";

    protected override void OnActivated()
    {
        Sounds.Play("secret", transform.position, 0.8f);
        ObjectiveDisplay.ShowMessage(message, 6f);
    }
}
