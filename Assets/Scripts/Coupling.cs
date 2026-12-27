using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

// Holds two cars together. Shot from the front one, everything behind it stays behind, with everybody in it.
// The door ahead only opens once the weight is off.
public class Coupling : InteractableObject
{
    private const float SECONDS_OF_WARNING = 1.5f;
    // From then until the way ahead is open
    private const float SECONDS_TO_OPEN = 1.2f;
    private const float SECONDS_TO_LEAVE = 4f;
    // Tiles per second, every second
    private const float FALLS_BACK = 6f;

    [Tooltip("In the world: where the part behind ends")]
    public float cut;
    [Tooltip("Everything that stands in the part behind")]
    public Transform behind;
    public Tilemap walls;
    [Tooltip("Shuts between the cars. Inactive until then.")]
    public GameObject shutter;
    [Tooltip("The door ahead")]
    public GameObject door;
    [Tooltip("Where everybody is brought who would stay behind")]
    public Rect ahead;

    private bool isShut;
    private bool hasLeft;
    private float nextLook;

    // Shot at, not used with Interact
    protected override bool CanInteract() => false;

    // Call on the machine that detected the hit
    public void Strike()
    {
        if (WasUsed) return;
        if (Health.Local == null || Health.Local.transform.position.x < cut)
            ObjectiveDisplay.ShowMessage("Get past the coupling first. Then shoot it.", 3f);
        else ActivateForEveryone();
    }

    // The whole time after that: players come back to life where they died
    private void Update()
    {
        if (!isShut) return;
        BringAlong();
        if (HasControl && hasLeft && Time.time >= nextLook)
        {
            nextLook = Time.time + 1f;
            LoseStragglers();
        }
    }

    // One that was shot on the way may have split into two
    private void LoseStragglers()
    {
        foreach (EnemyAI enemy in EnemyPool.instance.Active.ToArray())
            if (enemy.transform.position.x < cut) EnemyPool.instance.Release(enemy);
    }

    // Each machine moves its own player
    private void BringAlong()
    {
        Health player = Health.Local;
        if (player == null || player.IsDead || player.transform.position.x >= cut) return;
        Vector3 position = player.transform.position;
        player.transform.position = new Vector3(ahead.xMin + 1f, Mathf.Clamp(position.y, ahead.yMin + 1f, ahead.yMax - 1f), position.z);
    }

    protected override void OnActivated()
    {
        StartCoroutine(Leave());
    }

    private IEnumerator Leave()
    {
        ObjectiveDisplay.ShowMessage("The coupling is coming loose!", SECONDS_OF_WARNING + 1f);
        Vector3 place = transform.localPosition;
        Sounds.Play("clang", transform.position);
        for (float time = 0f; time < SECONDS_OF_WARNING; time += Time.deltaTime)
        {
            transform.localPosition = place + new Vector3(Mathf.Sin(time * 50f) * 0.05f, 0f);
            yield return null;
        }
        transform.localPosition = place;

        isShut = true;
        BringAlong();
        shutter.SetActive(true);
        Sounds.Play("container", transform.position);
        LevelNavMesh.Rebuild();
        Silence();
        List<(EnemyAI enemy, int lives)> passengers = HasControl ? TakePassengers() : new List<(EnemyAI, int)>();
        Transform hull = TakeWalls();

        bool isOpen = false;
        for (float time = 0f; time < SECONDS_TO_LEAVE; time += Time.deltaTime)
        {
            Vector3 step = Vector3.left * (FALLS_BACK * time * Time.deltaTime);
            behind.position += step;
            hull.position += step;
            foreach ((EnemyAI enemy, int lives) in passengers)
                if (enemy != null && enemy.Lives == lives) enemy.transform.position += step;
            if (!isOpen && time >= SECONDS_TO_OPEN)
            {
                isOpen = true;
                OpenDoor(door);
            }
            yield return null;
        }
        // Out of sight. No kills, and no XP: they are somebody else's problem now.
        foreach ((EnemyAI enemy, int lives) in passengers)
            if (enemy != null && enemy.Lives == lives) EnemyPool.instance.Release(enemy);
        hasLeft = true;
        Destroy(hull.gameObject);
        // Not destroyed: the results still count what was found back there
        behind.gameObject.SetActive(false);
    }

    // Nobody appears back there anymore
    private void Silence()
    {
        foreach (Encounter room in behind.GetComponentsInChildren<Encounter>()) room.enabled = false;
        foreach (Nest nest in behind.GetComponentsInChildren<Nest>()) nest.enabled = false;
        foreach (SleepingZombie sleeper in behind.GetComponentsInChildren<SleepingZombie>())
        {
            sleeper.StopAllCoroutines();
            sleeper.enabled = false;
        }
        foreach (SideDoor side in behind.GetComponentsInChildren<SideDoor>())
        {
            side.StopAllCoroutines();
            side.enabled = false;
        }
    }

    // Server in coop, local in solo. They stay on their car, and can still be shot at.
    private List<(EnemyAI enemy, int lives)> TakePassengers()
    {
        List<(EnemyAI enemy, int lives)> passengers = new List<(EnemyAI, int)>();
        foreach (EnemyAI enemy in EnemyPool.instance.Active.ToArray())
        {
            if (enemy.transform.position.x >= cut) continue;
            // These move and blow up by themselves
            if (enemy.TryGetComponent(out BlastSquare _))
            {
                EnemyPool.instance.Release(enemy);
                continue;
            }
            enemy.agent.enabled = false;
            passengers.Add((enemy, enemy.Lives));
        }
        return passengers;
    }

    // The walls of the whole train are one tilemap, so those behind move over to their own
    private Transform TakeWalls()
    {
        Tilemap hull = new GameObject("Hull").AddComponent<Tilemap>();
        hull.transform.SetParent(walls.transform.parent, false);
        hull.transform.SetPositionAndRotation(walls.transform.position, walls.transform.rotation);
        hull.tileAnchor = walls.tileAnchor;
        TilemapRenderer look = hull.gameObject.AddComponent<TilemapRenderer>(), old = walls.GetComponent<TilemapRenderer>();
        look.sharedMaterial = old.sharedMaterial;
        look.sortingLayerID = old.sortingLayerID;
        look.sortingOrder = old.sortingOrder;
        foreach (Vector3Int cell in walls.cellBounds.allPositionsWithin)
        {
            if (!walls.HasTile(cell) || walls.GetCellCenterWorld(cell).x >= cut) continue;
            hull.SetTile(cell, walls.GetTile(cell));
            walls.SetTile(cell, null);
        }
        return hull.transform;
    }
}
