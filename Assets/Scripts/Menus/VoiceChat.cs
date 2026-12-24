using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Core;
using Unity.Services.Vivox;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Push to talk, and the speaker and microphone for voice chat. The room itself joins and leaves the voice channel,
// that is Enable Voice Chat in DefaultWidgetConfiguration.
// The microphone is off unless the player holds the button down, and the screen shows it while it is on.
public class VoiceChat : MonoBehaviour
{
    private const string OUTPUT_KEY = "Voice.Output";
    private const string INPUT_KEY = "Voice.Input";
    // Vivox's name for whatever the system uses
    private const string SYSTEM_DEVICE = "Default System Device";
    private const int ORDER = 300;

    private static VoiceChat instance;
    private static bool isStarting;

    private IVivoxService vivox;
    private bool isReady;
    private InputAction keyboardTalk, gamepadTalk;
    private HudPanel sign;

    // The lists of devices are there, or something was plugged in
    public static event Action DevicesChanged;

    private static bool IsReady => instance != null && instance.isReady;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        DevicesChanged = null;
        isStarting = false;
        GameObject voice = new GameObject("Voice Chat");
        DontDestroyOnLoad(voice);
        instance = voice.AddComponent<VoiceChat>();
    }

    private void Awake()
    {
        GameSettings.Changed += ApplyVolume;
        Controls.Changed += ReadButtons;
        ReadButtons();
    }

    private void OnDestroy()
    {
        GameSettings.Changed -= ApplyVolume;
        Controls.Changed -= ReadButtons;
        Forget();
        keyboardTalk?.Dispose();
        gamepadTalk?.Dispose();
    }

    // Own actions, because those of the player are off in the lobby and change when the player dies
    private void ReadButtons()
    {
        keyboardTalk?.Dispose();
        gamepadTalk?.Dispose();
        keyboardTalk = ActionFor(Controls.KEYBOARD);
        gamepadTalk = ActionFor(Controls.GAMEPAD);
    }

    private static InputAction ActionFor(string device)
    {
        string path = Controls.PathOf("Talk", device);
        if (string.IsNullOrEmpty(path)) return null;
        InputAction action = new InputAction(type: InputActionType.Button, binding: path);
        action.Enable();
        return action;
    }

    private void Update()
    {
        Watch();
        bool talk = isReady && vivox.IsLoggedIn && vivox.ActiveChannels.Count > 0 && WantsToTalk();
        // Every frame, because the lobby's player list can also turn the microphone on
        SetMicrophone(talk);
        ShowSign(talk);
    }

    // The service comes with the multiplayer menu, or when the audio options ask for it
    private void Watch()
    {
        if (vivox != VivoxService.Instance)
        {
            Forget();
            vivox = VivoxService.Instance;
            if (vivox == null) return;
            vivox.LoggedIn += OnLoggedIn;
            vivox.AvailableInputDevicesChanged += OnDevicesChanged;
            vivox.AvailableOutputDevicesChanged += OnDevicesChanged;
        }

        bool ready = vivox != null && vivox.InitializationState == VivoxInitializationState.Initialized;
        if (ready == isReady) return;
        isReady = ready;
        if (!ready) return;
        SetMicrophone(false);
        ApplyVolume();
        OnDevicesChanged();
    }

    private void Forget()
    {
        if (vivox != null)
        {
            vivox.LoggedIn -= OnLoggedIn;
            vivox.AvailableInputDevicesChanged -= OnDevicesChanged;
            vivox.AvailableOutputDevicesChanged -= OnDevicesChanged;
        }
        vivox = null;
        isReady = false;
    }

    // Runs before a channel is joined. Vivox leaves out what it thinks is already set, but that was before there was an
    // account, so it is set again for sure.
    private void OnLoggedIn()
    {
        vivox.UnmuteInputDevice();
        vivox.MuteInputDevice();
        vivox.MuteOutputDevice();
        vivox.SetOutputDeviceVolume(-50);
        isReady = true;
        ApplyVolume();
        ApplyDevices();
    }

    private bool WantsToTalk()
    {
        if (!Application.isFocused || Controls.IsListening || IsTyping()) return false;
        if (keyboardTalk != null && keyboardTalk.IsPressed()) return true;
        // On a controller the same buttons walk through the menus
        return gamepadTalk != null && gamepadTalk.IsPressed() && !IsInMenu();
    }

    private static bool IsTyping()
    {
        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        return selected != null && selected.TryGetComponent(out TMP_InputField field) && field.isFocused;
    }

    private static bool IsInMenu()
    {
        if (Health.Local == null || OptionsMenu.IsOpen) return true;
        // The results are something to talk about
        return !EndScreen.IsOpen && (PauseManager.isPaused || GameTime.IsFrozen);
    }

    private void SetMicrophone(bool on)
    {
        if (!isReady || vivox.IsInputDeviceMuted == !on) return;
        if (on) vivox.UnmuteInputDevice();
        else vivox.MuteInputDevice();
    }

    // In the background there may be no more updates to notice that the button was let go
    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) SetMicrophone(false);
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused) SetMicrophone(false);
    }

    private void ShowSign(bool on)
    {
        if (sign == null)
        {
            if (!on) return;
            RectTransform root = MenuUI.Screen("Voice Sign", ORDER, Color.clear, blocksClicks: false);
            root.SetParent(transform, false);
            sign = HudPanel.Create(root, "Talking", Vector2.one, Vector2.one, new Vector2(-30f, -30f), 400f, 28f, null);
        }
        if (sign.gameObject.activeSelf != on) sign.Show(on ? "Microphone on" : "");
    }

    private void ApplyVolume()
    {
        if (!isReady) return;

        int percent = Mathf.RoundToInt(GameSettings.Voice.Value * GameSettings.Master.Value / 100f);
        if (percent == 0)
        {
            vivox.MuteOutputDevice();
            return;
        }

        vivox.UnmuteOutputDevice();
        // Vivox goes from -50 to 50, where 0 is the normal loudness and more gets distorted
        vivox.SetOutputDeviceVolume(percent / 2 - 50);
    }

    // The options want to list the devices, also when nobody opened the multiplayer menu yet. Does not sign in.
    public static async void FindDevices()
    {
        if (IsReady || isStarting) return;
        isStarting = true;
        try
        {
            if (UnityServices.State != ServicesInitializationState.Initialized) await UnityServices.InitializeAsync();
            if (VivoxService.Instance != null) await VivoxService.Instance.InitializeAsync();
        }
        catch (Exception e)
        {
            // Without internet, for example. The next time the options are opened it tries again.
            Debug.LogWarning($"The devices for voice chat cannot be listed: {e.Message}");
        }
        finally
        {
            isStarting = false;
        }
    }

    // The first is always what the system uses
    public static string[] Outputs => Names(OutputDevices().Select(d => d.DeviceName));
    public static string[] Inputs => Names(InputDevices().Select(d => d.DeviceName));

    public static int Output
    {
        get => PlaceOf(OUTPUT_KEY, OutputDevices().Select(d => d.DeviceID));
        set => Choose(OUTPUT_KEY, OutputDevices().Select(d => d.DeviceID), value);
    }

    public static int Input
    {
        get => PlaceOf(INPUT_KEY, InputDevices().Select(d => d.DeviceID));
        set => Choose(INPUT_KEY, InputDevices().Select(d => d.DeviceID), value);
    }

    public static void ResetDevices()
    {
        PlayerPrefs.DeleteKey(OUTPUT_KEY);
        PlayerPrefs.DeleteKey(INPUT_KEY);
        if (instance != null) instance.ApplyDevices();
    }

    private static List<VivoxOutputDevice> OutputDevices() => !IsReady ? new List<VivoxOutputDevice>()
        : instance.vivox.AvailableOutputDevices.Where(d => d.DeviceID != SYSTEM_DEVICE).ToList();

    private static List<VivoxInputDevice> InputDevices() => !IsReady ? new List<VivoxInputDevice>()
        : instance.vivox.AvailableInputDevices.Where(d => d.DeviceID != SYSTEM_DEVICE).ToList();

    private static string[] Names(IEnumerable<string> devices) => new[] { "System standard" }.Concat(devices).ToArray();

    // The standard one while the chosen one is not plugged in
    private static int PlaceOf(string key, IEnumerable<string> ids) => ids.ToList().IndexOf(PlayerPrefs.GetString(key, "")) + 1;

    private static void Choose(string key, IEnumerable<string> ids, int place)
    {
        PlayerPrefs.SetString(key, place == 0 ? "" : ids.ElementAt(place - 1));
        instance.ApplyDevices();
    }

    private void OnDevicesChanged()
    {
        ApplyDevices();
        DevicesChanged?.Invoke();
    }

    private async void ApplyDevices()
    {
        if (!isReady) return;
        try
        {
            string output = PlaceOf(OUTPUT_KEY, OutputDevices().Select(d => d.DeviceID)) > 0 ? PlayerPrefs.GetString(OUTPUT_KEY) : SYSTEM_DEVICE;
            string input = PlaceOf(INPUT_KEY, InputDevices().Select(d => d.DeviceID)) > 0 ? PlayerPrefs.GetString(INPUT_KEY) : SYSTEM_DEVICE;
            VivoxOutputDevice speaker = vivox.AvailableOutputDevices.FirstOrDefault(d => d.DeviceID == output);
            VivoxInputDevice microphone = vivox.AvailableInputDevices.FirstOrDefault(d => d.DeviceID == input);
            Task forSpeaker = speaker != null ? speaker.SetActiveDeviceAsync() : Task.CompletedTask;
            Task forMicrophone = microphone != null ? microphone.SetActiveDeviceAsync() : Task.CompletedTask;
            await Task.WhenAll(forSpeaker, forMicrophone);
        }
        catch (Exception e)
        {
            // Pulled out at this very moment, for example
            Debug.LogWarning($"Voice chat cannot use this device: {e.Message}");
        }
    }
}
