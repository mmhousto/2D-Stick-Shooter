using UnityEngine;

// What steam and explosions are made of
public static class Smoke
{
    private const int PIXELS = 64;

    private static Sprite picture;

    // A soft cloud with an uneven edge, one tile big. White, whoever uses it gives it a color.
    public static Sprite Picture
    {
        get
        {
            if (picture == null) picture = Draw();
            return picture;
        }
    }

    private static Sprite Draw()
    {
        Texture2D texture = new Texture2D(PIXELS, PIXELS, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color[] pixels = new Color[PIXELS * PIXELS];
        for (int y = 0; y < PIXELS; y++)
            for (int x = 0; x < PIXELS; x++)
            {
                Vector2 point = new Vector2(x + 0.5f, y + 0.5f) / PIXELS * 2f - Vector2.one;
                float noise = Mathf.PerlinNoise(x * 0.09f + 3f, y * 0.09f + 7f) - 0.5f;
                float edge = Mathf.Clamp01(1f - point.magnitude * (1.1f + noise * 0.6f));
                pixels[y * PIXELS + x] = new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, edge * 1.8f));
            }
        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, PIXELS, PIXELS), Vector2.one * 0.5f, PIXELS);
    }
}
