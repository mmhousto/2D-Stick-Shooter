using System;
using System.Collections.Generic;
using System.Linq;

// What of a character can be changed. The numbers are in files and go over the network, so new ones only go at the end.
public enum AvatarSlot { Color, Second, Cloth, Pattern, Eyes, Mouth, Face, Hat, Outfit, Gear }

// Every part a character can wear. Only for the looks: nothing here changes how a player moves, shoots or is hit.
public static class AvatarParts
{
    // Which color a picture that is drawn in white gets
    public enum Paint { None, Second, Cloth, Lids }

    public class Part
    {
        public string Name;
        // The achievement that brings it, null when it is there from the start
        public string Achievement;
        public Paint Paint;
        // Has a picture that keeps its own colors
        public bool IsDrawn = true;
        // The start of the name of its pictures in Resources/Avatar. The one to paint ends in Tint.
        public string File;
    }

    public class Tone
    {
        public string Name;
        // Red, green and blue, like in a web page
        public int Value;
    }

    // No red and no green, those are for enemies
    public static readonly Tone[] Colors =
    {
        Color("Sky", 0x1cb2f5), Color("Ocean", 0x2563d8), Color("Teal", 0x17b3a6), Color("Mint", 0x8fe3c4), Color("Violet", 0x8b5cf6),
        Color("Grape", 0x5b2a9e), Color("Pink", 0xff7ac0), Color("Magenta", 0xd0349a), Color("Peach", 0xffb38a), Color("Sand", 0xe2c48d),
        Color("Cocoa", 0x8a5a3c), Color("Slate", 0x62717f), Color("Snow", 0xeef3f7), Color("Night", 0x434e63)
    };

    // Only add at the end of each. What was saved with an older version would be something else otherwise.
    private static readonly Dictionary<AvatarSlot, Part[]> parts = new Dictionary<AvatarSlot, Part[]>
    {
        [AvatarSlot.Pattern] = Named("Pattern", Nothing("Plain"), Pattern("Stripes"), Pattern("Spots"), Pattern("Half"),
            Pattern("Camo", "full-arsenal"), Pattern("Hexes", "relic-harbor"), Pattern("Bolt", "in-a-hurry"), Pattern("Circuit", "relic-blockade")),
        [AvatarSlot.Eyes] = Named("Eyes", Drawn("Focused"), Drawn("Calm"), Drawn("Happy"), Drawn("Wink"), Drawn("Tired", null, Paint.Lids),
            Drawn("Scared", "pacifist"), Drawn("Suspicious", "bullet-time"), Drawn("Starry", "legendary"), Drawn("Hearts", "relic-government-lab"),
            Drawn("Cyclops", "blockade")),
        [AvatarSlot.Mouth] = Named("Mouth", Drawn("Smile"), Drawn("Smirk"), Drawn("Grin"), Drawn("Flat"), Drawn("Laugh"), Drawn("Tongue", "better-together"),
            Drawn("Shocked", "daily-dose"), Drawn("Gritted", "big-boom"), Drawn("Worried", "it-happens"), Drawn("Fangs", "boss-buster")),
        [AvatarSlot.Face] = Named("Face", Nothing("None"), Drawn("Round glasses"), Drawn("Shades"), Drawn("Eye patch", "harbor"), Drawn("Ski goggles", "maglev"),
            Drawn("Night vision", "secret-keeper"), Drawn("Gas mask", "exclusion-zone"), Drawn("Moustache", "silence"), Drawn("Bandage", "it-happens"),
            Drawn("Robot visor", "relic-exclusion-zone")),
        [AvatarSlot.Hat] = Named("Hat", Nothing("None"), Drawn("Cap"), Drawn("Beanie"), Drawn("Hard hat", "subway"), Drawn("Army helmet", "blockade"),
            Drawn("Top hat", "bookworm"), Drawn("Crown", "government-lab"), Drawn("Party hat"), Drawn("Chef hat", "house-special"), Drawn("Cowboy", "shotty-snipes"),
            Drawn("Pirate", "harbor"), Drawn("Viking", "endless-5"), Drawn("Propeller", "bunny-hop"), Drawn("Headphones"), Drawn("Traffic cone", "heavy-lifting"),
            Drawn("Halo", "no-bean-left-behind"), Drawn("Zomb plush", "kills-5000")),
        [AvatarSlot.Outfit] = Named("Outfit", Nothing("None"), Drawn("Hoodie", null, Paint.Cloth), Drawn("Lab coat", "lab"), Drawn("Scrubs", "quarantine"),
            Drawn("Combat vest", "kills-100"), Drawn("Police", "streets"), Drawn("Firefighter", "too-hot"), Drawn("Tuxedo", "boss-buster"),
            Drawn("Hero", "government-lab", Paint.Cloth), Drawn("Astronaut", "not-a-scratch"), Drawn("Hazmat", "cure-facility"), Drawn("Sailor")),
        [AvatarSlot.Gear] = Named("Gear", Nothing("None"), new Part { Name = "Cape", Achievement = "relic-maglev", Paint = Paint.Cloth, IsDrawn = false },
            Drawn("Backpack"), Drawn("Tanks", "kills-1000"), Drawn("Wings", "endless-20"))
    };

    public static readonly AvatarSlot[] Slots = (AvatarSlot[])Enum.GetValues(typeof(AvatarSlot));

    public static bool IsColor(AvatarSlot slot) => slot <= AvatarSlot.Cloth;
    public static int CountOf(AvatarSlot slot) => IsColor(slot) ? Colors.Length : parts[slot].Length;
    // Not for colors
    public static Part Of(AvatarSlot slot, int number) => parts[slot][number];
    public static string NameOf(AvatarSlot slot, int number) => IsColor(slot) ? Colors[number].Name : parts[slot][number].Name;
    // Null when it is there from the start, like every color
    public static string AchievementFor(AvatarSlot slot, int number) => IsColor(slot) ? null : parts[slot][number].Achievement;

    public static List<(AvatarSlot slot, int number)> RewardsOf(string achievement)
    {
        List<(AvatarSlot, int)> rewards = new List<(AvatarSlot, int)>();
        foreach (AvatarSlot slot in Slots)
            for (int i = 0; i < CountOf(slot); i++)
                if (AchievementFor(slot, i) == achievement) rewards.Add((slot, i));
        return rewards;
    }

    private static Tone Color(string name, int value) => new Tone { Name = name, Value = value };
    private static Part Nothing(string name) => new Part { Name = name, IsDrawn = false };
    private static Part Pattern(string name, string achievement = null) => new Part { Name = name, Achievement = achievement, Paint = Paint.Second, IsDrawn = false };
    private static Part Drawn(string name, string achievement = null, Paint paint = Paint.None) => new Part { Name = name, Achievement = achievement, Paint = paint };

    // Top hat for a hat: HatTopHat
    private static Part[] Named(string slot, params Part[] all)
    {
        foreach (Part part in all) part.File = slot + string.Concat(part.Name.Split(' ').Select(word => char.ToUpperInvariant(word[0]) + word.Substring(1)));
        return all;
    }
}
