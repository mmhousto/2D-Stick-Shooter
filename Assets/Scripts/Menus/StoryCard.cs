using UnityEngine;
using UnityEngine.InputSystem;

// The story before a level starts, as a page of a comic. A solo game waits behind it.
public class StoryCard : MonoBehaviour
{
    private const int ORDER = 50;
    private const float FADE_SECONDS = 0.5f;
    private static readonly Color SHADE = new Color(0.03f, 0.04f, 0.055f);

    private static StoryCard instance;

    // While it is there to read, not while it fades. The button that closes it must not open the pause menu.
    public static bool IsOpen => instance != null && (!instance.page.IsRead || instance.closedIn == Time.frameCount);

    private CanvasGroup group;
    private ComicPage page;
    private int closedIn = -1;
    private float fading;

    public static void Show(Comic story)
    {
        PauseHandler handler = FindFirstObjectByType<PauseHandler>();
        if (handler != null) MenuUI.CopyLook(handler.resumeButton);

        RectTransform root = MenuUI.Screen("Story", ORDER, SHADE);
        StoryCard card = root.gameObject.AddComponent<StoryCard>();
        card.group = root.gameObject.AddComponent<CanvasGroup>();
        card.page = ComicPage.Create(root, story);
        instance = card;
        GameTime.SetStoryPause(true);
    }

    private void Update()
    {
        if (!page.IsRead) return;
        if (closedIn < 0)
        {
            closedIn = Time.frameCount;
            GameTime.SetStoryPause(false);
            // Only something to look at from here on
            group.blocksRaycasts = false;
        }

        fading += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        group.alpha = 1f - fading / FADE_SECONDS;
        if (fading >= FADE_SECONDS) Destroy(gameObject);
    }

    private void OnDestroy()
    {
        GameTime.SetStoryPause(false);
    }

    public static bool AnyButton()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) return true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) return true;
        Gamepad pad = Gamepad.current;
        return pad != null && (pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame || pad.startButton.wasPressedThisFrame);
    }
}
