using System;

// The story, in order. New levels go here once their scene exists.
public static class StoryLevels
{
    private static readonly string[] SCENES = { "Lab", "Quarantine", "Streets", "Subway", "CureFacility", "Harbor", "Maglev", "ExclusionZone", "Blockade", "GovernmentLab" };
    private static readonly string[] NAMES = { "Lab", "Quarantine", "Streets", "Subway", "Cure Facility", "Harbor", "Maglev", "Exclusion Zone", "Blockade", "Government Lab" };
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
    private static readonly Comic[] OPENINGS =
    {
        new Comic("Lab", Comic.Layout.Four,
            new Comic.Panel("It was meant to cure everything."),
            new Comic.Panel("Last night the test subjects stopped breathing.\nThen they stood up.", Comic.Corner.TopLeft, "sleeper-wakes", 0.4f),
            new Comic.Panel("You wake up in a containment cell, and the alarm is the only thing still working. The Zombie Virus is loose in the Lab.", Comic.Corner.BottomRight, "alarm", 0.85f),
            new Comic.Panel("Break out.", Comic.Corner.TopRight, "growl")),
        new Comic("Quarantine", Comic.Layout.TallLeft,
            new Comic.Panel("The city hospital.\nThe first patients came in three days ago.", Comic.Corner.TopLeft, width: 0.8f),
            new Comic.Panel("The doctors were told it was the flu, and then somebody sealed the wing from the outside.", Comic.Corner.TopLeft, "crate-breaks", 0.3f),
            new Comic.Panel("There is an ambulance on the far side.\nGet to it.", Comic.Corner.TopRight, "growl")),
        new Comic("Streets", Comic.Layout.Four,
            new Comic.Panel("The city.\nThe ambulance made it eleven blocks.", Comic.Corner.TopLeft, "glass"),
            new Comic.Panel("The army has closed every bridge and is not letting anyone through.", Comic.Corner.TopRight, "spotted", 0.42f),
            new Comic.Panel("The only way under the blockade is the old subway, on the other side of town.", Comic.Corner.TopLeft, width: 0.36f),
            new Comic.Panel("The streets are full of them. They are also full of cars with fuel in the tank.\nGet across.", Comic.Corner.TopLeft, "pillar", 0.36f)),
        new Comic("Subway", Comic.Layout.WideOnTop,
            new Comic.Panel("The old subway.\nThe trains still run. Nobody is driving them.", Comic.Corner.BottomLeft, "train-horn"),
            new Comic.Panel("One line is not on the map. The Lab built it for itself, and it goes to the only place they were still working when everything else stopped.", Comic.Corner.BottomLeft),
            new Comic.Panel("Follow the line.", Comic.Corner.BottomRight, "growl")),
        new Comic("CureFacility", Comic.Layout.TallRight,
            new Comic.Panel("They had a cure.\nThey had it before the first patient came in, and they kept it here.", Comic.Corner.TopLeft, width: 0.85f),
            new Comic.Panel("They also kept the first test subject. It has had a lot of time to grow.", Comic.Corner.BottomLeft, "boss-wakes", 0.4f),
            new Comic.Panel("Take the cure.", Comic.Corner.TopLeft, "secret")),
        new Comic("Harbor", Comic.Layout.TallRight,
            new Comic.Panel("One vial saves one person."),
            new Comic.Panel("The radio says the government has a lab outside the blockade, and that it can make enough for everybody. It asks anyone with a sample to come.", Comic.Corner.BottomLeft, "beep"),
            new Comic.Panel("The roads are gone. The harbor is under water, but the freight line behind it still has power.\n\nBring them the cure.", Comic.Corner.TopLeft, "wade", 0.85f)),
        new Comic("Maglev", Comic.Layout.WideOnTop,
            new Comic.Panel("Four hundred kilometers an hour, straight through the dead land.", Comic.Corner.TopLeft, "boss-leap"),
            new Comic.Panel("The train was loaded before the city fell. Nobody checked what was in the cars.", Comic.Corner.BottomLeft, "growl", 0.7f),
            new Comic.Panel("The brakes are at the front.\nYou are at the back.", Comic.Corner.TopRight)),
        new Comic("ExclusionZone", Comic.Layout.TallLeft,
            new Comic.Panel("They bombed it on the fourth day.", Comic.Corner.BottomLeft, "boss-lands", 0.85f),
            new Comic.Panel("It did not work. It only made the ones who lived through it harder to kill.", Comic.Corner.TopLeft, "growl", 0.45f),
            new Comic.Panel("There are tracks in the ash. Big ones, and they go the same way you do.", Comic.Corner.TopRight, width: 0.35f)),
        new Comic("Blockade", Comic.Layout.TallRight,
            new Comic.Panel("Nobody leaves the city. That is the order, and the guns are following it without anybody behind them.", Comic.Corner.TopLeft, "turret-shot", 0.85f),
            new Comic.Panel("The radio still says to come.\nThe guns have not heard the radio.", Comic.Corner.BottomRight, "beep"),
            new Comic.Panel("Get to the gate.", Comic.Corner.BottomRight, "spotted")),
        new Comic("GovernmentLab", Comic.Layout.Four,
            new Comic.Panel("You made it.\nWhite floors, clean air, a door that locks.", Comic.Corner.TopLeft, "door", 0.6f),
            new Comic.Panel("They ask you to put the vial on the table.", Comic.Corner.BottomLeft, width: 0.34f),
            new Comic.Panel("Then the wall comes in.", Comic.Corner.BottomLeft, "pillar"),
            new Comic.Panel("It was never dead. It has been following the cure since you took it.", Comic.Corner.TopLeft, "boss-wakes", 0.4f))
    };

    // After the last level, see StoryEnding
    public static readonly Comic[] LAST_PAGES =
    {
        new Comic("EndingA", Comic.Layout.TallLeft,
            new Comic.Panel("This time you make sure.", Comic.Corner.TopLeft, width: 0.85f),
            new Comic.Panel("They thank you. They shake your hands, and the vial goes into a case, and the case goes through a door you are not allowed through."),
            new Comic.Panel("\"We will cure everyone,\" they say.\n\"You have our word.\"")),
        new Comic("EndingB", Comic.Layout.TallRight,
            new Comic.Panel("A week passes. Then a month.\nThe radio stops asking for samples. Then it stops.", Comic.Corner.BottomRight, width: 0.4f),
            new Comic.Panel("They never made a second vial.\nOut there the squares kept changing. They grew, in every direction there is.", Comic.Corner.TopLeft, "growl", 0.42f),
            new Comic.Panel("Years later nobody calls them squares any more.", Comic.Corner.TopLeft, "boss-wakes", 0.85f))
    };

    public static string First => SCENES[0];

    // Null after the last one, and in scenes that are not part of the story
    public static string After(string scene)
    {
        int index = Array.IndexOf(SCENES, scene);
        return index >= 0 && index + 1 < SCENES.Length ? SCENES[index + 1] : null;
    }

    // Its number and name. Null in scenes that are not part of the story.
    public static string NameOf(string scene)
    {
        int index = Array.IndexOf(SCENES, scene);
        return index >= 0 ? $"{index + 1} - {NAMES[index]}" : null;
    }

    // The ending of the story comes after it, see StoryEnding
    public static bool IsLast(string scene) => scene == SCENES[SCENES.Length - 1];

    // What to read before a level starts. Null in scenes that are not part of the story.
    public static Comic OpeningOf(string scene)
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
