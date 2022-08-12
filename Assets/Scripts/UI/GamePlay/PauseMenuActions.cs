using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuActions : MonoBehaviour
{

    [SerializeField] GameObject pauseMenuCanvas;
    [SerializeField] GameObject gameOverMenu;


    [SerializeField] PlayerInput playerInput;
    PlayerResources playerResources;


    private void Start()
    {
        playerInput = gameObject.GetComponent<PlayerInput>();
        playerResources = FindObjectOfType<PlayerResources>();
    }

    // todo only whyle Player Die.
    public void GameOverActive()
    {
        if (!playerResources.playerAlive)
        {
            //playerInput.SetActive(false);
            gameOverMenu.SetActive(!gameOverMenu.activeSelf);
        }
    }

    public bool IsGameOverMenuActive()
    {
        return gameOverMenu.activeSelf;
    }


    public void PauseGameMenu()
    {        
        pauseMenuCanvas.SetActive(!pauseMenuCanvas.activeSelf);
        PauseAndResumeApplication();
    }



    private void PauseAndResumeApplication()
    {
        if (pauseMenuCanvas.activeSelf)
        {
            Time.timeScale = 0;
            return;
        }
        else Time.timeScale = 1;
    }



}
