using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Scrap on the floor in Endless. Flies to the player of this machine when they come close, and the server then gives it to everybody.
// Not a network object: every machine makes its own picture of it, the server only knows the number and what it is worth.
public class ScrapDrop : MonoBehaviour
{
    private const float REACH = 3.5f;
    private const float TAKEN_AT = 0.5f;
    private const float SLOWEST = 5f, FASTER_PER_SECOND = 30f;
    private const float SECONDS_BETWEEN_ASKING = 1f;
    // Nobody waits for the last bit when all of it comes at once
    private const float LONGEST_FLIGHT = 1.5f;
    // Above floors and furniture, below players
    private const int ORDER = 1;

    private static readonly Dictionary<int, ScrapDrop> all = new Dictionary<int, ScrapDrop>();

    private int number;
    private float speed;
    private float nextAsk;
    // The team already has it, it only still has to get there
    private bool isPaid;
    private float flight;

    public static void Drop(Transform parent, Sprite picture, int number, Vector2 position)
    {
        if (all.ContainsKey(number)) return;
        SpriteRenderer look = new GameObject("Scrap").AddComponent<SpriteRenderer>();
        look.transform.SetParent(parent, false);
        look.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
        look.sprite = picture;
        look.sortingOrder = ORDER;
        ScrapDrop drop = look.gameObject.AddComponent<ScrapDrop>();
        drop.number = number;
        drop.speed = SLOWEST;
        all.Add(number, drop);
    }

    // Somebody got it
    public static void Take(int number)
    {
        if (!all.TryGetValue(number, out ScrapDrop drop)) return;
        Sounds.Play("pickup", drop.transform.position, 0.25f, 1.6f);
        drop.Remove();
    }

    // All that lies around comes to the team
    public static void TakeAll()
    {
        if (all.Count > 0) Sounds.PlayHere("pickup", 0.4f);
        foreach (ScrapDrop drop in all.Values.ToList())
        {
            drop.isPaid = true;
            all.Remove(drop.number);
        }
    }

    private void Remove()
    {
        all.Remove(number);
        Destroy(gameObject);
    }

    // Numbers start again in the next run
    private void OnDestroy()
    {
        if (all.TryGetValue(number, out ScrapDrop drop) && drop == this) all.Remove(number);
    }

    private void Update()
    {
        Health player = Health.Local;
        bool canFly = player != null && !player.IsDead;
        if (isPaid)
        {
            flight += Time.deltaTime;
            if (!canFly || flight > LONGEST_FLIGHT)
            {
                Destroy(gameObject);
                return;
            }
        }
        if (!canFly) return;

        Vector2 to = player.transform.position;
        float distance = Vector2.Distance(transform.position, to);
        if (!isPaid && distance > REACH)
        {
            speed = SLOWEST;
            return;
        }

        speed += FASTER_PER_SECOND * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, to, speed * Time.deltaTime);
        if (distance > TAKEN_AT) return;

        if (isPaid) Destroy(gameObject);
        else if (Time.time >= nextAsk)
        {
            nextAsk = Time.time + SECONDS_BETWEEN_ASKING;
            EndlessDirector.Instance.TakeScrap(number);
        }
    }
}
