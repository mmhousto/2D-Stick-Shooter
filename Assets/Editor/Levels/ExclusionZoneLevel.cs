// Story Level 8: the Exclusion Zone. Edit the map, then run ZombSquare > Build Exclusion Zone Level to rebuild the scene.
// See LabLevel for how changes made by hand get in here.
//
// Its pictures are in Assets/Sprites/ExclusionZone. New here are ash storms, the shelters against them, and mines.
//
// The way through, and what each part is for:
//  1. Wreck of the train    quiet start, crates in the way out
//  2. Highway               the first storms, with a roof never far away. The first mines at its end
//  3. Gas station           not needed to finish: a hidden way behind the shelf in the east
//  4. Hidden room           the other Assault Blaster
//  5. Motel                 not needed to finish: health, ammo and a nest
//  6. Checkpoint            the way out is blocked, a barrel opens it
//  7. Minefield             mines everywhere, for zombies too. Reaches both switches
//  8. Radar station         switch 1, and a hidden way behind the shelf
//  9. Hidden room           a relic
// 10. Field hospital        switch 2
// 11. Evacuation center     power door in. Health and ammo, and a rest from the storm
// 12. Dunes                 everything at once: storm, mines, and the longest ways between the roofs
// 13. Weather station       not needed to finish: a hidden way to research data
// 14. Command post          the keycard
// 15. Gatehouse             keycard door in. Health and ammo before the last field
// 16. Blockade field        the lockdown, with the storm. From shelter to shelter
// 17. The lights            the way out
public static class ExclusionZoneLevel
{
    public static LevelDefinition Create() => new LevelDefinition
    {
        Name = "ExclusionZone",
        ScenePath = "Assets/Scenes/ExclusionZone.unity",
        Layout = new LevelLayout(Map,
            new LevelLayout.Room("Highway Northwest", 16, 13, 23, 16),
            new LevelLayout.Room("Highway Northeast", 39, 13, 23, 16),
            new LevelLayout.Room("Highway Southwest", 16, 29, 23, 16),
            new LevelLayout.Room("Highway Southeast", 39, 29, 23, 16),
            new LevelLayout.Room("Gas Station", 16, 1, 30, 11),
            new LevelLayout.Room("Motel", 16, 46, 32, 11),
            new LevelLayout.Room("Checkpoint", 63, 20, 18, 18),
            new LevelLayout.Room("Minefield Northwest", 82, 14, 25, 15),
            new LevelLayout.Room("Minefield Northeast", 107, 14, 25, 15),
            new LevelLayout.Room("Minefield Southwest", 82, 29, 25, 15),
            new LevelLayout.Room("Minefield Southeast", 107, 29, 25, 15),
            new LevelLayout.Room("Radar Station", 88, 1, 28, 12),
            new LevelLayout.Room("Field Hospital", 86, 45, 34, 12),
            new LevelLayout.Room("Evacuation Center", 133, 18, 20, 22),
            new LevelLayout.Room("Dunes Northwest", 154, 10, 23, 19),
            new LevelLayout.Room("Dunes Northeast", 177, 10, 23, 19),
            new LevelLayout.Room("Dunes Southwest", 154, 29, 23, 19),
            new LevelLayout.Room("Dunes Southeast", 177, 29, 23, 19),
            new LevelLayout.Room("Weather Station", 162, 1, 28, 8),
            new LevelLayout.Room("Command Post", 162, 49, 30, 9)),

        Floors = new[]
        {
            new LevelDefinition.Floor("FloorTrain", 1, 23, 14, 12),             // Wreck of the train
            new LevelDefinition.Floor("FloorRoad", 16, 13, 46, 32),             // Highway
            new LevelDefinition.Floor("FloorShop", 16, 1, 30, 11),              // Gas station
            new LevelDefinition.Floor("FloorHidden", 47, 1, 15, 11),            // Hidden room, the other Assault Blaster
            new LevelDefinition.Floor("FloorMotel", 16, 46, 32, 11),            // Motel
            new LevelDefinition.Floor("FloorBunker", 63, 20, 18, 18),           // Checkpoint
            new LevelDefinition.Floor("FloorAsh", 82, 14, 50, 30),              // Minefield
            new LevelDefinition.Floor("FloorRadar", 88, 1, 28, 12),             // Radar station
            new LevelDefinition.Floor("FloorHidden", 117, 1, 14, 12),           // Hidden room, the relic
            new LevelDefinition.Floor("FloorTent", 86, 45, 34, 12),             // Field hospital
            new LevelDefinition.Floor("FloorBunker", 133, 18, 20, 22),          // Evacuation center
            new LevelDefinition.Floor("FloorDunes", 154, 10, 46, 38),           // Dunes
            new LevelDefinition.Floor("FloorRadar", 162, 1, 28, 8),             // Weather station
            new LevelDefinition.Floor("FloorHidden", 191, 1, 9, 8),             // Hidden room, research data
            new LevelDefinition.Floor("FloorBunker", 162, 49, 30, 9),           // Command post
            new LevelDefinition.Floor("FloorTent", 201, 22, 12, 16),            // Gatehouse
            new LevelDefinition.Floor("FloorBlockade", 214, 10, 34, 40),        // Blockade field
            new LevelDefinition.Floor("FloorBlockade", 249, 22, 12, 16)         // The lights
        },

        StormAreas = new[]
        {
            new LevelLayout.Rect(16, 13, 46, 32),    // Highway
            new LevelLayout.Rect(82, 14, 50, 30),    // Minefield
            new LevelLayout.Rect(154, 10, 46, 38),   // Dunes
            new LevelLayout.Rect(214, 10, 34, 40)    // Blockade field
        },

        // All of them are as big as the picture of one
        Shelters = new[]
        {
            new LevelLayout.Rect(23, 17, 9, 6),
            new LevelLayout.Rect(45, 19, 9, 6),
            new LevelLayout.Rect(33, 34, 9, 6),
            new LevelLayout.Rect(88, 18, 9, 6),
            new LevelLayout.Rect(118, 18, 9, 6),
            new LevelLayout.Rect(92, 34, 9, 6),
            new LevelLayout.Rect(115, 34, 9, 6),
            new LevelLayout.Rect(159, 14, 9, 6),
            new LevelLayout.Rect(184, 13, 9, 6),
            new LevelLayout.Rect(172, 27, 9, 6),
            new LevelLayout.Rect(158, 38, 9, 6),
            new LevelLayout.Rect(186, 38, 9, 6),
            new LevelLayout.Rect(218, 14, 9, 6),
            new LevelLayout.Rect(235, 14, 9, 6),
            new LevelLayout.Rect(218, 40, 9, 6),
            new LevelLayout.Rect(235, 40, 9, 6)
        },

        // Nobody sleeps under those roofs
        Swaps = new[]
        {
            new LevelDefinition.Swap("Bed", "Bench", 16, 13, 46, 32),
            new LevelDefinition.Swap("BedStained", "Bench", 16, 13, 46, 32),
            new LevelDefinition.Swap("Bed", "Bench", 82, 14, 50, 30),
            new LevelDefinition.Swap("BedStained", "Bench", 82, 14, 50, 30),
            new LevelDefinition.Swap("Bed", "Bench", 133, 18, 20, 22),
            new LevelDefinition.Swap("BedStained", "Bench", 133, 18, 20, 22),
            new LevelDefinition.Swap("Bed", "Bench", 154, 10, 46, 38),
            new LevelDefinition.Swap("BedStained", "Bench", 154, 10, 46, 38),
            new LevelDefinition.Swap("Bed", "Bench", 201, 22, 12, 16),
            new LevelDefinition.Swap("BedStained", "Bench", 201, 22, 12, 16),
            new LevelDefinition.Swap("Bed", "Bench", 214, 10, 34, 40),
            new LevelDefinition.Swap("BedStained", "Bench", 214, 10, 34, 40)
        },

        // First the tracks. They go the same way the players do.
        Decorations = new[]
        {
            new LevelDefinition.Decoration("Footprint", 22.5f, 29.5f),
            new LevelDefinition.Decoration("Footprint", 26.5f, 32.5f),
            new LevelDefinition.Decoration("Footprint", 29.5f, 27.5f),
            new LevelDefinition.Decoration("Footprint", 33.5f, 30.5f),
            new LevelDefinition.Decoration("Footprint", 36.5f, 25.5f),
            new LevelDefinition.Decoration("Footprint", 40.5f, 28.5f),
            new LevelDefinition.Decoration("Footprint", 44.5f, 25.5f),
            new LevelDefinition.Decoration("Footprint", 47.5f, 28.5f),
            new LevelDefinition.Decoration("Footprint", 50.5f, 26.5f),
            new LevelDefinition.Decoration("Footprint", 54.5f, 29.5f),
            new LevelDefinition.Decoration("Footprint", 58.5f, 26.5f),
            new LevelDefinition.Decoration("Footprint", 61.5f, 30.5f),
            new LevelDefinition.Decoration("Footprint", 63.5f, 27.5f),
            new LevelDefinition.Decoration("Footprint", 67.5f, 30.5f),
            new LevelDefinition.Decoration("Footprint", 71.5f, 26.5f),
            new LevelDefinition.Decoration("Footprint", 74.5f, 29.5f),
            new LevelDefinition.Decoration("Footprint", 78.5f, 25.5f),
            new LevelDefinition.Decoration("Footprint", 84.5f, 31.5f),
            new LevelDefinition.Decoration("Footprint", 88.5f, 27.5f),
            new LevelDefinition.Decoration("Footprint", 92.5f, 30.5f),
            new LevelDefinition.Decoration("Footprint", 96.5f, 25.5f),
            new LevelDefinition.Decoration("Footprint", 104.5f, 24.5f),
            new LevelDefinition.Decoration("Footprint", 108.5f, 31.5f),
            new LevelDefinition.Decoration("Footprint", 116.5f, 32.5f),
            new LevelDefinition.Decoration("Footprint", 119.5f, 28.5f),
            new LevelDefinition.Decoration("Footprint", 124.5f, 31.5f),
            new LevelDefinition.Decoration("Footprint", 127.5f, 27.5f),
            new LevelDefinition.Decoration("Footprint", 130.5f, 30.5f),
            new LevelDefinition.Decoration("Footprint", 134.5f, 27.5f),
            new LevelDefinition.Decoration("Footprint", 138.5f, 30.5f),
            new LevelDefinition.Decoration("Footprint", 141.5f, 27.5f),
            new LevelDefinition.Decoration("Footprint", 145.5f, 30.5f),
            new LevelDefinition.Decoration("Footprint", 148.5f, 27.5f),
            new LevelDefinition.Decoration("Footprint", 152.5f, 30.5f),
            new LevelDefinition.Decoration("Footprint", 156.5f, 27.5f),
            new LevelDefinition.Decoration("Footprint", 160.5f, 29.5f),
            new LevelDefinition.Decoration("Footprint", 163.5f, 24.5f),
            new LevelDefinition.Decoration("Footprint", 166.5f, 26.5f),
            new LevelDefinition.Decoration("Footprint", 170.5f, 21.5f),
            new LevelDefinition.Decoration("Footprint", 182.5f, 33.5f),
            new LevelDefinition.Decoration("Footprint", 186.5f, 29.5f),
            new LevelDefinition.Decoration("Footprint", 190.5f, 33.5f),
            new LevelDefinition.Decoration("Footprint", 194.5f, 27.5f),
            new LevelDefinition.Decoration("Footprint", 198.5f, 31.5f),
            new LevelDefinition.Decoration("Footprint", 201.5f, 28.5f),
            new LevelDefinition.Decoration("Footprint", 205.5f, 31.5f),
            new LevelDefinition.Decoration("Footprint", 208.5f, 28.5f),
            new LevelDefinition.Decoration("Footprint", 212.5f, 31.5f),
            new LevelDefinition.Decoration("Footprint", 215.5f, 28.5f),
            new LevelDefinition.Decoration("Footprint", 219.5f, 31.5f),
            new LevelDefinition.Decoration("Footprint", 222.5f, 30.5f),
            new LevelDefinition.Decoration("Footprint", 225.5f, 32.5f),
            new LevelDefinition.Decoration("Footprint", 228.5f, 29.5f),
            new LevelDefinition.Decoration("Footprint", 231.5f, 32.5f),
            new LevelDefinition.Decoration("Footprint", 235.5f, 29.5f),
            new LevelDefinition.Decoration("Footprint", 238.5f, 32.5f),
            new LevelDefinition.Decoration("Footprint", 242.5f, 28.5f),
            new LevelDefinition.Decoration("Crater", 44f, 16f),
            new LevelDefinition.Decoration("Crater", 184f, 41f),
            new LevelDefinition.Decoration("Crater", 102f, 26f),
            new LevelDefinition.Decoration("Crater", 110f, 40f),
            new LevelDefinition.Decoration("Crater", 244f, 34f),
            new LevelDefinition.Decoration("Crater", 53f, 27f),
            new LevelDefinition.Decoration("Crater", 18f, 23f),
            new LevelDefinition.Decoration("Crater", 169f, 26f),
            new LevelDefinition.Decoration("Crater", 216f, 46f),
            new LevelDefinition.Decoration("Crater", 182f, 21f),
            new LevelDefinition.Decoration("Crater", 119f, 25f),
            new LevelDefinition.Decoration("Crater", 88f, 38f),
            new LevelDefinition.Decoration("Crater", 235f, 24f),
            new LevelDefinition.Decoration("Crater", 27f, 38f),
            new LevelDefinition.Decoration("Crater", 196f, 24f),
            new LevelDefinition.Decoration("Crater", 219f, 29f),
            new LevelDefinition.Decoration("AshPile", 172.5f, 24.5f),
            new LevelDefinition.Decoration("AshPile", 243.5f, 38.5f),
            new LevelDefinition.Decoration("AshPile", 112.5f, 30.5f),
            new LevelDefinition.Decoration("AshPile", 226.5f, 24.5f),
            new LevelDefinition.Decoration("AshPile", 114.5f, 40.5f),
            new LevelDefinition.Decoration("AshPile", 156.5f, 21.5f),
            new LevelDefinition.Decoration("AshPile", 169.5f, 12.5f),
            new LevelDefinition.Decoration("AshPile", 228.5f, 39.5f),
            new LevelDefinition.Decoration("AshPile", 86.5f, 16.5f),
            new LevelDefinition.Decoration("AshPile", 110.5f, 21.5f),
            new LevelDefinition.Decoration("AshPile", 38.5f, 21.5f),
            new LevelDefinition.Decoration("AshPile", 55.5f, 16.5f),
            new LevelDefinition.Decoration("AshPile", 175.5f, 43.5f),
            new LevelDefinition.Decoration("AshPile", 49.5f, 35.5f),
            new LevelDefinition.Decoration("AshPile", 24.5f, 28.5f),
            new LevelDefinition.Decoration("AshPile", 182.5f, 25.5f),
            new LevelDefinition.Decoration("AshPile", 236.5f, 12.5f),
            new LevelDefinition.Decoration("AshPile", 219.5f, 35.5f),
            new LevelDefinition.Decoration("AshPile", 127.5f, 31.5f),
            new LevelDefinition.Decoration("AshPile", 237.5f, 27.5f),
            new LevelDefinition.Decoration("AshPile", 156.5f, 34.5f),
            new LevelDefinition.Decoration("AshPile", 236.5f, 46.5f),
            new LevelDefinition.Decoration("AshPile", 193.5f, 33.5f),
            new LevelDefinition.Decoration("AshPile", 19.5f, 37.5f),
            new LevelDefinition.Decoration("AshPile", 216.5f, 19.5f),
            new LevelDefinition.Decoration("AshPile", 196.5f, 20.5f),
            new LevelDefinition.Decoration("Rubble", 102.5f, 18.5f),
            new LevelDefinition.Decoration("Rubble", 184.5f, 37.5f),
            new LevelDefinition.Decoration("Rubble", 88.5f, 40.5f),
            new LevelDefinition.Decoration("Rubble", 161.5f, 23.5f),
            new LevelDefinition.Decoration("Rubble", 128.5f, 17.5f),
            new LevelDefinition.Decoration("Rubble", 233.5f, 15.5f),
            new LevelDefinition.Decoration("Rubble", 236.5f, 33.5f),
            new LevelDefinition.Decoration("Rubble", 31.5f, 34.5f),
            new LevelDefinition.Decoration("Rubble", 160.5f, 44.5f),
            new LevelDefinition.Decoration("Rubble", 192.5f, 20.5f),
            new LevelDefinition.Decoration("Rubble", 33.5f, 18.5f),
            new LevelDefinition.Decoration("Rubble", 55.5f, 37.5f),
            new LevelDefinition.Decoration("Rubble", 228.5f, 24.5f),
            new LevelDefinition.Decoration("Rubble", 178.5f, 16.5f),
            new LevelDefinition.Decoration("Rubble", 105.5f, 40.5f),
            new LevelDefinition.Decoration("Rubble", 91.5f, 25.5f),
            new LevelDefinition.Decoration("Rubble", 20.5f, 27.5f),
            new LevelDefinition.Decoration("Rubble", 222.5f, 36.5f),
            new LevelDefinition.Decoration("Rubble", 230.5f, 45.5f),
            new LevelDefinition.Decoration("Rubble", 43.5f, 28.5f),
            new LevelDefinition.Decoration("DeadTree", 38.5f, 29.5f),
            new LevelDefinition.Decoration("DeadTree", 193.5f, 16.5f),
            new LevelDefinition.Decoration("DeadTree", 22.5f, 34.5f),
            new LevelDefinition.Decoration("DeadTree", 128.5f, 19.5f),
            new LevelDefinition.Decoration("DeadTree", 124.5f, 35.5f),
            new LevelDefinition.Decoration("DeadTree", 223.5f, 20.5f),
            new LevelDefinition.Decoration("DeadTree", 116.5f, 24.5f),
            new LevelDefinition.Decoration("DeadTree", 224.5f, 37.5f),
            new LevelDefinition.Decoration("DeadTree", 166.5f, 20.5f),
            new LevelDefinition.Decoration("DeadTree", 186.5f, 32.5f),
            new LevelDefinition.Decoration("DeadTree", 168.5f, 42.5f),
            new LevelDefinition.Decoration("DeadTree", 175.5f, 13.5f),
            new LevelDefinition.Decoration("DeadTree", 238.5f, 20.5f),
            new LevelDefinition.Decoration("DeadTree", 38.5f, 15.5f),
            new LevelDefinition.Decoration("DeadTree", 28.5f, 23.5f),
            new LevelDefinition.Decoration("DeadTree", 181.5f, 44.5f)
        },

        SecretRooms = new[] { new LevelLayout.Rect(47, 1, 15, 11), new LevelLayout.Rect(117, 1, 14, 12), new LevelLayout.Rect(191, 1, 9, 8) },

        Intro = "The exclusion zone. They bombed it on the fourth day.\nThe ash is still falling.",
        FirstObjective = "Follow the highway east, from roof to roof",
        AfterPower = "The gate in the east of the minefield has power. Go through the evacuation center",
        AfterKeycard = "Use the keycard at the gatehouse, at the east end of the dunes",
        AfterKeycardDoor = "Cross the gatehouse and open the gate to the blockade",
        DuringLockdown = "Hold out until the gate is open. Watch the storm",
        AfterLockdown = "Get everyone to the lights",

        // In the order they stand on the map, from the top
        HiddenWeapons = new[] { "AssaultBlaster" },
        Relics = new[] { "OLD PHONE\nIt fell out of a plane, went through a roof and survived two bombs. Battery: 80 percent.\nHIGH SCORE, SNAKE: 2016." },

        // The same order
        Logs = new[]
        {
            LevelDefinition.Log.Note("CASHIER: Day 2. A soldier paid for forty canisters of water and told me to drive north.\nDay 3. The road north is closed, by the same soldiers."),
            LevelDefinition.Log.Screen("RADAR: One contact, on the ground. Speed: walking. Size: a tugboat.\nRADAR: We hit it with everything. It is still walking, and it is coming to us."),
            LevelDefinition.Log.Screen("WEATHER STATION: Ash storm. Ash storm. Clear for 25 seconds. Ash storm.\nWEATHER STATION: Forecast for the next eleven years: ash storm."),
            LevelDefinition.Log.Note("CHILD: Mom says the soldiers behind the lights will let us in when the ash is gone.\nMom says to count the storms. I am at two hundred."),
            LevelDefinition.Log.Screen("TRAIN: End of the line. Next stop: crater.\nTRAIN: Thank you for traveling with us. Please do not leave your cargo behind."),
            LevelDefinition.Log.Screen("CHECKPOINT 4: Orders are to turn everyone around. Checkpoints 1 to 3 do not answer.\nCHECKPOINT 4: Seal the east side. Whatever made these tracks does not stop for a barrier."),
            LevelDefinition.Log.Note("DOCTOR: The ash is not the problem. The ash with what was in the city is.\nTen breaths, then you cough. Fifty, and you stop. They never start to cough."),
            LevelDefinition.Log.Note("GUEST: We heard planes all night, and in the morning there was no more city on the horizon.\nThe ones outside kept walking. Burning, and walking."),
            LevelDefinition.Log.Note("COMMANDER: The blockade does not let my people through either. Same uniform.\nWe mined the road behind us, so it could not follow. It followed. It did not even slow down.")
        },

        // The same order
        Hints = new[]
        {
            "These shelves are empty. The wall behind them does not look right.",
            "Dust on the floor, but not in front of this shelf.",
            "Red lights on the ground are mines. They do not care who steps on them, so let the zombies go first.",
            "The gate in the east has no power. One switch is in the radar station in the north, one in the field hospital in the south.",
            "The train is done. Shoot the crates and walk.",
            "The ash hurts. When the white lights get brighter, run for a roof.",
            "They blocked the way out in a hurry. That barrel is still full.",
            "The gate at the far end needs a keycard. The command post is in the south.",
            "Look at the ground outside. Something huge went this way, and it did not go around the mines.",
            "The gate opens from the other side of this field, and it is slow. The storm does not wait for it.",
            "Lights, in a straight line. Get everyone together and walk up to them.",
            "Whatever you do, the storm comes back. Learn where the roofs are."
        },

        LockdownWaves = new[] { 42, 50, 58 }
    };

    // The letters are explained in the levels before this one. New here:
    // :  mine
    private static readonly string[] Map =
    {
        "               ################################################                        #############################################                             ########################################",
        "               #dT....................l.......#..ss...........#                        #S.........l.................#ss............#                             #A..........l.............H..#.......A.#",
        "               #.........................?....#.............$.#                        #...............E.......?....#............A.#                             #............1...............#.........#",
        "               #....F....E....................#...............#                        #......F..........E...U......#..............#                             #...dddd.&.U................sh.........#",
        "               #.....ssss....ssss............sh...............#                        #....dddd..........dT....@..sh..............#                             #............E..@..Edd......sh.....$...#",
        "               #.............F...............sh...............#                        #...........................sh..............#                             #........dT..........E......sh.........#",
        "               #..l...............E...E......sh.......!.......#                        #....1......C.....E....l....sh.......*......#                             #.......................E...sh.........#",
        "               #.......@.......&.............sh...............#                        #...........C...............sh..............#                             #.........F..................#.........#",
        "               #.....ssss..........ssss.......#...............#                        #....dddd..........dd........#..............#                             #l......................l....#.........#",
        "               #.....................U........#...............#                        #...........F................#..............#                     #####################.....######################            ####################################",
        "               #AE...........................H#.............A.#                        #..l..................E....@.#..............#                     #l............................................l#            #..................................#",
        "               #...........................l..#...............#                        #H...........................#............$.#                     #..F...................................F.......#            #.V...............V..............V.#",
        "               #############.....##############################                        #...........................A#..............#                     #..................l......cc...............E...#            #..................................#",
        "               #l..................cccc.....l.................#                  ###################.....############################                    #.........................cc....HF....U........#            #..................................#",
        "               #...................cccc...................F...#                  #l...............l................................l#                    #....U...Ebb..........1...cc...................#            #........bb..H......:.....bb.......#",
        "               #.............................E.....E........cc#                  #........@.E...............@.U..............E......#                    #.........................cc.:.................#            #..................................#",
        "               #.........................................U..cc#                  #..........................cc...................F..#                    #..............................................#            #..................................#",
        "               #........A...................................cc#                  #..........E...............cc.....:................######################.F....................:........3.........:....#            #.................l................#",
        "               #............................................cc#                  #.......A......F...r.....:.ccE..........bb.x.F.....#H..................l#...............:.................bb...........#            #.....A................A...........#",
        "               #................E.......@.....A..x............####################................E.rU.&....cc..E...................#....................#......A.E..&......cccc......E...............E.#            #..................................#",
        "               #cccc....................................55..F.#A........l.......l#........x.........r....l...E..........U...........#..............dT....#..................cccc......................cc#            #..................................#",
        "               #cccc...............E.F..................55....#..........@.E.....#...:.........F................................:...#....bb.U.bb.........#.........E........E.......@.......x..:......cc##############..V.......................:.......##############",
        "################...........bbE..E..................E......E...#..................#....................:...:......:...........&......#...........E........#.....:....................................:.cc#H.......l..H#...........:..cccc.............V..#l....CC.....#",
        "#A....dT.....CC#...................@..cccc....................#..................#..........bb................................H.....#l...................#............:.l..............:....r.........cc#............#..............cccc................#............#",
        "#..............#................E.....cccc.......bb...:.......#...dT.............#................:.............................55..#....................#.................@....:...........r.E.........#.....bb.....#..l...:....................cc....l#............#",
        "#..............#..............................&...............#..........CC.....O#.....:.....:.......E.......:..cccc.....:...:..551.#....bb...bb.........#.....2............................r...........#............#...........................cc.....#............#",
        "#..............#.................F..E...................?.....#.............F....#.......................:......cccc.:..............Q..F.E.....F.@..&.........cccc.........E............l.............&.#............#.......cc....rrr......O....cc.....#........GGG.#",
        "#..P.P.........X.................r...............................................W..................................................Q.........................cccc...U.......A..............:..@...1....L....................cc..:...............cc.....R........GGG.#",
        "#..............X..........l......r........l...........................r..........W...?...........cccc...........:...................Q.............3...................................:.................L....................cc.............:...........R........GGG.#",
        "#..P.P....?....X...?.............r..................:...:.............r.....?..x.W......rrr.:....cccc....................:..cccc....Q.......................?..:.........:.....................cccc.....L....................cc........Z................R........GGG.#",
        "#..............X.....................l..E..F..........................r..........W..........................:...............cccc....Q..........?......................r........................cccc.F...L.?.............................................R....?...GGG.#",
        "#..............X............E.....E................................F.............#......:..........:.................:......E.......Q.................................r......F..........................L........................l...:........l.........R........GGG.#",
        "#..............#..............E.....F......................:..#..............1...#..............@......E..l...r.....................#.........x..........#............r........bb......E......:.........L.................:.....................:.......R........GGG.#",
        "#..............#...................................E..cccc....#...&.......@.rrr..#............................r.........F....2.....l#....................#..............................................#............#...................rrr............#........GGG.#",
        "#.......l....CC#l.................H.........cc........cccc....#...dd.............#l.............bbU.......:...r..:..............:...#....bb...bb...l.....#..............l...U.E....E....1...........l...#............#............O.....................#............#",
        "################.................@..........cc......E.........#..................#.E...:..............:.................@...........#..............E.....#......:....:................Errr........:.....#.....bb.....#..........:.......................#............#",
        "               #...........................&cc...F............#...E...E..........#....................................x.............#....................#...F..........................................#............#..l.............cccc.............l#............#",
        "               #...........F.x..............cc................#l................H#.........F....@........................U...:......#....................#.....................:........................#A.l........A#.....:..........cccc..............#l....CC.....#",
        "               #................E....E....@......1.....E......####################..cc..............E...cccc..E..:.....E............#....................#.....E..bb.....:..........:......A.......55U..##############...............................V..##############",
        "               #....................bb........................#                  #..cc....F.EA.E.2......ccccF.........bb............#A.........l........A#..E......................................55...#            #..V...............................#",
        "               #..cccc............................rrr........l#                  #..cc.:...................................&......A.######################............3..........................F......#            #..................:...............#",
        "               #..cccc.............U....cccc............U.....#                  #..cc.........................E..............l...E.#                    #......@...x.........cccc.........x............#            #.....A................A...........#",
        "               #........................cccc..................#                  #..................................................#                    #....................cccc.E....................#            #.................l................#",
        "               #......................................E.......#                  #..................................................#                    #.....H...E.&................:..@..&bb..3......#            #..............:...................#",
        "               #..............................................#                  ###################.....############################                    #.............2..:.........................:..l#            #..................................#",
        "               #############.....##############################                      #l................................H#                                #..E...............................U...........#            #........bb.........:.H...bb.......#",
        "               #..bb....bb.......l....bb....bb..#                                    #..................................#                                #............................@.................#            #..................................#",
        "               #..........................E.....#                                    #............................U.....#                                #l.................l..........l................#            #..................................#",
        "               #..U.............................#                                    #...bb...bb...........bbE..bb......#                                #####################.....######################            #.V...............V..............V.#",
        "               #................................#                                    #............F................@....#                                        #l............................H#                    #..................................#",
        "               #.......E.....E........E..55.....#                                    #dT...............l................#                                        #..U..&........................#                    ####################################",
        "               #..dT.............E.l.....55....A#                                    #.........................E....@l..#                                        #...dddd..E.........dddd.......#",
        "               #.F..............................#                                    #....U....E............&.....F.....#                                        #..E.....................F.....#",
        "               #......................E.........#                                    #..................................#                                        #....F.....l..............lE...#",
        "               #................................#                                    #...bb...bbE......x?..bb...bb......#                                        #........@...........x.........#",
        "               #............F........@..........#                                    #........E.........................#                                        #...dddd............dT.........#",
        "               #H.bb....bb.......l....bb....bb..#                                    #A...........l....................S#                                        #.....@.2....................K.#",
        "               ##################################                                    ####################################                                        #A.............................#",
        "                                                                                                                                                                 ################################"
    };
}
