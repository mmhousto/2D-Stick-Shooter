using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Stop and go on: a run of somebody who plays alone can be left in a safe room and played on another time.
// The rooms are not saved, they come out of the number of the run again.
public partial class EndlessDirector
{
    // The run this one goes on with, until the player walks into the next area
    private EndlessSave saved;
    // Behind this safe room is nothing, its way back stays shut
    private int firstRoom;
    private readonly HashSet<int> openedChests = new HashSet<int>();

    // For the weapons of the player. Null for a run that starts now.
    public EndlessSave GoesOnFrom => saved;

    // Before anybody needs a place to stand, and after the level has put back what players had
    private void GoOn()
    {
        saved = IsCoop ? null : EndlessStart.TakeSavedRun();
        if (saved == null) return;
        RunProgress.Load(saved);
        firstRoom = saved.area;
        openedChests.UnionWith(saved.openedChests);
        soloStatus = new Status
        {
            Phase = Phase.Cleared, Kind = -1, NewEnemy = -1, Twist = -1,
            Seed = saved.seed, Area = saved.area, Start = saved.start, Day = saved.day, IsTest = saved.isTest ? 1 : 0,
            Scrap = saved.scrap, Relics = saved.relics,
            Challenge = (Challenge)saved.challenge, ChallengeState = (ChallengeState)saved.challengeState,
            Choices = saved.choices, Ways = unchecked((ulong)saved.ways),
            FirstTwist = InList(saved.firstTwist), SecondTwist = InList(saved.secondTwist),
            FirstLook = Mathf.Min(saved.firstLook, AreaPlanner.LooksOf(shapes).Count - 1)
        };
        // Or everything in it would be told as if it were new
        shown = soloStatus;

        own.Load(saved);
        ownPurse.Load(saved);
        boughtIn = saved.boughtIn;
        if (saved.offerDice != 0)
        {
            offerDice = Dice.GoOn(saved.offerDice);
            offers.AddRange(saved.offers.Where(kind => EndlessUpgrades.LimitOf((UpgradeKind)kind) > 0).Distinct().Take(OFFERS).Select(kind => (UpgradeKind)kind));
        }
    }

    // The list of twists can be shorter by now
    private int InList(int twist) => twist < rules.waves.twists.Length ? Mathf.Max(-1, twist) : -1;

    // Once the player is there
    private void RestoreBooks()
    {
        run.Load(saved);
        upgrades[0] = new EndlessUpgrades();
        upgrades[0].Load(saved);
        PurseOf(0).Load(saved);
        ArsenalOf(0).Load(saved);
        Health.Local.Restore(saved.health);
        Health.Local.GetComponent<PlayerArmor>().Add(saved.armor);
        NetworkGameManager.Instance.LoadStats(saved);
    }

    // A chest that was opened before must not have something again
    private void ShutOpened(EndlessRoom room, int area)
    {
        if (saved == null || area != saved.area) return;
        foreach (EndlessChest chest in room.GetComponentsInChildren<EndlessChest>(true))
            if (saved.openedChests.Contains(chest.number)) chest.ShowOpened();
    }

    // Alone, in the safe room of an area that was cleared, before going on to the next one
    public bool CanSave
    {
        get
        {
            if (IsCoop || !enabled || run == null || IsBuying) return false;
            Status now = Current;
            if (now.Phase != Phase.Cleared || now.Area <= now.Start || Health.Local == null || Health.Local.IsDead) return false;
            EndlessRoom safe = RoomOf(now.Area, PlanOf(now.Area).Safe);
            return safe != null && safe.Area.Contains((Vector2)Health.Local.transform.position);
        }
    }

    // False when it did not work
    public bool SaveRun()
    {
        if (!CanSave) return false;
        // What still lies around
        Status now = Current;
        CollectScrap(ref now);
        Tell(now);

        EndlessSave save = new EndlessSave
        {
            seed = now.Seed, area = now.Area, start = now.Start, day = now.Day, isTest = now.IsTest != 0, firstLook = now.FirstLook,
            scrap = now.Scrap, relics = now.Relics, challenge = (int)now.Challenge, challengeState = (int)now.ChallengeState,
            choices = now.Choices, ways = unchecked((long)now.Ways), firstTwist = now.FirstTwist, secondTwist = now.SecondTwist,
            openedChests = openedChests.ToArray(),
            offers = offers.Select(kind => (int)kind).ToArray(), offerDice = offerDice?.State ?? 0,
            health = Health.Local.CurrentHealth, armor = Health.Local.GetComponent<PlayerArmor>().Amount
        };
        run.Save(save);
        own.Save(save);
        ownPurse.Save(save);
        ArsenalOf(0).Save(save);
        if (PlayerWeapons.Local != null) PlayerWeapons.Local.Save(save);
        RunProgress.Save(save, Health.Local.CurrentMaxHealth);
        NetworkGameManager.Instance.SaveStats(save);
        score.Save(save);
        return EndlessStart.Save(save);
    }

    // The window was closed in a safe room
    private void OnApplicationQuit()
    {
        if (CanSave) SaveRun();
    }
}
