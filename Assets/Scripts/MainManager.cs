using Unity.Netcode;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : NetworkBehaviour
{

    public GameObject mainMenu, modeSelect, playersGroup, modesGroup, multiplayerLobby;

    public GameObject backButtonMode, backButtonOptions, playButton, optionsButton, lobbyBack;

    public GameObject createJoin, sessions, playerList, modesGroupCoop, storyButton, endlessButton, readyButton, leaveButton;

    public enum Players { Solo, Coop }
    public static Players players;
    public enum Mode { Story, Endless }
    public static Mode mode;

    private bool startingGame;

    private static bool IsHosting => NetworkManager.Singleton != null && NetworkManager.Singleton.IsHost;

    // Every run starts in the menu, and ends there. The levels have a MainManager too, those must keep it.
    private void Awake()
    {
        if (gameObject.scene.buildIndex == 0) RunProgress.Reset();
    }

    public void BackToMainFromModeSelect()
    {
        EventSystem.current.SetSelectedGameObject(playButton);
        mainMenu.SetActive(true);
        modeSelect.SetActive(false);
        playersGroup.SetActive(true);
        modesGroup.SetActive(false);
        multiplayerLobby.SetActive(false);
        sessions.SetActive(false);
        createJoin.SetActive(true);
    }

    public void ToModeSelect()
    {
        EventSystem.current.SetSelectedGameObject(backButtonMode);
        mainMenu.SetActive(false);
        modeSelect.SetActive(true);
        playersGroup.SetActive(true);
        modesGroup.SetActive(false);
    }

    public void PlaySolo()
    {
        players = Players.Solo;
        playersGroup.SetActive(false);
        modesGroup.SetActive(true);
        EventSystem.current.SetSelectedGameObject(backButtonMode);
    }

    public void PlayCoop()
    {
        players = Players.Coop;
        modeSelect.SetActive(false);
        playersGroup.SetActive(false);
        multiplayerLobby.SetActive(true);
        //modesGroup.SetActive(true);
        EventSystem.current.SetSelectedGameObject(lobbyBack);
    }

    // Somebody else came into the room
    private void OnConnectionEvent(NetworkManager manager, ConnectionEventData data)
    {
        bool isSomebodyElse = data.EventType == ConnectionEvent.PeerConnected
            || (data.EventType == ConnectionEvent.ClientConnected && data.ClientId != manager.LocalClientId);
        if (isSomebodyElse) Sounds.PlayHere("joined", 0.7f);
    }

    private void ListenForOthers(bool listens)
    {
        if (NetworkManager.Singleton == null) return;
        // Never twice
        NetworkManager.Singleton.OnConnectionEvent -= OnConnectionEvent;
        if (listens) NetworkManager.Singleton.OnConnectionEvent += OnConnectionEvent;
    }

    public override void OnDestroy()
    {
        ListenForOthers(false);
        base.OnDestroy();
    }

    public void SessionJoined()
    {
        Sounds.PlayHere("joined", 0.7f);
        ListenForOthers(true);
        createJoin.SetActive(false);
        sessions.SetActive(false);
        playerList.SetActive(true);
        modesGroupCoop.SetActive(true);
        lobbyBack.SetActive(false);

        // The host starts the game, once everybody is ready. See LobbyPlayers.
        storyButton.SetActive(IsHosting);
        endlessButton.SetActive(IsHosting);
        readyButton.SetActive(true);
        // The lobby package turns it off when a room is left, and not always on again
        leaveButton.GetComponent<Button>().interactable = true;
        EventSystem.current.SetSelectedGameObject(readyButton);
    }

    public void LeaveLobby()
    {
        ListenForOthers(false);
        playerList.SetActive(false);
        createJoin.SetActive(true);
        sessions.SetActive(false);
        modesGroupCoop.SetActive(false);
        lobbyBack.SetActive(true);
        EventSystem.current.SetSelectedGameObject(lobbyBack);
    }

    public void PlayStory()
    {
        mode = Mode.Story;
        SceneManager.LoadScene(StoryLevels.First);
    }

    // The menu for it asks how to begin
    public void PlayEndless()
    {
        EndlessMenu.Open(EventSystem.current.currentSelectedGameObject, false, () =>
        {
            mode = Mode.Endless;
            SceneManager.LoadScene("Endless");
        });
    }

    public void PlayCOOPStory()
    {
        StartCoopGame(Mode.Story, StoryLevels.First);
    }

    public void PlayCOOPEndless()
    {
        if (IsHosting) EndlessMenu.Open(endlessButton, true, () => StartCoopGame(Mode.Endless, "Endless"));
    }

    // Only when everybody is ready. The room closes first, so nobody can join a game in progress.
    private async void StartCoopGame(Mode newMode, string sceneName)
    {
        if (startingGame || !IsHosting || !GameSession.IsEverybodyReady) return;
        startingGame = true;

        try
        {
            await GameSession.SetRoomOpenAsync(false);

            // The lobby may have been left while waiting
            if (this == null || !IsHosting) return;
            // Somebody came in at the last moment
            if (!GameSession.IsEverybodyReady)
            {
                await GameSession.SetRoomOpenAsync(true);
                return;
            }
            mode = newMode;
            NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Could not close the room, the game was not started: {e.Message}");
        }
        finally
        {
            startingGame = false;
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
