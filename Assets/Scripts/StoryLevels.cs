using System;

// The story, in order. New levels go here once their scene exists.
public static class StoryLevels
{
    private static readonly string[] SCENES = { "Lab", "Quarantine" };
    private static readonly string[] ENDINGS =
    {
        "You escaped the Lab!\nThe only way out leads through the hospital.",
        "You made it out of the hospital!"
    };

    public static string First => SCENES[0];

    // Null after the last one, and in scenes that are not part of the story
    public static string After(string scene)
    {
        int index = Array.IndexOf(SCENES, scene);
        return index >= 0 && index + 1 < SCENES.Length ? SCENES[index + 1] : null;
    }

    public static string EndingOf(string scene)
    {
        int index = Array.IndexOf(SCENES, scene);
        return index >= 0 ? ENDINGS[index] : "Level complete!";
    }
}
