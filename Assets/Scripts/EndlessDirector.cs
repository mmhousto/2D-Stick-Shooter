using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

// Runs Endless: a break, a wave, and again, until everybody is down. What is in the waves comes from EndlessRun.
// The server decides in coop, the others only get to see the wave they are in.
public class EndlessDirector : NetworkBehaviour
{
    private const float LOST_CHECK_SECONDS = 2f;
    private const float TIP_SECONDS = 7f;
    private const int TRIES = 12;
    private const int GROUP_SIZE = 5;

    // Everything on the wave panel. Kind and new enemy are places in the lists of the rules, or -1.
    public struct Status : INetworkSerializeByMemcpy
    {
        public int Wave;
        // How many are still to beat, 0 in a break
        public int Left;
        public int SecondsToNext;
        public int Kind;
        public int NewEnemy;
        public int IsBig;
    }

    public static EndlessDirector Instance { get; private set; }

    public EndlessRules rules;

    private readonly NetworkVariable<Status> status = new NetworkVariable<Status>();
    private Status soloStatus;
    private int tipShownIn;
    private HudPanel panel;
    private string shownText;

    // Only used by the server or a solo player
    private EndlessRun run;
    private Wave wave;
    private readonly List<EnemyAI> toSpawn = new List<EnemyAI>();
    private float untilNext;
    private float nextLostCheck;
    private float side;
    private int spawned;

    private static bool IsCoop => MainManager.players == MainManager.Players.Coop;
    private bool HasControl => IsCoop ? IsSpawned && IsServer : true;
    private Status Current => IsCoop ? status.Value : soloStatus;

    // The one that is going on, or the last one that was beaten
    public int WaveNumber => Current.Wave;

    private void Awake()
    {
        Instance = this;
        // For the messages, story levels have one of their own
        gameObject.AddComponent<ObjectiveDisplay>();
    }

    public override void OnDestroy()
    {
        if (Instance == this) Instance = null;
        base.OnDestroy();
    }

    private void Start()
    {
        untilNext = rules.secondsBeforeFirstWave;
    }

    private void Update()
    {
        if (HasControl) Direct();
        Show();
    }

    private void Direct()
    {
        // Nobody is here yet, or it is over
        if (EnemyPool.instance == null || !Health.Players.Any(player => !player.IsDead)) return;

        if (wave == null)
        {
            untilNext -= Time.deltaTime;
            if (untilNext <= 0f) StartWave();
        }
        else
        {
            SpawnNext();
            if (Time.time >= nextLostCheck) BringBackLost();
            if (toSpawn.Count + EnemyPool.instance.CountActive == 0)
            {
                wave = null;
                untilNext = rules.secondsBetweenWaves;
            }
        }
        Tell();
    }

    private void StartWave()
    {
        if (run == null)
        {
            int seed = rules.sameRun != 0 ? rules.sameRun : Random.Range(1, int.MaxValue);
            Debug.Log($"Endless run {seed}. Set Same Run in the Endless rules to this to play it again.");
            run = new EndlessRun(rules.waves, rules.enemies.Select(enemy => enemy.wave), seed);
        }

        wave = run.Next(Health.Players.Count);
        EnemyPool.instance.healthScale = wave.Health;
        toSpawn.AddRange(wave.Enemies.Select(enemy => rules.enemies[enemy].prefab));
        side = Random.Range(0f, 360f);
        spawned = 0;
        untilNext = 0f;
    }

    private void SpawnNext()
    {
        untilNext -= Time.deltaTime;
        if (toSpawn.Count == 0 || untilNext > 0f || EnemyPool.instance.CountActive >= MostAlive()) return;
        // Tried again in the next frame
        if (!TryFindPlace(out Vector3 position)) return;

        EnemyPool.instance.Spawn(toSpawn[0], position).Chase();
        toSpawn.RemoveAt(0);
        spawned++;
        if (wave.Pattern == WavePattern.Groups && spawned % GROUP_SIZE == 0) side = Random.Range(0f, 360f);
        untilNext = wave.SecondsBetweenEnemies;
    }

    private int MostAlive()
    {
        return Mathf.Max(1, Mathf.Min(rules.mostAlive, Mathf.RoundToInt(rules.aliveAtFirst + rules.alivePerWave * (wave.Number - 1))));
    }

    private float Direction()
    {
        switch (wave.Pattern)
        {
            case WavePattern.OneSide: return side + Random.Range(-35f, 35f);
            case WavePattern.TwoSides: return side + 180f * Random.Range(0, 2) + Random.Range(-25f, 25f);
            case WavePattern.Groups: return side + Random.Range(-12f, 12f);
            default: return Random.Range(0f, 360f);
        }
    }

    // Around one of the players, out of sight of all of them, and with a way to get there
    private bool TryFindPlace(out Vector3 position)
    {
        List<Health> living = Health.Players.Where(player => !player.IsDead).ToList();
        Vector3 center = living[Random.Range(0, living.Count)].transform.position;
        position = default;
        // Somebody who hugs a wall stands a bit outside of where enemies can walk
        if (!NavMesh.SamplePosition(center, out NavMeshHit goal, 2f, NavMesh.AllAreas)) return false;

        for (int i = 0; i < TRIES; i++)
        {
            // With a wall on that side any other side will do
            float angle = (i < TRIES / 3 ? Direction() : Random.Range(0f, 360f)) * Mathf.Deg2Rad;
            position = center + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(rules.closest, rules.farthest);
            if (!NavMesh.SamplePosition(position, out NavMeshHit hit, 1f, NavMesh.AllAreas)) continue;

            position = new Vector3(hit.position.x, hit.position.y, center.z);
            if (Nearest(living, position) < rules.closest - 1f) continue;

            NavMeshPath path = new NavMeshPath();
            if (NavMesh.CalculatePath(hit.position, goal.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete) return true;
        }
        return false;
    }

    private static float Nearest(List<Health> players, Vector3 position)
    {
        return players.Min(player => Vector2.Distance(player.transform.position, position));
    }

    // Nobody should have to search the whole arena for the last one, and none can get stuck forever
    private void BringBackLost()
    {
        nextLostCheck = Time.time + LOST_CHECK_SECONDS;
        List<Health> living = Health.Players.Where(player => !player.IsDead).ToList();
        foreach (EnemyAI enemy in EnemyPool.instance.Active.ToArray())
        {
            if (enemy.agent.isOnNavMesh && Nearest(living, enemy.transform.position) < rules.lost) continue;
            toSpawn.Add(enemy.sourcePrefab);
            EnemyPool.instance.Release(enemy);
        }
    }

    // Only writes what changed, or it would be sent every time
    private void Tell()
    {
        Status now = Current;
        if (wave != null)
        {
            now.Wave = wave.Number;
            now.Kind = wave.Kind;
            now.NewEnemy = wave.NewEnemy;
            now.IsBig = wave.IsBig ? 1 : 0;
        }
        now.Left = wave != null ? toSpawn.Count + EnemyPool.instance.CountActive : 0;
        now.SecondsToNext = wave == null ? Mathf.Max(1, Mathf.CeilToInt(untilNext)) : 0;

        if (now.Equals(Current)) return;
        if (IsCoop) status.Value = now;
        else soloStatus = now;
    }

    // Runs on every peer
    private void Show()
    {
        if (panel == null)
        {
            Canvas canvas = ObjectiveDisplay.FindHud();
            if (canvas == null) return;
            panel = HudPanel.Create(canvas.transform, "Wave", Vector2.up, Vector2.up, new Vector2(30f, -30f), 700f, 30f,
                canvas.GetComponentInChildren<TMPro.TextMeshProUGUI>(true)?.font);
        }

        Status now = Current;
        string text = "";
        if (now.Left > 0) text = $"{TitleOf(now)}\nZombies left: {now.Left}";
        else if (now.SecondsToNext > 0) text = (now.Wave > 0 ? $"Wave {now.Wave} cleared\n" : "") + $"Next wave in {now.SecondsToNext}";
        if (text != shownText)
        {
            shownText = text;
            panel.Show(text);
        }

        if (now.Left == 0 || now.NewEnemy < 0 || now.NewEnemy >= rules.enemies.Length || tipShownIn == now.Wave) return;
        tipShownIn = now.Wave;
        ObjectiveDisplay.ShowMessage(rules.enemies[now.NewEnemy].wave.tip, TIP_SECONDS);
    }

    private string TitleOf(Status now)
    {
        string title = $"Wave {now.Wave}";
        if (now.IsBig != 0) title = "Big " + title;
        return now.Kind >= 0 && now.Kind < rules.waves.kinds.Length ? $"{title}: {rules.waves.kinds[now.Kind].name}" : title;
    }
}
