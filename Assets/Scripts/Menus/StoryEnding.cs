using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// What comes after the results of the last level: a row of cards, the credits, and what the squares turn into.
// Every player goes through it at their own speed. Time stands still behind it, see EndScreen.
public class StoryEnding : MonoBehaviour
{
    private const string ZOMBCUBE = "https://store.steampowered.com/app/3035180/ZombCube/";
    // In front of the results
    private const int ORDER = 110;
    private const float FADE_SECONDS = 0.8f;
    private const float SECONDS_BEFORE_SKIP = 0.6f;
    private const float SECONDS = 5f;
    private const float SECONDS_PER_LETTER = 0.05f;

    private static readonly string[] CARDS =
    {
        "This time you make sure.",
        "They thank you. They shake your hands, and the vial goes into a case, and the case goes through a door you are not allowed through.\n\n\"We will cure everyone,\" they say. \"You have our word.\"",
        "A week passes. Then a month.\n\nThe radio stops asking for samples. Then it stops.",
        "They never made a second vial.\n\nOut there the squares kept changing. They grew, in every direction there is.",
        "Years later nobody calls them squares any more."
    };

    private static StoryEnding instance;

    private RectTransform root, page;
    private CanvasGroup group;
    private int next;
    private float age, endAt;
    private bool isLastPage;

    public static void Show()
    {
        if (instance != null) return;
        AudioManager.Play(AudioManager.Moment.Ending);
        RectTransform root = MenuUI.Screen("Ending", ORDER, Color.black);
        instance = root.gameObject.AddComponent<StoryEnding>();
        instance.root = root;
        // Goes on over the main menu when the host leaves in the middle of it
        DontDestroyOnLoad(root.gameObject);
        // Any button turns the page, and must not press one of the results behind it
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        instance.Turn();
    }

    private void Update()
    {
        age += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        if (isLastPage)
        {
            group.alpha = Mathf.Clamp01(age / FADE_SECONDS);
            return;
        }
        if (age > SECONDS_BEFORE_SKIP && age < endAt && StoryCard.AnyButton()) endAt = age;
        group.alpha = Mathf.Min(Mathf.Clamp01(age / FADE_SECONDS), Mathf.Clamp01(1f - (age - endAt) / FADE_SECONDS));
        if (age >= endAt + FADE_SECONDS) Turn();
    }

    private void Turn()
    {
        if (page != null) Destroy(page.gameObject);
        page = HudPanel.Add<RectTransform>("Page", root, Vector2.zero, Vector2.zero);
        group = page.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        age = 0f;

        if (next < CARDS.Length) ShowText(CARDS[next], 44f);
        else if (next == CARDS.Length) ShowText($"{Application.productName.ToUpperInvariant()}\n\nA game by {Application.companyName}\n\nMade with Unity\n\nThank you for playing.", 44f);
        else ShowCube();
        next++;
    }

    private void ShowText(string text, float size)
    {
        MenuUI.Label(text, page, new Vector2(0f, 40f), new Vector2(1300f, 640f), size * GameSettings.TextScale);
        MenuUI.Label("Press any button", page, new Vector2(0f, -440f), new Vector2(800f, 60f), 28f);
        endAt = (SECONDS + text.Length * SECONDS_PER_LETTER) * GameSettings.MessageTimeScale;
    }

    private void ShowCube()
    {
        isLastPage = true;
        Image cube = HudPanel.Add<Image>("Cube", page, new Vector2(0f, 150f), new Vector2(460f, 460f));
        cube.sprite = Resources.Load<Sprite>("Effects/ZombCube");
        cube.raycastTarget = false;
        MenuUI.Label("ZOMBCUBE", page, new Vector2(0f, -150f), new Vector2(1200f, 110f), 90f).color = MenuUI.RED;
        Button home = MenuUI.Button("GO HOME", page, new Vector2(0f, -400f), new Vector2(560f, 84f), 32f, GoHome);
        MenuUI.Button("SEE ZOMBCUBE ON STEAM", page, new Vector2(0f, -295f), new Vector2(560f, 84f), 32f, () => Application.OpenURL(ZOMBCUBE));
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(home.gameObject);
    }

    private void GoHome()
    {
        // Already there, see Show
        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            Destroy(gameObject);
            return;
        }
        // Stays in front until the menu is loaded, and goes with this scene
        SceneManager.MoveGameObjectToScene(gameObject, SceneManager.GetActiveScene());
        GameSession.GoHome();
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
