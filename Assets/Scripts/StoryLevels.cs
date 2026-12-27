using System;

// The story, in order. New levels go here once their scene exists.
public static class StoryLevels
{
    private static readonly string[] SCENES = { "Lab", "Quarantine", "Streets", "Subway", "CureFacility", "Harbor", "Maglev", "ExclusionZone", "Blockade", "GovernmentLab" };
    private static readonly string[] ENDINGS =
    {
        "The blast door shuts behind you. The Lab is quiet again.\nThe tunnel out comes up under the city hospital.",
        "The ambulance breaks through the last barricade.\nThe city is dark, and the sirens have stopped.",
        "The gate drops shut behind you.\nBelow the city it is darker still, and something on the tracks is moving.",
        "The doors open on a station without a name.\nThe lights are on. Somebody has been paying the bill.",
        "It falls, and it stays down.\nOne vial. It is still cold.\n\nYou have the cure.",
        "The maglev pulls out of the dock.\nBehind you, something breaks the surface of the water.",
        "The line ends at a crater. The train finds out first.\nYou walk from here.",
        "Lights on the horizon, in a straight line.\nThe blockade. They can see you too.",
        "The gate opens before you reach it.\nMen in clean suits are waiting. They only look at the vial.",
        "It does not get up again.\nThe vial is in good hands now. That is what they say."
    };
    private static readonly string[] OPENINGS =
    {
        "It was meant to cure everything.\n\nLast night the test subjects stopped breathing.\nThen they stood up.\n\nYou wake up in a containment cell, and the alarm is the only thing still working. The Zombie Virus is loose in the Lab.\n\nBreak out.",
        "The city hospital.\n\nThe first patients came in three days ago. The doctors were told it was the flu, and then somebody sealed the wing from the outside.\n\nThere is an ambulance on the far side.\n\nGet to it.",
        "The city.\n\nThe ambulance made it eleven blocks.\n\nThe army has closed every bridge and is not letting anyone through. The only way under the blockade is the old subway, on the other side of town.\n\nThe streets are full of them. They are also full of cars with fuel in the tank.\n\nGet across.",
        "The old subway.\n\nThe trains still run. Nobody is driving them.\n\nOne line is not on the map. The Lab built it for itself, and it goes to the only place they were still working when everything else stopped.\n\nFollow the line.",
        "They had a cure.\n\nThey had it before the first patient came in, and they kept it here.\n\nThey also kept the first test subject. It has had a lot of time to grow.\n\nTake the cure.",
        "One vial saves one person.\n\nThe radio says the government has a lab outside the blockade, and that it can make enough for everybody. It asks anyone with a sample to come.\n\nThe roads are gone. The harbor is under water, but the freight line behind it still has power.\n\nBring them the cure.",
        "Four hundred kilometers an hour, straight through the dead land.\n\nThe train was loaded before the city fell. Nobody checked what was in the cars.\n\nThe brakes are at the front. You are at the back.",
        "They bombed it on the fourth day.\n\nIt did not work. It only made the ones who lived through it harder to kill.\n\nThere are tracks in the ash. Big ones, and they go the same way you do.",
        "Nobody leaves the city. That is the order, and the guns are following it without anybody behind them.\n\nThe radio still says to come. The guns have not heard the radio.\n\nGet to the gate.",
        "You made it.\n\nWhite floors, clean air, a door that locks. They ask you to put the vial on the table.\n\nThen the wall comes in.\n\nIt was never dead. It has been following the cure since you took it."
    };

    public static string First => SCENES[0];

    // Null after the last one, and in scenes that are not part of the story
    public static string After(string scene)
    {
        int index = Array.IndexOf(SCENES, scene);
        return index >= 0 && index + 1 < SCENES.Length ? SCENES[index + 1] : null;
    }

    // The ending of the story comes after it, see StoryEnding
    public static bool IsLast(string scene) => scene == SCENES[SCENES.Length - 1];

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
