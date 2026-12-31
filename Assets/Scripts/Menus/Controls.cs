using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;

// The keys and buttons, and changing them. Only the changes are kept on this machine.
public static class Controls
{
    public const string KEYBOARD = "Keyboard&Mouse";
    public const string GAMEPAD = "Gamepad";
    private const string PREFS_KEY = "Controls";
    private const float SECONDS_TO_PRESS = 6f;

    public class Row
    {
        public readonly string label, action, part;

        // The part is for actions made of several keys, like walking
        public Row(string label, string action, string part = null)
        {
            this.label = label;
            this.action = action;
            this.part = part;
        }
    }

    public static readonly Row[] ROWS =
    {
        new Row("Move up", "Move", "up"),
        new Row("Move down", "Move", "down"),
        new Row("Move left", "Move", "left"),
        new Row("Move right", "Move", "right"),
        new Row("Fire left hand", "LeftFire"),
        new Row("Fire right hand", "Fire"),
        new Row("Jump", "Jump"),
        new Row("Stand still to aim", "Stop"),
        new Row("Slow motion", "AutoMove"),
        new Row("Interact", "Interact"),
        new Row("Left weapon / wheel", "LeftWeapon"),
        new Row("Right weapon / wheel", "RightWeapon"),
        new Row("Push to talk", "Talk"),
        new Row("Leaderboard", "Leaderboard"),
        new Row("Pause", "Pause")
    };

    private static InputActionAsset actions;
    private static PlayerInput player;
    private static InputActionRebindingExtensions.RebindingOperation listening;

    public static event Action Changed;

    public static bool IsListening => listening != null;
    public static bool UsingGamepad => player != null && player.currentControlScheme == GAMEPAD;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        actions = null;
        player = null;
        listening = null;
        Changed = null;
    }

    // The player on this machine. Unity can give it a copy of the actions, so its own ones are the ones to change.
    public static void Use(PlayerInput localPlayer)
    {
        player = localPlayer;
        actions = localPlayer.actions;
        Load();
    }

    // In the main menu there is no player yet
    public static void Use(InputActionAsset menuActions)
    {
        if (player != null || menuActions == null) return;
        actions = menuActions;
        Load();
    }

    private static void Load()
    {
        string saved = PlayerPrefs.GetString(PREFS_KEY, "");
        try
        {
            actions.RemoveAllBindingOverrides();
            if (saved != "") actions.LoadBindingOverridesFromJson(saved);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"The saved controls cannot be read, using the standard ones: {e.Message}");
            actions.RemoveAllBindingOverrides();
            PlayerPrefs.DeleteKey(PREFS_KEY);
        }
        Changed?.Invoke();
    }

    public static void Reset()
    {
        if (actions == null) return;
        actions.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(PREFS_KEY);
        Changed?.Invoke();
    }

    // A controller walks with its stick, that is not a button to choose
    public static bool CanChange(Row row, string device) => TryFind(row, device, out _, out _);

    public static string NameOf(Row row, string device)
    {
        if (!TryFind(row, device, out InputAction action, out int index)) return "Left stick";
        string name = action.GetBindingDisplayString(index, InputBinding.DisplayStringOptions.DontIncludeInteractions);
        return string.IsNullOrEmpty(name) ? "-" : name;
    }

    // A picture of the key or button for a text, its name when there is none
    public static string SignOf(Row row, string device)
    {
        if (!TryFind(row, device, out InputAction action, out int index)) return Glyphs.Sign("<Gamepad>/leftStick", "Left stick");
        return Glyphs.Sign(action.bindings[index].effectivePath, NameOf(row, device));
    }

    // On what the player is using right now
    public static string SignOf(string action)
    {
        Row row = Array.Find(ROWS, r => r.action == action);
        return row == null || actions == null ? action : SignOf(row, UsingGamepad ? GAMEPAD : KEYBOARD);
    }

    // As the Input System writes it. Null when there is none.
    public static string PathOf(string action, string device)
    {
        Row row = Array.Find(ROWS, r => r.action == action);
        return row != null && TryFind(row, device, out InputAction found, out int index) ? found.bindings[index].effectivePath : null;
    }

    // For texts, on what the player is using right now
    public static string NameOf(string action)
    {
        Row row = Array.Find(ROWS, r => r.action == action);
        return row == null || actions == null ? action : NameOf(row, UsingGamepad ? GAMEPAD : KEYBOARD);
    }

    // Puts pictures of the player's own keys in a text: "Hold {Jump}"
    public static string Fill(string text)
    {
        return string.IsNullOrEmpty(text) ? text : Regex.Replace(text, @"\{(\w+)\}", match => SignOf(match.Groups[1].Value));
    }

    // Waits for the player to press something. Done runs afterwards, also when nothing was pressed.
    public static void Listen(Row row, string device, Action done)
    {
        if (IsListening || !TryFind(row, device, out InputAction action, out int index)) return;

        // Pressing the new key must not do anything else, and an action cannot be changed while it is on
        List<InputActionMap> active = new List<InputActionMap>();
        foreach (InputActionMap map in actions.actionMaps)
        {
            if (!map.enabled) continue;
            active.Add(map);
            map.Disable();
        }

        void Finish()
        {
            listening.Dispose();
            listening = null;
            // Dying in coop meanwhile switches to another map, that one has to stay
            bool switched = false;
            foreach (InputActionMap map in actions.actionMaps) switched |= map.enabled;
            if (!switched) foreach (InputActionMap map in active) map.Enable();
            PlayerPrefs.SetString(PREFS_KEY, actions.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
            Changed?.Invoke();
            done();
        }

        listening = action.PerformInteractiveRebinding(index)
            .WithExpectedControlType("Button")
            .WithTimeout(SECONDS_TO_PRESS)
            .OnMatchWaitForAnother(0.1f)
            .OnApplyBinding((operation, path) => Change(action, index, path))
            .OnComplete(operation => Finish())
            .OnCancel(operation => Finish());

        if (device == GAMEPAD)
        {
            // The sticks walk and aim
            listening.WithControlsHavingToMatchPath("<Gamepad>")
                .WithControlsExcluding("<Gamepad>/leftStick")
                .WithControlsExcluding("<Gamepad>/leftStick/*")
                .WithControlsExcluding("<Gamepad>/rightStick")
                .WithControlsExcluding("<Gamepad>/rightStick/*");
        }
        else
        {
            listening.WithControlsHavingToMatchPath("<Keyboard>")
                .WithControlsHavingToMatchPath("<Mouse>")
                .WithControlsExcluding("<Keyboard>/anyKey")
                .WithControlsExcluding("<Mouse>/press")
                .WithControlsExcluding("<Mouse>/position")
                .WithControlsExcluding("<Mouse>/position/*")
                .WithControlsExcluding("<Mouse>/delta")
                .WithControlsExcluding("<Mouse>/delta/*")
                .WithControlsExcluding("<Mouse>/scroll")
                .WithControlsExcluding("<Mouse>/scroll/*");
        }
        // Escape can be given back to pausing, there only waiting cancels
        if (row.action != "Pause") listening.WithCancelingThrough("<Keyboard>/escape");
        listening.Start();
    }

    public static void StopListening()
    {
        if (listening != null) listening.Cancel();
    }

    // Two actions on one key would be a trap. The other one gets the key this one had.
    private static void Change(InputAction action, int index, string path)
    {
        string device = DeviceOf(action.bindings[index]);
        string before = action.bindings[index].effectivePath;

        foreach (InputAction other in action.actionMap.actions)
        {
            for (int i = 0; i < other.bindings.Count; i++)
            {
                InputBinding binding = other.bindings[i];
                if ((other == action && i == index) || binding.isComposite || DeviceOf(binding) != device) continue;
                if (!ControlPaths.Overlap(binding.effectivePath, path)) continue;

                // Walking also works with the arrow keys. Those are not in the menu, and just stop doing it.
                Set(other, i, IsInMenu(other, i, device) ? before : "");
            }
        }
        Set(action, index, path);
    }

    private static void Set(InputAction action, int index, string path)
    {
        InputBinding binding = action.bindings[index];
        action.ApplyBindingOverride(index, path);

        // Pausing is there twice, dead players have their own actions
        foreach (InputActionMap map in actions.actionMaps)
        {
            InputAction same = map == action.actionMap ? null : map.FindAction(action.name);
            if (same == null) continue;
            for (int i = 0; i < same.bindings.Count; i++)
                if (same.bindings[i].path == binding.path) same.ApplyBindingOverride(i, path);
        }
    }

    private static bool IsInMenu(InputAction action, int index, string device)
    {
        foreach (Row row in ROWS)
            if (TryFind(row, device, out InputAction found, out int i) && found == action && i == index) return true;
        return false;
    }

    // The first one, there can be more for the same device
    private static bool TryFind(Row row, string device, out InputAction action, out int index)
    {
        index = -1;
        action = actions != null ? actions.FindAction($"Player/{row.action}") : null;
        if (action == null) return false;

        for (int i = 0; i < action.bindings.Count && index < 0; i++)
        {
            InputBinding binding = action.bindings[i];
            if (binding.isComposite || DeviceOf(binding) != device) continue;
            if (row.part == null ? !binding.isPartOfComposite : binding.isPartOfComposite && binding.name == row.part) index = i;
        }
        return index >= 0;
    }

    private static string DeviceOf(InputBinding binding)
    {
        if (binding.groups == null) return null;
        return binding.groups.Contains(KEYBOARD) ? KEYBOARD : binding.groups.Contains(GAMEPAD) ? GAMEPAD : null;
    }
}
