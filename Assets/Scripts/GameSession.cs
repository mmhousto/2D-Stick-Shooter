using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.SceneManagement;

// Closing the room when a coop game starts, and leaving it again
public static class GameSession
{
    private const int LEAVE_TIMEOUT_MS = 5000;

    private static bool leaving;

    // Domain reload can be turned off in the editor
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        leaving = false;
        // For levels opened without going through the menu
        RunProgress.Reset();
    }

    public static bool IsInRoom => CurrentSessions().Count > 0;

    // What the others see in the results. Empty when not signed in.
    public static string PlayerName => UnityServices.State == ServicesInitializationState.Initialized && AuthenticationService.Instance.IsSignedIn
        ? AuthenticationService.Instance.PlayerName ?? "" : "";

    private static List<ISession> CurrentSessions()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized || MultiplayerService.Instance == null)
            return new List<ISession>();

        return new List<ISession>(MultiplayerService.Instance.Sessions.Values);
    }

    // Locked: nobody can join, not even with the code. Private: no longer listed.
    public static async Task CloseRoomAsync()
    {
        foreach (ISession session in CurrentSessions())
        {
            if (!session.IsHost) continue;

            IHostSession hostSession = session.AsHost();
            hostSession.IsLocked = true;
            hostSession.IsPrivate = true;
            await hostSession.SavePropertiesAsync();
        }
    }

    // The host leaving (or the connection dropping) ends the game for the clients
    public static void ReturnHomeWhenStopped(NetworkManager networkManager)
    {
        // Called again in every level, and must only be there once
        networkManager.OnClientStopped -= OnClientStopped;
        networkManager.OnClientStopped += OnClientStopped;
    }

    private static void OnClientStopped(bool wasHost)
    {
        GoHome();
    }

    public static async void GoHome()
    {
        if (leaving) return;
        leaving = true;

        try
        {
            GameTime.Reset();

            // Lets a dropped connection finish its own cleanup. Cancels when the application is quitting.
            await Awaitable.WaitForSecondsAsync(0.25f, Application.exitCancellationToken);

            foreach (ISession session in CurrentSessions())
                await LeaveAsync(session);

            // The main menu brings its own NetworkManager
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.OnClientStopped -= OnClientStopped;
                UnityEngine.Object.Destroy(NetworkManager.Singleton.gameObject);
            }

            Application.exitCancellationToken.ThrowIfCancellationRequested();
            GameTime.Reset();
            SceneManager.LoadScene(0);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            leaving = false;
        }
    }

    private static async Task LeaveAsync(ISession session)
    {
        try
        {
            Task leave = session.LeaveAsync();
            if (await Task.WhenAny(leave, Task.Delay(LEAVE_TIMEOUT_MS)) == leave)
                await leave;
            else
                Debug.LogWarning("Leaving the session timed out, returning home anyway");
        }
        catch (Exception e)
        {
            // Already removed or offline, there is nothing left to leave
            Debug.LogWarning($"Leaving the session failed: {e.Message}");
        }
    }
}
