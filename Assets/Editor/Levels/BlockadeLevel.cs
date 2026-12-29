// Story Level 9: the Blockade. Edit the map, then run ZombSquare > Build Blockade Level to rebuild the scene.
// See LabLevel for how changes made by hand get in here.
//
// Its pictures are in Assets/Sprites/Blockade. New here are searchlights. The guns only see what the lights show them, players and
// zombies, and nobody can take them over. A light that finds a player stays on them.
//
// The way through, and what each part is for:
//  1. Culvert             quiet start, crates in the way out
//  2. No man's land       two guns, two lights, a lot of cover
//  3. Watchpost           not needed to finish: a hidden way behind the shelf in the east
//  4. Hidden room         a relic
//  5. Trench              not needed to finish: health, ammo and a nest
//  6. Bunker              the way out is blocked, a barrel opens it
//  7. Vehicle park        three guns, one of them in the middle. Reaches both switches
//  8. Barracks            switch 1, and a hidden way behind the shelf
//  9. Hidden room         research data
// 10. Ammunition depot    switch 2, and more ammo than anywhere else
// 11. Position 7          power door in. A gun that is quiet, because the boss went through it. Lasers in the way out
// 12. Kill zone           everything at once: three guns, four lights, mines
// 13. Command post        the keycard, and a hidden way to research data
// 14. Motor pool          not needed to finish: a nest and a lot of cars
// 15. Decontamination     keycard door in. Health and ammo before the yard
// 16. The yard            the lockdown, between two guns
// 17. The gate            the way out
public static class BlockadeLevel
{
    public static LevelDefinition Create() => new LevelDefinition
    {
        Name = "Blockade",
        ScenePath = "Assets/Scenes/Blockade.unity",
        Layout = new LevelLayout(Map,
            new LevelLayout.Room("No Man's Land Northwest", 14, 12, 25, 18),
            new LevelLayout.Room("No Man's Land Northeast", 39, 12, 25, 18),
            new LevelLayout.Room("No Man's Land Southwest", 14, 30, 25, 18),
            new LevelLayout.Room("No Man's Land Southeast", 39, 30, 25, 18),
            new LevelLayout.Room("Watchpost", 20, 1, 28, 10),
            new LevelLayout.Room("Trench", 18, 49, 34, 10),
            new LevelLayout.Room("Bunker", 65, 20, 20, 20),
            new LevelLayout.Room("Vehicle Park Northwest", 86, 12, 26, 18),
            new LevelLayout.Room("Vehicle Park Northeast", 112, 12, 26, 18),
            new LevelLayout.Room("Vehicle Park Southwest", 86, 30, 26, 18),
            new LevelLayout.Room("Vehicle Park Southeast", 112, 30, 26, 18),
            new LevelLayout.Room("Barracks", 92, 1, 30, 10),
            new LevelLayout.Room("Ammunition Depot", 90, 49, 34, 10),
            new LevelLayout.Room("Position 7", 139, 16, 24, 28),
            new LevelLayout.Room("Kill Zone Northwest", 164, 10, 27, 20),
            new LevelLayout.Room("Kill Zone Northeast", 191, 10, 27, 20),
            new LevelLayout.Room("Kill Zone Southwest", 164, 30, 27, 20),
            new LevelLayout.Room("Kill Zone Southeast", 191, 30, 27, 20),
            new LevelLayout.Room("Command Post", 172, 1, 30, 8),
            new LevelLayout.Room("Motor Pool", 174, 51, 34, 8)),

        Floors = new[]
        {
            new LevelDefinition.Floor("FloorCulvert", 1, 24, 12, 12),           // Culvert
            new LevelDefinition.Floor("FloorMud", 14, 12, 50, 36),              // No man's land
            new LevelDefinition.Floor("FloorPost", 20, 1, 28, 10),              // Watchpost
            new LevelDefinition.Floor("FloorHidden", 49, 1, 13, 10),            // Hidden room, the relic
            new LevelDefinition.Floor("FloorTrench", 18, 49, 34, 10),           // Trench
            new LevelDefinition.Floor("FloorBunker", 65, 20, 20, 20),           // Bunker
            new LevelDefinition.Floor("FloorAsphalt", 86, 12, 52, 36),          // Vehicle park
            new LevelDefinition.Floor("FloorPost", 92, 1, 30, 10),              // Barracks
            new LevelDefinition.Floor("FloorHidden", 123, 1, 14, 10),           // Hidden room, research data
            new LevelDefinition.Floor("FloorBunker", 90, 49, 34, 10),           // Ammunition depot
            new LevelDefinition.Floor("FloorMud", 139, 16, 24, 28),             // Position 7
            new LevelDefinition.Floor("FloorMud", 164, 10, 54, 40),             // Kill zone
            new LevelDefinition.Floor("FloorPost", 172, 1, 30, 8),              // Command post
            new LevelDefinition.Floor("FloorHidden", 203, 1, 12, 8),            // Hidden room, research data
            new LevelDefinition.Floor("FloorAsphalt", 174, 51, 34, 8),          // Motor pool
            new LevelDefinition.Floor("FloorClean", 219, 22, 12, 16),           // Decontamination
            new LevelDefinition.Floor("FloorAsphalt", 232, 10, 36, 40),         // The yard
            new LevelDefinition.Floor("FloorClean", 269, 22, 14, 16)            // The gate
        },

        // The lamp, and where its light goes. The way back to the first place is part of it.
        Searchlights = new[]
        {
            new LevelDefinition.Searchlight(44, 22, 24, 18, 52, 18, 52, 26, 24, 26),
            new LevelDefinition.Searchlight(36, 37, 24, 41, 24, 33, 52, 33, 52, 41),
            new LevelDefinition.Searchlight(102, 29, 95, 18, 110, 18, 110, 40, 95, 40),
            new LevelDefinition.Searchlight(124, 19, 118, 40, 130, 40, 130, 20, 118, 20),
            new LevelDefinition.Searchlight(114, 39, 104, 24, 122, 34),
            new LevelDefinition.Searchlight(184, 19, 172, 16, 196, 16, 196, 22, 172, 22),
            new LevelDefinition.Searchlight(184, 40, 172, 43, 172, 36, 198, 36, 198, 43),
            new LevelDefinition.Searchlight(208, 30, 204, 16, 211, 16, 211, 42, 204, 42),
            new LevelDefinition.Searchlight(181, 28, 177, 27, 200, 31),
            new LevelDefinition.Searchlight(250, 23, 240, 18, 260, 18, 260, 25, 240, 25),
            new LevelDefinition.Searchlight(250, 36, 260, 41, 240, 41, 240, 34, 260, 34)
        },

        // Everything on wheels belongs to the army
        Swaps = new[]
        {
            new LevelDefinition.Swap("Car", "Truck", 0, 0, 284, 60),
            new LevelDefinition.Swap("Bed", "Bench", 219, 22, 12, 16),
            new LevelDefinition.Swap("BedStained", "Bench", 219, 22, 12, 16)
        },

        Decorations = new[]
        {
            new LevelDefinition.Decoration("GunWreck", 150.5f, 28.5f),
            new LevelDefinition.Decoration("Footprint", 142.5f, 24.5f),
            new LevelDefinition.Decoration("Footprint", 145.5f, 27.5f),
            new LevelDefinition.Decoration("Footprint", 147.5f, 32.5f),
            new LevelDefinition.Decoration("Footprint", 152.5f, 32.5f),
            new LevelDefinition.Decoration("Footprint", 157.5f, 28.5f),
            new LevelDefinition.Decoration("Footprint", 160.5f, 25.5f),
            new LevelDefinition.Decoration("Crater", 101f, 40f),
            new LevelDefinition.Decoration("Crater", 203f, 16f),
            new LevelDefinition.Decoration("Crater", 125f, 40f),
            new LevelDefinition.Decoration("Crater", 257f, 30f),
            new LevelDefinition.Decoration("Crater", 45f, 40f),
            new LevelDefinition.Decoration("Crater", 128f, 24f),
            new LevelDefinition.Decoration("Crater", 16f, 35f),
            new LevelDefinition.Decoration("Crater", 236f, 32f),
            new LevelDefinition.Decoration("Crater", 176f, 15f),
            new LevelDefinition.Decoration("Crater", 208f, 44f),
            new LevelDefinition.Decoration("Crater", 56f, 26f),
            new LevelDefinition.Decoration("Crater", 29f, 19f),
            new LevelDefinition.Decoration("Crater", 166f, 31f),
            new LevelDefinition.Decoration("Crater", 187f, 27f),
            new LevelDefinition.Decoration("TireTracks", 244.5f, 13.5f),
            new LevelDefinition.Decoration("TireTracks", 201.5f, 42.5f),
            new LevelDefinition.Decoration("TireTracks", 95.5f, 29.5f),
            new LevelDefinition.Decoration("TireTracks", 257.5f, 43.5f),
            new LevelDefinition.Decoration("TireTracks", 180.5f, 43.5f),
            new LevelDefinition.Decoration("TireTracks", 174.5f, 20.5f),
            new LevelDefinition.Decoration("TireTracks", 238.5f, 42.5f),
            new LevelDefinition.Decoration("TireTracks", 195.5f, 13.5f),
            new LevelDefinition.Decoration("TireTracks", 18.5f, 15.5f),
            new LevelDefinition.Decoration("TireTracks", 260.5f, 31.5f),
            new LevelDefinition.Decoration("TireTracks", 33.5f, 33.5f),
            new LevelDefinition.Decoration("TireTracks", 117.5f, 34.5f),
            new LevelDefinition.Decoration("TireTracks", 23.5f, 40.5f),
            new LevelDefinition.Decoration("TireTracks", 170.5f, 34.5f),
            new LevelDefinition.Decoration("TireTracks", 207.5f, 31.5f),
            new LevelDefinition.Decoration("TireTracks", 57.5f, 19.5f),
            new LevelDefinition.Decoration("Rubble", 104.5f, 22.5f),
            new LevelDefinition.Decoration("Rubble", 239.5f, 27.5f),
            new LevelDefinition.Decoration("Rubble", 194.5f, 16.5f),
            new LevelDefinition.Decoration("Rubble", 209.5f, 17.5f),
            new LevelDefinition.Decoration("Rubble", 30.5f, 31.5f),
            new LevelDefinition.Decoration("Rubble", 128.5f, 34.5f),
            new LevelDefinition.Decoration("Rubble", 181.5f, 29.5f),
            new LevelDefinition.Decoration("Rubble", 254.5f, 43.5f),
            new LevelDefinition.Decoration("Rubble", 199.5f, 28.5f),
            new LevelDefinition.Decoration("Rubble", 42.5f, 28.5f),
            new LevelDefinition.Decoration("Rubble", 18.5f, 28.5f),
            new LevelDefinition.Decoration("Rubble", 60.5f, 28.5f),
            new LevelDefinition.Decoration("Rubble", 254.5f, 21.5f),
            new LevelDefinition.Decoration("Rubble", 124.5f, 15.5f),
            new LevelDefinition.Decoration("Rubble", 182.5f, 13.5f),
            new LevelDefinition.Decoration("Rubble", 29.5f, 14.5f),
            new LevelDefinition.Decoration("Casings", 27f, 18f),
            new LevelDefinition.Decoration("Casings", 119f, 28f),
            new LevelDefinition.Decoration("Casings", 206f, 16f),
            new LevelDefinition.Decoration("Casings", 58f, 38f),
            new LevelDefinition.Decoration("Casings", 133f, 40f),
            new LevelDefinition.Decoration("Casings", 173f, 26f),
            new LevelDefinition.Decoration("Casings", 27f, 34f),
            new LevelDefinition.Decoration("Casings", 191f, 22f),
            new LevelDefinition.Decoration("Casings", 245f, 39f),
            new LevelDefinition.Decoration("Casings", 235f, 24f),
            new LevelDefinition.Decoration("Casings", 181f, 39f),
            new LevelDefinition.Decoration("Casings", 177f, 17f),
            new LevelDefinition.Decoration("Casings", 214f, 15f),
            new LevelDefinition.Decoration("Casings", 101f, 31f),
            new LevelDefinition.Decoration("Casings", 110f, 14f),
            new LevelDefinition.Decoration("Casings", 38f, 14f),
            new LevelDefinition.Decoration("Casings", 199f, 39f),
            new LevelDefinition.Decoration("Casings", 58f, 23f),
            new LevelDefinition.Decoration("Casings", 247f, 14f),
            new LevelDefinition.Decoration("Casings", 125f, 38f),
            new LevelDefinition.Decoration("Casings", 237f, 41f),
            new LevelDefinition.Decoration("Casings", 192f, 31f),
            new LevelDefinition.Decoration("Casings", 175f, 35f),
            new LevelDefinition.Decoration("Casings", 169f, 41f),
            new LevelDefinition.Decoration("Casings", 20f, 34f),
            new LevelDefinition.Decoration("Casings", 257f, 26f),
            new LevelDefinition.Decoration("Casings", 117f, 22f),
            new LevelDefinition.Decoration("Casings", 40f, 32f),
            new LevelDefinition.Decoration("Casings", 45f, 43f),
            new LevelDefinition.Decoration("Casings", 21f, 28f),
            new LevelDefinition.Decoration("Casings", 238f, 35f),
            new LevelDefinition.Decoration("Casings", 106f, 41f),
            new LevelDefinition.Decoration("Casings", 253f, 45f),
            new LevelDefinition.Decoration("Casings", 126f, 26f)
        },

        SecretRooms = new[] { new LevelLayout.Rect(49, 1, 13, 10), new LevelLayout.Rect(123, 1, 14, 10), new LevelLayout.Rect(203, 1, 12, 8) },

        Intro = "The blockade. Nobody leaves the city.\nThe soldiers are gone. The guns are not.",
        FirstObjective = "Cross no man's land. Stay out of the lights",
        AfterPower = "The gate in the east of the vehicle park has power. Go through position 7",
        AfterKeycard = "Use the keycard at the east end of the kill zone",
        AfterKeycardDoor = "Call for the gate. Stay out of the lights",
        DuringLockdown = "Hold the yard until the gate opens",
        AfterLockdown = "Get everyone through the gate",

        Relics = new[] { "GRAY CARTRIDGE\nBLOCKS THAT FALL. Nobody has ever seen the ending, there is none. Blow into it before use.\nHIGH SCORE: one more round." },

        // The same order
        Logs = new[]
        {
            LevelDefinition.Log.Screen("WATCHPOST: Automatic mode. Orders: nobody leaves the city.\nWATCHPOST: Operators on duty: 0. Rounds fired today: 41,300."),
            LevelDefinition.Log.Screen("COMMAND: Every gun of the blockade reports: online. Every soldier of the blockade reports: nothing.\nCOMMAND: The laboratory still answers. It asks only about the sample."),
            LevelDefinition.Log.Note("CORPORAL: Rule one, stay out of the light. Rule two, the light does not know who you are.\nRule three, once it has found you it does not let go. Run sideways."),
            LevelDefinition.Log.Screen("BUNKER 2: Perimeter breach at position 7. Weapon destroyed. Not by an explosion. It was bent.\nBUNKER 2: Position 7 does not answer. Skipping position 7."),
            LevelDefinition.Log.Note("SMUGGLER: The culvert comes out right under the lights. They turn slowly, and always the same way around, until they see you.\nCount to ten and run. I counted to nine."),
            LevelDefinition.Log.Note("SERGEANT: It walked through the light. The gun fired until it was empty, and it did not even turn around.\nThen it did. I am glad I was under the table."),
            LevelDefinition.Log.Screen("DEPOT: Request from the Government Laboratory, priority one: let nobody pass. Exception: persons with a sample.\nDEPOT: The exception was not given to the guns."),
            LevelDefinition.Log.Note("PRIVATE: They turned our guns on the bridge first, and told us it was the infected.\nThen they left, and nobody turned them off.")
        },

        // The same order
        Hints = new[]
        {
            "Someone moved this shelf, and more than once.",
            "A draft, and it smells of old paper.",
            "This shelf has wheels.",
            "The guns only see what the lights show them, and they do not care what it is. Let the zombies walk in first.",
            "Nobody sits in those guns, and nobody can turn them off. If a light finds you, run out of it or get behind something.",
            "They closed the door behind them for good. A barrel opens it again.",
            "The gate in the east has no power. One switch is in the barracks in the north, one in the ammunition depot in the south.",
            "The gate at the far end needs a keycard. The command post is in the north. And watch your feet.",
            "Something out there shoots at everything that moves. Shoot the crates and take a look.",
            "This gun is quiet. Look what is left of it.",
            "The yard behind this has guns of its own. Look where their lights go before you call for the gate.",
            "The gate of the laboratory. Get everyone together.",
            "Shots fly right through a laser. The boxes next to it are what keeps it on.",
            "So much ammunition, and nobody left to carry it. Help yourself."
        },

        LockdownWaves = new[] { 46, 54, 62 }
    };

    // The letters are explained in the levels before this one. New here:
    // 0  lamp of a searchlight, where it shines is in Searchlights
    private static readonly string[] Map =
    {
        "                   ############################################                            ###############################################                                 #############################################",
        "                   #dT.........l...........?....#ss...........#                            #S...bb...bb...bb...bb....?....#ss...........A#                                 #K............l...........?....#...........A#",
        "                   #..................F...E.....#.............#                            #...........U..................#..............#                                 #.........2.........&..........#............#",
        "                   #.@........................Ush.............#                            #..E.....@....E........F......sh..............#                                 #.....Edddd...........dT.E....sh............#",
        "                   #....dddd........dd.........sh.............#                            #.....&.........E............Esh..............#                                 #...E...x..........@..........sh.......$....#",
        "                   #...............F.....E.....sh.......*.....#                            #..l..dddd.........dT.........sh.......A......#                                 #.E.l.1...U...................sh............#",
        "                   #...........................sh.............#                            #...........................1.sh..............#                                 #......dddd.......l..dddd.....sh............#",
        "                   #....dddd........dddd........#.............#                            #......................F.......#..............#                                 #...F.......................@..#............#",
        "                   #........E........&......E...#.............#                            #.....ddddE........dd..........#..........$...#                                 #H............................A#...........A#",
        "                   #..........................@.#............$#                            #..@...........................#..............#                         #####################.....##############################            ######################################",
        "                   #A.....................l....H#.............#                            #H.......................l....A#..............#                         #cccc.....l...........................................l#            #..........A..............A..........#",
        "             #################.....##############################                    ###################.....##############################                        #cccc..........E.................................@.....#            #.V......V..................V......V.#",
        "             #l................................................l#                    #l..................................................l#                        #........................4444...F....44.......E........#            #................ii..................#",
        "             #..................................................#                    #....................................................#                        #..2.....................4444........44U...........ii..#            #................ii..................#",
        "             #.............................YY...................#                    #..cccc......................YY.......&..4444........#                        #..........:.........................44............iiE.#            #..4444........................4444..#",
        "             #............................EYY..........F........#                    #..cccc...F...&..@.44........YY..........4444........##########################.1...F.F...........:.........:......44.......&........#            #..4444........................4444..#",
        "             #..............E.@....44...........................#                    #..................44................E...........ii..#A..........l............#.........................................@............#            #....................................#",
        "             #.....................44...........................#                    #..U.......E.......44............................ii..#........................#......................................................#            #H...................................#",
        "             #.....................44..............&........ii..#                    #..................44................................#.....&............55....#..............YY......E.....YY........................#            #................4444..............V.#",
        "             #.............E....E.F44.........U.............ii..######################...................................@..0.............#..................55.E..#...........@..YY....0.......YY...........:..1.....:...#            #................4444................#",
        "             #......YY....................................E.....#A........l.........l#......................E....1...........U........:...#.....YY.................#....YY...........:..................YY...............H#            #A..................................A#",
        "             #......YY.........YY.....................YY........#....E..........&....#.............x..F.............F...........:.........#.....YY.................#....YY....E.......................E.YY................##############........YY................YY........################",
        "             #.................YY...........0..4444...YY....F...#.......@.....E......#......YY..E...YY...................:................#.............r..........#...E...................:...................YY.........#H.......l..H#........YY................YY........#l...CC........#",
        "##############...............F..U..............4444.....x.......#...dT...............#......YY......YY........E.............@........E....#.............r.E.......e#.&.....:..........................E..:.....YY.......F.#............#..................0.................#..............#",
        "#A....dT...CC#A..........E...........E....U...E.................#...@.....F..........#A...........................U...cccc..YY............#.............r..........#A...................cccc....................x.........#.....bb.....#l..................................l#..............#",
        "#............#..................................................#..........CC........#............2...........E.......cccc.xYY........E...#.................F......#.U........4444......cccc.......:......................#............#......................O.............#..............#",
        "#............#..................................................#..............U....O#.......................................E............#.....F..................#..........4444........................44..............#............#....................................#........GGG...#",
        "#............X....................E...................@.E............................#....................................................Q........................g.........................ii.....l.....44....:.........L.................................................R........GGG...#",
        "#..P.P.......X............4444.......4444.......4444....................r............W..........l..........44.....F.....4444......:.......Q....................E...g......U...E..E...0.......ii...U.......44.........3....L.................................................R........GGG...#",
        "#............X...?........4444.......4444.......4444....?...............r..x....?....W...?............0....44.....ii....4444.:............Q........................g...?..................................44..............L........................YY....Z....YY............R........GGG...#",
        "#..P.P...?...X.........rrr..............................................r......F.....W.....................44.....ii......................Q....?...................g.......l...........................:........0...44....L..?..............l......YY.........YY.....l......R....?...GGG...#",
        "#............X...................rrr........rrr......................................W.....................44...................l.........Q...................?3...g...................:.........:..................44....L.................................................R........GGG...#",
        "#............#.................E................................#....................#.....@...2.4444..........................&..........Q........................g..............YY.......F........................44....L.................................................R........GGG...#",
        "#............#............................................l..F..#..1dddd.............#...........4444..............:....................F.#........x...............#...:..........YY...4444.....YY..................44....#............#.............O......................#........GGG...#",
        "#............#H.................E............E..E..............A#....................#................@...................................#A..............YY.......#......3............44442....YY............@...:....U..#............#....................................#..............#",
        "#l.........CC#..............x..........................E........#......E....rrr......#H.....YY.&..........cccc..............YY....:......A#...............YY.......#H..........@........................:..3.........U....#.....bb.....#l..................................l#..............#",
        "##############................YY&.....................YY........#....................#......YY............cccc..............YY.........@..#.......................e#.&...F...........E........:..........................l#............#..................0.................#..............#",
        "             #......YY........YY....0...........44....YY...U....#...E................#........E......YY.............E.....................#......rrr...............#....YY...x....:............................YY.........#A..l.......A#........YY................YY........#l...CC........#",
        "             #......YY..F.F.....................44..............#....................#...............YY.F..E...........................E..#........................#....YY..............U......................YY.........##############........YY................YY........################",
        "             #....................E.............44..........ii..#l..................H#............................0.......................#...........U............#............4444..E.............:...YY................#            #A..................................A#",
        "             #..............@..U................44..........ii..######################.......................E....E.................U.....#........................#.......:....4444....0.....4444......YY...............A#            #................4444................#",
        "             #............................YY........E...........#                    #.........U........44.....................:..........#...................@....#..................E.......4444........F.....x.E.......#            #................4444................#",
        "             #..cccc................E.....YY....................#                    #..................44E...........F............&..ii..#....E...................#.......................:..............................#            #.V.................................H#",
        "             #..cccc.......E...............@....................#                    #..................44............................ii..#l..........dT..........H#..............................E.......................#            #....................................#",
        "             #............4444.........................F........#                    #..cccc.........E..44....F...YY..3.......4444...E.U..##########################...........E.............................E.....&......#            #..4444........................4444..#",
        "             #............4444.............1......E.&...........#                    #..cccc.E....................YY...rrr....4444x.......#                        #...:..........:.......................E...........ii..#            #..4444........................4444..#",
        "             #..................................................#                    #....................................................#                        #........E.......................4444....2.......F.ii..#            #................ii..................#",
        "             #l................................................l#                    #l..................................................l#                        #................................4444...............1..#            #................ii..................#",
        "             #################.....##############################                    ###################.....##############################                        #..cccc........U..............................@........#            #.V......V..................V......V.#",
        "                 #..bb...bb...........bb...bb.......#                                    #A.........ss.....................H#                                      #..cccc..........l....................................l#            #..........A..............A..........#",
        "                 #...&....U.........................#                                    #..................................#                                      #######################.....############################            ######################################",
        "                 #.....E.....................F...U..#                                    #..2....F.......................F..#                                                #l...cccc............cccc.........A#",
        "                 #..................................#                                    #....4444............E.4444........#                                                #....cccc3...........cccc..........#",
        "                 #..............E.x.........55......#                                    #dT..4444...?...x......4444........#                                                #....U.......................E..U..#",
        "                 #dT...F..............l.....55..@...#                                    #.............................l....#                                                #...............................l..#",
        "                 #.........................E........#                                    #..........&...........E.@...E.....#                                                #......E.............&...E.........#",
        "                 #.............................E....#                                    #............@.lU....E.............#                                                #...........................@......#",
        "                 #..................................#                                    #....4444..U...........4444........#                                                #.F..cccc...E...E.55.......cccc.F..#",
        "                 #H.....ssss..l....................A#                                    #A...4444..............4444.......S#                                                #H...cccc..l......55.......cccc....#",
        "                 ####################################                                    ####################################                                                ####################################"
    };
}
