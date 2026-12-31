using System.Collections.Generic;
using System.Linq;

using TMPro;
using Unity.Collections;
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
    private HudPanel spectatingPanel;
    private string spectatingText = "";

    // The server fills it in before spawning the player, already cleaned
    [System.NonSerialized] public string nameAtStart = "";
    private readonly NetworkVariable<FixedString64Bytes> playerName = new NetworkVariable<FixedString64Bytes>();

    // Who it is in the room, see NetworkGameManager.IsFreeRoomId. Empty when that is not known.
    [System.NonSerialized] public string roomIdAtStart = "";
    private readonly NetworkVariable<FixedString64Bytes> roomId = new NetworkVariable<FixedString64Bytes>();
    // Of this level, counted by the server
    private readonly NetworkVariable<int> kills = new NetworkVariable<int>(), deaths = new NetworkVariable<int>();

    public string RoomId => IsSpawned ? roomId.Value.ToString() : roomIdAtStart;
    public int Kills => IsSpawned ? kills.Value : NetworkGameManager.Instance.SoloKills;
    public int Deaths => IsSpawned ? deaths.Value : NetworkGameManager.Instance.SoloDeaths;

    // Server only
    public void SetStats(int killed, int died)
    {
        kills.Value = killed;
        deaths.Value = died;
    }

    // What this player looks like. Only numbers of parts, and those that do not exist are left out, see AvatarLook.
    private readonly NetworkVariable<ulong> look = new NetworkVariable<ulong>(new AvatarLook().Pack(),
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    private PlayerAvatar avatar;

    // For the HUD of everybody
    public string DisplayName { get; private set; } = "Player";

    // Only what the prefab shows, some sprites are hidden on purpose
    private List<Renderer> visibleRenderers;
    private List<Light2D> visibleLights;

    private bool IsLocal => MainManager.players == MainManager.Players.Solo || IsLocalPlayer;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            playerName.Value = nameAtStart;
            roomId.Value = roomIdAtStart;
        }
        playerName.OnValueChanged += OnNameChanged;
        OnNameChanged(default, playerName.Value);
        if (IsLocalPlayer) look.Value = OwnAvatar.Look.Pack();
        look.OnValueChanged += OnLookChanged;
        OnLookChanged(0, look.Value);
    }

    public override void OnNetworkDespawn()
    {
        playerName.OnValueChanged -= OnNameChanged;
        look.OnValueChanged -= OnLookChanged;
    }

    // Comes from another machine, so it is cleaned here too
    private void OnNameChanged(FixedString64Bytes previous, FixedString64Bytes current)
    {
        string clean = LevelStats.CleanName(current.ToString());
        DisplayName = clean != "" ? clean : $"Player {OwnerClientId + 1}";
    }

    private void OnLookChanged(ulong previous, ulong current) => avatar.Show(AvatarLook.Unpack(current));

    private void Awake()
    {
        health = GetComponent<Health>();
        input = GetComponent<GetPlayerInput>();
        // It stays when the player is down, so it is not one of those below. Turns the plain circle of the prefab off.
        avatar = gameObject.AddComponent<PlayerAvatar>();
        visibleRenderers = GetComponentsInChildren<Renderer>(true).Where(r => r.enabled && !avatar.Has(r)).ToList();
        visibleLights = GetComponentsInChildren<Light2D>(true).Where(l => l.enabled).ToList();
        gameObject.AddComponent<SurroundingLight>();
        gameObject.AddComponent<Footsteps>();
    }

    // PlayerInput is disabled on the prefab. It claims the keyboard and gamepads when enabled,
    // so a remote player spawning first would leave the local player without any device.
    private void Start()
    {
        if (!IsLocal) return;
        if (!IsSpawned) avatar.Show(OwnAvatar.Look);
        PlayerInput playerInput = GetComponent<PlayerInput>();
        playerInput.enabled = true;
        Controls.Use(playerInput);
    }

    private void Update()
    {
        if (!IsLocal) return;

        if (input.isShowingLeaderboard)
        {
            input.isShowingLeaderboard = false;
            Leaderboard.Switch();
        }

        UpdateSpectating();
        ShowSpectating();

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
        avatar.SetDown(!alive);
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

    // Who the camera follows, and how to see somebody else
    private void ShowSpectating()
    {
        string text = "";
        if (spectated != null)
        {
            text = $"Spectating {spectated.GetComponent<PlayerManager>().DisplayName}";
            if (Health.Players.Count(p => p != health && !p.IsDead) > 1)
                text += "\n" + Glyphs.Sign(Controls.UsingGamepad ? "<Gamepad>/dpad/left" : "<Keyboard>/leftArrow", "Left") + " or "
                    + Glyphs.Sign(Controls.UsingGamepad ? "<Gamepad>/dpad/right" : "<Keyboard>/rightArrow", "Right") + " to switch players";
        }
        if (text == spectatingText) return;

        if (spectatingPanel == null)
        {
            Canvas canvas = ObjectiveDisplay.FindHud();
            if (canvas == null) return;
            // Where the interact prompt is, a dead player never gets that one
            spectatingPanel = HudPanel.Create(canvas.transform, "Spectating", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 28f), 860f, 20f);
        }
        spectatingText = text;
        spectatingPanel.Show(text);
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
        if (PauseManager.isPaused || Leaderboard.IsOpen) step = 0;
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
