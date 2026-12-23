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

    private Slider slowMoMeter;
    public float slowMoValue;
    private const float START_SLOW_MO = 1.5f;
    private float maxSlowMo => START_SLOW_MO * RunProgress.SlowMo;
    private GetPlayerInput playerInput;
    private Coroutine endSlowMo;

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
    }

    private void OnDisable()
    {
        SetActive(false);
    }

    private void Update()
    {
        if (!IsLocal || playerInput == null) return;

        if (playerInput.isAutoMoving && slowMoValue > 0)
        {
            slowMoValue -= Time.deltaTime * 2;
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
        if (local != null) local.ApplyUpgrade();
        UpgradeManager.UpgradeChosen();
    }

    private void ApplyUpgrade()
    {
        RunProgress.ImproveSlowMo();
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
