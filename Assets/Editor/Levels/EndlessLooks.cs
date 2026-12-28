using System.Linq;

// All rooms of Endless. A run starts in the first look, after that the team chooses, see AreaPlanner. New ones go at the end, so a run
// with the same number stays the same for as long as it can.
public static class EndlessLooks
{
    public static EndlessRoomMap[] Create() => In(LabRooms.Look, LabRooms.Create())
        .Concat(In(QuarantineRooms.Look, QuarantineRooms.Create()))
        .Concat(In(StreetsRooms.Look, StreetsRooms.Create()))
        .Concat(In(SubwayRooms.Look, SubwayRooms.Create()))
        .Concat(In(CureFacilityRooms.Look, CureFacilityRooms.Create()))
        .Concat(In(HarborRooms.Look, HarborRooms.Create()))
        .Concat(In(ExclusionZoneRooms.Look, ExclusionZoneRooms.Create()))
        .Concat(In(BlockadeRooms.Look, BlockadeRooms.Create()))
        .Concat(In(GovernmentLabRooms.Look, GovernmentLabRooms.Create())).ToArray();

    private static EndlessRoomMap[] In(string look, EndlessRoomMap[] maps)
    {
        foreach (EndlessRoomMap map in maps) map.Look = look;
        return maps;
    }
}
