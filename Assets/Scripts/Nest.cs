using System.Collections.Generic;
using UnityEngine;

// Zombies keep coming out of it as long as somebody is close, until it is shot to pieces.
[RequireComponent(typeof(Health))]
public class Nest : MonoBehaviour
{
    private const float SECONDS_BEFORE_FIRST = 2f;
    private const float SECONDS_BETWEEN = 5f;
    // Of its own, for one player. It waits until there is room.
    private const int MOST_ALIVE = 4;
    // With this many around in the whole level it waits, too
    private const int ENOUGH = 60;
    // Only that many of them give XP, so nobody can stand here and grow forever
    private const int WORTH_XP = 10;
    // How close to its room a player has to be, in tiles
    private const float MARGIN = 4f;
    private const float BEATS_PER_SECOND = 0.8f;

    // The nest itself is worth this much
    public const int XP = 30;

    [Tooltip("In the world. It works while a player is in there, or close to it.")]
    public Rect room;
    [Tooltip("Free tiles around it")]
    public Vector3[] exits = new Vector3[0];
    [Tooltip("The part that moves")]
    public Transform body;

    private readonly List<(EnemyAI enemy, int lives)> alive = new List<(EnemyAI, int)>();
    private float wait = SECONDS_BEFORE_FIRST;
    private int sent;
    // Each player is told once per level
    private static string toldIn;
    private float nextLook;

    private void Start()
    {
        SoundLoop.On(this, "nest", 0.8f, 13f);
    }

    private void Update()
    {
        // Breathes, so it is not taken for a piece of furniture. The collider stays as it is.
        body.localScale = Vector3.one * (1f + 0.04f * Mathf.Sin((Time.time + transform.position.x) * BEATS_PER_SECOND * 2f * Mathf.PI));

        if (Time.time >= nextLook)
        {
            nextLook = Time.time + 0.25f;
            Explain();
        }

        if (!InteractableObject.HasControl || !IsSomebodyNear()) return;
        wait -= Time.deltaTime;
        if (wait > 0f) return;

        // Enemies are reused, so one with another life is not the same anymore
        alive.RemoveAll(entry => entry.enemy == null || entry.enemy.Lives != entry.lives);
        if (alive.Count >= Encounter.ForTeam(MOST_ALIVE) || EnemyPool.instance.CountActive >= ENOUGH) return;

        wait = SECONDS_BETWEEN;
        EnemyAI enemy = EnemyPool.instance.SpawnRandom(exits[sent % exits.Length]);
        enemy.GivesXP = sent < WORTH_XP;
        enemy.Chase();
        alive.Add((enemy, enemy.Lives));
        sent++;
    }

    // Runs on every peer
    private void Explain()
    {
        Health player = Health.Local;
        if (toldIn == gameObject.scene.name || player == null || player.IsDead || !room.Contains((Vector2)player.transform.position)) return;
        toldIn = gameObject.scene.name;
        ObjectiveDisplay.ShowMessage("Zombies keep coming out of that nest. Shoot it to stop them.", 4f);
    }

    private bool IsSomebodyNear()
    {
        foreach (Health player in Health.Players)
        {
            if (player.IsDead) continue;
            Vector2 position = player.transform.position;
            if (position.x > room.xMin - MARGIN && position.x < room.xMax + MARGIN
                && position.y > room.yMin - MARGIN && position.y < room.yMax + MARGIN) return true;
        }
        return false;
    }
}
