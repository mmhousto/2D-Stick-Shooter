using Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : NetworkBehaviour
{

    private CinemachineVirtualCamera playerCam;

    private bool IsLocal => MainManager.players == MainManager.Players.Solo || IsLocalPlayer;

    // PlayerInput is disabled on the prefab. It claims the keyboard and gamepads when enabled,
    // so a remote player spawning first would leave the local player without any device.
    private void Start()
    {
        if (IsLocal) GetComponent<PlayerInput>().enabled = true;
    }

    private void Update()
    {
        if (!IsLocal) return;

        if (playerCam == null) playerCam = GameObject.FindWithTag("PlayerCam").GetComponent<CinemachineVirtualCamera>();

        if (playerCam != null && playerCam.Follow != transform)
        {
            playerCam.Follow = transform;
        }

    }
}
