using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The achievements of the player on this machine. The game tells it what happens, the list says what that is good for.
// They are only in a file here and nobody else relies on them, so changing it brings nothing but clothes.
public static class Achievements
{
    private const string FILE = "achievements";

    private static AchievementRecords records;
    private static bool isUnsaved;
    private static readonly StoryRun story = new StoryRun();
    // Since the level started
    private static bool wasHurt;
    // Since the lockdown started, by anybody
    private static bool wasShot;

    public static event Action<Achievement> Unlocked;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        records = null;
        isUnsaved = wasHurt = wasShot = false;
        Unlocked = null;
    }

    public static AchievementRecords Records
    {
        get
        {
            if (records != null) return records;
            records = SaveFiles.Load<AchievementRecords>(FILE) ?? new AchievementRecords();
            records.Repair();
            return records;
        }
    }

    public static bool IsDone(string id) => Records.IsDone(id);

    // While testing in the editor nothing counts, like the records of Endless
    private static bool Counts => EndlessDirector.Instance == null || !EndlessDirector.Instance.IsTest;

    public static void Add(string id, int times = 1)
    {
        Achievement one = AchievementList.Find(id);
        if (one == null || !Counts || Records.IsDone(one)) return;
        bool isDone = Records.Add(one, times);
        isUnsaved = true;
        if (!isDone) return;
        Save();
        Unlocked?.Invoke(one);
    }

    // Not with every kill, see AchievementPopup
    public static void Save()
    {
        if (!isUnsaved) return;
        isUnsaved = false;
        SaveFiles.Save(FILE, Records);
    }

    public static void Kill(int zombies)
    {
        Add("kills-100", zombies);
        Add("kills-1000", zombies);
        Add("kills-10000", zombies);
    }

    // ---- The player on this machine

    public static void Hurt() => wasHurt = true;

    // ---- Story

    public static void EnterLevel(string scene, bool isNewTry)
    {
        wasHurt = false;
        int level = AchievementList.NumberOf(scene);
        if (level >= 0) story.Enter(level, isNewTry);
    }

    // Every note and terminal of a level. Which levels are done stays, so they can be read in any order and on other days.
    public static void ReadEverything(string scene)
    {
        if (!Counts || !Records.Remember(AchievementList.ReadIn(scene))) return;
        isUnsaved = true;
        Add("all-notes");
    }

    public static void ShotFired() => wasShot = true;
    public static void LockdownStarted() => wasShot = false;

    // What moves by itself has to do all of it: trains in the Subway, cranes and current in the Harbor
    public static void LockdownWon(string scene)
    {
        if (wasShot) return;
        if (scene == "Subway") Add("pacifist");
        else if (scene == "Harbor") Add("heavy-lifting");
    }

    public static void CompleteLevel(string scene, LevelStats result, bool foundAll)
    {
        int level = AchievementList.NumberOf(scene);
        if (level < 0) return;
        Add(AchievementList.OfLevel(scene));
        if (!wasHurt) Add("not-a-scratch");
        if (foundAll) Add("secret-keeper");
        if (result.Seconds < AchievementList.PACE_SECONDS) Add("99-pace");
        if (result.KillsOf(LevelStats.NOBODY) >= AchievementList.TRAP_KILLS) Add("house-special");
        if (result.IsTeam) Add("better-together");
        if (story.Complete(level, result.Deaths, AchievementList.StoryLength)) Add("no-bean-left-behind");
    }

    // ---- Endless

    // Cleared: in this run, without those that were left out
    public static void ClearAreas(int cleared, bool isDaily)
    {
        if (cleared >= 5) Add("endless-5");
        if (cleared >= 20) Add("endless-20");
        if (cleared >= 5 && isDaily) Add("daily-dose");
    }

    // ---- Weapons

    // Names of the files in Assets/Weapons
    public static void Hold(string left, string right)
    {
        if ((left == "Shotblaster" && right == "SniperBlaster") || (left == "SniperBlaster" && right == "Shotblaster")) Add("shotty-snipes");
    }
}
