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
    private const float PUFFS_PER_TILE = 1.6f;
    private const float SLOWEST = 4f, FASTEST = 7.5f;
    private const float SMALLEST = 0.7f, LARGEST = 2.1f;
    // The still picture behind the puffs only shows where the steam is
    private const float HAZE = 0.3f;
    private const int PUFF_PIXELS = 64;

    private static Sprite puffPicture;

    [Tooltip("The picture of the steam, hidden until the pipe bursts. It hurts everybody inside of it.")]
    public SpriteRenderer steam;

    private bool wasHit;

    // One cloud on its way from the pipe to the other side
    private class Puff
    {
        public SpriteRenderer Look;
        public float Progress, Speed, Side, Size, Spin;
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
        Color color = steam.color;
        Vector2 full = steam.size;
        Vector3 middle = steam.transform.position;
        // Out of the wall, straight across. Always along one axis.
        Vector2 flow = middle - transform.position;
        flow = Mathf.Abs(flow.x) > Mathf.Abs(flow.y) ? new Vector2(Mathf.Sign(flow.x), 0f) : new Vector2(0f, Mathf.Sign(flow.y));
        float length = flow.x != 0f ? full.x : full.y, width = flow.x != 0f ? full.y : full.x;
        Vector2 start = (Vector2)middle - flow * length / 2f;
        Puff[] puffs = CreatePuffs(length, width);

        steam.enabled = true;
        float nextHit = 0f;
        for (float time = 0f; time < SECONDS + SECONDS_TO_CLEAR; time += Time.deltaTime)
        {
            float density = Mathf.Clamp01((SECONDS + SECONDS_TO_CLEAR - time) / SECONDS_TO_CLEAR);
            // Shoots out of the pipe first. It only hurts as far as it has come, see HurtEverybody.
            float reach = length * Mathf.Clamp01(time / SECONDS_TO_FILL);
            steam.size = flow.x != 0f ? new Vector2(reach, width) : new Vector2(width, reach);
            steam.transform.position = new Vector3(start.x + flow.x * reach / 2f, start.y + flow.y * reach / 2f, middle.z);
            float drift = 0.9f + 0.1f * Mathf.Sin(time * 7f);
            steam.color = new Color(color.r, color.g, color.b, color.a * HAZE * density * drift);
            foreach (Puff puff in puffs) Move(puff, start, flow, length, width, reach, density);

            // What is left while it clears is harmless
            if (HasControl && time < SECONDS && time >= nextHit)
            {
                nextHit = time + SECONDS_BETWEEN_HITS;
                HurtEverybody();
            }
            yield return null;
        }
        steam.enabled = false;
        foreach (Puff puff in puffs) Destroy(puff.Look.gameObject);
    }

    private Puff[] CreatePuffs(float length, float width)
    {
        Puff[] puffs = new Puff[Mathf.CeilToInt(length * width * PUFFS_PER_TILE)];
        for (int i = 0; i < puffs.Length; i++)
        {
            SpriteRenderer look = new GameObject("Puff").AddComponent<SpriteRenderer>();
            look.transform.SetParent(transform, false);
            look.sprite = PuffPicture();
            // Lit like the rest of the steam, so it does not glow in dark rooms
            look.sharedMaterial = steam.sharedMaterial;
            look.sortingLayerID = steam.sortingLayerID;
            look.sortingOrder = steam.sortingOrder + 1;
            look.color = Color.clear;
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
        puff.Spin = Random.Range(-60f, 60f);
        puff.Look.transform.rotation = Quaternion.Euler(0f, 0f, Random.value * 360f);
    }

    // Narrow and fast where it leaves the pipe, then it slows down, grows and fades
    private static void Move(Puff puff, Vector2 start, Vector2 flow, float length, float width, float reach, float density)
    {
        float along = Mathf.Clamp01(puff.Progress / length);
        puff.Progress += puff.Speed * Mathf.Lerp(1.8f, 0.7f, along) * Time.deltaTime;
        if (puff.Progress >= length) Restart(puff);
        if (puff.Progress <= 0f || puff.Progress > reach)
        {
            puff.Look.color = Color.clear;
            return;
        }

        along = puff.Progress / length;
        float size = Mathf.Min(Mathf.Lerp(SMALLEST, LARGEST, Mathf.Sqrt(along)) * puff.Size, width);
        // Stays between the edges of what hurts
        float side = puff.Side * (width - size) / 2f * Mathf.Clamp01(0.25f + along * 3f);
        Vector2 position = start + flow * puff.Progress + new Vector2(-flow.y, flow.x) * side;
        Transform place = puff.Look.transform;
        place.position = new Vector3(position.x, position.y, place.position.z);
        place.Rotate(0f, 0f, puff.Spin * Time.deltaTime);
        // One tile big at size 1, whatever the pipe is scaled to
        place.localScale = Vector3.one * size;
        float alpha = Mathf.Clamp01(along * 10f) * Mathf.Clamp01((1f - along) * 4f) * 0.4f * density;
        puff.Look.color = new Color(0.93f, 0.96f, 1f, alpha);
    }

    // A soft cloud with an uneven edge, the same one for every pipe
    private static Sprite PuffPicture()
    {
        if (puffPicture != null) return puffPicture;
        Texture2D texture = new Texture2D(PUFF_PIXELS, PUFF_PIXELS, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color[] pixels = new Color[PUFF_PIXELS * PUFF_PIXELS];
        for (int y = 0; y < PUFF_PIXELS; y++)
            for (int x = 0; x < PUFF_PIXELS; x++)
            {
                Vector2 point = new Vector2(x + 0.5f, y + 0.5f) / PUFF_PIXELS * 2f - Vector2.one;
                float noise = Mathf.PerlinNoise(x * 0.09f + 3f, y * 0.09f + 7f) - 0.5f;
                float edge = Mathf.Clamp01(1f - point.magnitude * (1.1f + noise * 0.6f));
                pixels[y * PUFF_PIXELS + x] = new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, edge * 1.8f));
            }
        texture.SetPixels(pixels);
        texture.Apply();
        puffPicture = Sprite.Create(texture, new Rect(0f, 0f, PUFF_PIXELS, PUFF_PIXELS), Vector2.one * 0.5f, PUFF_PIXELS);
        return puffPicture;
    }

    private void HurtEverybody()
    {
        Bounds area = steam.bounds;
        foreach (Collider2D found in Physics2D.OverlapBoxAll(area.center, area.size, 0f))
        {
            // Enemies also carry a large trigger for noticing players
            if (found.isTrigger || !(found.CompareTag("Player") || found.CompareTag("Enemy"))) continue;
            // Not somebody next to it who only touches it
            Vector2 position = found.transform.position;
            if (position.x < area.min.x || position.x > area.max.x || position.y < area.min.y || position.y > area.max.y) continue;
            if (found.TryGetComponent(out Health health))
                health.TakeDamage(found.CompareTag("Player") ? PLAYER_DAMAGE : ENEMY_DAMAGE, LevelStats.NOBODY);
        }
    }
}
