using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Tells about each achievement on the right side of the screen, one after the other. There the whole time, in every scene.
// Also writes the progress down now and then.
public class AchievementPopup : MonoBehaviour
{
    // Over everything, also over the results
    private const int ORDER = 300;
    private const float SECONDS = 5f, SECONDS_TO_SLIDE = 0.3f, SECONDS_BETWEEN_SAVES = 20f;
    private const float WIDTH = 620f, HEIGHT = 170f, MARGIN = 30f, UP = 180f;

    private readonly Queue<Achievement> waiting = new Queue<Achievement>();
    private RectTransform screen, panel;
    private float shownFor, nextSave;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        GameObject popup = new GameObject("Achievements");
        DontDestroyOnLoad(popup);
        AchievementPopup made = popup.AddComponent<AchievementPopup>();
        Achievements.Unlocked += made.waiting.Enqueue;
        SceneManager.sceneUnloaded += scene => Achievements.Save();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused) Achievements.Save();
    }

    private void OnApplicationQuit() => Achievements.Save();

    // Real time, the game often stands still when something is reached
    private void Update()
    {
        if (Time.unscaledTime >= nextSave)
        {
            nextSave = Time.unscaledTime + SECONDS_BETWEEN_SAVES;
            Achievements.Save();
        }

        if (panel == null)
        {
            if (waiting.Count > 0) Show(waiting.Dequeue());
            return;
        }
        // One long frame while a level loads must not swallow it
        shownFor += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        float part = Mathf.Clamp01(Mathf.Min(shownFor, SECONDS - shownFor) / SECONDS_TO_SLIDE);
        panel.anchoredPosition = new Vector2(Mathf.Lerp(WIDTH / 2f, -WIDTH / 2f - MARGIN, part), UP);
        if (shownFor < SECONDS) return;
        Destroy(screen.gameObject);
        screen = panel = null;
    }

    private void Show(Achievement one)
    {
        shownFor = 0f;
        screen = MenuUI.Screen("Achievement", ORDER, Color.clear, false);
        DontDestroyOnLoad(screen.gameObject);
        Image background = HudPanel.Add<Image>("Panel", screen, Vector2.zero, new Vector2(WIDTH, HEIGHT));
        background.color = new Color(0.08f, 0.1f, 0.13f, 0.95f);
        background.raycastTarget = false;
        MenuUI.Dress(background, "MessagePanel");
        panel = background.rectTransform;
        panel.anchorMin = panel.anchorMax = new Vector2(1f, 0.5f);
        panel.anchoredPosition = new Vector2(WIDTH / 2f, UP);

        List<(AvatarSlot slot, int number)> rewards = AvatarParts.RewardsOf(one.Id);
        AvatarLook look = OwnAvatar.Look.Copy();
        foreach ((AvatarSlot slot, int number) in rewards) look[slot] = number;
        AvatarPicture.Create(panel, new Vector2(-220f, -5f), 190f).Show(look);

        Line("ACHIEVEMENT", 48f, 20f, MenuUI.YELLOW);
        Line(one.Name, 12f, 30f, Color.white);
        if (rewards.Count > 0) Line("New: " + string.Join(", ", rewards.Select(reward => AvatarParts.NameOf(reward.slot, reward.number))), -36f, 22f, Color.white);
        Sounds.PlayHere("secret", 0.6f);
    }

    private void Line(string text, float y, float size, Color color)
    {
        TextMeshProUGUI label = HudPanel.Add<TextMeshProUGUI>("Text", panel, new Vector2(80f, y), new Vector2(400f, 40f));
        HudFont.Use(label);
        label.enableAutoSizing = true;
        label.fontSizeMax = size;
        label.fontSizeMin = size / 2f;
        label.alignment = TextAlignmentOptions.Left;
        label.color = color;
        label.raycastTarget = false;
        label.text = text;
    }
}
