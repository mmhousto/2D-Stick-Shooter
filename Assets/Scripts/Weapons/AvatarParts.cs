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

    // The white ring keeps red and green players apart from the enemies, which are never round.
    // At most 63, see AvatarLook. New ones go at the end, and into Palette.
    public static readonly Tone[] Colors =
    {
        Color("Sky", 0x1cb2f5), Color("Ocean", 0x2563d8), Color("Teal", 0x17b3a6), Color("Mint", 0x8fe3c4), Color("Violet", 0x8b5cf6),
        Color("Grape", 0x5b2a9e), Color("Pink", 0xff7ac0), Color("Magenta", 0xd0349a), Color("Peach", 0xffb38a), Color("Sand", 0xe2c48d),
        Color("Cocoa", 0x8a5a3c), Color("Slate", 0x62717f), Color("Snow", 0xeef3f7), Color("Night", 0x434e63),
        Color("Blush", 0xffb3ad), Color("Coral", 0xff7a6b), Color("Red", 0xf02d2d), Color("Cherry", 0xc9182f), Color("Crimson", 0x9c1a2c), Color("Maroon", 0x6b1f2c),
        Color("Apricot", 0xffa24d), Color("Orange", 0xff7a1a), Color("Rust", 0xc4531c), Color("Espresso", 0x5e3d2c),
        Color("Cream", 0xfff3b0), Color("Lemon", 0xffee6b), Color("Yellow", 0xffd91a), Color("Mustard", 0xc99a1e), Color("Olive", 0x7d6b1f),
        Color("Pistachio", 0xc9f29b), Color("Lime", 0x9be81c), Color("Green", 0x2eb83d), Color("Emerald", 0x12915a), Color("Moss", 0x648238), Color("Forest", 0x245c36),
        Color("Aqua", 0x4fe0d8), Color("Lagoon", 0x118c94), Color("Petrol", 0x14697a), Color("Deep sea", 0x1d4f5e),
        Color("Ice", 0xb5e3ff), Color("Azure", 0x3d8bff), Color("Cobalt", 0x2347b0), Color("Navy", 0x2b3d80),
        Color("Lavender", 0xcdb8ff), Color("Lilac", 0xa98bff), Color("Purple", 0x7d35d9), Color("Plum", 0x4f2a6e),
        Color("Rose", 0xffc4e1), Color("Hot pink", 0xff3d9e), Color("Raspberry", 0xa3246a), Color("Wine", 0x6e2350),
        Color("Silver", 0xb9c4cf), Color("Steel", 0x8795a3), Color("Coal", 0x353b47)
    };

    // How the menu shows them: one hue in each column, from light to dark
    public const int HUES = 9;
    private static readonly string[] palette =
    {
        "Blush", "Peach", "Cream", "Pistachio", "Mint", "Ice", "Lavender", "Rose", "Snow",
        "Coral", "Apricot", "Lemon", "Lime", "Aqua", "Sky", "Lilac", "Pink", "Silver",
        "Red", "Orange", "Yellow", "Green", "Teal", "Azure", "Violet", "Hot pink", "Steel",
        "Cherry", "Rust", "Sand", "Emerald", "Lagoon", "Ocean", "Purple", "Magenta", "Slate",
        "Crimson", "Cocoa", "Mustard", "Moss", "Petrol", "Cobalt", "Grape", "Raspberry", "Night",
        "Maroon", "Espresso", "Olive", "Forest", "Deep sea", "Navy", "Plum", "Wine", "Coal"
    };
    public static readonly int[] Palette = palette.Select(name => Array.FindIndex(Colors, color => color.Name == name)).ToArray();

    // Only add at the end of each. What was saved with an older version would be something else otherwise.
    private static readonly Dictionary<AvatarSlot, Part[]> parts = new Dictionary<AvatarSlot, Part[]>
    {
        [AvatarSlot.Pattern] = Named("Pattern", Nothing("Plain"), Pattern("Stripes"), Pattern("Spots"), Pattern("Half"),
            Pattern("Camo", "full-arsenal"), Pattern("Hexes", "relic-harbor"), Pattern("Bolt", "99-pace"), Pattern("Circuit", "relic-blockade")),
        [AvatarSlot.Eyes] = Named("Eyes", Drawn("Focused"), Drawn("Calm"), Drawn("Happy"), Drawn("Wink"), Drawn("Tired", null, Paint.Lids),
            Drawn("Scared", "pacifist"), Drawn("Suspicious", "bullet-time"), Drawn("Starry", "legendary"), Drawn("Hearts", "relic-government-lab"),
            Drawn("Cyclops", "blockade")),
        [AvatarSlot.Mouth] = Named("Mouth", Drawn("Smile"), Drawn("Smirk"), Drawn("Grin"), Drawn("Flat"), Drawn("Laugh"), Drawn("Tongue", "better-together"),
            Drawn("Shocked", "daily-dose"), Drawn("Gritted", "big-boom"), Drawn("Worried", "it-happens"), Drawn("Fangs", "boss-buster")),
        [AvatarSlot.Face] = Named("Face", Nothing("None"), Drawn("Round glasses"), Drawn("Shades"), Drawn("Eye patch", "harbor"), Drawn("Ski goggles", "maglev"),
            Drawn("Night vision", "secret-keeper"), Drawn("Gas mask", "exclusion-zone"), Drawn("Moustache", "silence"), Drawn("Bandage", "it-happens"),
            Drawn("Robot visor", "relic-exclusion-zone")),
        [AvatarSlot.Hat] = Named("Hat", Nothing("None"), Drawn("Cap"), Drawn("Beanie"), Drawn("Hard hat", "subway"), Drawn("Army helmet", "blockade"),
            Drawn("Top hat", "all-notes"), Drawn("Crown", "government-lab"), Drawn("Party hat"), Drawn("Chef hat", "house-special"), Drawn("Cowboy", "shotty-snipes"),
            Drawn("Pirate", "harbor"), Drawn("Viking", "endless-5"), Drawn("Propeller", "bunny-hop"), Drawn("Headphones"), Drawn("Traffic cone", "heavy-lifting"),
            Drawn("Halo", "no-bean-left-behind"), Drawn("Zomb plush", "kills-10000")),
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
