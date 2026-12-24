using System.Collections.Generic;
using System.Linq;

using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class PlayerManager : NetworkBehaviour
{

    private Unity.Cinemachine.CinemachineVirtualCamera playerCam;
    private Health health;
    private GetPlayerInput input;
    private Health spectated;
    private bool isAlive = true;

    // Only what the prefab shows, some sprites are hidden on purpose
    private List<Renderer> visibleRenderers;
    private List<Light2D> visibleLights;

    private bool IsLocal => MainManager.players == MainManager.Players.Solo || IsLocalPlayer;

    private void Awake()
    {
        health = GetComponent<Health>();
        input = GetComponent<GetPlayerInput>();
        visibleRenderers = GetComponentsInChildren<Renderer>(true).Where(r => r.enabled).ToList();
        visibleLights = GetComponentsInChildren<Light2D>(true).Where(l => l.enabled).ToList();
    }

    // PlayerInput is disabled on the prefab. It claims the keyboard and gamepads when enabled,
    // so a remote player spawning first would leave the local player without any device.
    private void Start()
    {
        if (!IsLocal) return;
        PlayerInput playerInput = GetComponent<PlayerInput>();
        playerInput.enabled = true;
        Controls.Use(playerInput);
    }

    private void Update()
    {
        if (!IsLocal) return;

        UpdateSpectating();

        if (playerCam == null) playerCam = GameObject.FindWithTag("PlayerCam").GetComponent<Unity.Cinemachine.CinemachineVirtualCamera>();

        Transform target = spectated != null ? spectated.transform : transform;
        if (playerCam != null && playerCam.Follow != target)
        {
            playerCam.Follow = target;
        }

    }

    // Runs on every peer. The object stays active so its data, position, pause menu and spectating survive death.
    public void SetAlive(bool alive)
    {
        if (isAlive == alive) return;
        isAlive = alive;

        foreach (Renderer visible in visibleRenderers) visible.enabled = alive;
        foreach (Light2D visible in visibleLights) visible.enabled = alive;
        foreach (EnemySpawner spawner in GetComponentsInChildren<EnemySpawner>(true)) spawner.enabled = alive;
        GetComponent<Collider2D>().enabled = alive;
        GetComponent<PlayerMovement>().enabled = alive;
        GetComponent<PlayerShoot>().enabled = alive;
        GetComponent<PlayerWeapons>().enabled = alive;

        if (!IsLocal) return;

        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        GetComponent<PlayerInput>().SwitchCurrentActionMap(alive ? "Player" : "Dead");
        input.ClearInput();
        spectated = null;
    }

    private void UpdateSpectating()
    {
        int step = (input.isNext ? 1 : 0) - (input.isPrev ? 1 : 0);
        input.isNext = false;
        input.isPrev = false;

        if (isAlive)
        {
            spectated = null;
            return;
        }

        bool lostTarget = spectated == null || spectated.IsDead;
        if (PauseManager.isPaused) step = 0;
        if (!lostTarget && step == 0) return;

        List<Health> alive = Health.Players.Where(p => p != health && !p.IsDead).OrderBy(p => p.OwnerClientId).ToList();
        if (alive.Count == 0)
        {
            spectated = null;
            return;
        }

        int index = alive.IndexOf(spectated);
        spectated = index < 0 ? alive[0] : alive[(index + step + alive.Count) % alive.Count];
    }
}
