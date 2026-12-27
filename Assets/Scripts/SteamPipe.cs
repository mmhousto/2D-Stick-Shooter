using System.Collections;
using UnityEngine;

// One shot bursts it, and for a while nothing gets through the steam alive. Works once.
public class SteamPipe : InteractableObject
{
    private const float SECONDS = 14f;
    private const float SECONDS_TO_CLEAR = 1.5f;
    private const float SECONDS_BETWEEN_HITS = 0.25f;
    private const int ENEMY_DAMAGE = 40;
    private const int PLAYER_DAMAGE = 5;

    // How it moves, in tiles and seconds
    private const float SECONDS_TO_FILL = 0.6f;
    private const float PUFFS_PER_TILE = 0.9f;
    private const float SLOWEST = 4f, FASTEST = 7.5f;
    private const float SMALLEST = 0.6f, LARGEST = 1.7f;
    private const int IN_FRONT_EVERY = 3;
    // On the floor, below players and enemies
    private const int BEHIND = 0;
    private static readonly Color COLOR = new Color(0.95f, 0.98f, 1f);

    [Tooltip("Never shown. Where it lies is where the steam goes and hurts everybody, the clouds take its material.")]
    public SpriteRenderer steam;

    private bool wasHit;

    // One cloud on its way from the pipe to the other side
    private class Puff
    {
        public SpriteRenderer Look;
        public float Progress, Speed, Side, Size;
    }

    private void Start()
    {
        steam.enabled = false;
    }

    // Shot at, not used with Interact
    protected override bool CanInteract() => false;

    // Call on the machine that detected the hit. Several pellets hit at once, once is enough.
    public void Burst()
    {
        if (wasHit || WasUsed) return;
        wasHit = true;
        ActivateForEveryone();
    }

    protected override void OnActivated()
    {
        StartCoroutine(Blow());
    }

    private IEnumerator Blow()
    {
        Vector2 full = steam.size;
        Vector3 middle = steam.transform.position;
        // Out of the wall, straight across. Always along one axis.
        Vector2 flow = middle - transform.position;
        flow = Mathf.Abs(flow.x) > Mathf.Abs(flow.y) ? new Vector2(Mathf.Sign(flow.x), 0f) : new Vector2(0f, Mathf.Sign(flow.y));
        float length = flow.x != 0f ? full.x : full.y, width = flow.x != 0f ? full.y : full.x;
        Vector2 start = (Vector2)middle - flow * length / 2f;
        Puff[] puffs = CreatePuffs(length, width);
        Sounds.Play("overheat", start);
        SoundLoop hiss = SoundLoop.On(this, "steam", 0.5f, 16f, ear => Sounds.Closest(new Rect((Vector2)middle - full / 2f, full), ear));

        float nextHit = 0f;
        for (float time = 0f; time < SECONDS + SECONDS_TO_CLEAR; time += Time.deltaTime)
        {
            float density = Mathf.Clamp01((SECONDS + SECONDS_TO_CLEAR - time) / SECONDS_TO_CLEAR);
            hiss.Volume = 0.5f * density;
            // Shoots out of the pipe first. It only hurts as far as it has come, see HurtEverybody.
            float reach = length * Mathf.Clamp01(time / SECONDS_TO_FILL);
            foreach (Puff puff in puffs) Move(puff, start, flow, length, width, reach, density);

            // What is left while it clears is harmless
            if (HasControl && time < SECONDS && time >= nextHit)
            {
                nextHit = time + SECONDS_BETWEEN_HITS;
                HurtEverybody(start + flow * reach / 2f, flow.x != 0f ? new Vector2(reach, width) : new Vector2(width, reach));
            }
            yield return null;
        }
        foreach (Puff puff in puffs) Destroy(puff.Look.gameObject);
        Destroy(hiss.gameObject);
    }

    private Puff[] CreatePuffs(float length, float width)
    {
        Puff[] puffs = new Puff[Mathf.CeilToInt(length * width * PUFFS_PER_TILE)];
        for (int i = 0; i < puffs.Length; i++)
        {
            SpriteRenderer look = Smoke.CreatePuff("Puff", transform, i);
            // Lit like the rest of the steam, so it does not glow in dark rooms
            look.sharedMaterial = steam.sharedMaterial;
            look.sortingLayerID = steam.sortingLayerID;
            // Behind everybody and in front of them, so they stand in it and can still be seen
            look.sortingOrder = i % IN_FRONT_EVERY == 0 ? steam.sortingOrder + 1 : BEHIND;
            look.color = COLOR;
            puffs[i] = new Puff { Look = look };
            Restart(puffs[i]);
            // Spread out, so they do not all come at once
            puffs[i].Progress = -Random.value * length;
        }
        return puffs;
    }

    private static void Restart(Puff puff)
    {
        puff.Progress = 0f;
        puff.Speed = Random.Range(SLOWEST, FASTEST);
        puff.Side = Random.Range(-1f, 1f);
        puff.Size = Random.Range(0.8f, 1.2f);
    }

    // Narrow and fast where it leaves the pipe, then it slows down and grows, and shrinks to nothing at the other side
    private static void Move(Puff puff, Vector2 start, Vector2 flow, float length, float width, float reach, float density)
    {
        float along = Mathf.Clamp01(puff.Progress / length);
        puff.Progress += puff.Speed * Mathf.Lerp(1.8f, 0.7f, along) * Time.deltaTime;
        if (puff.Progress >= length) Restart(puff);
        if (puff.Progress <= 0f || puff.Progress > reach)
        {
            puff.Look.transform.localScale = Vector3.zero;
            return;
        }

        along = puff.Progress / length;
        float size = Mathf.Min(Mathf.Lerp(SMALLEST, LARGEST, Mathf.Sqrt(along)) * puff.Size, width);
        // Stays between the edges of what hurts
        float side = puff.Side * (width - size) / 2f * Mathf.Clamp01(0.25f + along * 3f);
        Vector2 position = start + flow * puff.Progress + new Vector2(-flow.y, flow.x) * side;
        Transform place = puff.Look.transform;
        place.position = new Vector3(position.x, position.y, place.position.z);
        // Never see-through, that would show the outlines of those behind it
        place.localScale = Vector3.one * (size * Mathf.Clamp01(along * 12f) * Mathf.Clamp01((1f - along) * 5f) * density);
    }

    private static void HurtEverybody(Vector2 center, Vector2 size)
    {
        Rect area = new Rect(center - size / 2f, size);
        foreach (Collider2D found in Physics2D.OverlapBoxAll(center, size, 0f))
        {
            // Enemies also carry a large trigger for noticing players
            if (found.isTrigger || !(found.CompareTag("Player") || found.CompareTag("Enemy"))) continue;
            // Not somebody next to it who only touches it
            if (!area.Contains((Vector2)found.transform.position)) continue;
            if (found.TryGetComponent(out Health health))
                health.TakeDamage(found.CompareTag("Player") ? PLAYER_DAMAGE : ENEMY_DAMAGE, LevelStats.NOBODY);
        }
    }
}
