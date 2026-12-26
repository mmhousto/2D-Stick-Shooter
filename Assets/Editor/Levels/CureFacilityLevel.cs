// Story Level 5: the Cure Facility, and the first boss. Edit the map, then run
// ZombSquare > Build Cure Facility Level to rebuild the scene. See LabLevel for how changes made by hand get in here.
//
// Its pictures are in Assets/Sprites/CureFacility. New here are turrets with a terminal, laser grids with emitters, pressure plates,
// and the BossSquare. Something from every level before it comes back once.
//
// The way through, and what each part is for:
//  1. Arrival               quiet start: the Assault Blaster, and crates to try it on
//  2. Decontamination       the first fight, and a laser grid whose emitter can be seen through it
//  3. Security hall         four turrets, pillars to hide behind, and their terminal on the far wall. Reaches both wings
//  4. Archive               the north wing: a fight between shelves
//  5. Cold storage          dark, with a fuse box. Switch 1 is at the far end
//  6. Test wards            the south wing: sleepers and gas
//  7. Loading hall          two pressure plates, and a crate on rails for those who are alone
//  8. Switch room           switch 2
//  9. Main laboratory       power door in. Steam pipes, and a cracked wall with a barrel
// 10. Director's office     the keycard
// 11. Guard post, west      keycard door in. Two turrets, and the emitters of the next laser grid
// 12. Hidden room           the secret: hidden research data
// 13. Guard post, east      three turrets, crates to the rest
// 14. Stores                not needed to finish: health and ammo behind glass
// 15. Workshop              not needed to finish: health and ammo
// 16. Containment           the biggest crowd of the level, with two pipes to stop it
// 17. Last stop             health and ammo before the boss
// 18. The arena             Subject Zero. The pillars are cover until it comes through them
// 19. The vault             the cure, and the lift out
public static class CureFacilityLevel
{
    public static LevelDefinition Create() => new LevelDefinition
    {
        Name = "CureFacility",
        ScenePath = "Assets/Scenes/CureFacility.unity",
        Layout = new LevelLayout(Map,
            new LevelLayout.Room("Decontamination", 16, 15, 16, 16),
            new LevelLayout.Room("Security West", 33, 12, 16, 22),
            new LevelLayout.Room("Security East", 49, 12, 10, 22),
            new LevelLayout.Room("Archive", 36, 1, 22, 10),
            new LevelLayout.Room("Cold Storage", 59, 1, 25, 12),
            new LevelLayout.Room("Test Wards", 33, 35, 26, 10),
            new LevelLayout.Room("Loading Hall", 60, 34, 28, 11),
            new LevelLayout.Room("Switch Room", 89, 34, 12, 11),
            new LevelLayout.Room("Main Laboratory North", 60, 14, 30, 9),
            new LevelLayout.Room("Main Laboratory South", 60, 23, 30, 9),
            new LevelLayout.Room("Office", 86, 1, 18, 12),
            new LevelLayout.Room("Guard Post West", 91, 15, 16, 16),
            new LevelLayout.Room("Guard Post East", 108, 15, 18, 16),
            new LevelLayout.Room("Stores", 106, 1, 18, 13),
            new LevelLayout.Room("Workshop", 113, 32, 13, 12),
            new LevelLayout.Room("Containment", 127, 17, 22, 12)),

        Floors = new[]
        {
            new LevelDefinition.Floor("FloorDock", 1, 17, 14, 12),            // Arrival
            new LevelDefinition.Floor("FloorClean", 16, 15, 16, 16),          // Decontamination
            new LevelDefinition.Floor("FloorSecurity", 33, 12, 26, 22),       // Security hall
            new LevelDefinition.Floor("FloorOffice", 36, 1, 22, 10),          // Archive
            new LevelDefinition.Floor("FloorCold", 59, 1, 25, 12, hasWalls: true),            // Cold storage
            new LevelDefinition.Floor("FloorClean", 33, 35, 26, 10),          // Test wards
            new LevelDefinition.Floor("FloorDock", 60, 34, 28, 11),           // Loading hall
            new LevelDefinition.Floor("FloorDock", 89, 34, 12, 11),           // Switch room
            new LevelDefinition.Floor("FloorLab", 60, 14, 30, 18),            // Main laboratory
            new LevelDefinition.Floor("FloorOffice", 86, 1, 18, 12),          // Director's office
            new LevelDefinition.Floor("FloorSecurity", 91, 15, 16, 16),       // Guard post, west
            new LevelDefinition.Floor("FloorSecurity", 108, 15, 18, 16),      // Guard post, east
            new LevelDefinition.Floor("FloorDock", 106, 1, 18, 13),           // Stores
            new LevelDefinition.Floor("FloorDock", 103, 32, 8, 8),            // Hidden room
            new LevelDefinition.Floor("FloorDock", 113, 32, 13, 12),          // Workshop
            new LevelDefinition.Floor("FloorCold", 127, 17, 22, 12),          // Containment
            new LevelDefinition.Floor("FloorClean", 150, 16, 8, 14),          // Last stop
            new LevelDefinition.Floor("FloorArena", 159, 6, 34, 34),          // The arena
            new LevelDefinition.Floor("FloorVault", 194, 16, 16, 14)          // The vault
        },

        // Cold storage
        DarkRooms = new[] { new LevelLayout.Cell(59, 1) },

        Decorations = new[]
        {
            new LevelDefinition.Decoration("Emblem", 180.5f, 22.5f),
            new LevelDefinition.Decoration("Cables", 37f, 4f),
            new LevelDefinition.Decoration("Cables", 104f, 34f),
            new LevelDefinition.Decoration("Cables", 87f, 4f),
            new LevelDefinition.Decoration("Cables", 34f, 19f),
            new LevelDefinition.Decoration("Cables", 2f, 21f),
            new LevelDefinition.Decoration("Cables", 34f, 28f),
            new LevelDefinition.Decoration("Cables", 90f, 34f),
            new LevelDefinition.Decoration("Cables", 160f, 14f),
            new LevelDefinition.Decoration("Cables", 61f, 27f),
            new LevelDefinition.Decoration("Cables", 107f, 1f),
            new LevelDefinition.Decoration("Cables", 160f, 26f),
            new LevelDefinition.Decoration("Cables", 160f, 35f),
            new LevelDefinition.Decoration("Rubble", 48.5f, 9.5f),
            new LevelDefinition.Decoration("Rubble", 76.5f, 11.5f),
            new LevelDefinition.Decoration("Rubble", 4.5f, 27.5f),
            new LevelDefinition.Decoration("Rubble", 33.5f, 14.5f),
            new LevelDefinition.Decoration("Rubble", 110.5f, 12.5f),
            new LevelDefinition.Decoration("Rubble", 36.5f, 2.5f),
            new LevelDefinition.Decoration("Rubble", 91.5f, 18.5f),
            new LevelDefinition.Decoration("Rubble", 208.5f, 25.5f),
            new LevelDefinition.Decoration("Rubble", 159.5f, 28.5f),
            new LevelDefinition.Decoration("Rubble", 164.5f, 6.5f),
            new LevelDefinition.Decoration("Rubble", 162.5f, 38.5f),
            new LevelDefinition.Decoration("Rubble", 69.5f, 1.5f),
            new LevelDefinition.Decoration("Rubble", 109.5f, 37.5f),
            new LevelDefinition.Decoration("Rubble", 93.5f, 34.5f),
            new LevelDefinition.Decoration("Rubble", 40.5f, 35.5f),
            new LevelDefinition.Decoration("Rubble", 191.5f, 27.5f)
        },

        // Moved by hand in the scene
        Placements = new[]
        {
            new LevelDefinition.Placement(25, 15, 0f, -0.07f)
        },

        SecretRooms = new[] { new LevelLayout.Rect(103, 32, 8, 8) },

        Intro = "The Lab's own station.\nEverything here still works.",
        FirstObjective = "Get past the security hall and restore the power, both switches",
        AfterPlates = "Use the switch behind the loading hall",
        AfterPower = "The door in the east of the security hall has power. Find the director's keycard",
        AfterKeycard = "Use the keycard in the east of the main laboratory",
        AfterKeycardDoor = "Fight through the guard posts to the containment",
        DuringLockdown = "Bring down Subject Zero",
        AfterLockdown = "Take the cure from the vault",
        AfterCure = "Get everyone into the lift",

        NewWeapon = "AssaultBlaster",

        // In the order they stand on the map, from the top
        Logs = new[]
        {
            LevelDefinition.Log.Note("DIRECTOR: The cure works. It has worked since March.\nIt also works too well on Subject Zero, so we keep the last vial behind it. Nobody will go in there twice."),
            LevelDefinition.Log.Screen("ARCHIVE: Subject Zero. First to receive the treatment. First to stand up again.\nARCHIVE: Mass on day 1: 80 kg. Day 9: 410 kg. Day 30: scale broken."),
            LevelDefinition.Log.Note("TECHNICIAN: Lasers stop people. They do not stop a bullet.\nShoot the emitter and the whole grid is gone, that is why it sits on the other side."),
            LevelDefinition.Log.Screen("LIFT LOG: Vial requested by: Government Laboratory, office of production.\nLIFT LOG: Request 1 of 1. Quantity needed: one."),
            LevelDefinition.Log.Note("GUARD: The turrets shoot at whatever the terminal tells them to. It is on the east wall, between two of them.\nWhoever put it there never had to run to it."),
            LevelDefinition.Log.Screen("RESEARCH: It learns. It walks at first. When it is hurt it runs, straight, and stops when it hits something.\nRESEARCH: That is when you want to be somewhere else."),
            LevelDefinition.Log.Note("PORTER: Last train in, and nobody came to meet it. The doors shut by themselves behind the trolley.\nI left the good blaster on the platform. I am not going in there with it."),
            LevelDefinition.Log.Note("SURGEON: The pillars in there are concrete. They held it for a while, each time.\nThere used to be more of them."),
            LevelDefinition.Log.Note("FOREMAN: Door 2 needs weight on both plates. It was built for two people, but the crate on rails does it, too.\nShove it from the left.")
        },

        // The same order
        Hints = new[]
        {
            "It is dark in here. Your flashlights point where your guns aim. The switch is at the far end.",
            "One of these walls is cracked, and the barrel next to it still works.",
            "The Assault Blaster is steady and hits hard. Its bullets go exactly where you aim.",
            "Get ready. Once you wake it up, the door stays shut until one of you is down. Red on the floor is where it will charge.",
            "A lamp on its head and warning stripes: a BlastSquare. When it beeps, run, or shoot it while it is among the others.",
            "Lasers block the way, but not your shots. Shoot the glowing emitter behind them.",
            "The pipes still hold pressure. One shot stops everything in its way for a while.",
            "There it is. Take the cure, then get everyone into the lift.",
            "Two rooms, two terminals. Take the turrets here first, then they cover you.",
            "Turrets light up before they fire. Hide behind the pillars, and use their terminal on the east wall.",
            "The door opens when both plates are down at once. A friend can stand on one. So can that crate.",
            "Some of them only sleep. Close the gas valve, or let the gas do the work."
        },

        // With each phase of the boss
        LockdownWaves = new[] { 8, 14, 18 }
    };

    // The letters are explained in the levels before this one. New here:
    // i  turret, 2x2       j  its terminal, in the same room       g  laser       e  emitter, turns off the laser closest to it
    // o  pressure plate, 2x2       a  the door they open       q  rolls onto a plate       m  boss       k  the cure
    // 1  FastArmorSquare     2  DupeArmorSquare     3  ShieldedArmorSquare     x  BlastSquare
    // 5  nest, 2x2. Zombies keep coming out of it until it is destroyed
    private static readonly string[] Map =
    {
        "                                   ##########################################################################################",
        "                                   #l...................H.#.......NN...NNE..55NN....##..................##ssss........ssss..#",
        "                                   #......E.........@.F..E#.......NN...NN...55NN..S.##...........F......##..................#",
        "                                   #...ssssssss..ssss............U...E..............##....ssssK....E.s..##..................#",
        "                                   #...E..............F................E.E..........##........&......s..##..................#",
        "                                   #...................l.....?..............F.......##...............s..##ssss........ssss..#                                 ####################################",
        "                                   #......U......x................@.rrrlx..rrr....F.##...............s..##..................#                                 #..................................#",
        "                                   #...ssssss....ssss.......................&....l..##..........dT......##..................#                                 #.V...........A...V....A.........V.#",
        "                                   #....E............dT...#........U................##....@.......dd....##.......El.....E...#                                 #..................................#",
        "                                   #.A....................#.......NN....NN....NN....##..................##................H.#                                 #....l........................l....#",
        "                                   #.......&..............#...u...NN....NN....NN....##l.......&.........##............F.@...#                                 #..................................#",
        "                                ############.....###########.......E..............A.##...........x.E..A.##..................#                                 #..................................#",
        "                                #.......ii.............ii..#..........&.@...........##..............l...##.A..............A.#                                 #.A.......YY........O.....YY.....A.#",
        "                                #.A.....ii.............ii..###########################WWW#################..................#                                 #.........YY..............YY.......#",
        "               ##################...................E...l..#............p..55l.........O..########################=====########                               #..................................#",
        "               #....I....dTI....#..............&...........#.A.............55.............#.A.............l#..ii..........ii..#                      ##########..................................##################",
        "################....I......I....#....YY................F...#.......................E......#................#..ii..........ii..########################....l...#......O.........YY................#........l...dT..#",
        "#..ss...l......#l...I...E.EI..Fl#....YY......YY............#........NN.....F...NN.........#.....U..ii....j.#...........2......#....NN..p..NN..NN..l..#.H....H.#................YY................#................#",
        "#..............#................#............YYE...YY....j.#.&......NN.F.......NN.....?...#........ii......#..........YY......#.A..NN.F.x.NN&.NN.....#........#.H................................#I...............#",
        "#...........?..#......E.r.x.....#.................EYY....U.#....dddd..........U..E........#....YY..........#..........YY.....l#.................@..E.#........#..................................#I...............#",
        "#..P.P.........X....&...r.......g.........E................Q....@.........dd.......I.E....L....YY.....YY...g..l.E.............X.............x.3...........?......................................RI...............#",
        "#..............X........r.......g........................@.Q.............x.........I......L........F..YYE..g......e...@.......X......E.F.U......E..........................YY....................R.........GGGGGG.#",
        "#..P.P...w.....X..?........x.?..g......e......dd...........Q......E................I......L......x.........g.............x....X..?............3...E........................YY....................R..?..k...GGGGGG.#",
        "#..............X................g...........E.....dTF......Q...l..............F...........L..?......&......g...@...........E..X.................E.....................Z...............m..........R.........GGGGGG.#",
        "#..............X........rF......g.?........................Q...E........................&.L...........YY...g......e.....&.....X............@.....................................................R................#",
        "#..............X....@...r......Eg.........@................Q......E.......dT.......I......L....YY@....YY1..g...E..............X......1.........E...2.......................YY....................RI...............#",
        "#dT............#........r.......#..................YY......#....dddd...U.......1...I......#....YY..........#........E.YY......#........U..@.......O..#........#............YY....................#I...............#",
        "#...........A..#................#........F.F.YY....YY...l..#.......FNN...x.....NN..I......#........ii.E....#.....F....YY....j.#....F.NN...NNx...NN...#dT......#.H................................#I...............#",
        "#.......l......#....I......I...O#....YY......YY.........E..#........NN.........NN.........#..e....Eii......#.........1........#...l..NN...NNp...NN...#..A..A..#................YY................#................#",
        "################.A..I......I....#....YY....................#..........E...................#................#..A...........ii..########################........#......O.........YY................#........l.......#",
        "               #....I......I....#..........E....E...E..&...#.A...E......................H.#l..........O....#..............ii..#                      ##########..................................##################",
        "               ##################..........................#............p....l............#############WWW##########.....######                               #..................................#",
        "                                #.A.....ii.............ii..################################           #.......l##.............#                               #.........YY..............YY.......#",
        "                                #.......ii.............ii..############################################........##.E.........U.#                               #.A.......YY........O.....YY.....A.#",
        "                                ############.....###########......l.....55..dT..........#............##........##....@....F.ss#                               #..................................#",
        "                                #..........................#..........F.55.........@....#..........H.##........##.............#                               #..................................#",
        "                                #................E...@...v.#............x.......E.......#..MM........##........##J............#                               #....l........................l....#",
        "                                #..bb..bz.E.....lbb...bzF.........................E.....a..MM....E...##....$...##J.....l....A.#                               #..................................#",
        "                                #..................................qq...............&...a..MM.E......##.A......##J............#                               #.V...........A...V....A.........V.#",
        "                                #...............................?..qq...oo......ooU.....a...@..l..S.&##........##.x...........#                               #..................................#",
        "                                #A.........&..?.........U.........Eqq...oo&.....oo....E.a............############.............#                               ####################################",
        "                                #.......................................................a....E.....F.#          #.............#",
        "                                #..zb..bb.........zb..bb...#............................#..MM........#          #..55.......H.#",
        "                                #................F..E......#.A......F...................#..MM........#          #..55..ssss...#",
        "                                #..........l...........E.H.#..........ssss...@.....l....#..MM.....A..#          ###############",
        "                                ######################################################################",
    };
}
