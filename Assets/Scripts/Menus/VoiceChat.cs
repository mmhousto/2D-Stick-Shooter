using System;
using System.Collections.Generic;
using System.Linq;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using System.Threading.Tasks;
using TMPro;
using Unity.Multiplayer.Widgets;
using Unity.Services.Core;
using Unity.Services.Vivox;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Push to talk, joining and leaving voice, and the speaker and microphone for it.
// The microphone is off unless the player pushes to talk, and the screen shows it while it is on.
// The lobby package joins one channel per room, with or without sound: Enable Voice Chat in its configuration. Changing
// that later means leaving the channel and joining it again.
public class VoiceChat : MonoBehaviour
{
    private const string OUTPUT_KEY = "Voice.Output";
    private const string INPUT_KEY = "Voice.Input";
    private const string BLOCKED_KEY = "Voice.Blocked";
    // The oldest one is let go for a new one
    private const int MOST_BLOCKED = 100;
    private const int BLOCK_TIMEOUT_MS = 5000;
    // Vivox's name for whatever the system uses
    private const string SYSTEM_DEVICE = "Default System Device";
    private const int ORDER = 300;
    private const float CHECK_INTERVAL = 0.1f;
#if UNITY_WEBGL && !UNITY_EDITOR
    // The browser first asks whether the game may use the microphone, and Vivox waits 30 seconds for the answer
    private const float SECONDS_TO_CONNECT = 45f;

    // In a browser the mute methods of Vivox do nothing. These are what it uses itself, 1 is on and 0 is off.
    [DllImport("__Internal")]
    private static extern void vx_setLocalCapture(int isOn);
    [DllImport("__Internal")]
    private static extern void vx_setLocalRender(int isOn);
#else
    private const float SECONDS_TO_CONNECT = 15f;
#endif
    // Vivox still tidies up right after leaving
    private const float SECONDS_BETWEEN_CHANNELS = 0.5f;
    // The object of the lobby package that joins and leaves the channel, and what it does when the room is entered and left
    private const string PACKAGE_MANAGER = "VivoxManager", PACKAGE_JOIN = "OnSessionJoined", PACKAGE_LEAVE = "OnSessionLeft";

    public enum RoomState { NoRoom, Connecting, Joined, NotJoined }
    private enum Step { None, Leaving, Joining }

    private static VoiceChat instance;
    private static bool isStarting;

    private IVivoxService vivox;
    private bool isReady;
    private InputAction keyboardTalk, gamepadTalk;
    private HudPanel sign;
    private bool gamepadWalksMenus;
    private bool isTalkingByTap;
#if UNITY_WEBGL && !UNITY_EDITOR
    private bool isTransmissionOff;
    private bool isSilenced;
#endif

    private WidgetConfiguration configuration;
    private bool projectEnablesVoice;
    private Step step;
    private bool wantsVoice;
    private bool wasInRoom;
    private float nextCheck, connectUntil, joinAt;

    // The lists of devices are there, or something was plugged in
    public static event Action DevicesChanged;

    public static RoomState State { get; private set; }
    public static event Action StateChanged;

    // Chosen in the lobby or on the leaderboard: the microphone stays off, also while pushing to talk. Until the room is left.
    public static bool IsMicrophoneMuted { get; set; }

    // Players this one does not want to hear, by the id of their account. Muted ones until the room is left, and they still
    // hear this player. Blocked ones for good, in both directions, also when they are met again.
    private static readonly HashSet<string> mutedPlayers = new HashSet<string>();
    private static readonly List<string> blockedPlayers = new List<string>();
    // Vivox gets one after the other, so the last click counts
    private Task blocking = Task.CompletedTask;

    public static bool IsBlocked(string playerId) => blockedPlayers.Contains(playerId);
    public static bool IsMuted(string playerId) => mutedPlayers.Contains(playerId) || IsBlocked(playerId);

    // Oneself for everybody, others only for oneself
    public static void SwitchMute(string playerId, bool isMe)
    {
        if (isMe)
        {
            IsMicrophoneMuted = !IsMicrophoneMuted;
            if (IsMicrophoneMuted) Achievements.Add("silence");
            return;
        }
        if (!mutedPlayers.Remove(playerId)) mutedPlayers.Add(playerId);
        KeepMuted(playerId);
    }

    public static void SwitchBlock(string playerId)
    {
        if (string.IsNullOrEmpty(playerId)) return;
        if (!blockedPlayers.Remove(playerId)) blockedPlayers.Add(playerId);
        if (blockedPlayers.Count > MOST_BLOCKED) blockedPlayers.RemoveAt(0);
        PlayerPrefs.SetString(BLOCKED_KEY, string.Join("\n", blockedPlayers));
        PlayerPrefs.Save();
        KeepMuted(playerId);
        if (instance != null) instance.blocking = instance.SendBlock(instance.blocking, playerId);
    }

    private static void LoadBlocked()
    {
        mutedPlayers.Clear();
        blockedPlayers.Clear();
        blockedPlayers.AddRange(PlayerPrefs.GetString(BLOCKED_KEY, "").Split('\n').Where(id => id != "").Distinct().Take(MOST_BLOCKED));
    }

    // Works at once and without an answer from Vivox. Blocking there also keeps this player from being heard.
    private static void KeepMuted(string playerId)
    {
        VivoxParticipant participant = ParticipantOf(playerId);
        if (participant == null || participant.IsSelf) return;
        if (IsMuted(playerId)) participant.MutePlayerLocally();
        else participant.UnmutePlayerLocally();
    }

    // Somebody who comes back, or who was there before voice was joined
    private void KeepMuted()
    {
        if (State != RoomState.Joined || !IsInChannel) return;
        foreach (VivoxParticipant participant in vivox.ActiveChannels.Values.SelectMany(channel => channel).ToList())
            if (!participant.IsSelf && !participant.IsMuted && IsMuted(participant.PlayerId)) participant.MutePlayerLocally();
    }

    private async Task SendBlock(Task before, string playerId)
    {
        await before;
        // Signing in sends all of them
        if (!isReady || !vivox.IsLoggedIn) return;
        try
        {
            Task request = IsBlocked(playerId) ? vivox.BlockPlayerAsync(playerId) : vivox.UnblockPlayerAsync(playerId);
            if (await Task.WhenAny(request, Task.Delay(BLOCK_TIMEOUT_MS)) == request) await request;
            else Debug.LogWarning("Voice chat did not answer about blocking a player");
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Voice chat could not block or unblock a player: {e.Message}");
        }
    }

    // Null for who is not in voice chat, and for everybody while the player is not
    public static VivoxParticipant ParticipantOf(string playerId)
    {
        if (State != RoomState.Joined || instance == null || !instance.IsInChannel) return null;
        return instance.vivox.ActiveChannels.Values.SelectMany(channel => channel).FirstOrDefault(p => p.PlayerId == playerId);
    }

    // A browser decides itself which speaker and microphone are used, and how loud voices are
    public static bool IsInBrowser => Application.platform == RuntimePlatform.WebGLPlayer;

    private static bool IsReady => instance != null && instance.isReady;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        DevicesChanged = StateChanged = null;
        IsMicrophoneMuted = false;
        LoadBlocked();
        State = RoomState.NoRoom;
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
        // In the editor it would stay changed after playing
        if (configuration != null) configuration.EnableVoiceChat = projectEnablesVoice;
    }

    // Own actions, because those of the player are off in the lobby and change when the player dies
    private void ReadButtons()
    {
        keyboardTalk?.Dispose();
        gamepadTalk?.Dispose();
        keyboardTalk = ActionFor(Controls.KEYBOARD);
        gamepadTalk = ActionFor(Controls.GAMEPAD);

        string button = Controls.PathOf("Talk", Controls.GAMEPAD) ?? "";
        gamepadWalksMenus = button.Contains("/dpad") || button.EndsWith("/buttonSouth") || button.EndsWith("/buttonEast");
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
        if (Time.unscaledTime >= nextCheck)
        {
            nextCheck = Time.unscaledTime + CHECK_INTERVAL;
            WatchRoom();
            KeepMuted();
#if UNITY_WEBGL && !UNITY_EDITOR
            if (isSilenced) ApplyVolume();
#endif
        }

        bool talk = isReady && State == RoomState.Joined && Application.isFocused && !IsMicrophoneMuted && WantsToTalk();
        // Leaving voice or the window ends it, so it never comes back on by itself
        if (!talk) isTalkingByTap = false;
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
            vivox.ChannelJoined += OnChannelJoined;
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
            vivox.ChannelJoined -= OnChannelJoined;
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
        // It forgets them with each sign-in
        foreach (string playerId in blockedPlayers) blocking = SendBlock(blocking, playerId);
    }

    // For the lobby, before a room is entered
    public static void Use(WidgetConfiguration lobbyConfiguration)
    {
        if (instance == null || instance.configuration == lobbyConfiguration) return;
        instance.configuration = lobbyConfiguration;
        instance.projectEnablesVoice = lobbyConfiguration.EnableVoiceChat;
        instance.WatchRoom();
    }

    // For the button that does it
    public static string JoinText => State == RoomState.Joined ? "LEAVE VOICE CHAT" : State == RoomState.Connecting ? "CONNECTING..." : "JOIN VOICE CHAT";

    public static void JoinOrLeave()
    {
        if (instance == null || (State != RoomState.Joined && State != RoomState.NotJoined)) return;
        instance.Switch(State != RoomState.Joined);
    }

    private bool IsInChannel => isReady && vivox.IsLoggedIn && vivox.ActiveChannels.Count > 0;

    private void Switch(bool toVoice)
    {
        wantsVoice = toVoice;
        step = Step.Leaving;
        joinAt = -1f;
        connectUntil = Time.unscaledTime + SECONDS_TO_CONNECT;
        // Not there after a failed connection
        if (IsInChannel) TellPackage(PACKAGE_LEAVE);
        WatchRoom();
    }

    private void WatchRoom()
    {
        if (configuration == null) return;

        bool isInRoom = GameSession.IsInRoom;
        if (isInRoom && !wasInRoom) connectUntil = Time.unscaledTime + SECONDS_TO_CONNECT;
        wasInRoom = isInRoom;
        if (!isInRoom)
        {
            step = Step.None;
            IsMicrophoneMuted = false;
            mutedPlayers.Clear();
            configuration.EnableVoiceChat = GameSettings.AutoJoinVoice.IsOn;
            SetState(RoomState.NoRoom);
            return;
        }

        if (Time.unscaledTime >= connectUntil) step = Step.None;
        else if (step == Step.Joining && IsInChannel) step = Step.None;
        else if (step == Step.Leaving && !IsInChannel)
        {
            if (joinAt < 0f) joinAt = Time.unscaledTime + SECONDS_BETWEEN_CHANNELS;
            else if (Time.unscaledTime >= joinAt)
            {
                step = Step.Joining;
                configuration.EnableVoiceChat = wantsVoice;
                TellPackage(PACKAGE_JOIN);
            }
        }

        if (step != Step.None) SetState(RoomState.Connecting);
        else if (IsInChannel) SetState(configuration.EnableVoiceChat ? RoomState.Joined : RoomState.NotJoined);
        else SetState(Time.unscaledTime < connectUntil ? RoomState.Connecting : RoomState.NotJoined);
    }

    private static void SetState(RoomState state)
    {
        if (State == state) return;
        State = state;
        StateChanged?.Invoke();
    }

    // The package only does this by itself when a room is entered or left
    private static void TellPackage(string message)
    {
        GameObject manager = GameObject.Find(PACKAGE_MANAGER);
        if (manager != null) manager.SendMessage(message);
        else Debug.LogWarning($"Voice chat cannot be joined or left: {PACKAGE_MANAGER} of the Multiplayer Widgets is missing");
    }

    // Also runs while the browser tab is hidden, when there are no updates
    private void OnChannelJoined(string channel)
    {
        StopTalking();
        ApplyVolume();
    }

    private bool WantsToTalk()
    {
        bool canPress = !Controls.IsListening && !IsTyping();
        // Some buttons of a controller also walk through the menus
        bool canUseGamepad = canPress && !(gamepadWalksMenus && IsInMenu());

        if (!GameSettings.TalkByTapping.IsOn)
        {
            isTalkingByTap = false;
            return (canPress && keyboardTalk != null && keyboardTalk.IsPressed())
                || (canUseGamepad && gamepadTalk != null && gamepadTalk.IsPressed());
        }

        bool tapped = (canPress && keyboardTalk != null && keyboardTalk.WasPressedThisFrame())
            || (canUseGamepad && gamepadTalk != null && gamepadTalk.WasPressedThisFrame());
        if (tapped) isTalkingByTap = !isTalkingByTap;
        return isTalkingByTap;
    }

    private static bool IsTyping()
    {
        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        return selected != null && selected.TryGetComponent(out TMP_InputField field) && field.isFocused;
    }

    private static bool IsInMenu()
    {
        if (Health.Local == null || OptionsMenu.IsOpen || Leaderboard.IsOpen) return true;
        // The results are something to talk about
        return !EndScreen.IsOpen && (PauseManager.isPaused || GameTime.IsFrozen);
    }

    private void SetMicrophone(bool on)
    {
        if (!isReady) return;
#if UNITY_WEBGL && !UNITY_EDITOR
        // Otherwise Vivox turns the microphone on by itself when the sound of a channel connects
        if (!on && vivox.IsLoggedIn && !isTransmissionOff)
        {
            isTransmissionOff = IsInChannel;
            _ = vivox.SetChannelTransmissionModeAsync(TransmissionMode.None);
        }
        if (!IsInChannel) isTransmissionOff = false;
        vx_setLocalCapture(on ? 1 : 0);
#else
        if (vivox.IsInputDeviceMuted == !on) return;
        if (on) vivox.UnmuteInputDevice();
        else vivox.MuteInputDevice();
#endif
    }

    // In the background there may be no more updates to notice that the button was let go
    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) StopTalking();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused) StopTalking();
    }

    private void StopTalking()
    {
        isTalkingByTap = false;
        SetMicrophone(false);
    }

    private void ShowSign(bool on)
    {
        if (sign == null)
        {
            if (!on) return;
            RectTransform root = MenuUI.Screen("Voice Sign", ORDER, Color.clear, blocksClicks: false);
            root.SetParent(transform, false);
            sign = HudPanel.Create(root, "Talking", Vector2.one, Vector2.one, new Vector2(-30f, -30f), 400f, 24f);
        }
        if (sign.gameObject.activeSelf != on) sign.Show(on ? "Microphone on" : "");
    }

    private void ApplyVolume()
    {
        if (!isReady) return;

        int percent = Mathf.RoundToInt(GameSettings.Voice.Value * GameSettings.Master.Value / 100f);
#if UNITY_WEBGL && !UNITY_EDITOR
        // Only on or off. Again for players who join later, but not without need: it fails for a player without sound.
        if (percent == 0) vx_setLocalRender(0);
        else if (isSilenced) vx_setLocalRender(1);
        isSilenced = percent == 0;
#else
        if (percent == 0)
        {
            vivox.MuteOutputDevice();
            return;
        }

        vivox.UnmuteOutputDevice();
        // Vivox goes from -50 to 50, where 0 is the normal loudness and more gets distorted
        vivox.SetOutputDeviceVolume(percent / 2 - 50);
#endif
    }

    // The options want to list the devices, also when nobody opened the multiplayer menu yet. Does not sign in.
    public static async void FindDevices()
    {
        if (IsInBrowser || IsReady || isStarting) return;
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
        if (IsInBrowser) return;
        ApplyDevices();
        DevicesChanged?.Invoke();
    }

    private async void ApplyDevices()
    {
        if (!isReady || IsInBrowser) return;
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
