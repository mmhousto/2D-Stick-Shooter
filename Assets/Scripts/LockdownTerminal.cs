using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Using it sets off the alarm: the way in shuts, and both doors open once every wave is dead
public class LockdownTerminal : InteractableObject
{
    private const float SECONDS_BEFORE_WAVE = 3f;
    private const float SECONDS_BETWEEN_ENEMIES = 0.3f;
    // Every how many enemies the special one comes
    private const int SPECIAL_EVERY = 4;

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

    protected override void OnActivated()
    {
        ObjectiveDisplay.ShowMessage("LOCKDOWN", 3f);
        if (entrance != null)
        {
            BringInside();
            entrance.SetActive(true);
            LevelNavMesh.Rebuild();
        }
        if (HasControl) StartCoroutine(RunWaves());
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

    private IEnumerator RunWaves()
    {
        List<(EnemyAI enemy, int lives)> alive = new List<(EnemyAI, int)>();
        foreach (int wave in waves)
        {
            yield return new WaitForSeconds(SECONDS_BEFORE_WAVE);

            int count = Encounter.ForTeam(wave);
            for (int i = 0; i < count; i++)
            {
                Vector3 position = spawnPoints[i % spawnPoints.Length].position;
                bool isSpecial = specialEnemy != null && i % SPECIAL_EVERY == SPECIAL_EVERY - 1;
                EnemyAI enemy = isSpecial ? EnemyPool.instance.Spawn(specialEnemy, position) : EnemyPool.instance.SpawnRandom(position);
                enemy.Chase();
                alive.Add((enemy, enemy.Lives));
                yield return new WaitForSeconds(SECONDS_BETWEEN_ENEMIES);
            }

            while (alive.Count > 0)
            {
                alive.RemoveAll(entry => entry.enemy == null || entry.enemy.Lives != entry.lives);
                yield return null;
            }
        }
        exit.ActivateForEveryone();
    }
}
