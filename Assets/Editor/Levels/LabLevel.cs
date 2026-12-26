// Story Level 1: the Lab. Edit the map, then run ZombSquare > Build Lab Level to rebuild the scene.
// Rebuilding replaces the scene. What was moved by hand has to be added here first: the letter to the map,
// and a Placement when it does not stand exactly on a tile.
//
// The way through, and what each part teaches:
//  1. Containment cell      interact: press the button to open the door
//  2. Corridor              jump: toppled crates close it off from wall to wall
//  3. Security office       shoot crates: the staff barricaded the only way out. Side crates hide the evidence locker.
//  4. Main hall             first horde, and the hub. The way on needs power from two generators' switches.
//  5. Storage, generator    explosives: a barrel is the only thing that opens the cracked wall to switch 1
//  6. Specimen lab          barrels against a crowd, first DupeSquares
//  7. Observation           switch 2, and a cracked wall that hides a lab nobody mentions
//  8. Director's office     barricaded from inside, holds the keycard
//  9. Checkpoint            power door in, keycard door out. Last rest before the lockdown.
// 10. Quarantine ward       the lockdown: the door shuts behind the team, survive the waves
// 11. Airlock               break the last barricade and get everyone out
public static class LabLevel
{
    public static LevelDefinition Create() => new LevelDefinition
    {
        Name = "Lab",
        ScenePath = "Assets/Scenes/Lab.unity",
        Layout = new LevelLayout(Map,
            new LevelLayout.Room("Corridor", 13, 44, 14, 5),
            new LevelLayout.Room("Security Office", 28, 40, 16, 12),
            new LevelLayout.Room("Main Hall", 20, 24, 36, 15),
            new LevelLayout.Room("Storage", 3, 22, 16, 16),
            new LevelLayout.Room("Generator Room", 3, 10, 16, 11),
            new LevelLayout.Room("Specimen Lab", 22, 8, 15, 15),
            new LevelLayout.Room("Observation", 38, 8, 16, 15),
            new LevelLayout.Room("Director's Office", 40, 1, 12, 6),
            new LevelLayout.Room("Checkpoint", 57, 25, 14, 13),
            new LevelLayout.Room("Airlock", 74, 10, 16, 11)),

        Floors = new[]
        {
            new LevelDefinition.Floor("FloorTile", 2, 42, 10, 8),       // Containment cell
            new LevelDefinition.Floor("FloorMetal", 13, 44, 14, 5),     // Corridor
            new LevelDefinition.Floor("FloorOffice", 28, 40, 16, 12),   // Security office
            new LevelDefinition.Floor("FloorMetal", 45, 47, 5, 5),      // Evidence locker
            new LevelDefinition.Floor("FloorHall", 20, 24, 36, 15),     // Main hall
            new LevelDefinition.Floor("FloorMetal", 3, 22, 16, 16),     // Storage
            new LevelDefinition.Floor("FloorMetal", 3, 10, 16, 11),     // Generator room
            new LevelDefinition.Floor("FloorTile", 22, 8, 15, 15),      // Specimen lab
            new LevelDefinition.Floor("FloorTile", 38, 8, 16, 15),      // Observation
            new LevelDefinition.Floor("FloorTile", 55, 16, 5, 5),       // Hidden lab
            new LevelDefinition.Floor("FloorOffice", 40, 1, 12, 6),     // Director's office
            new LevelDefinition.Floor("FloorHall", 57, 25, 14, 13),     // Checkpoint
            new LevelDefinition.Floor("FloorTile", 72, 22, 20, 19),     // Quarantine ward
            new LevelDefinition.Floor("FloorMetal", 74, 16, 16, 5),     // Before the airlock
            new LevelDefinition.Floor("FloorMetal", 74, 10, 16, 5)      // Airlock
        },

        Placements = new[]
        {
            // Director's office, generator room, specimen lab, observation
            new LevelDefinition.Placement(41, 2, -0.11f, 0.31f),
            new LevelDefinition.Placement(3, 11, -0.14f, 0.02f),
            new LevelDefinition.Placement(17, 10, -0.08f, -0.03f),
            new LevelDefinition.Placement(35, 22, -0.46f, -0.01f),
            new LevelDefinition.Placement(53, 10, 0.15f, -0.17f),
            // Storage, main hall
            new LevelDefinition.Placement(12, 11, 0f, -0.64f),
            new LevelDefinition.Placement(12, 22, 0.03f, -0.16f),
            new LevelDefinition.Placement(49, 29, 0.04f, -0.39f, height: 5),
            new LevelDefinition.Placement(34, 36, 0.01f, -0.15f, turned: true),
            new LevelDefinition.Placement(20, 38, 0.43f, 0.12f),
            // Checkpoint: the desk, and the short side of the barrier
            new LevelDefinition.Placement(69, 25, -0.13f, -0.08f),
            new LevelDefinition.Placement(62, 33, -0.31f, -0.28f, width: 3),
            // Security office
            new LevelDefinition.Placement(31, 47, 0f, -0.5f, width: 4)
        },

        SecretRooms = new[] { new LevelLayout.Rect(55, 16, 5, 5), new LevelLayout.Rect(45, 47, 5, 5) },

        Intro = "The experiment went wrong.\nThe Zombie Virus is loose in the Lab.\nBreak out.",
        FirstObjective = "Escape the containment cell",
        AfterButton = "Get past security and restore the power",
        AfterKeycard = "Use the keycard at the checkpoint in the east",
        AfterKeycardDoor = "Release the lockdown in the quarantine ward",
        AfterPower = "The checkpoint in the east has power. Get through with a keycard",
        DuringLockdown = "Survive the lockdown",
        AfterLockdown = "Get everyone to the airlock",

        // Director, generator, specimen lab, checkpoint, main hall, security office
        Logs = new LevelDefinition.Log[]
        {
            LevelDefinition.Log.Note("DIRECTOR: Nobody leaves until I know who opened the pods.\nMy keycard stays with me."),
            LevelDefinition.Log.Note("MAINTENANCE: Generators are split on purpose.\nBoth switches, or the checkpoint stays dark."),
            LevelDefinition.Log.Screen("SPECIMEN LOG: Kill a glowing red one and you get two.\nThe green ones are fast. Do not let them get close."),
            LevelDefinition.Log.Screen("CHECKPOINT: Nobody passes without a keycard.\nThe ward beyond locks down when the terminal is used."),
            LevelDefinition.Log.Screen("RECEPTION: Power is out at the east checkpoint.\nSwitches: generator room behind storage, and observation."),
            LevelDefinition.Log.Note("SECURITY: We blocked the north door with crates.\nIf you can read this, shoot your way through.")
        },

        // Airlock, storage, security office, corridor
        Hints = new[]
        {
            "One last barricade. Break it and run.",
            "That wall is cracked. Shoot the barrel next to it.",
            "These crates are weak. Shoot them.",
            "The crates block the way. Hold {Jump} and move over them."
        },

        LockdownWaves = new[] { 14, 17, 20 }
    };

    // #  wall        .  floor             (space)  nothing
    // P  player      G  exit area         ?  hint          T  log, takes the place of one d and lies on that desk
    // C  low crate, jump over it          X  breakable crate, shoot it
    // d  desk   s  shelf   b  bed   r  barrier: like a low crate, in rows of 2, 4, 6 (barriers any number)
    // N  containment pod (2x2)            M  generator (2x3)
    // Y  pillar (2x2)                     I  medical cabinet, J  fuse cabinet (both 1x3)
    // O  explosive barrel                 W  cracked wall, only an explosion breaks it
    // B  button      opens D              K  keycard       opens L
    // S  switches    all of them open Q   Z  lockdown      shuts the way in, opens both after the waves from V
    // H  health station                   $  hidden research data (XP for the team)
    // E  enemy       F  FastSquare        U  DupeSquare
    // w  new weapon  A  ammo box          @  ArmorSquare       (not used in the Lab)
    // =  glass       v  gas valve, fills its room   z  sleeping zombie, takes the place of one b  (not used in the Lab)
    // 5  nest, 2x2. Zombies keep coming out of it until it is destroyed
    private static readonly string[] Map =
    {
        "                                       ##############",
        "                                       #............#",
        "                                       #.K.......E..#",
        "                                       #....dddT....#",
        "                                       #............#",
        "                                       #............#",
        "                                       #.E........E.#",
        "                     ########################XXX#######",
        "                     #...............#................#",
        "  ################## #.E..U..E.....E.#................#                  ##################",
        "  #..............dT# #55.............#...E.........F.S#                  #................#",
        "  #S........J......# #55NN..NN..NN...#................#                  #.....GGGGGG.....#",
        "  #.......F.J...E..# #..NN..NN..NN...#..........E.....#                  #..F..GGGGGG..F..#",
        "  #.E.......J......# #...............#................#                  #.....GGGGGG.....#",
        "  #.....MM.........# #....U........................F..#                  #..E..........E..#",
        "  #.....MM...F.....# #.E...O.E.O.U...........U........#######            #######XXXX#######",
        "  #.....MM.........# #................................#.....#            #................#",
        "  #................# #...............#..........E.....W.....#            #....F...........#",
        "  #..E..........E..# #..NN..NN..NN...#................W..$..#            #................#",
        "  #.......E........# #..NN..NN..NN...#................W.....#            #.E.....?......E.#",
        "  #................# #.E...........E.#...E....E......O#.....#            #................#",
        "  #######WWW######## #...............#.............E..#######          #########RRRR#########",
        "  #.........O......# #.............dT#.H..............#                #....................#",
        "  #.E...E........E.#########...##########################              #.V................V.#",
        "  #................#....................................################....................#",
        "  #..ssss...ssss...#....................................#.....55.....dT#....................#",
        "  #.......E........#...E......E.......E.......E.........#.H.E.55E......#....................#",
        "  #................#.................................E..#..........F...#....O..........O....#",
        "  #..ssss...ssss...#......YY......YY......YY......YY....#..............#.......bbbbbb.......#",
        "  #.......?...............YY......YY......YY.....rYY....#....r.........#....................#",
        "  #..............................................r......Q....r.....U...L....I...........I...#",
        "  #..ssss.E.ssss...........E......E....O......E..r..F...Q....r..U......L.V..I.....Z.....I.V.#",
        "  #................#.....................E.......r......Q....r.........L....I...........I...#",
        "  #.E..............#.............................r......#....rrrr......#....................#",
        "  #55ssss...ssss...#......YY......YY......YY......YY....#..............#.......bbbbbb.......#",
        "  #55.....F......E.#......YY......YY......YY......YY.E..#....E.....F...#....O..........O....#",
        "  #...E......F.....#....E....E....dT..........E.........#.E.....E......#....................#",
        "  #................#.....................F..............#..............#....................#",
        "  ##################H...................................################....................#",
        "                   ###############XXX####################              #.V........V.......V.#",
        "                           #................#                          #H...................#",
        " ############              #.E............E.#                          ######################",
        " #..........#              #..........E.....#",
        " #........B.################.......?........#",
        " #..P..P....#.....C...C....#................#",
        " #..........D.....C...C..E.....dddT.........#",
        " #..........D..?..C...C.............E....E..#######",
        " #..P..P....D.....C...C..E.....dddd.........#.....#",
        " #..........#.....C...C....#................X.....#",
        " #..........################.....E..........X..$..#",
        " ############              #..........E.....X.....#",
        "                           #................#.....#",
        "                           ########################",
    };
}
