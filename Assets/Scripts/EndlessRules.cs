using System;
using UnityEngine;

// What Endless is made of. Change the numbers in the Inspector (Assets/Endless).
[CreateAssetMenu(menuName = "ZombSquare/Endless Rules")]
public class EndlessRules : ScriptableObject
{
    [Serializable]
    public class Enemy
    {
        public EnemyAI prefab;
        public WaveEnemy wave = new WaveEnemy();
    }

    [Tooltip("0: every run is different. Any other number always gives the same run, to try something again.")]
    public int sameRun;
    [Tooltip("In the order they join. The first is there from the start.")]
    public Enemy[] enemies = new Enemy[0];
    public WaveRules waves = new WaveRules();

    [Header("Breaks")]
    public float secondsBeforeFirstWave = 6f;
    public float secondsBetweenWaves = 8f;

    [Header("Enemies at the same time")]
    public int aliveAtFirst = 10;
    public float alivePerWave = 1f;
    public int mostAlive = 35;

    [Header("Distance to the players, in tiles")]
    [Tooltip("Has to be out of sight")]
    public float closest = 13f;
    public float farthest = 16f;
    [Tooltip("Enemies that are farther behind come back in close by")]
    public float lost = 35f;
}
