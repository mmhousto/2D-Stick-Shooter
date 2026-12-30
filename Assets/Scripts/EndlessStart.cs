using System;
using UnityEngine;

// How the next run of Endless begins, chosen in the menu by the host or a solo player. Starting again after a game over does the same.
// Also keeps the records and the saved run of this machine.
public static class EndlessStart
{
    private const string RECORDS = "endless-records", RUN = "endless-run";

    public static bool IsDaily { get; private set; }
    // How many areas are left out
    public static int LeftOut { get; private set; }
    private static bool goesOn;
    private static EndlessRecords records;

    // For levels opened without going through the menu
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        Choose(0);
        records = null;
    }

    public static EndlessRecords Records
    {
        get
        {
            if (records != null) return records;
            records = SaveFiles.Load<EndlessRecords>(RECORDS) ?? new EndlessRecords();
            records.Repair();
            return records;
        }
    }

    public static void SaveRecords() => SaveFiles.Save(RECORDS, Records);

    public static void Choose(int leftOut)
    {
        IsDaily = goesOn = false;
        LeftOut = leftOut;
    }

    public static void ChooseDaily()
    {
        Choose(0);
        IsDaily = true;
    }

    public static void ChooseSaved()
    {
        Choose(0);
        goesOn = true;
    }

    // Null without one
    public static EndlessSave SavedRun()
    {
        EndlessSave run = SaveFiles.Load<EndlessSave>(RUN);
        return run != null && run.Repair() ? run : null;
    }

    // Only once. Starting again after that begins a new run of the same kind, not this one.
    public static EndlessSave TakeSavedRun()
    {
        if (!goesOn) return null;
        EndlessSave run = SavedRun();
        Choose(run != null && run.day == 0 ? run.start : 0);
        IsDaily = run != null && run.day > 0;
        return run;
    }

    public static bool Save(EndlessSave run) => SaveFiles.Save(RUN, run);
    public static void DeleteSavedRun() => SaveFiles.Delete(RUN);

    public static int Today => DailyRun.DayOf(DateTime.UtcNow);
}
