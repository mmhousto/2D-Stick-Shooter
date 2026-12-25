// What the first part of the story is about. The way out only works once somebody took it, see LevelExit.
public class Cure : InteractableObject
{
    protected override void OnActivated()
    {
        ObjectiveDisplay.ShowMessage("One vial. It is still cold.\nYou have the cure.", 6f);
    }
}
