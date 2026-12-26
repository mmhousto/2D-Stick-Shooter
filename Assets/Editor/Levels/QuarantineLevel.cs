// Story Level 2: the Quarantine Wing of the hospital above the Lab. Edit the map, then run
// ZombSquare > Build Quarantine Level to rebuild the scene. See LabLevel for how changes made by hand get in here.
//
// It has its own pictures in Assets/Sprites/Quarantine. New here are glass windows, gas valves and
// zombies asleep in the beds.
//
// The way through, and what each part is for:
//  1. Intake                quiet start, the wing is locked
//  2. Security locker       the Shotblaster, and the button that opens the wing. No enemies until then.
//  3. West corridor         first targets, with crates and barriers to keep a distance
//  4. Ward A                tight, beds on both sides, some still taken: sneak past, or use the Shotblaster
//  5. Ward B                switch 1. From the corridor, or through the glass from ward A.
//  6. Triage, waiting room  not needed to finish: health and ammo, but behind gas and behind glass
//  7. East corridor         behind the staff's barricade
//  8. Pharmacy              behind glass. The barrel opens the cracked wall to the records
//  9. Records               switch 2
// 10. Operating theatre     the keycard, in gas until the valve by the door is closed. Another cracked wall with a barrel hides the morgue.
// 11. Morgue                the secret: hidden research data, XP for the team
// 12. Decontamination       power door in, keycard door out. Health and ammo before the lockdown.
// 13. Isolation hall        the lockdown, with barrels in every corner
// 14. Ambulance bay         one last barricade, then out
public static class QuarantineLevel
{
    public static LevelDefinition Create() => new LevelDefinition
    {
        Name = "Quarantine",
        ScenePath = "Assets/Scenes/Quarantine.unity",
        Layout = new LevelLayout(Map,
            new LevelLayout.Room("West Corridor", 12, 14, 28, 6),
            new LevelLayout.Room("Ward A", 12, 1, 14, 12),
            new LevelLayout.Room("Ward B", 27, 1, 13, 12),
            new LevelLayout.Room("Triage", 12, 21, 14, 12),
            new LevelLayout.Room("Waiting Room", 27, 21, 13, 12),
            new LevelLayout.Room("East Corridor", 41, 14, 26, 6),
            new LevelLayout.Room("Pharmacy", 41, 1, 14, 12),
            new LevelLayout.Room("Records", 56, 3, 11, 8),
            new LevelLayout.Room("Operating Theatre", 41, 21, 14, 12),
            new LevelLayout.Room("Ambulance Bay", 101, 11, 13, 12)),

        Floors = new[]
        {
            new LevelDefinition.Floor("FloorMetal", 1, 14, 10, 6),      // Intake
            new LevelDefinition.Floor("FloorMetal", 1, 3, 10, 10),      // Security locker
            new LevelDefinition.Floor("FloorHall", 12, 14, 28, 6),      // West Corridor
            new LevelDefinition.Floor("FloorTile", 12, 1, 14, 12),      // Ward A
            new LevelDefinition.Floor("FloorTile", 27, 1, 13, 12),      // Ward B
            new LevelDefinition.Floor("FloorTile", 12, 21, 14, 12),     // Triage
            new LevelDefinition.Floor("FloorOffice", 27, 21, 13, 12),   // Waiting Room
            new LevelDefinition.Floor("FloorHall", 41, 14, 26, 6),      // East Corridor
            new LevelDefinition.Floor("FloorTile", 41, 1, 14, 12),      // Pharmacy
            new LevelDefinition.Floor("FloorOffice", 56, 3, 11, 8),     // Records
            new LevelDefinition.Floor("FloorTheatre", 41, 21, 14, 12),  // Operating Theatre
            new LevelDefinition.Floor("FloorMorgue", 56, 25, 9, 8),     // Morgue
            new LevelDefinition.Floor("FloorMetal", 68, 11, 11, 12),    // Decontamination
            new LevelDefinition.Floor("FloorHall", 80, 6, 20, 22),      // Isolation hall
            new LevelDefinition.Floor("FloorBay", 101, 11, 13, 12)      // Ambulance Bay
        },

        Swaps = new[]
        {
            new LevelDefinition.Swap("Barrier", "Bench", 27, 21, 13, 12),                // Waiting Room
            new LevelDefinition.Swap("Bed", "OperatingTable", 41, 21, 14, 12),           // Operating Theatre
            new LevelDefinition.Swap("BedStained", "OperatingTable", 41, 21, 14, 12),
            new LevelDefinition.Swap("Bed", "MorgueTray", 56, 25, 9, 8),                 // Morgue
            new LevelDefinition.Swap("BedStained", "MorgueTray", 56, 25, 9, 8)
        },

        // Between the beds: ward A, ward B, triage
        Decorations = new[]
        {
            new LevelDefinition.Decoration("Curtain", 12.5f, 3.5f),
            new LevelDefinition.Decoration("Curtain", 12.5f, 6.5f),
            new LevelDefinition.Decoration("Curtain", 12.5f, 9.5f),
            new LevelDefinition.Decoration("Curtain", 24.5f, 3.5f),
            new LevelDefinition.Decoration("Curtain", 24.5f, 6.5f),
            new LevelDefinition.Decoration("Curtain", 24.5f, 9.5f),
            new LevelDefinition.Decoration("Curtain", 32.5f, 1.5f, true),
            new LevelDefinition.Decoration("Curtain", 32.5f, 10.5f, true),
            new LevelDefinition.Decoration("Curtain", 14.5f, 25.5f),
            new LevelDefinition.Decoration("Curtain", 22.5f, 25.5f)
        },

        // Moved by hand in the scene
        Placements = new[]
        {
            new LevelDefinition.Placement(20, 1, 0f, -0.05f),
            new LevelDefinition.Placement(65, 3, -0.07f, -0.16f),
            new LevelDefinition.Placement(9, 14, 0f, -0.15f),
            // The benches
            new LevelDefinition.Placement(29, 24, -0.5f, 0f, width: 4, height: 5),
            new LevelDefinition.Placement(35, 24, -0.45f, 0f, width: 4, height: 5),
            // The beds in the isolation hall
            new LevelDefinition.Placement(88, 12, 0.61f, -0.44f, width: 4),
            new LevelDefinition.Placement(90, 21, 0.04f, 0f, width: 4)
        },

        SecretRooms = new[] { new LevelLayout.Rect(56, 25, 9, 8) },

        Intro = "The hospital above the Lab.\nThey locked the wing with everyone still inside.",
        FirstObjective = "Find a weapon in the security locker and open the wing",
        AfterButton = "Restore the power, both switches",
        AfterPower = "Decontamination in the east has power. Get through with a keycard",
        AfterKeycard = "Use the keycard past decontamination in the east",
        AfterKeycardDoor = "Release the lockdown in the isolation hall",
        DuringLockdown = "Survive the lockdown",
        AfterLockdown = "Get everyone to the ambulance bay",

        NewWeapon = "Shotblaster",

        // Ward A, records, decontamination, intake, waiting room, operating theatre
        Logs = new[]
        {
            LevelDefinition.Log.Note("NURSE: They stopped answering to their names today.\nNow they sleep in their straps. Do not make a noise in there."),
            LevelDefinition.Log.Screen("RECORDS: 212 patients admitted. 0 released.\nThe Lab told us it was the flu."),
            LevelDefinition.Log.Screen("DECONTAMINATION: The hall beyond locks down when the terminal is used.\nStock up. There is no way back."),
            LevelDefinition.Log.Screen("INTAKE: The wing is sealed.\nIt opens from the security locker, north of this desk."),
            LevelDefinition.Log.Note("VISITOR: I have waited two days to see my wife.\nI can hear her behind the wall."),
            LevelDefinition.Log.Note("SURGEON: The Lab hid its research data in the morgue and bricked up the door.\nBadly. The wall is already cracked.")
        },

        // Pharmacy, security locker, ward A, west corridor, between pharmacy and theatre
        Hints = new[]
        {
            "The wall to the records is cracked. The barrel should do it.",
            "The Blaster never runs out, it only gets hot. Everything else needs ammo, one box fills all your weapons.",
            "Some patients are asleep. Gunfire close by wakes them, and so does walking right up to a bed.",
            "The staff blocked the corridor with crates. Shoot them.",
            "Shoot the glass to get into the pharmacy. The theatre is full of gas: it hurts you and the zombies until the valve inside is closed."
        },

        LockdownWaves = new[] { 20, 24, 28 }
    };

    // The letters are explained in LabLevel. New here:
    // w  the new weapon      A  ammo box      @  ArmorSquare
    // =  glass window        v  gas valve     z  zombie asleep in a bed, takes the place of one b
    // 5  nest, 2x2. Zombies keep coming out of it until it is destroyed
    private static readonly string[] Map =
    {
        "           #############################################",
        "           #bb......dT..bz#...bz..bb....#.E..55..E.....#",
        "############......F.......#..........E..#....55........#############",
        "#ss........#...E.....@....#.E..........S#..ssss..ss....#..ssss...dT#",
        "#..........#......I.......#.............#............E.#.......F...#",
        "#....w.....#bz....I.E...bb=....E.I......#..............W...........#           ######################",
        "#ss........#....E.I.......=......I..E...#..ssss....?..OW...E..E..S.#           #..........V.........#",
        "#..........#.........U....=..F...I......#.......@......W.E.........#           #.V................V.#",
        "#..........#bb....E.....bz=....U.....@..#...........E..#.......E...#           #..O..............O..#",
        "#ss..?...B.#...E......F...#.............#..ssss..ss....#.........E.#           #....................#",
        "#..........#..............#.E.bb..bz....#..............#A.ssss.....#############.....YY.......YY....###############",
        "#..........#..............#..........U..#A.E...E..F..F.#############H.........A#.....YY.......YY....#.....X.......#",
        "#..........#bz..........bb#A............#..............#           #...........#........bbbb........#.@...X.F..F..#",
        "####....#########....###########....##########====##################.....dT....#....................#..@..X.......#",
        "#........dT#..........r.................#...........YY....55.......#...........#....................#.....X.......#",
        "#.P.P......D..........r.E.E...E...F.....X....E.E....YY...@55@..F...Q...........L....................R.....X.GGGGGG#",
        "#..........D......?.E......F..CC.....?..X........E.....F....r......Q...........L....A.....Z.........R...E.X.GGGGGG#",
        "#..........D..................CC........X..E...?............r......Q...........L................A...R.....X.GGGGGG#",
        "#.P.P......D..........r.E..E.....E..E...X...........YY.E.@.....U...Q...........L....................R...E.X.......#",
        "#..........#..........r........F........#........E..YY.............#...........#....................#.....X...E.E.#",
        "#################....##########====###########....##################.....I.....#....................#..@..X.E.....#",
        "           #..............#.............#H.............#           #.....I.....#.....YY...bbbbYY....#.....X....F..#",
        "           #.U............#.E....E....E.#..E..........v#           #.....I....A#.....YY.......YY....#.....X.......#",
        "           #..............#.............#...........E..#           #############....................###############",
        "           #..bb......bb..#..rrrr..rrrr.#....E.........###########             #....................#",
        "           #..............#.............#..I...bb..I...#..bb...bb#             #..O..............O..#",
        "           #.....E..E.....#...E..E..F...#..I.E.....I...#.........#             #.V................V.#",
        "           #..bb......bb..#.............#..I.......I.@.#.........#             #..........V.........#",
        "           #..............#..rrrr..rrrr.#......bb......W.......bb#             ######################",
        "           #.F...E..@....v#.............#.E..E.....U..OW.........#",
        "           #...E.......F..#......F......#........U.....W........$#",
        "           #......E.......#....F...E..E.#......E55...@.#.........#",
        "           #H............A#..Td.........#K..dT..55.....#..bb...bb#",
        "           #######################################################",
        "",
    };
}
