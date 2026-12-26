// Story Level 6: the Flooded Harbor. Edit the map, then run ZombSquare > Build Harbor Level to rebuild the scene.
// See LabLevel for how changes made by hand get in here.
//
// Its pictures are in Assets/Sprites/Harbor. New here are shallow and deep water, torn cables, cranes, containers, and ways through
// a wall that are hidden behind something to jump over.
//
// The way through, and what each part is for:
//  1. Slipway               quiet start, crates in the way out
//  2. Quay                  shallow water slows everybody, the walkways between it do not
//  3. Fish market           not needed to finish: the first hidden way, behind the shelves in the west
//  4. Hidden room           the other Shotblaster
//  5. Pump house            not needed to finish: the first torn cable, with a crowd in its water
//  6. Canal                 deep water. A crane drops a container that becomes the bridge
//  7. Container yard        corners everywhere, and a crane that crushes. Reaches both switches
//  8. Harbor office         switch 1, and a hidden way behind the cabinets
//  9. Hidden room           the other Submachine Blaster
// 10. Fish hall             switch 2, on the far side of the water with the cable
// 11. Long pier             power door in. One long sight line between deep water, and a cracked wall with a barrel
// 12. Hidden room           a relic
// 13. Customs house         the keycard
// 14. Breach                keycard door in. A wall broken from the outside
// 15. Ferry terminal        health and ammo before the dock
// 16. Freight dock          the lockdown, between two pools with cables and two cranes
// 17. Maglev                the way out
public static class HarborLevel
{
    public static LevelDefinition Create() => new LevelDefinition
    {
        Name = "Harbor",
        ScenePath = "Assets/Scenes/Harbor.unity",
        Layout = new LevelLayout(Map,
            new LevelLayout.Room("Quay North", 16, 12, 30, 10),
            new LevelLayout.Room("Quay South", 16, 22, 30, 12),
            new LevelLayout.Room("Fish Market", 16, 1, 30, 10),
            new LevelLayout.Room("Pump House", 16, 35, 30, 10),
            new LevelLayout.Room("Canal West", 47, 8, 8, 30),
            new LevelLayout.Room("Canal East", 61, 8, 8, 30),
            new LevelLayout.Room("Yard Northwest", 70, 5, 18, 13),
            new LevelLayout.Room("Yard Northeast", 88, 5, 18, 13),
            new LevelLayout.Room("Container Yard", 70, 18, 36, 8),
            new LevelLayout.Room("Yard Southwest", 70, 26, 18, 15),
            new LevelLayout.Room("Yard Southeast", 88, 26, 18, 15),
            new LevelLayout.Room("Harbor Office", 107, 1, 24, 11),
            new LevelLayout.Room("Fish Hall", 107, 30, 24, 15),
            new LevelLayout.Room("Long Pier West", 107, 13, 20, 16),
            new LevelLayout.Room("Long Pier East", 127, 13, 30, 16),
            new LevelLayout.Room("Customs House", 132, 30, 25, 15),
            new LevelLayout.Room("Breach", 158, 14, 10, 14)),

        Floors = new[]
        {
            new LevelDefinition.Floor("FloorSlip", 1, 18, 14, 12),            // Slipway
            new LevelDefinition.Floor("FloorHidden", 1, 1, 14, 10),           // Hidden room, the other Shotblaster
            new LevelDefinition.Floor("FloorQuay", 16, 12, 30, 22),           // Quay
            new LevelDefinition.Floor("FloorMarket", 16, 1, 30, 10),          // Fish market
            new LevelDefinition.Floor("FloorPump", 16, 35, 30, 10),           // Pump house
            new LevelDefinition.Floor("FloorQuay", 47, 8, 22, 30),            // Canal
            new LevelDefinition.Floor("FloorYard", 70, 5, 36, 36),            // Container yard
            new LevelDefinition.Floor("FloorOffice", 107, 1, 24, 11),         // Harbor office
            new LevelDefinition.Floor("FloorHidden", 132, 1, 12, 11),         // Hidden room, the other Submachine Blaster
            new LevelDefinition.Floor("FloorHidden", 145, 1, 12, 11),         // Hidden room, the relic
            new LevelDefinition.Floor("FloorPier", 107, 13, 50, 16),          // Long pier
            new LevelDefinition.Floor("FloorMarket", 107, 30, 24, 15),        // Fish hall
            new LevelDefinition.Floor("FloorOffice", 132, 30, 25, 15),        // Customs house
            new LevelDefinition.Floor("FloorYard", 158, 14, 10, 14),          // Breach
            new LevelDefinition.Floor("FloorMarket", 158, 29, 10, 12),        // Ferry terminal
            new LevelDefinition.Floor("FloorDock", 169, 5, 30, 36),           // Freight dock
            new LevelDefinition.Floor("FloorRail", 200, 16, 16, 14)           // Maglev
        },

        Decorations = new[]
        {
            new LevelDefinition.Decoration("Breach", 161.5f, 16.5f),
            new LevelDefinition.Decoration("Net", 91f, 5.5f),
            new LevelDefinition.Decoration("Net", 134f, 30.5f),
            new LevelDefinition.Decoration("Net", 154f, 1.5f),
            new LevelDefinition.Decoration("Net", 19f, 1.5f),
            new LevelDefinition.Decoration("Net", 10f, 18.5f),
            new LevelDefinition.Decoration("Net", 121f, 1.5f),
            new LevelDefinition.Decoration("Net", 119f, 30.5f),
            new LevelDefinition.Decoration("Net", 34f, 12.5f),
            new LevelDefinition.Decoration("Net", 20f, 35.5f),
            new LevelDefinition.Decoration("Puddle", 104.5f, 19.5f),
            new LevelDefinition.Decoration("Puddle", 192.5f, 17.5f),
            new LevelDefinition.Decoration("Puddle", 98.5f, 30.5f),
            new LevelDefinition.Decoration("Puddle", 182.5f, 21.5f),
            new LevelDefinition.Decoration("Puddle", 142.5f, 37.5f),
            new LevelDefinition.Decoration("Puddle", 151.5f, 43.5f),
            new LevelDefinition.Decoration("Puddle", 141.5f, 22.5f),
            new LevelDefinition.Decoration("Puddle", 171.5f, 13.5f),
            new LevelDefinition.Decoration("Puddle", 17.5f, 19.5f),
            new LevelDefinition.Decoration("Puddle", 173.5f, 36.5f),
            new LevelDefinition.Decoration("Puddle", 149.5f, 2.5f),
            new LevelDefinition.Decoration("Puddle", 85.5f, 12.5f),
            new LevelDefinition.Decoration("Puddle", 34.5f, 4.5f),
            new LevelDefinition.Decoration("Puddle", 79.5f, 6.5f),
            new LevelDefinition.Decoration("Puddle", 115.5f, 42.5f),
            new LevelDefinition.Decoration("Puddle", 210.5f, 16.5f),
            new LevelDefinition.Decoration("Puddle", 114.5f, 1.5f),
            new LevelDefinition.Decoration("Puddle", 6.5f, 3.5f),
            new LevelDefinition.Decoration("Rope", 84.5f, 16f),
            new LevelDefinition.Decoration("Rope", 195.5f, 13f),
            new LevelDefinition.Decoration("Rope", 71.5f, 31f),
            new LevelDefinition.Decoration("Rope", 175.5f, 5f),
            new LevelDefinition.Decoration("Rope", 146.5f, 41f),
            new LevelDefinition.Decoration("Rope", 160.5f, 39f),
            new LevelDefinition.Decoration("Rope", 144.5f, 26f),
            new LevelDefinition.Decoration("Rope", 128.5f, 7f),
            new LevelDefinition.Decoration("Rope", 194.5f, 39f),
            new LevelDefinition.Decoration("Rope", 24.5f, 6f),
            new LevelDefinition.Decoration("Rope", 5.5f, 2f),
            new LevelDefinition.Decoration("Rope", 43.5f, 14f),
            new LevelDefinition.Decoration("Rope", 171.5f, 27f),
            new LevelDefinition.Decoration("Rope", 28.5f, 32f)
        },

        SecretRooms = new[] { new LevelLayout.Rect(1, 1, 14, 10), new LevelLayout.Rect(132, 1, 12, 11), new LevelLayout.Rect(145, 1, 12, 11) },

        Intro = "The harbor, or what the water left of it.\nThe freight line on the other side still has power.",
        FirstObjective = "Get across the canal, then restore the power, both switches",
        AfterPower = "The gate in the east of the container yard has power. Cross the long pier",
        AfterKeycard = "Use the keycard at the east end of the pier",
        AfterKeycardDoor = "Go through the breach to the freight dock and call the train",
        DuringLockdown = "Hold the dock until the train is here",
        AfterLockdown = "Get everyone on the train",

        // In the order they stand on the map, from the top
        HiddenWeapons = new[] { "Shotblaster", "SubmachineBlaster" },
        Relics = new[] { "ZOMBCUBE\nThe zombies in this one are cubes. So is the hero. Release date: after the end of the world.\nHIGH SCORE: 999999. INSERT COIN." },

        // The same order
        Logs = new[]
        {
            LevelDefinition.Log.Note("FISHMONGER: The other Shotblaster? Behind the shelves on the west wall, where the storm broke the bricks.\nI put the shelves there myself. Nobody looks behind shelves."),
            LevelDefinition.Log.Screen("HARBOR MASTER: Radar contact in the outer basin, 02:40. No engine. Swimming.\nHARBOR MASTER: Weight, estimated: the same as a tugboat."),
            LevelDefinition.Log.Note("DOCKER: We bolted this wall shut from the inside. It did not come through the door.\nIt did not come in for us, either. It walked right past, towards the rails."),
            LevelDefinition.Log.Note("FERRYMAN: Water is up to the second step, and rising. They wade as badly as we do.\nStay on the boards and let them come to you through it."),
            LevelDefinition.Log.Screen("RADIO: This is the Government Laboratory. If you have a sample, come to us.\nRADIO: We will cure everyone. We repeat, everyone."),
            LevelDefinition.Log.Note("PLUMBER: The cable came down into the basin. It goes off by itself every few seconds, and at once if anything knocks it.\nDo not be in there when it does."),
            LevelDefinition.Log.Note("CRANE DRIVER: Dropped one on a dozen of them today. Then I had to wait for the winch.\nSomebody has their own arsenal behind the cabinets in the harbor office, by the way. You did not hear it from me."),
            LevelDefinition.Log.Screen("CUSTOMS: Maglev freight, sealed, no papers. Order from the Government Laboratory: do not inspect.\nCUSTOMS: Inspected one. Cages. All empty, all new.")
        },

        // The same order
        Hints = new[]
        {
            "Some walls only look closed. Try to {Jump} over what stands in front of a broken one.",
            "There is a draft from behind those cabinets.",
            "The bricks behind these crates are loose, and something in there is playing music.",
            "Nobody swims through deep water. The crane can drop a container into it, use its console.",
            "Your shots carry over the water. So do theirs, if somebody gives them a reason to run.",
            "Water slows you down, and them too. The walkways do not.",
            "The train still has power. Get everyone on board.",
            "The gate has no power. One switch is in the harbor office to the north, the other in the fish hall to the south.",
            "Something big came through this wall. From the outside.",
            "The harbor. Shoot the crates to get out of here.",
            "The south wall is cracked, and the barrel next to it still works.",
            "This crane crushes whatever stands on its mark. Also you. It needs a moment before it works again.",
            "Get ready. Two cranes, two cables, and a lot of them. Calling the train is loud.",
            "Shoot the torn cable while they are in the water and you are not.",
            "When the water flickers, get out of it. The torn cable puts all of it under current."
        },

        LockdownWaves = new[] { 34, 42, 50 }
    };

    // The letters are explained in the levels before this one. New here:
    // ~  shallow water     ,  deep water     n  torn cable, for the shallow water next to it     4  container, 4x2 or 2x4
    // y  crane, for the place closest to it: % drops on land, + becomes a bridge, both 6x3 or 3x6
    // h  hidden way through a wall, with something to jump over in front of it     !  hidden weapon     *  relic
    // 5  nest, 2x2. Zombies keep coming out of it until it is destroyed
    private static readonly string[] Map =
    {
        "###############################################                                                           ####################################################",
        "#...........l..#..............E...l.......dT..#                                                           #ssss........S....A.....l#l...........#l...........#",
        "#.$............#................E.............#                                                           #........................#..........$.#............#",
        "#..............#......dddd........E.dddd......#                                                           #...@....E.........E.....#............#............#",
        "#..............hs...?.........................#                      ######################################....dddd.....F.........sh............#.....*......#          ################################",
        "#s.....!.......hs...................U........A#                      #O...................................#...&.........dT........sh............#............#          #.....A............A...........#",
        "#s.............hs.............................#                      #...F................................#.....U.................sh......!.....#............#          #.V.............V............V.#",
        "#..............hs.................@...........########################................................@.....................E.....sh............#............#          #..............................#",
        "#..............#......dddd..........dddd......#CC......,,,,,,.....A55#...E4444...&44....4444..F.4444E..........dddd..F..dd....?....#............#............#          #.......~~~~~~~~~~~~~~~~.......#",
        "#.A............#.............................H#........,,,,,,......55#....4444....44....4444....4444...............................#............#............#          #.......~~~~~~~~~~~~~~~~.......#",
        "#..............#l.......E.......F.............#........,,,,,,........#l...........44........U.......................E..............#..........A.#..........A.#          #.......~~~V~~~~~~~~~V~~.......#",
        "############################.....##############.....r..,,,,,,......1.#............44...F............E.....#l...............ssss....#ssss........#ss..........#          #...O...~~~~~~~~~~~~~~~~...O...#",
        "               #l............................l#l....r..,,,,,,.E.....l#....................................###########################################hhhh#####          #.......~~~~~~~~~~~~~~~~.......#",
        "               #...........................E..#.....r..,,,,,,..CE....#....44....@.E...........44....4444..#l..,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...CCCC...l############...............n..............#",
        "               #.............F....@...........#........,,,,,,.FC.....#....44..E.CC............44....4444..#...,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...........#l.......dT#..............................#",
        "               #C...~~~~~~~~~~.&~~~~~~~~~~....#........,,,,,,........#....44............CC....44..x..F....#...,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,.........?.#..........#4444l....................l4444##################",
        "               #C...~~~~~~~~~~..~~~E~~~~~~....#........,,,,,,......E.#A...44E.................44..........#...,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...........#..........#4444....%%%%%%............4444#l.....CC........#",
        "################....~~~~~~~~~~..~~~~~~~~~~....#.?......,,,,,,E...E...#....................................#.........44....................r..................#..........#........%%%%%%................#................#",
        "#A....dT.....CC#....~~~~~~~E~~..~x~~~~~~~~.E..#........,,,,,,........#...................................lQ.........44..F......&.3...F...xr@.....&...........L.......1..#H.......%%%%%%...............A#................#",
        "#..............#....~~~~~~~~~~..~~~~~~~~~~....#....y...,,,,,,........#.................F..........E.......Q.?.....E.44....................r..........U.F..E..L....E.....#..............................#................#",
        "#..............#....~~~~~~~~~~F.~~~~~~~~~~.............,,,,,,......................%%%%%%...F.............Q.........44x...........44...E....1.x...E..........L.E.........A.............................R..........GGG...#",
        "#..............X.......................................++++++.x................1...%%%%%%.................Q................r.E....44......&..................L......................y..................R..........GGG...#",
        "#..P.P.........X..?..................CC................++++++......................%%%%%%.................Q.....E...F...E..r....@.44..E.F....U.......E.......L..........................Z..............R..?.......GGG...#",
        "#..............X........CC.............................++++++....................E..E.....................Q................r@.l...44.........................#................l...................l....R..........GGG...#",
        "#..P.P.........X..............@........................,,,,,,...................l..........l...........?..#...,,,,,,,,,,,,,,,,,,,,,,,,,,,,...................#..?...........................y..........R..........GGG...#",
        "#.........?....X....~~~~~~~~~~..~~~~~~~~~~E............,,,,,,.....&...................x.....U.E...........#...,,,,,,,,,,,,,,,,,,,,,,,,,,,,...................#A........................................R..........GGG...#",
        "#..............X....~~~~~~~~~~.F~~~~~~~~~~....#........,,,,,,........#.......E..@.E.&.y...................#...,,,,,,,,,,,,,,,,,,,,,,,,,,,,...?...............#..........#..............................#................#",
        "#..............#r...~~~~~~~E~~..~~~~~~~~~~...r#........,,,,,,.....@..#......................U.............#...,,,,,,,,,,,,,,,,,,,,,,,,,,,,...................#..........#A...............%%%%%%.......A#................#",
        "#..............#r...~~~~~~~~~~..~~~~~E~~~~...r#........,,,,,,..C.....#....44....x..?..........44.........l#l..,,,,,,,,,,,,,,,,,,,,,,,,,,,,..l......O........A####....####................%%%%%%.......H#................#",
        "#.......l....CC#r...~~E~~~F~~~..~~~~~~~~~~...r#........,,,,,,..C.F...#....44......F...........44....E.....####################################WWWW############l....?....#4444............%%%%%%....4444#l.....CC........#",
        "################....~~~~~~~~~~..~~~~~~~~~~....#l....r..,,,,,,........#....44..........E.......44....4444..#l....CC.........55.....l#l........................#.........H#4444l....................l4444##################",
        "               #...U..........................#.....r..,,,,,,........#....44..............F...44....4444..#.?E.....U..E....55E..F..#..@......................#..........#..............................#",
        "               #...........................E..#.....r..,,,,,,........#l.........4444....4444.......@......#......E....n............#........2.............F.A#rrrr......#...............n..............#",
        "               #l............................l#....E...,,,,,,.......l#..........4444....4444...E..........#...~~~~~~~~~~~~~~~~.....#.....U............E.@....#..........#.......~~~~~~~~~~~~~~~~.......#",
        "               ##############.....#############C.......,,,,,,...@....#..E.................................#..1~~~~~~~~~~~~~~~~E....#....dddd.E......dddd.....#..........#.......~~~~~~~~~~~~~~~~.......#",
        "               #..l...........................#C..F....,,,,,,........#.............F......F...E....E..........~~~~~~F~~~~~~~~~.....#.........................#.........A#...O...~~~V~~~~~~~~~V~~...O...#",
        "               #....F.....?......x...........H#........,,,,,,E..U....#....4444..................4444..........~~~~~~~~~~~~~~~~.....#........................l#rrrr......#.......~~~~~~~~~~~~~~~~.......#",
        "               #J.......E.....n.............E.#..A.....,,,,,,........#....4444....44............4444..........~~~~~~~~~~~~~~~~.....#............U....E.......#..........#.......~~~~~~~~~~~~~~~~.......#",
        "               #J..~~~~~~~~~~~~~~~~~~~~~~~~...########################............44...U.............2........~~~~~~~~~~~~~~x~..E.l#....dddd......x.ddddE....#..........#..............................#",
        "               #J..~~~~~~~~~~~~~~~~~~~~E~~~...#                      #...........@44.........55..............@~~~~~~~~~~~~~~~~.....#..&......................#.........H#.V.............V............V.#",
        "               #..E~~~~~~~~~~~~~~~~~~~~~~E~...#                      #............44......H..55..........O#...~~~~~~~~~~~~~~~~.....#................E.......H#A.....dT..#............A............A....#",
        "               #...~E~~~~~~~~~~~~~~~~~E~~~~...#                      ######################################..................@.....#.........................###########################################",
        "               #...~~~~~~~~~~~~~~~~~~~~~~~~...#                                                           #......E.................#...............F.........#",
        "               #............................F.#                                                           #A........U............S.#..K.....55...............#",
        "               #.....U....@........dT......l.A#                                                           #.......ssss..dT.........#........55..l..........dT#",
        "               ################################                                                           ####################################################",
    };
}
