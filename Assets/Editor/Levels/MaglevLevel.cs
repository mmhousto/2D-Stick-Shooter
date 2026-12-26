// Story Level 7: the Maglev. Edit the map, then run ZombSquare > Build Maglev Level to rebuild the scene.
// See LabLevel for how changes made by hand get in here.
//
// Its pictures are in Assets/Sprites/Maglev. New here are doors in the side of the train that pull everything out, couplings that
// leave the cars behind them behind, and the wind on a car without a roof.
//
// One long line of cars from the back (left) to the front (right), and what each is for:
//  1. Guard's van               quiet start, crates in the way out
//  2. Baggage car               a hidden way behind the shelves, to the other Sniper Blaster
//  3. First freight car         the first side door, with a crowd to try it on
//  4. Mail car                  walled up in the middle, a barrel opens it
//  5. Passenger car             seats to jump over, sleepers in some of them, and the keycard
//  6. Dining car                keycard door out
//  7. Sleeping car              dark and full. Nobody has to win this one:
//  8. Behind the first coupling shoot it, and everything so far stays behind. Health and ammo
//  9. Flat car                  no roof. Containers against the wind, and those that charge have it in their backs
// 10. Cage car                  power switch 1, and a hidden way behind the crates, to a relic
// 11. Power car                 power switch 2 between two steam pipes, power door out
// 12. Second freight car        two side doors on two sides
// 13. Behind the second coupling the sign of what waits in level 10: a dent in the roof. Health and ammo
// 14. Control car               the lockdown, with a side door on each side
// 15. Nose                      the way out
public static class MaglevLevel
{
    public static LevelDefinition Create() => new LevelDefinition
    {
        Name = "Maglev",
        ScenePath = "Assets/Scenes/Maglev.unity",
        Landscape = "Landscape",
        Layout = new LevelLayout(Map,
            new LevelLayout.Room("Baggage Car", 21, 1, 28, 12),
            new LevelLayout.Room("First Freight Car", 53, 1, 30, 12),
            new LevelLayout.Room("Mail Car", 87, 1, 26, 12),
            new LevelLayout.Room("Passenger Car", 117, 1, 32, 12),
            new LevelLayout.Room("Dining Car", 153, 1, 28, 12),
            new LevelLayout.Room("Sleeping Car", 185, 1, 32, 12),
            new LevelLayout.Room("Flat Car", 235, 1, 40, 12),
            new LevelLayout.Room("Cage Car", 279, 1, 32, 12),
            new LevelLayout.Room("Power Car", 315, 1, 26, 12),
            new LevelLayout.Room("Second Freight Car", 345, 1, 34, 12)),

        Floors = new[]
        {
            new LevelDefinition.Floor("FloorFreight", 1, 1, 16, 12),          // Guard's van
            new LevelDefinition.Floor("FloorGangway", 18, 5, 2, 4),
            new LevelDefinition.Floor("FloorFreight", 21, 1, 28, 12, hasWalls: true),// Baggage car
            new LevelDefinition.Floor("FloorGangway", 50, 5, 2, 4),
            new LevelDefinition.Floor("FloorSteel", 53, 1, 30, 12),           // First freight car
            new LevelDefinition.Floor("FloorGangway", 84, 5, 2, 4),
            new LevelDefinition.Floor("FloorFreight", 87, 1, 26, 12, hasWalls: true),// Mail car
            new LevelDefinition.Floor("FloorGangway", 114, 5, 2, 4),
            new LevelDefinition.Floor("FloorCarpet", 117, 1, 32, 12, hasWalls: true),// Passenger car
            new LevelDefinition.Floor("FloorGangway", 150, 5, 2, 4),
            new LevelDefinition.Floor("FloorDining", 153, 1, 28, 12),         // Dining car
            new LevelDefinition.Floor("FloorGangway", 182, 5, 2, 4),
            new LevelDefinition.Floor("FloorCarpet", 185, 1, 32, 12),         // Sleeping car, dark
            new LevelDefinition.Floor("FloorGangway", 218, 5, 2, 4),
            new LevelDefinition.Floor("FloorSteel", 221, 1, 10, 12),          // Behind the first coupling
            new LevelDefinition.Floor("FloorGangway", 232, 5, 2, 4),
            new LevelDefinition.Floor("FloorOpen", 235, 1, 40, 12),           // Flat car
            new LevelDefinition.Floor("FloorGangway", 276, 5, 2, 4),
            new LevelDefinition.Floor("FloorCage", 279, 1, 32, 12, hasWalls: true),// Cage car
            new LevelDefinition.Floor("FloorGangway", 312, 5, 2, 4),
            new LevelDefinition.Floor("FloorSteel", 315, 1, 26, 12),          // Power car
            new LevelDefinition.Floor("FloorGangway", 342, 5, 2, 4),
            new LevelDefinition.Floor("FloorSteel", 345, 1, 34, 12),          // Second freight car
            new LevelDefinition.Floor("FloorGangway", 380, 5, 2, 4),
            new LevelDefinition.Floor("FloorCage", 383, 1, 20, 12),           // Behind the second coupling
            new LevelDefinition.Floor("FloorGangway", 404, 5, 2, 4),
            new LevelDefinition.Floor("FloorControl", 407, 1, 42, 12),        // Control car
            new LevelDefinition.Floor("FloorGangway", 450, 5, 2, 4),
            new LevelDefinition.Floor("FloorNose", 453, 1, 12, 12)            // Nose
        },

        // Against the direction of the train
        Winds = new[] { new LevelDefinition.Wind(235, 1, 40, 12, -2.2f, 0f) },

        DarkRooms = new[] { new LevelLayout.Cell(185, 1) },

        Swaps = new[]
        {
            new LevelDefinition.Swap("Wall", "WallRail", 235, 0, 40, 14),
            new LevelDefinition.Swap("DeskComputer", "DiningTable", 153, 1, 22, 12),
            new LevelDefinition.Swap("DeskPapers", "DiningTable", 153, 1, 22, 12)
        },

        Decorations = new[]
        {
            new LevelDefinition.Decoration("Dent", 392.5f, 5.5f),
            new LevelDefinition.Decoration("Luggage", 10.5f, 8f),
            new LevelDefinition.Decoration("Luggage", 25.5f, 5f),
            new LevelDefinition.Decoration("Luggage", 141.5f, 12f),
            new LevelDefinition.Decoration("Luggage", 206.5f, 10f),
            new LevelDefinition.Decoration("Luggage", 125.5f, 8f),
            new LevelDefinition.Decoration("Luggage", 41.5f, 12f),
            new LevelDefinition.Decoration("Luggage", 201.5f, 5f),
            new LevelDefinition.Decoration("Luggage", 213.5f, 4f),
            new LevelDefinition.Decoration("Luggage", 139.5f, 4f),
            new LevelDefinition.Decoration("Luggage", 37.5f, 2f),
            new LevelDefinition.Decoration("Luggage", 147.5f, 7f),
            new LevelDefinition.Decoration("Papers", 426f, 12f),
            new LevelDefinition.Decoration("Papers", 147f, 3f),
            new LevelDefinition.Decoration("Papers", 408f, 6f),
            new LevelDefinition.Decoration("Papers", 140f, 1f),
            new LevelDefinition.Decoration("Papers", 127f, 3f),
            new LevelDefinition.Decoration("Papers", 103f, 6f),
            new LevelDefinition.Decoration("Papers", 438f, 7f),
            new LevelDefinition.Decoration("Papers", 140f, 8f),
            new LevelDefinition.Decoration("Papers", 415f, 3f),
            new LevelDefinition.Decoration("Papers", 444f, 8f),
            new LevelDefinition.Decoration("Papers", 109f, 8f),
            new LevelDefinition.Decoration("Papers", 15f, 7f),
            new LevelDefinition.Decoration("Papers", 170f, 6f),
            new LevelDefinition.Decoration("Papers", 124f, 12f),
            new LevelDefinition.Decoration("Cables", 281f, 8f),
            new LevelDefinition.Decoration("Cables", 56f, 9f),
            new LevelDefinition.Decoration("Cables", 299f, 4f),
            new LevelDefinition.Decoration("Cables", 414f, 12f),
            new LevelDefinition.Decoration("Cables", 327f, 10f),
            new LevelDefinition.Decoration("Cables", 352f, 5f),
            new LevelDefinition.Decoration("Cables", 373f, 8f),
            new LevelDefinition.Decoration("Cables", 79f, 12f),
            new LevelDefinition.Decoration("Cables", 69f, 1f)
        },

        SecretRooms = new[] { new LevelLayout.Rect(32, 1, 8, 3), new LevelLayout.Rect(303, 1, 8, 3) },

        Intro = "The maglev. Four hundred kilometers an hour, and nobody at the front.",
        FirstObjective = "Work your way to the front of the train",
        AfterKeycard = "Use the keycard at the front of the dining car",
        AfterKeycardDoor = "Get through the sleeping car",
        AfterCoupling = "Go on to the front of the train",
        AfterPower = "The door of the power car is open. Go on to the front",
        DuringLockdown = "Hold the control car until the train has slowed down",
        AfterLockdown = "Get everyone to the nose of the train",

        HiddenWeapons = new[] { "SniperBlaster" },
        Relics = new[] { "MOVIE POSTER\nSQUARES ON A TRAIN. They bought a ticket. You did not.\nIn theaters this summer. There was no summer." },

        // In the order they stand on the map, from the top
        Logs = new[]
        {
            LevelDefinition.Log.Note("GUARD: They loaded the front half before the alarm even went off. Then they told me to look the other way.\nI am at the back of a train with no brakes back here. That is the last time I look the other way."),
            LevelDefinition.Log.Note("POSTWOMAN: We welded the mail car shut with everything we had. A barrel of solvent is still standing next to it, so nobody light anything."),
            LevelDefinition.Log.Note("CONDUCTOR: The keycard for the dining car stays with me. If I turn, it is still in my compartment.\nPlease also take the tickets."),
            LevelDefinition.Log.Screen("COUPLING 1: Load on the rear part exceeds limit. Passengers registered: 0. Weight registered: 9 tons.\nCOUPLING 1: Uncoupling is possible from this side."),
            LevelDefinition.Log.Screen("HULL SENSOR, 02:51: Impact on the roof, from above. Estimated weight: the same as a tugboat.\nHULL SENSOR, 02:58: It got off. At four hundred kilometers an hour."),
            LevelDefinition.Log.Note("COOK: Something walked over the roof tonight, from the back to the front. The glasses fell off the shelf with every step."),
            LevelDefinition.Log.Screen("DRIVER: Destination, Government Laboratory. The track ends eleven kilometers before it. Nobody told the train.\nDRIVER: The brakes need time, and they are loud."),
            LevelDefinition.Log.Screen("FREIGHT LIST, GOVERNMENT LABORATORY: 8 cages, occupied. Status on departure: alive. Status wanted on arrival: the same.\nOrdered two weeks before the first patient.")
        },

        // The same order
        Hints = new[]
        {
            "The brakes are at the front. Shoot the crates to get out of here.",
            "The door to the sleeping car needs a keycard. The conductor had a compartment in the passenger car.",
            "The wall behind these crates is loose. Somebody hung a poster on the other side.",
            "The line ends here. Get everyone to the front.",
            "Somebody walled this up from the other side. A barrel still helps.",
            "The car behind is full, and the door ahead is locked. Shoot the coupling next to the way in, and it stays behind.",
            "No roof. The wind pushes you back, so rest behind the containers.",
            "The door ahead has no power. One switch is in here, the other one in the car with the cages.",
            "Something sat on this roof. It bent the steel like paper.",
            "There is a draft from behind those shelves.",
            "The lever opens the side door, and everything that is not holding on goes out. Stay away from the opening.",
            "Two side doors, one lever at each end. Do not be in the middle when somebody else pulls one."
        },

        LockdownWaves = new[] { 38, 46, 54 }
    };

    private static readonly string[] Map =
    {
        "##################  ##############################  ###############999999###########  ############################  ##################################  ##############################  ##################################  ############  ##########################################  ##################################  ############################  #########999999#####################  ######################  ###########999999###########################  ##############",
        "#ss...dT.....l...#  #l........E#$......l#.......l#  #l.......44...................l#  #l..........dT..#l........H#  #l...b...b...b.E.b...b....#dT..K.#  #l...d....d....d....d....r.Ud#  #...b....b....b.u..b.E.Eb..U.b...#  #l...dT...l#  #l....44....F.....l..44...A.......4444..H#  #l...NN...NN...NN...NN.E#l..*....#  #J....MM...p...@MM.....l..A#  #l..F.......E..F.4455........A....l#  #l.............dT...l#  #l...l..YY........l..V..A..............A...#  #l...........#",
        "#................#  #....E.....#...!....#E.......#  #........44....E...............#  #...............#......E.F.#  #....b...b...b...b...b....#......#  #....d....d....d@...d....r..T#  #...bE...z....b....b....z....b.E.#  #..........#  #.....44.............44..E........4444...#  #....NN...NN...NN...NN..#.......A#  #J....MM...x....MM.........#  #................4455...E......E8.E#  #....................#  #.......YY...........................8...V.#  #............#",
        "#................#  #....ssss..#........#..ssss..#  #........44............CCC...E.#  #...ssss......E.#E..ssss...#  #....bF..z.@.b...z...b....#......#  #...E.E...............E..r...#  #................................#  #..........#  #.....44...C..F......44..................#  #........E..............#$.......#  #J....MM........MM.E.......#  #....C...........44................#  #....................#  #.V.V......................rrr.............#  #............#",
        "#................####......E...###hhhh###........####........44..E..........E.E....####..............O#..........####....b...b...b...b...b....#====######.......E................r...####...E.E.....................F....###6..........####.....44.E.C....x....44..@......C.E.U....####....F..............&...###hhhh######.....E..........F.........####....C...........44.F...CCC....E...###6....................####A.................CCC....................H####.......GGG..#",
        "#..P.P...........X................ssss......................................................F.........W.........U........................F......E...................E................L.....................E......E....................7.......x........44.........r..44..C.....................@................CCCC.1...........E................E.Q........E..E.......E......E....E.............................7................YY...........................R..........GGG..#",
        "#........?.......X...................................................E................................W..E..E.........................E.......................................E?.....L.........E.E..E..................................7................44.........rE.44................................@...?.............................F.E........Q.............&..............E................................7................YY......Z........dT..........R......?...GGG..#",
        "#................X........E......E.......E......................................................?.....W........................E..................U.....................@............L.........................E......F........?.......7....?........E..44.........r..44........2.............x..................................E.?.E...............Q...........E....................&............?...............7.............................................R..........GGG..#",
        "#..P.P...........X..............?.......................?.....E.......................................W....................E........E........E..............E.....x..................L..............E.....E............................7......E.........44E.C.........44..........................&..E.....E....................................x....Q......?......@........U......................................7..............................YY.............R..........GGG..#",
        "#................####....E..F....F...............####............F..........4444...####......E........#..........####....b...b...b...b...b.........U.####................E...........####.......E............F......E....####..........####.....44..1.......C...............44...F.####.......E........E.....@......E.F####.............&..E.........####.............E44..........U...x...####....................####H....................CCC...YY............A####.......GGG..#",
        "#................#  #....ssss....CCC......ssss...#  #.....E....CCC....E...E.4444...#  #...ssss.......E#..EssssU..#  #....b...b...b...b...b...........#  #...................F........#  #...E......F..E..................#  #..........#  #.....44.....F....C...............44.....#  #..................E.....E.......#  #.....MM........MM..2......#  #.....E........44..................#  #....................#  #.....8.......rrr......................V.V.#  #............#",
        "#............C...#  #...............E.......E....#  #....8........55..............E#  #....E..........#..........#  #....b...b...b..Eb...b.........A.#  #....d....d....d55..d...F....#  #...z...Eb....z....b....b....z...#  #..........#  #.....44.E...........4444.E......F44.....#  #....NN...NN..ENN...NN55.........#  #.....MM........MM........E#  #..8...........44@..F......3..C....#  #....................#  #.V...............................YY.......#  #............#",
        "#l...........C.A.#  #.................l.........A#  #l............55.....E........l#  #.............El#.AF......l#  #l...b..Ez..xb...b...b..........l#  #l...d..E.d....d55..d....H..l#  #...b....bU...b...@b....b....bE.A#  #.H...A...l#  #l..1.44....O...l....4444....E.O..44....A#  #l...NN...NN.S.NN...NN55l...l..dT#  #l....MM.E.E.S..MM...p....l#  #l...E....1....44.......x.....C...l#  #..H.A.....l....A.H..#  #...A..............A..V..l........YY..l...l#  #l...........#",
        "##################  ##############################  ################################  ############################  ##################################  ##############################  ##################################  ############  ##########################################  ##################################  ############################  #####################999999#########  ######################  ###########################999999###########  ##############"
    };
}
