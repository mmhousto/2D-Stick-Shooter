using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The results of a level, and game over. The game stands still behind it. The next scene takes it away.
public class EndScreen : MonoBehaviour
{
    private const int ORDER = 100;
    // Nobody should choose something with the click that was meant to be a shot
    private const float SECONDS_BEFORE_BUTTONS = 0.8f;
    private const float LINE = 58f;

    private static EndScreen instance;

    private readonly List<Button> buttons = new List<Button>();

    public static bool IsOpen => instance != null;

    // Main is what the host or a solo player goes on with. Null for the others, they wait and read why.
    public static void Show(string title, string text, IReadOnlyList<(string name, string value)> lines,
        string mainName, Action main, string waiting)
    {
        if (instance != null) return;
        OptionsMenu.Close();
        PauseManager.Close();
        GameTime.SetEnded(true);

        PauseHandler handler = FindFirstObjectByType<PauseHandler>();
        if (handler != null) MenuUI.CopyLook(handler.resumeButton);
        RectTransform root = MenuUI.Screen(title, ORDER, new Color(0f, 0f, 0f, 0.8f));
        instance = root.gameObject.AddComponent<EndScreen>();
        instance.Build(root, title, text, lines, mainName, main, waiting);
    }

    private void Build(RectTransform root, string title, string text, IReadOnlyList<(string name, string value)> lines,
        string mainName, Action main, string waiting)
    {
        MenuUI.Panel(root, Vector2.zero, new Vector2(1100f, 960f));
        MenuUI.Label(title, root, new Vector2(0f, 395f), new Vector2(1000f, 110f), 84f);
        MenuUI.Label(text, root, new Vector2(0f, 262f), new Vector2(1000f, 130f), 34f);

        for (int i = 0; i < lines.Count; i++)
        {
            float y = 150f - i * LINE;
            MenuUI.Label(lines[i].name, root, new Vector2(-190f, y), new Vector2(380f, LINE), 40f, TextAlignmentOptions.Left);
            MenuUI.Label(lines[i].value, root, new Vector2(230f, y), new Vector2(300f, LINE), 40f, TextAlignmentOptions.Right);
        }

        if (main != null) AddButton(root, mainName, -270f, main);
        else if (waiting != null) MenuUI.Label(waiting, root, new Vector2(0f, -270f), new Vector2(1000f, 80f), 34f);
        AddButton(root, "GO HOME", -390f, GameSession.GoHome);
        StartCoroutine(TurnOnButtons());
    }

    private void AddButton(RectTransform root, string text, float y, Action action)
    {
        Button button = MenuUI.Button(text, root, new Vector2(0f, y), new Vector2(560f, 104f), 46f, () =>
        {
            // Once is enough, loading takes a moment
            SetButtons(false);
            action();
        });
        button.interactable = false;
        buttons.Add(button);
    }

    private IEnumerator TurnOnButtons()
    {
        yield return new WaitForSecondsRealtime(SECONDS_BEFORE_BUTTONS);
        SetButtons(true);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(buttons[0].gameObject);
    }

    private void SetButtons(bool on)
    {
        foreach (Button button in buttons) button.interactable = on;
    }

    // The host could not load the scene and can try again
    public static void AllowAnotherTry()
    {
        if (instance != null) instance.SetButtons(true);
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
