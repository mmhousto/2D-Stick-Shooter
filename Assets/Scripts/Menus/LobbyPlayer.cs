using System;
using TMPro;
using Unity.Services.Multiplayer;
using Unity.Services.Vivox;
using UnityEngine;
using UnityEngine.UI;

// One player in the list of the lobby: green with a check when ready, red until then. See LobbyPlayers.
public class LobbyPlayer : MonoBehaviour
{
    private static readonly Color READY = new Color(0.13f, 0.52f, 0.22f);
    private static readonly Color NOT_READY = new Color(0.62f, 0.12f, 0.12f);

    public Image panel;
    public Image check;
    public TMP_Text playerName;
    public Button muteButton;
    public Button kickButton;
    public Image voice;
    public Sprite quiet, speaking, muted;

    private TMP_Text muteLabel;
    private string playerId;
    private bool isMe;

    private void Awake()
    {
        muteLabel = muteButton.GetComponentInChildren<TMP_Text>(true);
        // Names come from other players, so nothing in them is formatting
        playerName.richText = false;
        muteButton.onClick.AddListener(SwitchMute);
        kickButton.onClick.AddListener(Kick);
    }

    public void Show(ISession session, IReadOnlyPlayer player)
    {
        playerId = player.Id;
        isMe = session.CurrentPlayer != null && session.CurrentPlayer.Id == playerId;

        bool isReady = GameSession.IsReady(player);
        panel.color = isReady ? READY : NOT_READY;
        // Keeps its place, so the name does not jump
        check.enabled = isReady;
        playerName.text = GameSession.NameOf(player);
        kickButton.gameObject.SetActive(session.IsHost && !isMe);

        VivoxParticipant participant = VoiceChat.ParticipantOf(playerId);
        muteButton.gameObject.SetActive(participant != null);
        voice.enabled = participant != null;
        if (participant == null) return;
        // The microphone is also off while not pushing to talk, that is not the same as muted
        bool isMuted = isMe ? VoiceChat.IsMicrophoneMuted : VoiceChat.IsMuted(playerId) || participant.IsMuted;
        muteLabel.text = !isMe && VoiceChat.IsBlocked(playerId) ? "Unblock" : isMuted ? "Unmute" : "Mute";
        voice.sprite = isMuted ? muted : participant.SpeechDetected ? speaking : quiet;
    }

    // Blocking is on the leaderboard of a level, and can be taken back here
    private void SwitchMute()
    {
        if (!isMe && VoiceChat.IsBlocked(playerId)) VoiceChat.SwitchBlock(playerId);
        else VoiceChat.SwitchMute(playerId, isMe);
    }

    private async void Kick()
    {
        try
        {
            await GameSession.KickAsync(playerId);
        }
        catch (Exception e)
        {
            // Already gone, for example
            Debug.LogWarning($"Could not remove the player: {e.Message}");
        }
    }
}
