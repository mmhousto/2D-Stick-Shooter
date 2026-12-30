using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

// Slow motion is shared: while any player uses it, every peer runs at the same reduced speed
public class SlowMo : NetworkBehaviour
{
    private static readonly HashSet<SlowMo> activeUsers = new HashSet<SlowMo>();
    private static SlowMo local;

    public static bool AnyActive => activeUsers.Count > 0;

    private NetworkVariable<bool> isSlowing = new NetworkVariable<bool>(false,
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    // How full the meter is, for the team list of the others. In steps, so it is not sent every frame.
    private const byte METER_STEPS = 20;
    private NetworkVariable<byte> meterSteps = new NetworkVariable<byte>(METER_STEPS,
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    private Slider slowMoMeter;
    public float slowMoValue;
    private const float START_SLOW_MO = 1.5f;
    private float maxSlowMo => START_SLOW_MO * RunProgress.SlowMo;
    private GetPlayerInput playerInput;
    private Coroutine endSlowMo;
    private SoundLoop pulse;
    // Not yet counted for the achievement
    private float secondsUsed;

    public float PartLeft => IsLocal ? Mathf.Clamp01(slowMoValue / maxSlowMo) : Mathf.Clamp01((float)meterSteps.Value / METER_STEPS);
    private bool IsLocal => MainManager.players == MainManager.Players.Solo || IsLocalPlayer;

    public override void OnNetworkSpawn()
    {
        isSlowing.OnValueChanged += OnSlowingChanged;
        SetActive(isSlowing.Value);
    }

    public override void OnNetworkDespawn()
    {
        isSlowing.OnValueChanged -= OnSlowingChanged;
    }

    // Start is called before the first frame update
    void Start()
    {
        if (!IsLocal) return;
        local = this;
        playerInput = GetComponent<GetPlayerInput>();
        slowMoMeter = GameObject.FindWithTag("SlowMo").GetComponent<Slider>();
        slowMoValue = maxSlowMo;
        slowMoMeter.maxValue = maxSlowMo;
        slowMoMeter.value = slowMoValue;
        // Wherever the camera is
        pulse = SoundLoop.On(this, "slow-motion", 0.8f, 1f, ear => ear);
        pulse.StartsOver = true;
        pulse.IsOn = false;
    }

    private void OnDisable()
    {
        SetActive(false);
    }

    private void Update()
    {
        if (!IsLocal || playerInput == null) return;
        // Also when a teammate started it, everybody is slow then
        pulse.IsOn = AnyActive;

        if (playerInput.isAutoMoving && slowMoValue > 0)
        {
            slowMoValue -= Time.deltaTime * 2;
            if (!GameTime.IsFrozen) secondsUsed += Time.unscaledDeltaTime;
            if (secondsUsed >= 1f)
            {
                Achievements.Add("bullet-time");
                secondsUsed = 0f;
            }
            slowMoMeter.value = slowMoValue;
        }
        else if (playerInput.isAutoMoving == false && slowMoValue < maxSlowMo && endSlowMo == null)
        {
            endSlowMo = StartCoroutine(StartRegenSlowMo());
        }

        if (slowMoValue <= 0)
        {
            slowMoValue = 0;
            playerInput.isAutoMoving = false;
        }

        if (IsSpawned) meterSteps.Value = (byte)Mathf.RoundToInt(PartLeft * METER_STEPS);
        if (!IsSpawned)
            SetActive(playerInput.isAutoMoving);
        else if (isSlowing.Value != playerInput.isAutoMoving)
            isSlowing.Value = playerInput.isAutoMoving;
    }

    private void OnSlowingChanged(bool previous, bool current)
    {
        SetActive(current);
    }

    private void SetActive(bool active)
    {
        bool changed = active ? activeUsers.Add(this) : activeUsers.Remove(this);
        if (changed) GameTime.Refresh();
    }

    // Hooked to the upgrade menu, whose buttons reference the disabled scene player
    public void IncreaseMaxSlowMo()
    {
        Improve();
        UpgradeManager.UpgradeChosen();
    }

    // For the player on this machine
    public static void Improve()
    {
        RunProgress.ImproveSlowMo();
        if (local != null) local.FillUp();
    }

    private void FillUp()
    {
        slowMoValue = maxSlowMo;
        slowMoMeter.maxValue = maxSlowMo;
        slowMoMeter.value = slowMoValue;
    }

    IEnumerator StartRegenSlowMo()
    {
        yield return new WaitForSeconds(5f);
        while (slowMoValue < maxSlowMo && playerInput.isAutoMoving == false)
        {
            slowMoValue += Time.deltaTime;
            slowMoMeter.value = slowMoValue;
            yield return null;
        }

        endSlowMo = null;
    }

}
