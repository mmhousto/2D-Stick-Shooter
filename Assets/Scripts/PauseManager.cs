using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    private PauseHandler pauseHandler;
    private GetPlayerInput playerInput;
    public static bool isPaused;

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
        isPaused = false;
        pauseHandler.resumeButton.GetComponent<Button>().onClick.AddListener(PauseResume);
    }

    // Update is called once per frame
    void Update()
    {
        if (playerInput.isPausing)
        {
            PauseResume();
            playerInput.isPausing = false;
        }
    }

    public void PauseResume()
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            GameTime.Freeze();
            pauseHandler.pauseMenu.SetActive(true);
            EventSystem.current.SetSelectedGameObject(pauseHandler.resumeButton);
        }
        else
        {
            GameTime.Resume();
            pauseHandler.pauseMenu.SetActive(false);
        }
    }

    public void GoHome()
    {
        isPaused = false;
        GameTime.Resume();
        SceneManager.LoadScene(0);
    }
}
