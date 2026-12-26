// Story Level 3: the City Streets above the hospital. Edit the map, then run
// ZombSquare > Build Streets Level to rebuild the scene. See LabLevel for how changes made by hand get in here.
//
// A city of the future after three weeks of zombies. Its pictures are in Assets/Sprites/Streets. New here are cars, fuel, dumpsters and the ShieldedSquare.
//
// The way through, and what each part is for:
//  1. Crash site            quiet start: the Submachine Blaster, and a dumpster to shove out of the way
//  2. Roadblock             a car, and fuel that runs from it to the crates: one car clears the whole way
//  3. Main Street           the horde, wide open, with cars and fuel to use against it. Reaches four buildings.
//  4. Supermarket           switch 1, behind glass, between the aisles
//  5. Gas station           the barrel by the wall opens the office. More fuel than is good for anybody.
//  6. Station office        switch 2
//  7. Parking garage        not needed to finish: ammo, and a dumpster in front of the alley
//  8. Back alley            the secret: hidden research data
//  9. Park                  not needed to finish: health and ammo between the trees
// 10. The Avenue            power door in. The biggest crowd, with many shields.
// 11. Police station        the keycard, behind glass
// 12. Apartment             not needed to finish: health, ammo and a story
// 13. Army camp             crates in, keycard door out. Health and ammo before the lockdown.
// 14. City Square           the lockdown, with cars, barrels and fuel on every side
// 15. Subway entrance       one last barricade, then down the stairs
public static class StreetsLevel
{
    public static LevelDefinition Create() => new LevelDefinition
    {
        Name = "Streets",
        ScenePath = "Assets/Scenes/Streets.unity",
        Layout = new LevelLayout(Map,
            new LevelLayout.Room("Roadblock", 16, 13, 16, 18),
            new LevelLayout.Room("Main Street West", 33, 15, 15, 14),
            new LevelLayout.Room("Main Street", 48, 15, 15, 14),
            new LevelLayout.Room("Main Street East", 63, 15, 15, 14),
            new LevelLayout.Room("Supermarket", 34, 1, 19, 13),
            new LevelLayout.Room("Gas Station", 56, 1, 12, 13),
            new LevelLayout.Room("Station Office", 69, 1, 8, 13),
            new LevelLayout.Room("Parking Garage", 34, 30, 20, 13),
            new LevelLayout.Room("Park", 66, 30, 12, 13),
            new LevelLayout.Room("Avenue West", 79, 13, 13, 18),
            new LevelLayout.Room("Avenue East", 92, 13, 13, 18),
            new LevelLayout.Room("Police Station", 80, 1, 14, 11),
            new LevelLayout.Room("Apartment", 88, 32, 16, 11),
            new LevelLayout.Room("Subway Entrance", 145, 15, 14, 13)),

        Floors = new[]
        {
            new LevelDefinition.Floor("FloorRoad", 1, 17, 14, 10),        // Crash site
            new LevelDefinition.Floor("FloorRoad", 16, 13, 16, 18),       // Roadblock
            new LevelDefinition.Floor("FloorSidewalk", 33, 15, 45, 2),    // Main Street
            new LevelDefinition.Floor("FloorRoad", 33, 17, 45, 10),
            new LevelDefinition.Floor("FloorSidewalk", 33, 27, 45, 2),
            new LevelDefinition.Floor("FloorShop", 34, 1, 19, 13),        // Supermarket
            new LevelDefinition.Floor("FloorRoad", 56, 1, 12, 13),        // Gas station
            new LevelDefinition.Floor("FloorShop", 69, 1, 8, 13),         // Station office
            new LevelDefinition.Floor("FloorGarage", 34, 30, 20, 13),     // Parking garage
            new LevelDefinition.Floor("FloorSidewalk", 55, 30, 10, 13),   // Back alley
            new LevelDefinition.Floor("FloorGrass", 66, 30, 12, 13),      // Park
            new LevelDefinition.Floor("FloorSidewalk", 79, 13, 26, 2),    // The Avenue
            new LevelDefinition.Floor("FloorRoad", 79, 15, 26, 14),
            new LevelDefinition.Floor("FloorSidewalk", 79, 29, 26, 2),
            new LevelDefinition.Floor("FloorOffice", 80, 1, 14, 11),      // Police station
            new LevelDefinition.Floor("FloorOffice", 88, 32, 16, 11),     // Apartment
            new LevelDefinition.Floor("FloorSidewalk", 106, 14, 11, 15),  // Army camp
            new LevelDefinition.Floor("FloorPlaza", 118, 8, 26, 27),      // City Square
            new LevelDefinition.Floor("FloorPlaza", 145, 15, 14, 13)      // Subway entrance
        },

        // The one that brought the team here
        Swaps = new[] { new LevelDefinition.Swap("Car", "Ambulance", 1, 17, 14, 10) },

        Decorations = new[]
        {
            new LevelDefinition.Decoration("RoadLine", 35.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 39.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 43.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 47.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 51.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 55.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 59.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 63.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 67.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 71.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 75.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 81.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 85.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 89.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 93.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 97.5f, 21.5f),
            new LevelDefinition.Decoration("RoadLine", 101.5f, 21.5f),
            new LevelDefinition.Decoration("Crosswalk", 42.5f, 19f),
            new LevelDefinition.Decoration("Crosswalk", 42.5f, 23f),
            new LevelDefinition.Decoration("Crosswalk", 64.5f, 19f),
            new LevelDefinition.Decoration("Crosswalk", 64.5f, 23f),
            new LevelDefinition.Decoration("Manhole", 50f, 20f),
            new LevelDefinition.Decoration("Manhole", 74f, 25f),
            new LevelDefinition.Decoration("Manhole", 88f, 22f),
            new LevelDefinition.Decoration("Manhole", 22f, 28f),
            new LevelDefinition.Decoration("Manhole", 10f, 20f),
            // Ruins, and the signs that point to the subway
            new LevelDefinition.Decoration("HoloSign", 25f, 16f),
            new LevelDefinition.Decoration("HoloSign", 72f, 20f),
            new LevelDefinition.Decoration("HoloSign", 112f, 21f),
            new LevelDefinition.Decoration("HoloSign", 138f, 21f),
            new LevelDefinition.Decoration("Crater", 55f, 24f),
            new LevelDefinition.Decoration("Crater", 125f, 20f),
            new LevelDefinition.Decoration("Crater", 101f, 22f),
            new LevelDefinition.Decoration("Crater", 126f, 33f),
            new LevelDefinition.Decoration("Crater", 17f, 17f),
            new LevelDefinition.Decoration("Crater", 138f, 32f),
            new LevelDefinition.Decoration("Crater", 139f, 13f),
            new LevelDefinition.Decoration("Cables", 67f, 42f),
            new LevelDefinition.Decoration("Cables", 57f, 13f),
            new LevelDefinition.Decoration("Cables", 119f, 34f),
            new LevelDefinition.Decoration("Cables", 146f, 15f),
            new LevelDefinition.Decoration("Cables", 17f, 30f),
            new LevelDefinition.Decoration("Cables", 56f, 42f),
            new LevelDefinition.Decoration("Cables", 17f, 13f),
            new LevelDefinition.Decoration("Cables", 57f, 1f),
            new LevelDefinition.Decoration("Cables", 89f, 32f),
            new LevelDefinition.Decoration("Rubble", 30.5f, 26.5f),
            new LevelDefinition.Decoration("Rubble", 114.5f, 14.5f),
            new LevelDefinition.Decoration("Rubble", 24.5f, 13.5f),
            new LevelDefinition.Decoration("Rubble", 63.5f, 34.5f),
            new LevelDefinition.Decoration("Rubble", 22.5f, 29.5f),
            new LevelDefinition.Decoration("Rubble", 53.5f, 15.5f),
            new LevelDefinition.Decoration("Rubble", 157.5f, 24.5f),
            new LevelDefinition.Decoration("Rubble", 84.5f, 29.5f),
            new LevelDefinition.Decoration("Rubble", 157.5f, 17.5f),
            new LevelDefinition.Decoration("Rubble", 118.5f, 28.5f),
            new LevelDefinition.Decoration("Rubble", 68.5f, 15.5f),
            new LevelDefinition.Decoration("Rubble", 79.5f, 13.5f),
            new LevelDefinition.Decoration("Rubble", 132.5f, 8.5f),
            new LevelDefinition.Decoration("Rubble", 34.5f, 40.5f),
            new LevelDefinition.Decoration("Rubble", 92.5f, 9.5f),
            new LevelDefinition.Decoration("Rubble", 16.5f, 27.5f),
            new LevelDefinition.Decoration("Rubble", 62.5f, 1.5f),
            new LevelDefinition.Decoration("Rubble", 49.5f, 27.5f),
            new LevelDefinition.Decoration("Rubble", 57.5f, 30.5f),
            new LevelDefinition.Decoration("Rubble", 99.5f, 41.5f),
            new LevelDefinition.Decoration("Rubble", 123.5f, 33.5f),
            new LevelDefinition.Decoration("Rubble", 92.5f, 41.5f)
        },

        SecretRooms = new[] { new LevelLayout.Rect(55, 30, 10, 13) },

        Intro = "The ambulance is done for.\nThe subway is on the other side of town.",
        FirstObjective = "Get to Main Street and restore the power, both switches",
        AfterPower = "The army gate in the east has power. Get to the Avenue and find a keycard",
        AfterKeycard = "Use the keycard past the army camp in the east",
        AfterKeycardDoor = "Open the subway from the terminal in the City Square",
        DuringLockdown = "Survive the lockdown",
        AfterLockdown = "Get everyone down into the subway",

        NewWeapon = "SubmachineBlaster",

        // Station office, police station, supermarket, army camp, crash site, apartment, parking garage
        Logs = new[]
        {
            LevelDefinition.Log.Note("ATTENDANT: The pumps will not shut off and it is running down the street.\nIf anybody so much as crashes a car out there, we all go."),
            LevelDefinition.Log.Screen("DISPATCH: All units to the City Square.\nDISPATCH: Any unit to the City Square.\nDISPATCH: Is anybody there?"),
            LevelDefinition.Log.Note("MANAGER: Took the cash box and left the food.\nI have regretted it since Tuesday."),
            LevelDefinition.Log.Screen("ARMY: The subway gate opens from the terminal in the Square.\nThe siren comes with it. They will all hear it."),
            LevelDefinition.Log.Note("OFFICER: The small ones ride on top now. Shoot those first, nothing gets through until they are gone.\nTake my SMB. I am not going to need it."),
            LevelDefinition.Log.Note("TENANT: The man from the Lab lived upstairs. He carried boxes into the alley behind the garage every night.\nThen he pushed the dumpster in front of it."),
            LevelDefinition.Log.Note("GUARD: Level 1 is full. Nobody is coming back for their cars.\nThe alarms still work, so do not touch them.")
        },

        // Gas station, roadblock, army camp, the Avenue, crash site, Main Street west and middle, parking garage
        Hints = new[]
        {
            "The office wall is cracked, and the barrel next to it still works.",
            "Shoot a car until it burns, then run: the alarm draws them in, and it explodes. Explosions set fuel on fire.",
            "Cars, barrels and fuel are all around the Square. Save them for when it is full.",
            "Somebody at the police station must have had a keycard.",
            "Press {Interact} to shove the dumpster out of the way. It rolls over whatever is behind it.",
            "ShieldedSquares carry a small one on top. Shoot that first, nothing hurts the big one until it is gone.",
            "The gate in the east has no power. One switch is in the supermarket, the other at the gas station.",
            "That dumpster was put there for a reason."
        },

        LockdownWaves = new[] { 26, 31, 36 }
    };

    // The letters are explained in LabLevel and QuarantineLevel. New here:
    // c  car, 4x2 or 2x4     f  fuel, lit by any explosion close by     q  dumpster, 2x3, rolls to the right
    // l  street lamp         &  ShieldedSquare
    // 5  nest, 2x2. Zombies keep coming out of it until it is destroyed
    private static readonly string[] Map =
    {
        "                                 ##################### ####################### ################",
        "                                 #H........55......S.# #..OE........#....Td..# #..@...&.......#",
        "                                 #.....U...55..U.....# #.......E....#.A......# #.........E..K.#",
        "                                 #.E.ssssss..ssssss..# #&.ffff......#.....E.S# #I....dd..I....#",
        "                                 #..........E.....E..# #.....f......#........# #I.@..F...I..E.#",
        "                                 #...................# #.....f......W........# #I........I....#",
        "                                 #...ssssss..ssssss..# #..E...E....OW....E...# #.....Td.E.....#",
        "                                 #....F.............E# #............W........# #..E..&........#                      ############################",
        "                                 #..............&....# #..MM..MM....#........# #.........ss...#                      #..........................#",
        "                                 #.E.ssssss.Fssssss..# #..MM..MM.?..#......E.# #...........E..#                      #.V..........V...........V.#",
        "                                 #...................# #.EMM..MM.F..#........# #..............#                      #..................cc......#",
        "                                 #................E..# #............#ssss....# #A............H#                      #..................cc......#",
        "               ###################.A.................# #...........l#.....&..#######====##################           #...cccc...........cc......#",
        "               #..l............l##.............dT....# #l...........#........##..l..........l.....F.....l#############...ccccffffffffff.cc......#",
        "               #................########======################......###########&.....................E...#l...dT....A#..........................################",
        "               #...F.r.E........#..El...........l...........l...........l.....#....cccc....E...E.........#...........#..........................#l...X........A#",
        "################.....r.....E....#..................F....E.................E...#....ccccfff.........&.....#...........#.......YY........YY.......#....X....E....#",
        "#......l.......#.....r..?.......#......................................E......#...............r..cccc....#..bb.......#.......YY........YY....O..#....X.........#",
        "#..P.P.....A...#.....r..........#....cccc......F.....ccccffffff........cccc...#.........U....&r..cccc....#.......?...#.............l............#....X.&.....F.#",
        "#........w.....#.......E........X....ccccE...........cccc.....f........cccc...Q........r......r.U........X...........L...O......................R....X..GGGGGG.#",
        "#..P.P........qq................X..........rF......E......E...f&..E...E.......Q.?....E.r...E.............X...........L..........................R....X..GGGGGG.#",
        "#..........?..qq........ccccffffX.....E....r..................f...............Q....@...r...........E.....X...........L..A..........Z..........A.R....X..GGGGGG.#",
        "#.............qq........ccccffffX.?........r..E................cccc..r.@.E....Q........r......E..........X...........L..........................R....XF........#",
        "#..cccc........#.....E..........X........E.......@...&....r..E.cccc..r........Q..................@.......X...........L..........................R....X.......F.#",
        "#..cccc........#..........E.....X...........&ccccfffff..E.r.....F..E.rU.......Q.A..F....F.ccccffffff.&...X...........L...O...YY....l...YY.......R....X...E.....#",
        "#..............#.A...r..........#............cccc.........r...................#...........cccc.....cccc..#...........#.......YY........YY....O..#....X.........#",
        "#........dT....#.....r.F..cccc..#....E.....................................&..#.....cccc.......E..Fcccc..#..bb..bb...#..........................#....X.........#",
        "################...E.r....cccc..#..............F...E..&?..U...F..F..........A.#.....cccc...E...........A.#...........#..........................#....X.@...@..l#",
        "               #.....r..........#.&.l...........l...........l............l....#..E..&.................F..#H.........A#.....cc............cccc...################",
        "               #..........E.....########....##########################....#####55......E.................#############.....cc............cccc...#",
        "               #..l.............##....................#..........#............#55l..........l...........l#           #.....cc...fffffffff.......#",
        "               ###################.................E..#..........#............################....########           #.....cc...................#",
        "                                 #.&cc........cc......#..........#............#        #bb..........bb..#            #..........................#",
        "                                 #..cc........ccff....#..........#..YY....YY..#        #................#            #.V..........V...........V.#",
        "                                 #..cc........ccf@....#..........#..YYE...YY..#        #................#            #..........................#",
        "                                 #55cc.E......ccf....qq..........#............#        #...&........E...#            ############################",
        "                                 #55.......F.l..ff...qq..........#.F...l.E....#        #bb.....E........#",
        "                                 #.F.................qq..........#............#        #.....ss....ss...#",
        "                                 #......cccc.....E....#..........#..YY....YY55#        #................#",
        "                                 #..cc..cccc.......?..#..........#..YYE...YY55#        #....E.........E.#",
        "                                 #..cc......E.........#..........#............#        #.......dT.......#",
        "                                 #..cc.E...........U..#.A......$.#.F........&.#        #.F.........U....#",
        "                                 #A.cc.....dT.........#..........#...rrH&rr..A#        #.A.............H#",
        "                                 ##############################################        ##################",
    };
}
