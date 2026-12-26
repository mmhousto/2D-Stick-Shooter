using UnityEngine;

// What steam and explosions are made of: drawn puffs with an outline, one tile big.
// They are light gray, whoever uses them gives them a color. The outline stays dark.
public static class Smoke
{
    private const int PICTURES = 5;
    // Puffs overlap. Each lies a little closer to the camera than the one before, so they never swap places.
    private const float APART = 0.01f;

    private static Sprite[] pictures;

    // Below its parent, not to be seen yet
    public static SpriteRenderer CreatePuff(string name, Transform parent, int index)
    {
        if (pictures == null)
        {
            // Not every scene that needs them has a place to put them
            pictures = new Sprite[PICTURES];
            for (int i = 0; i < PICTURES; i++) pictures[i] = Resources.Load<Sprite>($"Effects/Puff{i + 1}");
        }

        SpriteRenderer look = new GameObject(name).AddComponent<SpriteRenderer>();
        look.transform.SetParent(parent, false);
        look.transform.localPosition = new Vector3(0f, 0f, -APART * index);
        // The light always comes from above, however the parent is turned
        look.transform.rotation = Quaternion.identity;
        look.transform.localScale = Vector3.zero;
        look.sprite = pictures[Random.Range(0, PICTURES)];
        return look;
    }
}
