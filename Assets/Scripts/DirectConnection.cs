using System.Net;
using System.Net.Sockets;
using Unity.Multiplayer.Widgets;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

// Coop without a relay: the others connect straight to the computer of the host, over Unity Transport.
// The room tells its players the address of the host. That is the one in the local network, so over the internet it
// does not work. The host's firewall has to allow the game on the port of the configuration (UDP).
public class DirectConnection : MonoBehaviour
{
    private const string SAME_COMPUTER = "127.0.0.1";
    // Reserved for documentation, nobody has it
    private const string ANY_REMOTE_ADDRESS = "192.0.2.1";

    [Tooltip("The one the room is created with")]
    public WidgetConfiguration configuration;

    private static int maxPlayers;
    private string projectAddress;

    // Before a room can be created or joined
    private void Awake()
    {
        projectAddress = configuration.ListenIpAddress;
        maxPlayers = configuration.MaxPlayers;

        // Without a relay anybody in the network can reach the port, also without the code of the room.
        // Has to be the same for the host and the others.
        NetworkManager networkManager = NetworkManager.Singleton;
        networkManager.NetworkConfig.ConnectionApproval = true;
        networkManager.ConnectionApprovalCallback = Approve;
    }

    // Every time the lobby is opened, the computer may be in another network by now
    private void OnEnable()
    {
        configuration.ListenIpAddress = LocalAddress();
    }

    // In the editor it would stay changed after playing
    private void OnDestroy()
    {
        configuration.ListenIpAddress = projectAddress;
    }

    // Static, because it is still used in the levels
    private static void Approve(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        NetworkManager networkManager = NetworkManager.Singleton;
        bool isInLobby = SceneManager.GetActiveScene().buildIndex == 0;
        response.Approved = request.ClientNetworkId == NetworkManager.ServerClientId
            || (isInLobby && networkManager.ConnectedClientsIds.Count < maxPlayers);
        response.CreatePlayerObject = false;
        if (!response.Approved) response.Reason = isInLobby ? "The room is full" : "The game has already started";
    }

    // The address this computer uses to reach others. Connecting with UDP only looks up the way, it sends nothing.
    private static string LocalAddress()
    {
        try
        {
            using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            socket.Connect(ANY_REMOTE_ADDRESS, 9);
            return ((IPEndPoint)socket.LocalEndPoint).Address.ToString();
        }
        catch (SocketException)
        {
            Debug.LogWarning("No network found, only players on this computer can join");
            return SAME_COMPUTER;
        }
    }
}
