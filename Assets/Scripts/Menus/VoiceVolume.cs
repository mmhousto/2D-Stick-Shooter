using Unity.Services.Vivox;
using UnityEngine;
using UnityEngine.SceneManagement;

// How loud the other players are in voice chat. Does nothing while nobody is in a voice chat.
public static class VoiceVolume
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Follow()
    {
        GameSettings.Changed -= Apply;
        GameSettings.Changed += Apply;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Logging in happens in the lobby, so this is after it
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Apply();

    private static void Apply()
    {
        if (VivoxService.Instance == null || !VivoxService.Instance.IsLoggedIn) return;

        int percent = Mathf.RoundToInt(GameSettings.Voice.Value * GameSettings.Master.Value / 100f);
        if (percent == 0)
        {
            VivoxService.Instance.MuteOutputDevice();
            return;
        }

        VivoxService.Instance.UnmuteOutputDevice();
        // Vivox goes from -50 to 50, where 0 is the normal loudness and more gets distorted
        VivoxService.Instance.SetOutputDeviceVolume(percent / 2 - 50);
    }
}
