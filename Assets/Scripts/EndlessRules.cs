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

    // Said when the way into a sector opens, and written on the door to it
    [Serializable]
    public class Look
    {
        [Tooltip("As in the rooms")]
        public string look;
        public string title;
        public string tip;
    }

    [Tooltip("0: every run is different. Any other number always gives the same run, to try something again.")]
    public int sameRun;
    [Tooltip("In the order they join. The first is there from the start.")]
    public Enemy[] enemies = new Enemy[0];
    public WaveRules waves = new WaveRules();

    [Header("Scrap")]
    public Sprite scrapPicture;
    public ScrapRules scrap = new ScrapRules();

    public Look[] looks = new Look[0];

    [Header("Bosses")]
    [Tooltip("At the end of each sector, one after the other, then from the start again")]
    public BossSquare[] bosses = new BossSquare[0];
    [Tooltip("Times the scrap for clearing an area")]
    public int scrapForBoss = 3;
    [Tooltip("The same for the first area behind a door that promises more scrap")]
    public int scrapBehindDoor = 2;

    [Header("Lockdown")]
    [Tooltip("From using the terminal until the door shuts")]
    public float secondsBeforeLockdown = 5f;
    public float secondsBetweenWaves = 3f;
    [Tooltip("Zombies at the same time, also in the rooms before")]
    public int mostAlive = 40;
}
