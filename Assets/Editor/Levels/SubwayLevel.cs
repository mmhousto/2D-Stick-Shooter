// Story Level 4: the old Subway under the blockade. Edit the map, then run
// ZombSquare > Build Subway Level to rebuild the scene. See LabLevel for how changes made by hand get in here.
//
// Its pictures are in Assets/Sprites/Subway. New here are trains, dark rooms with a fuse box, and steam pipes.
//
// The way through, and what each part is for:
//  1. Entrance              quiet start: the Sniper Blaster, and crates to try it on
//  2. Ticket hall           the first fight, over the gates. A barrel stands next to a cracked wall.
//  3. Hidden room           the secret: hidden research data
//  4. Ticket office         not needed to finish: health and ammo behind glass
//  5. Green Line            two platforms and a train in between. Reaches four rooms.
//  6. Control room          switch 1
//  7. Kiosk                 not needed to finish: health and ammo behind glass
//  8. Maintenance           dark, with a fuse box. The barrel in the back opens the store.
//  9. Store                 switch 2
// 10. Pump room             not needed to finish: health and ammo
// 11. Dark tunnel           power door in. Past the sleeping crowd with flashlights, or lights on and fight
// 12. The crossing          two tracks, three platforms
// 13. Signal room           the keycard, on the far side of the north track
// 14. Workshop              not needed to finish: health and ammo, on the far side of the south track
// 15. Steam tunnel          keycard door in. A long way for the Sniper Blaster, and pipes to stop the rush
// 16. Shelter               crates in. Health and ammo before the lockdown.
// 17. Grand Station         the lockdown: hold the middle, everything has to come over the tracks
// 18. Lab station           the last ones, then the line that is on no map
public static class SubwayLevel
{
    public static LevelDefinition Create() => new LevelDefinition
    {
        Name = "Subway",
        ScenePath = "Assets/Scenes/Subway.unity",
        Layout = new LevelLayout(Map,
            new LevelLayout.Room("Ticket Hall", 15, 11, 18, 20),
            new LevelLayout.Room("Ticket Office", 17, 1, 14, 9),
            new LevelLayout.Room("Green Line Northwest", 34, 10, 24, 10),
            new LevelLayout.Room("Green Line Northeast", 58, 10, 24, 10),
            new LevelLayout.Room("Green Line Southwest", 34, 24, 24, 10),
            new LevelLayout.Room("Green Line Southeast", 58, 24, 24, 10),
            new LevelLayout.Room("Control Room", 38, 1, 18, 8),
            new LevelLayout.Room("Kiosk", 62, 1, 16, 8),
            new LevelLayout.Room("Maintenance", 36, 35, 24, 8),
            new LevelLayout.Room("Pump Room", 70, 35, 12, 8),
            new LevelLayout.Room("Dark Tunnel", 83, 23, 23, 11),
            new LevelLayout.Room("Crossing North", 107, 5, 26, 10),
            new LevelLayout.Room("Crossing", 107, 19, 26, 11),
            new LevelLayout.Room("Crossing South", 107, 34, 26, 9),
            new LevelLayout.Room("Signal Room", 84, 5, 22, 11),
            new LevelLayout.Room("Workshop", 84, 35, 22, 8),
            new LevelLayout.Room("Steam Tunnel", 134, 20, 20, 9),
            new LevelLayout.Room("Lab Station", 193, 17, 14, 13)),

        Floors = new[]
        {
            new LevelDefinition.Floor("FloorConcourse", 1, 15, 13, 12),       // Entrance
            new LevelDefinition.Floor("FloorConcourse", 15, 11, 18, 20),      // Ticket hall
            new LevelDefinition.Floor("FloorService", 16, 32, 8, 6),          // Hidden room
            new LevelDefinition.Floor("FloorOffice", 17, 1, 14, 9),           // Ticket office
            new LevelDefinition.Floor("FloorPlatform", 34, 10, 48, 24),       // Green Line, the track lies on top
            new LevelDefinition.Floor("FloorOffice", 38, 1, 18, 8),           // Control room
            new LevelDefinition.Floor("FloorConcourse", 62, 1, 16, 8),        // Kiosk
            new LevelDefinition.Floor("FloorService", 36, 35, 24, 8),         // Maintenance
            new LevelDefinition.Floor("FloorService", 61, 35, 8, 8),          // Store
            new LevelDefinition.Floor("FloorService", 70, 35, 12, 8),         // Pump room
            new LevelDefinition.Floor("FloorTunnel", 83, 23, 23, 11),         // Dark tunnel
            new LevelDefinition.Floor("FloorOffice", 84, 5, 22, 11),          // Signal room
            new LevelDefinition.Floor("FloorService", 84, 35, 22, 8),         // Workshop
            new LevelDefinition.Floor("FloorPlatform", 107, 5, 26, 38),       // The crossing, two tracks
            new LevelDefinition.Floor("FloorTunnel", 134, 20, 20, 9),         // Steam tunnel
            new LevelDefinition.Floor("FloorService", 155, 17, 7, 14),        // Shelter
            new LevelDefinition.Floor("FloorPlatform", 163, 6, 29, 34),       // Grand Station, two tracks
            new LevelDefinition.Floor("FloorLab", 193, 17, 14, 13)            // The Lab's own station
        },

        // Maintenance and the dark tunnel
        DarkRooms = new[] { new LevelLayout.Cell(36, 35), new LevelLayout.Cell(83, 23) },

        Decorations = new[]
        {
            new LevelDefinition.Decoration("LineMap", 28f, 21f),
            new LevelDefinition.Decoration("LineMap", 54f, 14f),
            new LevelDefinition.Decoration("LineMap", 77f, 28f),
            new LevelDefinition.Decoration("LineMap", 118f, 28f),
            new LevelDefinition.Decoration("LineMap", 145f, 23f),
            new LevelDefinition.Decoration("LineMap", 173f, 22f),
            new LevelDefinition.Decoration("Cables", 16f, 29f),
            new LevelDefinition.Decoration("Cables", 164f, 36f),
            new LevelDefinition.Decoration("Cables", 108f, 42f),
            new LevelDefinition.Decoration("Cables", 85f, 12f),
            new LevelDefinition.Decoration("Cables", 164f, 13f),
            new LevelDefinition.Decoration("Cables", 108f, 19f),
            new LevelDefinition.Decoration("Cables", 16f, 11f),
            new LevelDefinition.Decoration("Cables", 62f, 42f),
            new LevelDefinition.Decoration("Cables", 63f, 6f),
            new LevelDefinition.Decoration("Cables", 37f, 42f),
            new LevelDefinition.Decoration("Cables", 84f, 32f),
            new LevelDefinition.Decoration("Cables", 35f, 28f),
            new LevelDefinition.Decoration("Rubble", 104.5f, 14.5f),
            new LevelDefinition.Decoration("Rubble", 183.5f, 38.5f),
            new LevelDefinition.Decoration("Rubble", 89.5f, 41.5f),
            new LevelDefinition.Decoration("Rubble", 80.5f, 31.5f),
            new LevelDefinition.Decoration("Rubble", 44.5f, 10.5f),
            new LevelDefinition.Decoration("Rubble", 11.5f, 15.5f),
            new LevelDefinition.Decoration("Rubble", 76.5f, 6.5f),
            new LevelDefinition.Decoration("Rubble", 138.5f, 20.5f),
            new LevelDefinition.Decoration("Rubble", 26.5f, 11.5f),
            new LevelDefinition.Decoration("Rubble", 200.5f, 17.5f),
            new LevelDefinition.Decoration("Rubble", 131.5f, 41.5f),
            new LevelDefinition.Decoration("Rubble", 74.5f, 41.5f),
            new LevelDefinition.Decoration("Rubble", 20.5f, 1.5f),
            new LevelDefinition.Decoration("Rubble", 59.5f, 32.5f),
            new LevelDefinition.Decoration("Rubble", 49.5f, 41.5f),
            new LevelDefinition.Decoration("Rubble", 117.5f, 5.5f),
            new LevelDefinition.Decoration("Rubble", 31.5f, 20.5f),
            new LevelDefinition.Decoration("Rubble", 205.5f, 26.5f),
            new LevelDefinition.Decoration("Rubble", 120.5f, 41.5f),
            new LevelDefinition.Decoration("Rubble", 99.5f, 35.5f),
            new LevelDefinition.Decoration("Rubble", 155.5f, 20.5f),
            new LevelDefinition.Decoration("Rubble", 40.5f, 35.5f),
            new LevelDefinition.Decoration("Rubble", 131.5f, 12.5f),
            new LevelDefinition.Decoration("Rubble", 92.5f, 14.5f),
            new LevelDefinition.Decoration("Rubble", 69.5f, 32.5f),
            new LevelDefinition.Decoration("Rubble", 61.5f, 10.5f)
        },

        SecretRooms = new[] { new LevelLayout.Rect(16, 32, 8, 6) },

        Intro = "The old subway, under the blockade.\nThe trains still run. Nobody is driving them.",
        FirstObjective = "Get to the Green Line and restore the power, both switches",
        AfterPower = "The gate in the east of the Green Line has power. Go through the dark tunnel",
        AfterKeycard = "Use the keycard east of the crossing, on the middle platform",
        AfterKeycardDoor = "Fight through the steam tunnel to the Grand Station",
        DuringLockdown = "Hold the platform. Let the trains help",
        AfterLockdown = "Get everyone to the station that is on no map",

        NewWeapon = "SniperBlaster",

        // Ticket office, control room, signal room, entrance, shelter, workshop, maintenance
        Logs = new[]
        {
            LevelDefinition.Log.Note("CLERK: Three men in white coats, every Friday. No tickets, no line they could name.\nThey went behind the wall in the hall, next to the gates. There is no door there."),
            LevelDefinition.Log.Screen("CONTROL: Drivers sent home. Trains on automatic.\nCONTROL: They will not stop for anything on the track. Stay behind the lights."),
            LevelDefinition.Log.Screen("SIGNALS: Unlisted train through the Grand Station again, 03:10.\nSIGNALS: Destination: Cure Facility. That is not one of ours."),
            LevelDefinition.Log.Note("SOLDIER: Took the long rifle down here because the tunnels are straight.\nIt goes through five of them in a row. There are more than five."),
            LevelDefinition.Log.Note("NURSE: Nine of us made it to this room. The terminal in the station opens the last gate, but it rings every bell in the building.\nWe voted to stay."),
            LevelDefinition.Log.Note("MECHANIC: The pipes in the east tunnel will not hold another year.\nOne good knock and nobody gets through there until the pressure is gone."),
            LevelDefinition.Log.Note("ELECTRICIAN: I left the lights off on purpose. They do not see any better than we do.\nSwitch 2 is in the store. I lost the key, so I left something by the wall.")
        },

        // Entrance, Green Line west, ticket hall, steam tunnel, shelter, Green Line east, dark tunnel, the crossing, maintenance
        Hints = new[]
        {
            "The Sniper Blaster charges before it fires, and goes through up to five enemies in a row.",
            "When the edges of the track turn red, a train is coming. It kills everything on the track, also you.",
            "One of these walls is cracked, and the barrel next to it still works.",
            "Shoot a steam pipe when they rush you. Nothing gets through the steam alive for a while.",
            "In the Grand Station, stay between the tracks. They have to cross them to get to you.",
            "The gate has no power. One switch is in the control room, the other in the store behind maintenance.",
            "In the dark they only notice you close by, or when you shoot. The fuse box turns the lights on for everybody.",
            "Two tracks, two trains. The signal room is behind the north one.",
            "It is dark in here. Your flashlights point where your guns aim."
        },

        LockdownWaves = new[] { 30, 36, 42 }
    };

    // The letters are explained in LabLevel, QuarantineLevel and StreetsLevel. New here:
    // t  track, 4 rows from wall to wall     p  steam pipe, on a wall     u  fuse box of a dark room
    // 5  nest, 2x2. Zombies keep coming out of it until it is destroyed
    private static readonly string[] Map =
    {
        "                ################     ####################    ##################",
        "                #dT.....dd..I..#     #...dT....dd.......#    #ssss....ssss..HA#",
        "                #.........F.I..#     #...............ES.#    #................#",
        "                #.E...E.....I..#     #I............&....#    #................#",
        "                #..............#     #I.................#    #........F.......#    ###################################################",
        "                #..............#     #I..dd....ddE..@...#    #ssss....ssss....#    #J.........I..........l#...bbbb........bbbb.....A.#                            ###############################",
        "                #ss.......&....#     #......E...........#    #................#    #J....&...EI.......@...#.......&...@..............#                            #.............................#",
        "                #..............#     #...............E..#    #..E.....E.......#    #J.....dT..I..dd.......#...F......................#                            #..V...........V...........V..#",
        "                #..............#     #A.................#    #................#    #55.E........................l...E..El.E.....l....#                            #.............................#",
        "                #A............H# ############.....#################======###########55...............................................#                            #...l...bbbb...l....bbbb..l...#",
        "              #######======#######............F.....E........................H....##......dd.....dd..................................#                            #.............................#",
        "              #.........r........#........E..................E..E.........U....EA.##..........I.E...........F........Urrrr...........#                            #.............................#",
        "              #.........r........#........bbbb.....E....bbbb..........bbbb........##......&...I.......E................E..........O..#                            #....O....rrrr....rrrr....O...#",
        "              #...YY....r....YY...............................&....F..............##..........I...........#..........................#                            #.............................#",
        "###############...YY..E......YY.........E...............&.........................##..K..F................#..........................#                            #ttttttttttttttttttttttttttttt#",
        "#ss.....l.....#.U.....................l...........l...........l..........Fl.......##A.....................#tttttttttttttttttttttttttt#                            #ttttttttttttttttttttttttttttt#",
        "#.............#.....E.......................E.YY...@..F.........E.YY...........E..#########################tttttttttttttttttttttttttt#                    #########ttttttttttttttttttttttttttttt################",
        "#..........?..#........Er.E..............U....YY..........rrr.....YY.@............#                       #tttttttttttttttttttttttttt#                    #...l...#ttttttttttttttttttttttttttttt#A..l..........#",
        "#..P.P........X.........r........#.?..............................................#                       #tttttttttttttttttttttttttt#                    #.H...A.#.............................#..............#",
        "#.............X.E.......r........#................................................#                       #..........................######################.......#......YY............YY.......#.&............#",
        "#..P.P...w....X..?...l......l....#tttttttttttttttttttttttttttttttttttttttttttttttt#                       #.............@..........A.#......p....p....p...#.......#.A....YY............YY.....A.R...E.E........#",
        "#.............X..................#tttttttttttttttttttttttttttttttttttttttttttttttt#                       #........YY.....&.YYE......L...........F.&.E.E..X.....................................R..............#",
        "#.............X.........r...E....#tttttttttttttttttttttttttttttttttttttttttttttttt#########################......E.YY.......YY.....U.L.........E...F......X......................Z..............R..@..F.GGGGGG.#",
        "#.............X.........r........#tttttttttttttttttttttttttttttttttttttttttttttttt#.........YY......YY....#..........................L...........E....F...X.....................................R.......GGGGGG.#",
        "#.............#..YY.....r........#................................................#.u.......YY..E..EYY....#.....l..&....l..@....l.F..L..?...........F...@.X...................l.....l...........R.....&.GGGGGG.#",
        "#...........A.#..YY..............#........E.........rrr.................rrr.......#........&.............................E...........L........@...&.......X.........A....YY............YY.......R..............#",
        "#dT...........#.E................#............YY@.............ss..YY....F.........Q............rF.&................YY.......YY...F...L..........E...U.E.E.X..............YY............YY.....A.#..............#",
        "###############............F.YY55#.........E..YY.....E.....E......YY.......F.E.E..Q............r.....E.............YY.E.....YY.......#........U...E.......#...?...#.............................#..............#",
        "              #.........r....YY55#....F............E...................&........?.Q..?...lU..E.rl......l.....?...........E.........A.#.A.......l.........l#.......#ttttttttttttttttttttttttttttt#.@............#",
        "              #.....F...r........#....l...........l...........l@..........l.......Q...............U...@..............................######################.....A.#ttttttttttttttttttttttttttttt#...l..........#",
        "              #.A....O..r........#O................F........U......E...E..........Q.........YY......YY....#tttttttttttttttttttttttttt#                    #dT.....#ttttttttttttttttttttttttttttt################",
        "              ####WWW#############........bbbb..........bbbb.....@...bbbb.........#....bb...YY......YYF...#tttttttttttttttttttttttttt#                    #########ttttttttttttttttttttttttttttt#",
        "               #........#        #.A.................&............................#.......E..55F..E.......#tttttttttttttttttttttttttt#                            #.............................#",
        "               #........#        #................................................#.A........55ss.........#tttttttttttttttttttttttttt#                            #....O....rrrr....rrrr....O...#",
        "               #........#        ##########.....##########################....#############################..........................#                            #.............................#",
        "               #....ss..#          #.............u..........#..ss....#............##A.....................#........&...............E.#                            #.............................#",
        "               #.A....$.#          #..............@...E.....#........#............##..........U...........#...........rrrr........O..#                            #...l...bbbb...l....bbbb..l...#",
        "               #........#          #...E.?..........J....F..W........#..MME.@...MM##..dT......l..ss................F..........E....55#                            #.............................#",
        "               ##########          #.......J...U....J....O..W......S.#..MM..l...MM##............................E................@.55#                            #..V...........V...........V..#",
        "                                   #....l..J....l.F.J..El...W........#..MM......MM##..........E..@.F............l.......lU...E..l....#                            #.............................#",
        "                                   #..E....J..ss............#........#.......E....##......ssss...ssss..................F.............#                            ###############################",
        "                                   #........................#........#............##....E.................#..........................#",
        "                                   #..ssss..............dT.A#......A.#A..........H##H.....................#...bbbb........bbbb.......#",
        "                                   ###################################################################################################",
    };
}
