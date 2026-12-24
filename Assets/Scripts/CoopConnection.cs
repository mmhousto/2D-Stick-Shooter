using Unity.Multiplayer.Widgets;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;

// Coop over the internet: client-server on Unity Transport, through Unity Relay. That works between all platforms and
// players do not see each other's address. Belongs to the lobby, and shows there what goes wrong.
public class CoopConnection : MonoBehaviour
{
    private const float SECONDS_SHOWN = 20f;
    private const int MAX_LENGTH = 240;
    private const int ORDER = 200;

    [Tooltip("The one the room is created with")]
    public WidgetConfiguration configuration;

    private static int maxPlayers;

    private RectTransform screen;
    private HudPanel message;
    private string newError;
    private float hideAt;

    // Before a room can be created or joined
    private void Awake()
    {
        maxPlayers = configuration.MaxPlayers;
        NetworkManager networkManager = NetworkManager.Singleton;

        // The session package takes WebSockets for the Web platform (also in the editor) and UDP for all others, and
        // does not tell the transport. When the two differ nobody can connect. Relay lets both kinds play together.
#if UNITY_WEBGL
        const bool USES_WEB_SOCKETS = true;
#else
        const bool USES_WEB_SOCKETS = false;
#endif
        ((UnityTransport)networkManager.NetworkConfig.NetworkTransport).UseWebSockets = USES_WEB_SOCKETS;

        // Has to be the same for the host and the others
        networkManager.NetworkConfig.ConnectionApproval = true;
        networkManager.ConnectionApprovalCallback = Approve;
    }

    private void OnEnable()
    {
        Application.logMessageReceived += OnLog;
    }

    private void OnDisable()
    {
        Application.logMessageReceived -= OnLog;
        newError = null;
        if (message != null) message.Show("");
    }

    private void OnDestroy()
    {
        if (screen != null) Destroy(screen.gameObject);
    }

    // The room is also locked when the game starts, this is for somebody who was still connecting or goes around the room.
    // Static, because it is still used in the levels.
    private static void Approve(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        bool isInLobby = SceneManager.GetActiveScene().buildIndex == 0;
        response.Approved = request.ClientNetworkId == NetworkManager.ServerClientId
            || (isInLobby && NetworkManager.Singleton.ConnectedClientsIds.Count < maxPlayers);
        response.CreatePlayerObject = false;
        if (!response.Approved) response.Reason = isInLobby ? "The room is full" : "The game has already started";
    }

    // The packages only write to the log when signing in or connecting fails. Shown in Update, so an error while showing
    // it cannot go round in circles.
    private void OnLog(string text, string stackTrace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception) newError = text;
    }

    private void Update()
    {
        if (newError != null)
        {
            string text = newError.Trim();
            newError = null;
            if (text.Length > MAX_LENGTH) text = text.Substring(0, MAX_LENGTH) + "...";
            if (message == null)
            {
                screen = MenuUI.Screen("Coop Error", ORDER, Color.clear, blocksClicks: false);
                message = HudPanel.Create(screen, "Error", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30f, -30f), 380f, 22f, null);
            }
            // No formatting from texts of others
            message.Show("Something went wrong:\n" + text.Replace('<', '('));
            hideAt = Time.unscaledTime + SECONDS_SHOWN;
        }
        else if (message != null && message.gameObject.activeSelf && Time.unscaledTime >= hideAt) message.Show("");
    }
}
