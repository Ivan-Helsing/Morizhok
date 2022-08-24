using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuActions : MonoBehaviour
{

    [SerializeField] GameObject pauseMenuCanvas;
    [SerializeField] GameObject gameOverMenu;
    [SerializeField] GameObject levelCompletedMenu;


    PlayerInput playerInput;
    PlayerResources playerResources;


    private void Start()
    {
        playerInput = FindObjectOfType<PlayerInput>();
        playerResources = FindObjectOfType<PlayerResources>();
        if (!playerInput.inputIsActive) playerInput.ActivateInput();
    }

    
    public void GameOverActive()
    {
        if (!playerResources.playerAlive)
        {
            playerInput.DeactivateInput();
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


    public void PopupLevelCompletedMenu()
    {
        levelCompletedMenu.SetActive(true);
    }

    private void PauseAndResumeApplication()
    {
        if (Time.timeScale != 0)
        {
            Time.timeScale = 0;
            return;
        }
        else Time.timeScale = 1;
    }



}
