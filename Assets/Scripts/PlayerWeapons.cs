using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

// Which weapons a player carries and holds. Tapping the button of a hand switches to its next weapon, holding it opens a wheel.
public class PlayerWeapons : NetworkBehaviour
{
    private const float HOLD_SECONDS = 0.25f;
    private const float STICK_DEADZONE = 0.5f;
    private const float MOUSE_DEADZONE = 15f;
    // From overheated to cold in two seconds, before upgrades
    private const float COOLING_PER_SECOND = 0.5f;

    // The weapons of the player controlled on this machine
    public static PlayerWeapons Local { get; private set; }

    [Tooltip("Every weapon in the game. Both hands start with the first.")]
    public Weapon[] catalog = new Weapon[0];
    [Tooltip("A white ring, colored and cut into parts for the wheel")]
    public Sprite wheelRing;
    [Tooltip("Shown instead of a number for weapons that never run out")]
    public Sprite unlimitedAmmo;

    // What everybody else sees this player hold
    private readonly NetworkVariable<byte> left = new NetworkVariable<byte>(0,
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    private readonly NetworkVariable<byte> right = new NetworkVariable<byte>(0,
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    private WeaponLoadout loadout;
    // One for each hand, in the order of Hand. It keeps cooling down while the hand holds something else.
    private readonly WeaponHeat[] heat = { new WeaponHeat(), new WeaponHeat() };
    private static bool explainedHeat;
    // Part of all the heat it can take, for each kill
    private const float HEAT_LOST_BY_KILL = 0.25f;
    // One shot can kill several, but there is only one to give back
    private int shotsToGiveBack;
    private AmmoGauge gauge;
    private readonly float[] heldFor = new float[2];
    private GetPlayerInput input;
    private PlayerShoot shooting;
    private WeaponWheel wheel;
    private Hand wheelHand;
    private Vector2? cursorAtOpening;

    public bool IsWheelOpen => wheel != null;
    private bool IsLocal => MainManager.players == MainManager.Players.Solo || IsLocalPlayer;

    private void Awake()
    {
        input = GetComponent<GetPlayerInput>();
        shooting = GetComponent<PlayerShoot>();
        loadout = CreateLoadout(WeaponTier.Uncommon);
    }

    private WeaponLoadout CreateLoadout(WeaponTier first)
    {
        return new WeaponLoadout(catalog.Select(w => new AmmoLimits(w.foundAmmo, w.maxAmmo, w.boxAmmo)).ToList(), first);
    }

    private void Start()
    {
        if (IsLocal)
        {
            Local = this;
            // Not in Awake, only now it is certain which mode this is
            if (RunProgress.IsEndless) loadout = CreateLoadout(EndlessArsenal.FirstTier);
            EndlessSave before = EndlessDirector.Instance != null ? EndlessDirector.Instance.GoesOnFrom : null;
            if (before != null) loadout.Load(before);
            loadout = RunProgress.Loadout(loadout);
        }
        ShowHeld(Hand.Left);
        ShowHeld(Hand.Right);
    }

    public override void OnNetworkSpawn()
    {
        left.OnValueChanged += OnLeftChanged;
        right.OnValueChanged += OnRightChanged;
    }

    public override void OnNetworkDespawn()
    {
        left.OnValueChanged -= OnLeftChanged;
        right.OnValueChanged -= OnRightChanged;
    }

    private void OnDisable()
    {
        LetGo();
        if (gauge != null) Destroy(gauge.gameObject);
    }

    public override void OnDestroy()
    {
        if (Local == this) Local = null;
        base.OnDestroy();
    }

    // Null for a number that does not exist, it can come from another machine
    public Weapon Find(int index) => index >= 0 && index < catalog.Length ? catalog[index] : null;

    public int Held(Hand hand)
    {
        if (IsLocal) return loadout.Equipped(hand);
        return hand == Hand.Left ? left.Value : right.Value;
    }

    public bool CanTake(Weapon weapon)
    {
        int index = Array.IndexOf(catalog, weapon);
        return index >= 0 && loadout.CanTake(index);
    }

    public void Take(Weapon weapon)
    {
        if (!CanTake(weapon)) return;

        Hand hand = loadout.Take(Array.IndexOf(catalog, weapon)).Value;
        // An open wheel does not have the new weapon on it
        LetGo();
        ShowHeld(hand);
        CheckAchievements();
        string tip = loadout.CanTake(Array.IndexOf(catalog, weapon))
            ? $"For the {HandName(Other(hand))} hand, first switch this one with {ButtonName(hand)}."
            : $"Now you have one for each hand. Tap {ButtonName(hand)} to switch, hold it for the weapon wheel.";
        ObjectiveDisplay.ShowMessage($"{weapon.displayName} in your {HandName(hand)} hand.\n{tip}", 6f);
    }

    // ---- Tiers, in Endless

    public bool CanUse(Weapon weapon, WeaponTier tier) => Has(weapon, out int index) && loadout.CanUse(index, tier);
    public bool CanMerge(Weapon weapon) => Has(weapon, out int index) && loadout.CanMerge(index);
    public WeaponTier BestOf(Weapon weapon) => loadout.BestOf(Array.IndexOf(catalog, weapon));
    public WeaponTier TierOf(Hand hand) => loadout.TierFor(hand, loadout.Equipped(hand));
    public WeaponTier BlasterTier => loadout.BestOf(0);
    public bool CanImproveBlaster => loadout.CanImproveFirst;
    public void ImproveBlaster()
    {
        loadout.ImproveFirst();
        CheckAchievements();
    }


    private bool Has(Weapon weapon, out int index)
    {
        index = Array.IndexOf(catalog, weapon);
        return index >= 0;
    }

    // Null when it is in no hand: one of three was left over, or there is no such weapon
    public Hand? Take(Weapon weapon, WeaponTier tier, out WeaponTier? leftOver)
    {
        leftOver = null;
        if (!Has(weapon, out int index)) return null;
        Hand? hand = loadout.Take(index, tier, out leftOver);
        LetGo();
        if (hand != null) ShowHeld(hand.Value);
        CheckAchievements();
        return hand;
    }

    public void Merge(Weapon weapon)
    {
        if (!Has(weapon, out int index) || !loadout.Merge(index)) return;
        LetGo();
        ShowHeld(Hand.Left);
        CheckAchievements();
    }

    // Only for the player on this machine
    private void CheckAchievements()
    {
        if (loadout.Owned.Count >= catalog.Length) Achievements.Add("full-arsenal");
        if (loadout.Owned.Any(weapon => loadout.BestOf(weapon) == WeaponTier.Legendary)) Achievements.Add("legendary");
    }

    public void CountShot(WeaponSpecial special)
    {
        if (special == WeaponSpecial.GivesShotsBack) shotsToGiveBack = Mathf.Min(shotsToGiveBack + 1, 2);
    }

    // The server says that a legendary weapon of this player killed something
    public void RewardKill(WeaponSpecial special)
    {
        int weapon = Array.FindIndex(catalog, one => one.special == special);
        if (weapon < 0) return;
        if (special == WeaponSpecial.CoolsWithKills)
        {
            foreach (Hand hand in new[] { Hand.Left, Hand.Right })
                if (loadout.Equipped(hand) == weapon) heat[(int)hand].Lose(HEAT_LOST_BY_KILL);
        }
        else if (special == WeaponSpecial.GivesShotsBack && shotsToGiveBack > 0)
        {
            shotsToGiveBack--;
            loadout.GiveBack(weapon, 1);
        }
    }

    public void Save(EndlessSave into) => loadout.Save(into);

    public bool NeedsAmmo => loadout.NeedsAmmo();
    public void TakeAmmoBox() => loadout.TakeAmmoBox();
    public bool UsesAmmo => loadout.UsesAmmo();
    public void ImproveAmmoReserve() => loadout.ImproveReserve();

    // Only on the machine that controls the player, ammo is not synced
    public bool HasAmmo(Hand hand) => loadout.HasAmmo(loadout.Equipped(hand));
    public bool SpendAmmo(Hand hand) => loadout.Spend(loadout.Equipped(hand));

    // Only on the machine that controls the player as well
    public bool IsOverheated(Hand hand) => Holding(hand).heatPerShot > 0f && heat[(int)hand].IsOverheated;

    private Weapon Holding(Hand hand) => catalog[loadout.Equipped(hand)];

    public void HeatUp(Hand hand)
    {
        Weapon weapon = Holding(hand);
        if (!heat[(int)hand].Add(weapon.heatPerShot * RunProgress.HeatPerShot)) return;
        Sounds.PlayHere("overheat", 0.6f);
        if (IsOverheated(Hand.Left) && IsOverheated(Hand.Right)) Achievements.Add("too-hot");
        if (explainedHeat) return;
        explainedHeat = true;
        ObjectiveDisplay.ShowMessage($"Your {weapon.displayName} overheated and has to cool down.\nTake short breaks, or fire with the other hand.", 5f);
    }

    // Back to the weapon that never runs out
    public void PutAwayEmpty(Hand hand)
    {
        if (loadout.Equip(hand, 0)) ShowHeld(hand);
    }

    private void Update()
    {
        if (!IsLocal) return;
        for (int hand = 0; hand < heat.Length; hand++)
        {
            bool isReady = heat[hand].Cool(Time.deltaTime, COOLING_PER_SECOND * RunProgress.Cooling);
            // Not for one that was put away meanwhile
            if (isReady && Holding((Hand)hand).heatPerShot > 0f) Sounds.PlayHere("cooled", 0.6f);
        }
        ShowAmmo();
        if (PauseManager.isPaused || Leaderboard.IsOpen || GameTime.IsFrozen)
        {
            LetGo();
            return;
        }

        CheckButton(Hand.Left, input.isLeftWeapon);
        CheckButton(Hand.Right, input.isRightWeapon);
        if (wheel != null) PointWheel();
    }

    private void ShowAmmo()
    {
        if (gauge == null)
        {
            Canvas canvas = ObjectiveDisplay.FindHud();
            if (canvas == null) return;
            gauge = AmmoGauge.Create(canvas, unlimitedAmmo);
        }

        ShowAmmo(Hand.Left);
        ShowAmmo(Hand.Right);
    }

    private void ShowAmmo(Hand hand)
    {
        int weapon = loadout.Equipped(hand);
        WeaponHeat warmth = heat[(int)hand];
        bool getsHot = catalog[weapon].heatPerShot > 0f;
        if (getsHot) gauge.ShowHeat(hand, catalog[weapon], warmth.Heat, warmth.IsOverheated);
        else gauge.Show(hand, catalog[weapon], loadout.Ammo(weapon), loadout.MaxAmmo(weapon));
        // In the story all are the same
        gauge.ShowStars(hand, RunProgress.IsEndless ? WeaponTiers.StarsOf(TierOf(hand)) : 0);
        shooting.Glow(hand, getsHot ? warmth.Heat : 0f);
    }

    private void CheckButton(Hand hand, bool isPressed)
    {
        ref float held = ref heldFor[(int)hand];
        if (isPressed)
        {
            // Real time, so slow motion does not make it feel slower
            held += Time.unscaledDeltaTime;
            if (held >= HOLD_SECONDS && wheel == null) OpenWheel(hand);
            return;
        }

        if (held <= 0f) return;
        bool wasTap = held < HOLD_SECONDS;
        held = 0f;

        bool changed = false;
        if (wheel != null && wheelHand == hand)
        {
            changed = loadout.Equip(hand, loadout.Owned[wheel.Selected]);
            CloseWheel();
        }
        // Not while the wheel of the other hand shows what this one holds
        else if (wasTap && wheel == null)
        {
            changed = loadout.EquipNext(hand);
            if (!changed && loadout.Owned.Count > 1) ExplainNoSwitch(hand);
        }
        if (changed) ShowHeld(hand);
    }

    // The other weapons are empty or in the other hand
    private void ExplainNoSwitch(Hand hand)
    {
        int blocked = loadout.Equipped(Other(hand));
        ObjectiveDisplay.ShowMessage(loadout.IsFree(hand, blocked)
            ? "Your other weapons are out of ammo."
            : $"The {catalog[blocked].displayName} is in your {HandName(Other(hand))} hand. Switch that hand first.", 3f);
    }

    private WeaponWheel.Entry EntryFor(Hand hand, int weapon)
    {
        bool isBlocked = !loadout.IsFree(hand, weapon);
        string tier = RunProgress.IsEndless ? $"{loadout.TierFor(hand, weapon)}\n" : "";
        return new WeaponWheel.Entry
        {
            weapon = catalog[weapon],
            isBlocked = isBlocked,
            detail = tier + (isBlocked ? $"in your {HandName(Other(hand))} hand"
                : loadout.IsUnlimited(weapon) ? "unlimited" : $"{loadout.Ammo(weapon)} / {loadout.MaxAmmo(weapon)}")
        };
    }

    private void OpenWheel(Hand hand)
    {
        Canvas canvas = ObjectiveDisplay.FindHud();
        if (canvas == null) return;

        List<int> owned = loadout.Owned.ToList();
        wheelHand = hand;
        wheel = WeaponWheel.Open(canvas, wheelRing, $"{HandName(hand)} hand", owned.Select(w => EntryFor(hand, w)).ToList(), owned.IndexOf(loadout.Equipped(hand)));
        // Around the cursor, which is the shortest way to every weapon. With a gamepad on the side of the hand.
        cursorAtOpening = shooting.UsingMouse ? Mouse.current.position.ReadValue() : (Vector2?)null;
        if (cursorAtOpening != null) wheel.MoveTo(cursorAtOpening.Value);
        else wheel.MoveTo(new Vector2(Screen.width * (hand == Hand.Left ? 0.3f : 0.7f), Screen.height * 0.5f));
    }

    private void PointWheel()
    {
        if (shooting.UsingMouse)
        {
            // Near the edge of the screen the wheel is not exactly around the cursor, so it only counts once it moves
            Vector2 cursor = Mouse.current.position.ReadValue();
            if (cursorAtOpening != null && (cursor - cursorAtOpening.Value).magnitude < MOUSE_DEADZONE) return;
            cursorAtOpening = null;
            wheel.PointAt(cursor);
        }
        else if (input.look.magnitude >= STICK_DEADZONE) wheel.Point(input.look);
    }

    private void CloseWheel()
    {
        if (wheel != null) Destroy(wheel.gameObject);
        wheel = null;
    }

    // Without choosing anything
    private void LetGo()
    {
        CloseWheel();
        heldFor[0] = heldFor[1] = 0f;
    }

    private void OnLeftChanged(byte previous, byte current)
    {
        if (!IsLocal) ShowHeld(Hand.Left);
    }

    private void OnRightChanged(byte previous, byte current)
    {
        if (!IsLocal) ShowHeld(Hand.Right);
    }

    private void ShowHeld(Hand hand)
    {
        int index = Held(hand);
        if (IsLocal && IsSpawned) (hand == Hand.Left ? left : right).Value = (byte)index;

        Weapon weapon = Find(index);
        if (weapon != null) shooting.Hold(hand, weapon);
        if (IsLocal) Achievements.Hold(Holding(Hand.Left).name, Holding(Hand.Right).name);
    }

    private static Hand Other(Hand hand) => hand == Hand.Left ? Hand.Right : Hand.Left;
    private static string HandName(Hand hand) => hand == Hand.Left ? "left" : "right";

    private static string ButtonName(Hand hand)
    {
        return Controls.SignOf(hand == Hand.Left ? "LeftWeapon" : "RightWeapon");
    }
}
