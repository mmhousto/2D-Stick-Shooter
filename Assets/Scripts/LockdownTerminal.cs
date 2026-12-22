using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Using it sets off the alarm: the way out opens once every wave is dead
public class LockdownTerminal : InteractableObject
{
    private const float SECONDS_BEFORE_WAVE = 3f;
    private const float SECONDS_BETWEEN_ENEMIES = 0.3f;

    public RemoteDoor exit;
    public Transform[] spawnPoints = new Transform[0];
    [Tooltip("Enemies per wave for one player")]
    public int[] waves = new int[0];

    protected override void OnActivated()
    {
        Tint(Color.red);
        ObjectiveDisplay.ShowMessage("LOCKDOWN", 3f);
        if (HasControl) StartCoroutine(RunWaves());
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
                EnemyAI enemy = EnemyPool.instance.SpawnRandom(spawnPoints[i % spawnPoints.Length].position);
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
