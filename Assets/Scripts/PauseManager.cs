using System.Collections;
using System.Collections.Generic;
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
        pauseHandler.resumeButton.GetComponent<Button>().onClick.AddListener(PauseResume);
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
            EventSystem.current.SetSelectedGameObject(pauseHandler.resumeButton);
        }
        else
        {
            GameTime.SetMenuPause(false);
            pauseHandler.pauseMenu.SetActive(false);
        }
    }

    // When the game ends while the menu is open
    public static void Close()
    {
        if (local != null && isPaused) local.PauseResume();
    }

    public void GoHome()
    {
        isPaused = false;
        GameSession.GoHome();
    }
}
