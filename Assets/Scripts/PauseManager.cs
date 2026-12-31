using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    private PauseHandler pauseHandler;
    private GetPlayerInput playerInput;
    public static bool isPaused;
    private static PauseManager local;
    private static bool hasFailedToSave;
    private TMP_Text quitLabel, savingLabel;

    // Start is called before the first frame update
    void Start()
    {
        // Remote players must not listen to this machine's pause menu
        if (MainManager.players == MainManager.Players.Coop && !GetComponent<NetworkObject>().IsLocalPlayer)
        {
            enabled = false;
            return;
        }

        pauseHandler = GameObject.FindWithTag("PauseHandler").GetComponent<PauseHandler>();
        playerInput = GetComponent<GetPlayerInput>();
        local = this;
        isPaused = false;
        DrawMenu(pauseHandler.pauseMenu);
        pauseHandler.resumeButton.GetComponent<Button>().onClick.AddListener(PauseResume);
    }

    // Dark behind it, and the panel of the other menus around the buttons
    private static void DrawMenu(GameObject menu)
    {
        if (!menu.TryGetComponent(out Image shade)) return;
        shade.sprite = null;
        shade.color = new Color(0f, 0f, 0f, 0.6f);
        MenuUI.Panel(menu.transform, Vector2.zero, new Vector2(700f, 660f), "OptionsPanel").transform.SetAsFirstSibling();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerInput.isPausing)
        {
            playerInput.isPausing = false;
            // From the options this goes back to the pause menu, one step at a time
            if (OptionsMenu.IsOpen) OptionsMenu.Close();
            else if (UpgradeShop.IsOpen) UpgradeShop.Close();
            else if (Leaderboard.IsOpen) Leaderboard.Close();
            else if (!EndScreen.IsOpen && !StoryCard.IsOpen) PauseResume();
        }
    }

    public void PauseResume()
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            GameTime.SetMenuPause(true);
            pauseHandler.pauseMenu.SetActive(true);
            ShowSaving();
            EventSystem.current.SetSelectedGameObject(pauseHandler.resumeButton);
        }
        else
        {
            GameTime.SetMenuPause(false);
            pauseHandler.pauseMenu.SetActive(false);
        }
    }

    // Alone in Endless the button to quit saves the run where that is possible, and says so
    private void ShowSaving()
    {
        hasFailedToSave = false;
        EndlessDirector director = EndlessDirector.Instance;
        if (director == null || MainManager.players == MainManager.Players.Coop) return;
        if (quitLabel == null) quitLabel = FindQuitLabel();
        if (quitLabel != null) quitLabel.text = director.CanSave ? "SAVE AND QUIT" : "QUIT";
        Tell(director.CanSave ? "You can go on from here another time." : "A run can only be saved in the safe room behind a lockdown. Quit now, and this one is over.");
    }

    // It is the one that goes home
    private TMP_Text FindQuitLabel()
    {
        foreach (Button button in pauseHandler.pauseMenu.GetComponentsInChildren<Button>(true))
            for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
                if (button.onClick.GetPersistentMethodName(i) == nameof(GoHome)) return button.GetComponentInChildren<TMP_Text>(true);
        return null;
    }

    private void Tell(string text)
    {
        if (savingLabel == null)
        {
            MenuUI.CopyLook(pauseHandler.resumeButton);
            savingLabel = MenuUI.Label("", pauseHandler.pauseMenu.transform, new Vector2(0f, -385f), new Vector2(1300f, 70f), 26f);
        }
        savingLabel.text = text;
    }

    // When the game ends while the menu is open
    public static void Close()
    {
        if (local != null && isPaused) local.PauseResume();
    }

    public void GoHome()
    {
        // Staying is better than losing the run without a word. The second time it goes.
        EndlessDirector director = EndlessDirector.Instance;
        if (director != null && director.CanSave && !director.SaveRun() && !hasFailedToSave)
        {
            hasFailedToSave = true;
            local.Tell("Your run could not be saved. Quit again to leave without it.");
            return;
        }
        isPaused = false;
        GameSession.GoHome();
    }
}
