using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// A black screen with the story before a level starts. Any button skips it. A solo game waits behind it.
public class StoryCard : MonoBehaviour
{
    private const int ORDER = 50;
    private const float FADE_SECONDS = 0.5f;
    // Reading takes about this long, but it never shows shorter than the first number
    private const float SECONDS = 5f;
    private const float SECONDS_PER_LETTER = 0.04f;
    // The button that started the level may still be down
    private const float SECONDS_BEFORE_SKIP = 0.4f;

    private static StoryCard instance;

    // While it is there to read, not while it fades
    public static bool IsOpen => instance != null && instance.age < instance.endAt;

    private CanvasGroup group;
    private float age, endAt;

    public static void Show(string story)
    {
        PauseHandler handler = FindFirstObjectByType<PauseHandler>();
        if (handler != null) MenuUI.CopyLook(handler.resumeButton);

        RectTransform root = MenuUI.Screen("Story", ORDER, Color.black);
        MenuUI.Label(story, root, new Vector2(0f, 40f), new Vector2(1300f, 640f), 44f * GameSettings.TextScale);
        MenuUI.Label("Press any button", root, new Vector2(0f, -440f), new Vector2(800f, 60f), 28f);

        StoryCard card = root.gameObject.AddComponent<StoryCard>();
        instance = card;
        card.group = root.gameObject.AddComponent<CanvasGroup>();
        card.endAt = (SECONDS + story.Length * SECONDS_PER_LETTER) * GameSettings.MessageTimeScale;
        GameTime.SetStoryPause(true);
    }

    private void Update()
    {
        // The first frame of a level is a long one
        age += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        if (age > SECONDS_BEFORE_SKIP && age < endAt && AnyButton()) endAt = age;
        if (age < endAt) return;

        GameTime.SetStoryPause(false);
        group.alpha = 1f - (age - endAt) / FADE_SECONDS;
        // Only something to look at from here on
        group.blocksRaycasts = false;
        if (age >= endAt + FADE_SECONDS) Destroy(gameObject);
    }

    private void OnDestroy()
    {
        GameTime.SetStoryPause(false);
    }

    private static bool AnyButton()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) return true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) return true;
        Gamepad pad = Gamepad.current;
        return pad != null && (pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame || pad.startButton.wasPressedThisFrame);
    }
}
