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

    // The weapons of the player controlled on this machine
    public static PlayerWeapons Local { get; private set; }

    [Tooltip("Every weapon in the game. Both hands start with the first.")]
    public Weapon[] catalog = new Weapon[0];
    [Tooltip("A white ring, colored and cut into parts for the wheel")]
    public Sprite wheelRing;

    // What everybody else sees this player hold
    private readonly NetworkVariable<byte> left = new NetworkVariable<byte>(0,
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    private readonly NetworkVariable<byte> right = new NetworkVariable<byte>(0,
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    private readonly WeaponLoadout loadout = new WeaponLoadout();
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
    }

    private void Start()
    {
        if (IsLocal) Local = this;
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
        return index >= 0 && loadout.HandFor(index) != null;
    }

    public void Take(Weapon weapon)
    {
        if (!CanTake(weapon)) return;

        Hand hand = loadout.Take(Array.IndexOf(catalog, weapon)).Value;
        // An open wheel does not have the new weapon on it
        LetGo();
        ShowHeld(hand);
        ObjectiveDisplay.ShowMessage($"{weapon.displayName} in your {HandName(hand)} hand.\nTap {ButtonName(hand)} to switch, hold it for the weapon wheel.", 6f);
    }

    private void Update()
    {
        if (!IsLocal) return;
        if (PauseManager.isPaused || GameTime.IsFrozen)
        {
            LetGo();
            return;
        }

        CheckButton(Hand.Left, input.isLeftWeapon);
        CheckButton(Hand.Right, input.isRightWeapon);
        if (wheel != null) PointWheel();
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
            changed = loadout.Equip(hand, loadout.Owned(hand)[wheel.Selected]);
            CloseWheel();
        }
        else if (wasTap)
        {
            changed = loadout.EquipNext(hand);
        }
        if (changed) ShowHeld(hand);
    }

    private void OpenWheel(Hand hand)
    {
        Canvas canvas = ObjectiveDisplay.FindHud();
        if (canvas == null) return;

        List<int> owned = loadout.Owned(hand).ToList();
        wheelHand = hand;
        wheel = WeaponWheel.Open(canvas, wheelRing, $"{HandName(hand)} hand", owned.Select(Find).ToList(), owned.IndexOf(loadout.Equipped(hand)));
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
    }

    private static string HandName(Hand hand) => hand == Hand.Left ? "left" : "right";

    private string ButtonName(Hand hand)
    {
        if (shooting.UsingMouse) return hand == Hand.Left ? "Q" : "E";
        return hand == Hand.Left ? "left on the d-pad" : "right on the d-pad";
    }
}
