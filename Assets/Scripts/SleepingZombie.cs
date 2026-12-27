using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Lies in a bed until something wakes it: gunfire or an explosion close by, or a player right next to the bed.
// Only a picture until then, the enemy appears when it gets up.
public class SleepingZombie : InteractableObject
{
    // How far noise reaches, in tiles, also through walls
    public const float GUNFIRE = 6f;
    public const float EXPLOSION = 10f;

    private const float NOTICES_PLAYER = 1.75f;
    private const float CHECK_INTERVAL = 0.2f;
    private const float SECONDS_TO_GET_UP = 0.7f;

    private static readonly List<SleepingZombie> asleep = new List<SleepingZombie>();

    [Tooltip("Empty: the standard enemy")]
    public EnemyAI enemy;

    private float nextCheck;
    private SoundLoop snoring;

    // It wakes up by itself, there is nothing to use
    protected override bool CanInteract() => false;

    private void OnEnable()
    {
        asleep.Add(this);
    }

    private void OnDisable()
    {
        asleep.Remove(this);
    }

    private void Start()
    {
        snoring = SoundLoop.On(this, "snore", 0.35f, 9f);
    }

    // Can be called on every peer, the server decides in coop
    public static void Hear(Vector2 noise, float radius)
    {
        if (!HasControl) return;
        FuseBox.Hear(noise);
        // Backwards, waking up takes them off the list
        for (int i = asleep.Count - 1; i >= 0; i--)
            if (asleep[i].IsWithin(noise, radius)) asleep[i].ActivateForEveryone();
    }

    private bool IsWithin(Vector2 position, float radius)
    {
        return ((Vector2)transform.position - position).sqrMagnitude <= radius * radius;
    }

    private void Update()
    {
        if (!HasControl || Time.time < nextCheck || !asleep.Contains(this)) return;
        nextCheck = Time.time + CHECK_INTERVAL;

        foreach (Health player in Health.Players)
        {
            if (player.IsDead || !IsWithin(player.transform.position, NOTICES_PLAYER)) continue;
            ActivateForEveryone();
            return;
        }
    }

    protected override void OnActivated()
    {
        asleep.Remove(this);
        StartCoroutine(GetUp());
        if (snoring != null) snoring.IsOn = false;
        Sounds.Play("sleeper-wakes", transform.position, 0.6f);
    }

    // A moment to react
    private IEnumerator GetUp()
    {
        Vector3 bed = transform.localPosition;
        for (float time = 0f; time < SECONDS_TO_GET_UP; time += Time.deltaTime)
        {
            transform.localPosition = bed + new Vector3(Mathf.Sin(time * 60f) * 0.04f, 0f);
            yield return null;
        }
        GetComponent<SpriteRenderer>().enabled = false;
        if (!HasControl) yield break;

        Vector3 position = transform.position;
        if (NavMesh.SamplePosition(position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            position = new Vector3(hit.position.x, hit.position.y, position.z);
        EnemyPool.instance.Spawn(enemy != null ? enemy : EnemyPool.instance.enemyPrefab, position).Chase();
    }
}
