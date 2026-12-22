using System.Collections.Generic;

// Everything that makes one story level different from the next. LevelBuilder turns it into a scene.
public class LevelDefinition
{
    public string Name;
    public string ScenePath;
    public LevelLayout Layout;

    public string Intro;
    public string FirstObjective;
    public string AfterButton;
    public string AfterKeycard;
    public string AfterKeycardDoor;
    public string AfterPower;
    public string DuringLockdown;
    public string AfterLockdown;

    // Texts for the story terminals (T) and hints (?), in the order the letters appear on the map:
    // top row first, then left to right
    public string[] Logs = new string[0];
    public string[] Hints = new string[0];

    // Lockdown enemies per wave, for one player
    public int[] LockdownWaves = new int[0];

    public List<string> Validate()
    {
        List<string> problems = Layout.Validate();
        CheckTexts(LevelLayout.StoryTerminal, Logs);
        CheckTexts(LevelLayout.Hint, Hints);
        if (Layout.Find(LevelLayout.LockdownTerminal).Count > 0 && LockdownWaves.Length == 0)
            problems.Add("The lockdown has no waves");
        return problems;

        void CheckTexts(char letter, string[] texts)
        {
            int count = Layout.Find(letter).Count;
            if (count != texts.Length) problems.Add($"{count} '{letter}' on the map, but {texts.Length} texts for them");
        }
    }
}
