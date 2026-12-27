using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Using it sets off the alarm: the way in shuts, and both doors open once every wave is dead, or the boss is down
public class LockdownTerminal : InteractableObject
{
    private const float SECONDS_BEFORE_WAVE = 3f;
    private const float SECONDS_BETWEEN_ENEMIES = 0.3f;
    // Every how many enemies the special one comes
    private const int SPECIAL_EVERY = 4;
    // A big wave of a full team comes in as fast as room is made, so it stays playable and smooth
    private const int MOST_ALIVE = 40;
    private const float ALARM_SPEED = 2.5f;
    private const float SECONDS_AFTER_BOSS = 3f;
    // The light goes on until the end, nobody wants to hear a siren for that long
    private const float SECONDS_OF_SIREN = 9f;

    public RemoteDoor exit;
    [Tooltip("The door that shuts behind the team. Inactive until the lockdown starts, the exit opens it again.")]
    public GameObject entrance;
    [Tooltip("The inside of the locked room")]
    public Rect room;
    public Transform[] spawnPoints = new Transform[0];
    [Tooltip("Enemies per wave for one player")]
    public int[] waves = new int[0];
    [Tooltip("Optional: the enemy this level introduces, sent in between the others")]
    public EnemyAI specialEnemy;
    [Tooltip("Optional: it wakes up, and one wave comes with each of its phases")]
    public BossSquare boss;
    public Transform bossSpawn;

    protected override void OnActivated()
    {
        ObjectiveDisplay.ShowMessage(boss == null ? "LOCKDOWN" : boss.isFinal ? $"{boss.displayName} WAS NEVER DEAD" : $"{boss.displayName} IS AWAKE", 3f);
        if (entrance != null)
        {
            BringInside();
            entrance.SetActive(true);
            Sounds.Play("door", Sounds.MiddleOf(entrance), 0.8f, 0.7f);
            LevelNavMesh.Rebuild();
        }
        StartCoroutine(FlashAlarm());
        if (HasControl) StartCoroutine(boss != null ? RunBoss() : RunWaves());
    }

    // The whole time, because players come back to life where they died, which can be on the other side of the door
    private void Update()
    {
        if (entrance != null && entrance.activeSelf) BringInside();
    }

    // Nobody can be left outside: the fight could never end if the players inside died. Each machine moves its own player.
    private void BringInside()
    {
        Health player = Health.Local;
        if (player == null || player.IsDead) return;

        Vector3 position = player.transform.position;
        if (room.Contains(new Vector2(position.x, position.y))) return;

        // One tile away from the walls, the closest spot to where the player was
        player.transform.position = new Vector3(
            Mathf.Clamp(position.x, room.xMin + 1f, room.xMax - 1f),
            Mathf.Clamp(position.y, room.yMin + 1f, room.yMax - 1f),
            position.z);
    }

    // Runs on every peer, until the doors open again
    private IEnumerator FlashAlarm()
    {
        Light2D alarm = new GameObject("Alarm").AddComponent<Light2D>();
        alarm.transform.SetParent(transform, false);
        alarm.transform.position = new Vector3(room.center.x, room.center.y, transform.position.z);
        alarm.lightType = Light2D.LightType.Point;
        alarm.color = new Color(1f, 0.1f, 0.05f);
        alarm.pointLightOuterRadius = room.size.magnitude * 0.6f;
        SoundLoop siren = SoundLoop.On(alarm, "alarm", 0.4f, 20f, ear => Sounds.Closest(room, ear));
        AudioManager.Play(boss == null ? AudioManager.Moment.Fight : boss.isFinal ? AudioManager.Moment.FinalBoss : AudioManager.Moment.Boss);
        float quietFrom = Time.time + SECONDS_OF_SIREN;

        while (exit != null && !exit.WasUsed)
        {
            // Swells slowly, far from what is a risk for people who react to flashing lights
            float swell = GameSettings.ReduceFlashes.IsOn ? 0.5f : (1f - Mathf.Cos(Time.time * ALARM_SPEED)) / 2f;
            alarm.intensity = Mathf.Lerp(0.1f, 0.7f, swell);
            siren.IsOn = Time.time < quietFrom;
            yield return null;
        }
        Destroy(alarm.gameObject);
        AudioManager.Play(AudioManager.Moment.Usual);
    }

    private IEnumerator RunWaves()
    {
        List<(EnemyAI enemy, int lives)> alive = new List<(EnemyAI, int)>();
        foreach (int wave in waves)
        {
            yield return new WaitForSeconds(SECONDS_BEFORE_WAVE);

            yield return SendWave(wave, alive);
            while (CountLiving(alive) > 0) yield return null;
        }
        exit.ActivateForEveryone();
    }

    private IEnumerator SendWave(int wave, List<(EnemyAI enemy, int lives)> alive)
    {
        int count = Encounter.ForTeam(wave);
        for (int i = 0; i < count; i++)
        {
            Vector3 position = spawnPoints[i % spawnPoints.Length].position;
            bool isSpecial = specialEnemy != null && i % SPECIAL_EVERY == SPECIAL_EVERY - 1;
            EnemyAI enemy = isSpecial ? EnemyPool.instance.Spawn(specialEnemy, position) : EnemyPool.instance.SpawnRandom(position);
            enemy.Chase();
            alive.Add((enemy, enemy.Lives));
            yield return new WaitForSeconds(SECONDS_BETWEEN_ENEMIES);
            while (CountLiving(alive) >= MOST_ALIVE) yield return null;
        }
    }

    private IEnumerator RunBoss()
    {
        yield return new WaitForSeconds(SECONDS_BEFORE_WAVE);
        BossSquare awake = EnemyPool.instance.Spawn(boss.GetComponent<EnemyAI>(), bossSpawn.position).GetComponent<BossSquare>();
        awake.Begin(room);

        List<(EnemyAI enemy, int lives)> alive = new List<(EnemyAI, int)>();
        List<Coroutine> sending = new List<Coroutine>();
        int sent = 0;
        while (!awake.IsDown)
        {
            if (sent <= awake.Phase && sent < waves.Length) sending.Add(StartCoroutine(SendWave(waves[sent++], alive)));
            yield return null;
        }

        // No more of them, but those that are here go on
        foreach (Coroutine wave in sending) StopCoroutine(wave);
        yield return new WaitForSeconds(SECONDS_AFTER_BOSS);
        exit.ActivateForEveryone();
    }

    // Forgets the dead. Enemies are reused, so one with another life is not the same anymore.
    private static int CountLiving(List<(EnemyAI enemy, int lives)> alive)
    {
        alive.RemoveAll(entry => entry.enemy == null || entry.enemy.Lives != entry.lives);
        return alive.Count;
    }
}
