using UnityEngine;

// What rushes by outside. One picture that repeats, kept around the camera, so it never ends.
public class Landscape : MonoBehaviour
{
    // In tiles per second. Slow for people who react badly to it.
    private const float SPEED = 46f, CALM_SPEED = 7f;
    // What is left of it at the end of the fight for the brakes, and how fast it gets there
    private const float BRAKING = 0.25f;
    private const float SECONDS_TO_BRAKE = 45f, SECONDS_TO_STOP = 4f;

    [Tooltip("Repeats sideways, wider than the screen by at least one picture")]
    public SpriteRenderer picture;
    [Tooltip("The width of the picture before it repeats, in tiles")]
    public float period = 8f;
    [Tooltip("Optional: the train slows down once this was used, and stops when its door opens")]
    public LockdownTerminal brakes;

    private float speed = 1f;
    private float way;

    private void LateUpdate()
    {
        float goal = 1f, seconds = SECONDS_TO_BRAKE;
        if (brakes != null && brakes.WasUsed)
        {
            bool isOver = brakes.exit.WasUsed;
            goal = isOver ? 0f : BRAKING;
            if (isOver) seconds = SECONDS_TO_STOP;
        }
        speed = Mathf.MoveTowards(speed, goal, Time.deltaTime / seconds);
        way = Mathf.Repeat(way + speed * (GameSettings.ReduceFlashes.IsOn ? CALM_SPEED : SPEED) * Time.deltaTime, period);

        Camera view = Camera.main;
        if (view == null) return;
        // In whole pictures, so it does not move along with the camera
        float middle = Mathf.Floor(view.transform.position.x / period) * period;
        Transform place = picture.transform;
        place.position = new Vector3(middle - way, place.position.y, place.position.z);
    }
}
