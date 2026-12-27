// Story Level 10: the Government Lab, and the final battle. Edit the map, then run
// ZombSquare > Build Government Lab Level to rebuild the scene. See LabLevel for how changes made by hand get in here.
//
// Its pictures are in Assets/Sprites/GovernmentLab. Nothing is new but the boss: everything from the levels before comes back once.
//
// The way through, and what each part is for:
//  1. The handover        quiet start: the table, and the hole the boss came through
//  2. Great hall          four turrets, their terminal is at the far end (level 5)
//  3. Press office        not needed to finish: a hidden way behind the shelf
//  4. Hidden room         a relic
//  5. Canteen             not needed to finish: steam pipes and a nest (level 4)
//  6. Security            the way out is blocked, a barrel opens it (level 1)
//  7. Research floor      pods and generators for cover, a nest. Reaches both switches
//  8. Cold store          dark, with a fuse box (level 4). Switch 1, and a hidden way behind the shelf
//  9. Hidden room         research data
// 10. Pump room           flooded, with a torn cable (level 6). Switch 2
// 11. Test ward           power door in. Sleepers and gas (level 2), lasers in the way out (level 5)
// 12. Production hall     guns, searchlights (level 9) and mines (level 8)
// 13. Director's office   the keycard, and a hidden way to research data
// 14. Dispatch            not needed to finish: a nest, and a letter
// 15. Last stop           keycard door in. Health and ammo
// 16. The final battle    Subject Zero, five phases. New pillars come up twice
// 17. The handover        put the vial on the table, then leave
public static class GovernmentLabLevel
{
    public static LevelDefinition Create() => new LevelDefinition
    {
        Name = "GovernmentLab",
        ScenePath = "Assets/Scenes/GovernmentLab.unity",
        Layout = new LevelLayout(Map,
            new LevelLayout.Room("Great Hall Northwest", 18, 12, 22, 18),
            new LevelLayout.Room("Great Hall Northeast", 40, 12, 22, 18),
            new LevelLayout.Room("Great Hall Southwest", 18, 30, 22, 18),
            new LevelLayout.Room("Great Hall Southeast", 40, 30, 22, 18),
            new LevelLayout.Room("Press Office", 22, 1, 26, 10),
            new LevelLayout.Room("Canteen", 20, 49, 34, 10),
            new LevelLayout.Room("Security", 63, 20, 18, 18),
            new LevelLayout.Room("Research Northwest", 82, 12, 25, 18),
            new LevelLayout.Room("Research Northeast", 107, 12, 25, 18),
            new LevelLayout.Room("Research Southwest", 82, 30, 25, 18),
            new LevelLayout.Room("Research Southeast", 107, 30, 25, 18),
            new LevelLayout.Room("Cold Store", 88, 1, 30, 10),
            new LevelLayout.Room("Pump Room", 86, 49, 34, 10),
            new LevelLayout.Room("Test Ward", 133, 16, 22, 28),
            new LevelLayout.Room("Production Hall Northwest", 156, 10, 25, 20),
            new LevelLayout.Room("Production Hall Northeast", 181, 10, 25, 20),
            new LevelLayout.Room("Production Hall Southwest", 156, 30, 25, 20),
            new LevelLayout.Room("Production Hall Southeast", 181, 30, 25, 20),
            new LevelLayout.Room("Director's Office", 164, 1, 28, 8),
            new LevelLayout.Room("Dispatch", 166, 51, 34, 8)),

        Floors = new[]
        {
            new LevelDefinition.Floor("FloorClean", 1, 22, 16, 16),             // The handover
            new LevelDefinition.Floor("FloorHall", 18, 12, 44, 36),             // Great hall
            new LevelDefinition.Floor("FloorOffice", 22, 1, 26, 10),            // Press office
            new LevelDefinition.Floor("FloorHidden", 49, 1, 13, 10),            // Hidden room, the relic
            new LevelDefinition.Floor("FloorOffice", 20, 49, 34, 10),           // Canteen
            new LevelDefinition.Floor("FloorSecurity", 63, 20, 18, 18),         // Security
            new LevelDefinition.Floor("FloorLab", 82, 12, 50, 36),              // Research floor
            new LevelDefinition.Floor("FloorCold", 88, 1, 30, 10),              // Cold store
            new LevelDefinition.Floor("FloorHidden", 119, 1, 13, 10),           // Hidden room, research data
            new LevelDefinition.Floor("FloorPump", 86, 49, 34, 10),             // Pump room
            new LevelDefinition.Floor("FloorClean", 133, 16, 22, 28),           // Test ward
            new LevelDefinition.Floor("FloorPlant", 156, 10, 50, 40),           // Production hall
            new LevelDefinition.Floor("FloorOffice", 164, 1, 28, 8),            // Director's office
            new LevelDefinition.Floor("FloorHidden", 193, 1, 12, 8),            // Hidden room, research data
            new LevelDefinition.Floor("FloorPump", 166, 51, 34, 8),             // Dispatch
            new LevelDefinition.Floor("FloorClean", 207, 22, 12, 16),           // Last stop
            new LevelDefinition.Floor("FloorArena", 220, 8, 42, 44),            // The final battle
            new LevelDefinition.Floor("FloorClean", 263, 22, 16, 16)            // The handover, again
        },

        // The lamp, and where its light goes. The way back to the first place is part of it.
        Searchlights = new[]
        {
            new LevelDefinition.Searchlight(176, 20, 164, 17, 188, 17, 188, 23, 164, 23),
            new LevelDefinition.Searchlight(177, 40, 164, 43, 164, 37, 190, 37, 190, 43),
            new LevelDefinition.Searchlight(198, 28, 196, 16, 200, 16, 200, 42, 196, 42)
        },

        // Cold store
        DarkRooms = new[] { new LevelLayout.Cell(88, 1) },

        // Benches where people wait, not beds
        Swaps = new[]
        {
            new LevelDefinition.Swap("Bed", "Bench", 18, 12, 44, 36),
            new LevelDefinition.Swap("BedStained", "Bench", 18, 12, 44, 36),
            new LevelDefinition.Swap("Bed", "Bench", 207, 22, 12, 16),
            new LevelDefinition.Swap("BedStained", "Bench", 207, 22, 12, 16)
        },

        Decorations = new[]
        {
            new LevelDefinition.Decoration("Breach", 1.5f, 29.5f),
            new LevelDefinition.Decoration("Footprint", 4.5f, 28.5f),
            new LevelDefinition.Decoration("Footprint", 15.5f, 31.5f),
            new LevelDefinition.Decoration("Footprint", 24.5f, 30.5f),
            new LevelDefinition.Decoration("Footprint", 43.5f, 26.5f),
            new LevelDefinition.Decoration("Footprint", 58.5f, 30.5f),
            new LevelDefinition.Decoration("Footprint", 65.5f, 30.5f),
            new LevelDefinition.Decoration("Footprint", 78.5f, 32.5f),
            new LevelDefinition.Decoration("Footprint", 91.5f, 31.5f),
            new LevelDefinition.Decoration("Footprint", 103.5f, 29.5f),
            new LevelDefinition.Decoration("Footprint", 129.5f, 31.5f),
            new LevelDefinition.Decoration("Footprint", 140.5f, 33.5f),
            new LevelDefinition.Decoration("Footprint", 151.5f, 33.5f),
            new LevelDefinition.Decoration("Footprint", 163.5f, 33.5f),
            new LevelDefinition.Decoration("Footprint", 178.5f, 31.5f),
            new LevelDefinition.Decoration("Footprint", 203.5f, 31.5f),
            new LevelDefinition.Decoration("Footprint", 210.5f, 33.5f),
            new LevelDefinition.Decoration("Footprint", 216.5f, 28.5f),
            new LevelDefinition.Decoration("Footprint", 223.5f, 31.5f),
            new LevelDefinition.Decoration("Emblem", 240.5f, 31.5f),
            new LevelDefinition.Decoration("Rubble", 250.5f, 18.5f),
            new LevelDefinition.Decoration("Rubble", 118.5f, 39.5f),
            new LevelDefinition.Decoration("Rubble", 140.5f, 36.5f),
            new LevelDefinition.Decoration("Rubble", 41.5f, 15.5f),
            new LevelDefinition.Decoration("Rubble", 37.5f, 33.5f),
            new LevelDefinition.Decoration("Rubble", 192.5f, 41.5f),
            new LevelDefinition.Decoration("Rubble", 58.5f, 40.5f),
            new LevelDefinition.Decoration("Rubble", 253.5f, 43.5f),
            new LevelDefinition.Decoration("Rubble", 236.5f, 10.5f),
            new LevelDefinition.Decoration("Rubble", 47.5f, 43.5f),
            new LevelDefinition.Decoration("Rubble", 174.5f, 17.5f),
            new LevelDefinition.Decoration("Rubble", 173.5f, 31.5f),
            new LevelDefinition.Decoration("Rubble", 27.5f, 17.5f),
            new LevelDefinition.Decoration("Rubble", 227.5f, 43.5f),
            new LevelDefinition.Decoration("Rubble", 106.5f, 25.5f),
            new LevelDefinition.Decoration("Rubble", 138.5f, 24.5f),
            new LevelDefinition.Decoration("Rubble", 85.5f, 16.5f),
            new LevelDefinition.Decoration("Rubble", 159.5f, 34.5f),
            new LevelDefinition.Decoration("Rubble", 104.5f, 40.5f),
            new LevelDefinition.Decoration("Rubble", 180.5f, 43.5f),
            new LevelDefinition.Decoration("Papers", 237.5f, 17.5f),
            new LevelDefinition.Decoration("Papers", 141.5f, 29.5f),
            new LevelDefinition.Decoration("Papers", 243.5f, 44.5f),
            new LevelDefinition.Decoration("Papers", 100.5f, 32.5f),
            new LevelDefinition.Decoration("Papers", 182.5f, 30.5f),
            new LevelDefinition.Decoration("Papers", 253.5f, 24.5f),
            new LevelDefinition.Decoration("Papers", 187.5f, 43.5f),
            new LevelDefinition.Decoration("Papers", 165.5f, 38.5f),
            new LevelDefinition.Decoration("Papers", 98.5f, 18.5f),
            new LevelDefinition.Decoration("Papers", 30.5f, 29.5f),
            new LevelDefinition.Decoration("Papers", 188.5f, 18.5f),
            new LevelDefinition.Decoration("Papers", 122.5f, 30.5f),
            new LevelDefinition.Decoration("Papers", 36.5f, 41.5f),
            new LevelDefinition.Decoration("Papers", 23.5f, 40.5f),
            new LevelDefinition.Decoration("Papers", 24.5f, 16.5f),
            new LevelDefinition.Decoration("Papers", 230.5f, 31.5f),
            new LevelDefinition.Decoration("Papers", 48.5f, 32.5f),
            new LevelDefinition.Decoration("Papers", 170.5f, 27.5f),
            new LevelDefinition.Decoration("Papers", 87.5f, 28.5f),
            new LevelDefinition.Decoration("Papers", 177.5f, 38.5f),
            new LevelDefinition.Decoration("Papers", 170.5f, 13.5f),
            new LevelDefinition.Decoration("Papers", 254.5f, 40.5f),
            new LevelDefinition.Decoration("Blood", 38.5f, 24.5f),
            new LevelDefinition.Decoration("Blood", 54.5f, 34.5f),
            new LevelDefinition.Decoration("Blood", 242.5f, 15.5f),
            new LevelDefinition.Decoration("Blood", 92.5f, 24.5f),
            new LevelDefinition.Decoration("Blood", 144.5f, 34.5f),
            new LevelDefinition.Decoration("Blood", 251.5f, 32.5f),
            new LevelDefinition.Decoration("Blood", 98.5f, 38.5f),
            new LevelDefinition.Decoration("Blood", 122.5f, 22.5f),
            new LevelDefinition.Decoration("Blood", 230.5f, 11.5f),
            new LevelDefinition.Decoration("Blood", 174.5f, 21.5f),
            new LevelDefinition.Decoration("Blood", 186.5f, 25.5f),
            new LevelDefinition.Decoration("Blood", 191.5f, 44.5f),
            new LevelDefinition.Decoration("Blood", 198.5f, 30.5f),
            new LevelDefinition.Decoration("Blood", 234.5f, 46.5f)
        },

        SecretRooms = new[] { new LevelLayout.Rect(49, 1, 13, 10), new LevelLayout.Rect(119, 1, 13, 10), new LevelLayout.Rect(193, 1, 12, 8) },

        Intro = "The Government Lab.\nIt followed the cure the whole way.",
        FirstObjective = "Get the vial through the great hall, away from it",
        AfterPower = "The door in the east of the research floor has power. Go through the test ward",
        AfterKeycard = "Use the keycard at the east end of the production hall",
        AfterKeycardDoor = "It is waiting. Get ready, then end this",
        DuringLockdown = "Kill Subject Zero. For good",
        AfterLockdown = "Put the vial on the table",
        AfterCure = "Leave",
        CureMessage = "You put it on the table.\nSomebody takes it before you can let go.",

        HasFinalBoss = true,

        Relics = new[] { "WHITE BOX WITH A HEART\nIt never talks, and it never lets you down. Do not throw it into the fire, whatever the voice says.\nHIGH SCORE: there was cake." },

        // The same order
        Logs = new[]
        {
            LevelDefinition.Log.Note("PRESS OFFICE: Speech for the day after. 'We will cure everyone. You have our word.'\nKeep it short. Do not say when."),
            LevelDefinition.Log.Screen("DISTRIBUTION LIST, FIRST DOSE: 1. The Minister.\nDISTRIBUTION LIST, SECOND DOSE: no entries."),
            LevelDefinition.Log.Screen("ORDER 114, office of production: Stop production of the cure.\nORDER 114: Remark: production has not started."),
            LevelDefinition.Log.Screen("LINE 1: Vials filled today: 0. Vials filled in total: 0.\nLINE 1: Status: running. Do not change this message."),
            LevelDefinition.Log.Screen("RECEPTION: Welcome. Please put the sample on the table and step back.\nRECEPTION: Do not wait for a receipt."),
            LevelDefinition.Log.Screen("SECURITY: Breach in reception. Object: Subject Zero. Status in our files: dead.\nSECURITY: Our files have been corrected."),
            LevelDefinition.Log.Note("NURSE: They all volunteered. They were told that whoever tries it first is first in line for the cure.\nThere was nothing to try. We only needed them to stop asking."),
            LevelDefinition.Log.Note("COOK: They moved the good food down to the bunker last week. Enough for forty people.\nThere are three hundred of us up here."),
            LevelDefinition.Log.Note("PLUMBER: I told them, water and cables do not belong in one room. They told me the inspection is tomorrow.\nIt has been tomorrow for a year."),
            LevelDefinition.Log.Note("LETTER: I resign. You asked me for a line that never runs, and for lights in the windows so that it looks like it does.\nI hope somebody takes that vial and walks away with it.")
        },

        // The same order
        Hints = new[]
        {
            "Behind this shelf nobody took down the old posters.",
            "Even in the dark: the frost in front of this shelf is gone.",
            "The director had a way out of his own.",
            "It is dark in here. The fuse box is on the north wall.",
            "There is the table. This time nothing comes through the wall.",
            "You still have the vial. Get it to the production hall before IT gets to you.",
            "Everything you have learned on the way is in this building. So is everything you ran from.",
            "The door is gone, and so is the wall next to it, almost. One barrel should do.",
            "The east side has no power. One switch is in the cold store in the north, one in the flooded pump room in the south.",
            "The gate behind this hall needs the director's keycard. The office is in the north. Watch the lights, and your feet.",
            "They sleep. Close the valve, or walk softly.",
            "Lasers. Shoot the boxes on both sides.",
            "It is in there. It has been following the cure since you took it. Take everything you can carry.",
            "That cable again. Wait until it has gone off, then run."
        },

        // With each phase of the boss
        LockdownWaves = new[] { 10, 12, 14, 16, 18 }
    };

    // The letters are explained in the levels before this one, there are no new ones
    private static readonly string[] Map =
    {
        "                     ##########################################                        ##############################################                              ###########################################",
        "                     #dT.......l...........?....#ss...........#                        #S.............u..........?....#ss..........A#                              #K..........l...........?....#...........A#",
        "                     #..........................#.............#                        #...............E..............#.............#                              #....E.........&...E..U......#............#",
        "                     #......@..U............@..sh.............#                        #..@..NN...NN.F.........E.....sh.............#                              #......dddd.x.......dT......sh............#",
        "                     #.....dddd.......dddd.....sh.............#                        #.....NN...NN...F.NN...NN....Ush.............#                              #....@......................sh.......$....#",
        "                     #..E.......E.x.......&....sh.......*.....#                        #.................NN...NN.....sh......A......#                              #...l.......@.....F...1.2...sh............#",
        "                     #..............F..F.......sh.............#                        #....................E........sh.............#                              #....E.dddd.....l..dddd.....sh............#",
        "                     #.....dddd.......dd.....E..#.............#                        #.....NNE..NN..........1.......#.............#                              #......E.....................#............#             ############################################",
        "                     #..E.1.....................#.............#                        #.....NN..&NN.......@..........#..........$..#                              #H..........................A#...........A#             #..............A............A..............#",
        "                     #..........................#............$#                        #................?......E......#.............#                      #####################.....##########################            #..........................................#",
        "                     #A...................l....H#.............#                        #H..................dT........A#.............#                      #.........l....dT.................................l#            #..V.................V..................V..#",
        "                 ################.....#########################                  ###################.....############################                      #.E............U...................................#            #..........................................#",
        "                 #l..........................................l#                  #l................................................l#                      #............U...........4444........E..........E..#            #.....O..............................O.....#",
        "                 #.................................E..........#                  #..................................................#                      #........E...............4444..................ii..#            #....................YY....................#",
        "                 #........ii...................@..............#                  #.E.....E..........................................#                      #..............................................ii..#            #A...................YY...................A#",
        "                 #........ii&.................................#                  #..................................E...E..E........########################.....2.....E.......:......1..:..E.................#            #..........................................#",
        "                 #................U..........E..x.............#                  #...E..............YY..............YY..........55..#A..bz....bb..........l#....................................:.............#            #.........YY....................YY.........#",
        "                 #............................YY...U..........#                  #.........F........YY.......E......YY..........55..#............E.........#.............................................&....#            #.........YY....................YY.........#",
        "                 #..bb........................YY..............#                  #..............x...................................#......................#........:.............&.....YY....................#            #..........................................#",
        "                 #..........E........E......1.............&...####################..................................1...............#......................#............................YY......@....:........#            #H...................l....................H#",
        "                 #A........YY.......YY........................#A........l.......l#........YY............@...NN..........&...........#...bb..@.bz...........#....YY..............0...............YY...........H#            #..........................................#",
        "##################.........YY.......YY.....U............ii....#..................#........YY......2.........NN.@....................#...........E..........#....YY....F......1.............x....YY............##############..........................................##################",
        "#l....dT........l#.........@...E...E....l...............ii....#..........E.......#..........&..@.....E................U.....YY......#.............E.......e#...E.......................................@......#H.......l..H#...........................YY.............#l......dd......l#",
        "#................#..........................F....F........E...#..FdT.............#A..U......................................YY..U..H#...bz....bb...........#..........................&...U...................#............#..............YY...........YY.............#................#",
        "#................#............E..............................j#....x........@....#......dddd..........dddd...l.....dddd.............#....E.................#A.......:............F........................E.j.#.....bb.....#A...l.........YY.....................l...A#................#",
        "#................#............................................#..........CC......#.............FNN.....................x.........F..#.................3....#..E.......4444....4444....U....3...F..............#............#..........................................#...?............#",
        "#......P..P......#.............rrrrF.E........................#.................O#..............NN...........................F......#.....&.........l......#..........4444....4444..........4444..:...........#............#..........................................#............GGG.#",
        "#................X...........F..............E.....YY.............................#......................E...........................Q......................g.........................ii.....4444..............L.......................................................R............GGG.#",
        "#................X......................r.........YY.................r...........W........................MM.@..MM..................Q..............E.......g..........E..@...........ii....F..........0.......L.......................................................R............GGG.#",
        "#.......dd...?...X...?..................r............................r......?....W...?........l...........MM....MM......NN....l.....Q.............YY.......g...?...........YY.................................L......................Z......O..........m...........V..R............GGG.#",
        "#................X......................r...l......................U.r...........W........................MM....MM......NN..........Q...?.........YY..?....g.......l.......YY...............l.................L..?....................................................R.....k......GGG.#",
        "#................X......................r........................................W...................................l..............Q...F........U.........g.....................U....F..:....................L.......................................................R............GGG.#",
        "#................X................@......................@....#..................#.....@.....E......................E...............Q......................g..................E.................YY............L.......................................................R............GGG.#",
        "#......P..P......#.............U..................YY..........#..&dddd......@....#..........................F.......................#......................#...:.....E4444....4444..............YY.....@......#............#..........................................#............GGG.#",
        "#................#.............rrrr........E......YY......@...#....1.............#......dddd....NN&..........l.....dddd.............#...............l......#..........4444....4444......YY................:...#............#..........................................#................#",
        "#................#.........E..........................F.......#..E...F..Errr.....#.........2....NN....dddd...................U.....A#l.....................#H...........................YY......:.............#.....bb.....#....l.........YY.....................l....#................#",
        "#................#..................................F.........#...............E..#H.............U....................x.....EYY......#......................#..............................1..........:.......l#............#..............YY...........YY.............#................#",
        "#l..........A...l#.........x........E.F.l......E........ii....#l................H#........E.................NN.E............YY......#.................F...e#.F..YY...@......:.................................#A..l.......A#...........................YY.............#l......dd......l#",
        "##################.........YY.......YY...........&......ii....####################.E......YY........U..F....NN....................U.#...bz....bb...........#....YY.......&...............................3....##############..........................................##################",
        "                 #H........YY.2.....YY.................E....1.#                  #........YY........................................#......................#...................2.............&................#            #..........................................#",
        "                 #.................................E.........A#                  #.......................E...E......................#......................#.......:.............0...........................A#            #H...................l....................H#",
        "                 #..bb...........E.E..........YY..............#                  #.........@........................................#...bb....bz...........#............:...x.U...........................:...#            #..........................................#",
        "                 #...........E........F.......YY..............#                  #..................YYE..........&..YY..............#......................#............................:..............E......#            #.........YY....................YY.........#",
        "                 #............................................#                  #..................YY..............YY..............#v.............dT.....H#.......E.........E....................x.E.........#            #.........YY....................YY.........#",
        "                 #........ii..................................#                  #...............E............3.................F...########################....................................U.............#            #..........................................#",
        "                 #........ii........................U..E......#                  #.......F...................................@......#                      #...:...................................E.E....ii..#            #A...................YY...................A#",
        "                 #..........&.................................#                  #............................&.....................#                      #...........E4444.......3......@.4444..........iiU.#            #....................YY....................#",
        "                 #l..........................................l#                  #l................................................l#                      #............4444................4444..............#            #....................................O.....#",
        "                 ##################.....#######################                  ###################.....############################                      #...F...................................2......F...#            #..........................................#",
        "                   #.......p.................p........#                              #..........l...............l......H#                                  #..................l..............................l#            #..V.................V..................V..#",
        "                   #..........................E....F..#                              #.E...E............................#                                  #########################.....######################            #..........................................#",
        "                   #dT.E..F.&....@................l...#                              #...............n..................#                                            #l...4444............4444.........A#                  #..............A............A..............#",
        "                   #..........x.......................#                              #......E~~~~~~~~~~~~~~~~~~~........#                                            #....4444..F.........4444..........#                  ############################################",
        "                   #....dddd.....dddd....dddd.U...E...#                              #dT.F..~~~~~~@~~~~~~~~~~~~~...E..2.#                                            #...3................U..U..........#",
        "                   #..................................#                              #......~~~~~~~~~~~~~F~~~~~~........#                                            #dT..........F..................l..#",
        "                   #.......................E..........#                              #..E...~~~~~~~~~~~~~~~~~U~~.U......#                                            #.................@.E......E.......#",
        "                   #....dddd.....dddd.................#                              #...?.&~~~~~~~~~~~~~~~~~~~~........#                                            #.......E..........................#",
        "                   #..............U..........E..55....#                              #........x.....@...................#                                            #....4444.E......55&.....4444E.....#",
        "                   #H.........l.................55...A#                              #A.......l...............l........S#                                            #H...4444...l....55......4444......#",
        "                   ####################################                              ####################################                                            ####################################",
        ""
    };
}
