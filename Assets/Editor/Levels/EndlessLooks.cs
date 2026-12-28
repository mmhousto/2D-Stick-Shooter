using System.Linq;

// All rooms of Endless. Each sector has the next look, after the last one it starts again. New ones go at the end, so a run
// with the same number stays the same for as long as it can.
public static class EndlessLooks
{
    public static EndlessRoomMap[] Create() => In(LabRooms.Look, LabRooms.Create())
        .Concat(In(QuarantineRooms.Look, QuarantineRooms.Create()))
        .Concat(In(StreetsRooms.Look, StreetsRooms.Create())).ToArray();

    private static EndlessRoomMap[] In(string look, EndlessRoomMap[] maps)
    {
        foreach (EndlessRoomMap map in maps) map.Look = look;
        return maps;
    }
}
