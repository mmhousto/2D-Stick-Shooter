using System;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

// The players in the lobby, and whether everybody is ready. Only then the host can start.
public class LobbyPlayers : MonoBehaviour
{
    private const float SECONDS_BETWEEN_LOOKS = 0.15f;
    // The room or the connection can be gone for a moment
    private const float SECONDS_UNTIL_LEFT = 3f;

    public MainManager manager;
    [Tooltip("Copied for each player")]
    public LobbyPlayer row;

    private readonly List<LobbyPlayer> rows = new List<LobbyPlayer>();
    private Button ready, story, endless;
    private TMP_Text readyLabel;
    private bool isSaving;
    private float nextLook, lastThere;

    private void Awake()
    {
        ready = manager.readyButton.GetComponent<Button>();
        story = manager.storyButton.GetComponent<Button>();
        endless = manager.endlessButton.GetComponent<Button>();
        readyLabel = ready.GetComponentInChildren<TMP_Text>(true);
        ready.onClick.AddListener(SwitchReady);
    }

    private void OnEnable()
    {
        lastThere = Time.unscaledTime;
        Show();
    }

    private void Update()
    {
        if (Time.unscaledTime < nextLook) return;
        Show();

        NetworkManager network = NetworkManager.Singleton;
        if (GameSession.IsInRoom && network != null && network.IsListening) lastThere = Time.unscaledTime;
        // Removed by the host, or the host is gone. The same as leaving, so nobody waits for a game that cannot start.
        else if (Time.unscaledTime - lastThere >= SECONDS_UNTIL_LEFT) manager.leaveButton.GetComponent<Button>().onClick.Invoke();
    }

    private void Show()
    {
        nextLook = Time.unscaledTime + SECONDS_BETWEEN_LOOKS;
        ISession session = GameSession.Current;
        int count = session != null ? session.Players.Count : 0;
        while (rows.Count < count) rows.Add(Instantiate(row, row.transform.parent));
        for (int i = 0; i < rows.Count; i++)
        {
            rows[i].gameObject.SetActive(i < count);
            if (i < count) rows[i].Show(session, session.Players[i]);
        }

        readyLabel.text = GameSession.AmReady ? "UNREADY" : "READY";
        story.interactable = endless.interactable = GameSession.IsEverybodyReady;
    }

    private async void SwitchReady()
    {
        if (isSaving) return;
        isSaving = true;
        try
        {
            await GameSession.SetReadyAsync(!GameSession.AmReady);
        }
        catch (Exception e)
        {
            Debug.LogError($"Could not tell the others: {e.Message}");
        }
        finally
        {
            isSaving = false;
        }
    }
}
