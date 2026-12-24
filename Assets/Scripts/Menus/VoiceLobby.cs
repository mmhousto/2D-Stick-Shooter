using TMPro;
using Unity.Multiplayer.Widgets;
using UnityEngine;
using UnityEngine.UI;

// The voice chat button in the multiplayer lobby. Players who do not join voice automatically can do it here, and leave again.
public class VoiceLobby : MonoBehaviour
{
    [Tooltip("The one the room is created and joined with")]
    public WidgetConfiguration configuration;
    public Button button;
    [Tooltip("The list with the mute buttons")]
    public GameObject playerList;

    private TextMeshProUGUI label;

    // Before anybody can join a room
    private void Awake()
    {
        label = button.GetComponentInChildren<TextMeshProUGUI>(true);
        button.onClick.AddListener(VoiceChat.JoinOrLeave);
        VoiceChat.Use(configuration);
    }

    private void OnEnable()
    {
        VoiceChat.StateChanged += Show;
        VoiceChat.Rejoining += RefreshPlayers;
        Show();
    }

    private void OnDisable()
    {
        VoiceChat.StateChanged -= Show;
        VoiceChat.Rejoining -= RefreshPlayers;
    }

    private void Show()
    {
        VoiceChat.RoomState state = VoiceChat.State;
        button.interactable = state == VoiceChat.RoomState.Joined || state == VoiceChat.RoomState.NotJoined;
        label.text = state == VoiceChat.RoomState.Joined ? "LEAVE VOICE CHAT"
            : state == VoiceChat.RoomState.Connecting ? "CONNECTING..." : "JOIN VOICE CHAT";
    }

    // The list only decides when it opens whether players can be muted
    private void RefreshPlayers()
    {
        if (!playerList.activeInHierarchy) return;
        playerList.SetActive(false);
        playerList.SetActive(true);
    }
}
