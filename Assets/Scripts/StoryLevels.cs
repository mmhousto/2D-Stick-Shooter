using System;

// The story, in order. New levels go here once their scene exists.
public static class StoryLevels
{
    private static readonly string[] SCENES = { "Lab", "Quarantine" };
    private static readonly string[] ENDINGS =
    {
        "The blast door shuts behind you. The Lab is quiet again.\nThe tunnel out comes up under the city hospital.",
        "The ambulance breaks through the last barricade.\nThe city is dark, and the sirens have stopped."
    };
    private static readonly string[] OPENINGS =
    {
        "It was meant to cure everything.\n\nLast night the test subjects stopped breathing.\nThen they stood up.\n\nYou wake up in a containment cell, and the alarm is the only thing still working. The Zombie Virus is loose in the Lab.\n\nBreak out.",
        "The city hospital.\n\nThe first patients came in three days ago. The doctors were told it was the flu, and then somebody sealed the wing from the outside.\n\nThere is an ambulance on the far side.\n\nGet to it."
    };

    public static string First => SCENES[0];

    // Null after the last one, and in scenes that are not part of the story
    public static string After(string scene)
    {
        int index = Array.IndexOf(SCENES, scene);
        return index >= 0 && index + 1 < SCENES.Length ? SCENES[index + 1] : null;
    }

    // What to read before a level starts. Null in scenes that are not part of the story.
    public static string OpeningOf(string scene)
    {
        int index = Array.IndexOf(SCENES, scene);
        return index >= 0 ? OPENINGS[index] : null;
    }

    public static string EndingOf(string scene)
    {
        int index = Array.IndexOf(SCENES, scene);
        return index >= 0 ? ENDINGS[index] : "Level complete!";
    }
}
