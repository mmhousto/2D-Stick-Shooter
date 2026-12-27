using System;
using System.Linq;
using UnityEngine;

// The steps of one player, and the landing after a jump. Works by where the player is, so it is the same for teammates.
// Water has a sound of its own, see Water.
public class Footsteps : MonoBehaviour
{
    private const float TILES_PER_STEP = 1.7f;
    // More than that in one frame is no walking: brought back, or pulled inside
    private const float FARTHEST = 1f;
    // A jump goes towards the camera
    private const float OFF_THE_GROUND = 0.1f;
    private const float VOLUME = 0.2f;

    // What the builder calls the floor pictures of a level
    private const string FLOORS = "Floors";
    private static readonly string[] METAL = { "FloorMetal", "FloorSteel", "FloorGangway", "FloorCage", "FloorFreight", "FloorTrain", "FloorNose", "FloorOpen", "FloorVault" };

    private Health health;
    private SpriteRenderer[] metalFloors = new SpriteRenderer[0];
    private Vector2 last;
    private float ground;
    private float walked;
    private bool wasInTheAir;

    private void Start()
    {
        health = GetComponent<Health>();
        last = transform.position;
        ground = transform.position.z;
        GameObject floors = GameObject.Find(FLOORS);
        if (floors != null)
            metalFloors = floors.GetComponentsInChildren<SpriteRenderer>()
                .Where(floor => floor.sprite != null && Array.IndexOf(METAL, floor.sprite.name) >= 0).ToArray();
    }

    private void Update()
    {
        Vector2 position = transform.position;
        float step = Vector2.Distance(position, last);
        last = position;

        bool isInTheAir = transform.position.z < ground - OFF_THE_GROUND;
        bool hasLanded = wasInTheAir && !isInTheAir;
        wasInTheAir = isInTheAir;
        // Who dies in a jump is put back on the ground
        if (health.IsDead || isInTheAir || step > FARTHEST) return;

        bool isInWater = Water.SpeedAt(position) < 1f;
        if (hasLanded)
        {
            walked = 0f;
            Sounds.Play(isInWater ? "wade" : "land", position, 0.4f);
            return;
        }

        walked += step;
        if (walked < TILES_PER_STEP) return;
        walked = 0f;
        if (!isInWater) Sounds.Play(IsOnMetal(position) ? "step-metal" : "step", position, VOLUME);
    }

    private bool IsOnMetal(Vector2 position)
    {
        foreach (SpriteRenderer floor in metalFloors)
        {
            if (floor == null) continue;
            Bounds area = floor.bounds;
            if (position.x > area.min.x && position.x < area.max.x && position.y > area.min.y && position.y < area.max.y) return true;
        }
        return false;
    }
}
