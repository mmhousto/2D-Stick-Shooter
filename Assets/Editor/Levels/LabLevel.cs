// Story Level 1: the Lab. Edit the map, then run ZombSquare > Build Lab Level to rebuild the scene.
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
// 10. Quarantine ward       the lockdown: survive the waves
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
            "The crates block the way. Hold jump and move over them."
        },

        LockdownWaves = new[] { 6, 8, 10 }
    };

    // #  wall        .  floor             (space)  nothing
    // P  player      G  exit area         ?  hint          T  story terminal
    // C  low crate, jump over it          X  breakable crate, shoot it
    // d  desk   s  shelf   b  bed   r  barrier: like a low crate, in rows of 2, 4, 6 (barriers any number)
    // N  containment pod (2x2)            M  generator (2x3)
    // O  explosive barrel                 W  cracked wall, only an explosion breaks it
    // B  button      opens D              K  keycard       opens L
    // S  switches    all of them open Q   Z  lockdown      opens R after the waves from V
    // H  health station                   $  hidden research data (XP for the team)
    // E  enemy       F  FastSquare        U  DupeSquare
    private static readonly string[] Map =
    {
        "                                       ##############",
        "                                       #............#",
        "                                       #.........T..#",
        "                                       #..K.dddd....#",
        "                                       #............#",
        "                                       #............#",
        "                                       #.E........E.#",
        "                     ########################XXX#######",
        "                     #...............#................#",
        "  ################## #.E.....E.....E.#................#                  ##################",
        "  #................# #...............#...E..........S.#                  #................#",
        "  #.........#....T.# #..NN..NN..NN...#................#                  #.....GGGGGG.....#",
        "  #..S....F.#...E..# #..NN..NN..NN...#..........E.....#                  #..F..GGGGGG..F..#",
        "  #.........#......# #...............#................#                  #.....GGGGGG.....#",
        "  #.....MM.........# #....U........................F..#                  #..E..........E..#",
        "  #.....MM...F.....# #.E...O...O.U...........U........#######            #######XXXX#######",
        "  #.....MM.........# #................................#.....#            #................#",
        "  #................# #..NN..NN..NN...#................W.....#            #................#",
        "  #..E..........E..# #..NN..NN..NN...#..............O.W..$..#            #................#",
        "  #................# #...............#................W.....#            #.......?........#",
        "  #................# #.............E.#...E....E.......#.....#            #................#",
        "  #######WWW######## #...............#................#######          #########RRRR#########",
        "  #................# #.............T.#.H..............#                #....................#",
        "  #.E.....O......E.#########...##########################              #.V................V.#",
        "  #................#....................................################....................#",
        "  #..ssss...ssss...#....................................#..............#....................#",
        "  #.......E........#...E......E.......E.......E.........#.H.....E....T.#....................#",
        "  #................#.................................E..#..........F...#.....O.........O....#",
        "  #..ssss...ssss...#......##......##......##......##....#..............#.......bbbbbb.......#",
        "  #.......?...............##......##......##....r.##....#....r.........#....................#",
        "  #.............................................r.......Q....r....r....L....#...........#...#",
        "  #..ssss...ssss.......................O........r...F...Q....r..U.r....L.V..#.....Z.....#.V.#",
        "  #................#............................r.......Q....r....r....L....#...........#...#",
        "  #.E..............#............................r.......#....r.........#....................#",
        "  #..ssss...ssss...#......##......##......##......##....#..............#.......bbbbbb.......#",
        "  #.......F......E.#......##......##......##......##.E..#....E.....F...#.....O.........O....#",
        "  #................#....E............T........E.........#.......E......#....................#",
        "  #................#........H...........................#..............#..H.................#",
        "  ##################....................................################....................#",
        "                   ###############XXX####################              #.V........V.......V.#",
        "                           #................#                          #....................#",
        " ############              #..T.............#                          ######################",
        " #..........#              #..........E.....#",
        " #........B.################.......?........#",
        " #..P..P....#.....C...C....#................#",
        " #..........D.....C...C..E.....dddd.........#",
        " #..........D..?..C...C..................E..#######",
        " #..P..P....D.....C...C..E.....dddd.........#.....#",
        " #..........#.....C...C....#................X.....#",
        " #..........################.....E..........X..$..#",
        " ############              #..........E.....X.....#",
        "                           #................#.....#",
        "                           ########################",
    };
}
