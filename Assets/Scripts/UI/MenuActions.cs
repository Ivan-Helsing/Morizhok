using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuActions : MonoBehaviour
{

    [SerializeField] GameObject pauseMenuCanvas;
    [SerializeField] GameObject gameOverMenu;


    // todo only whyle Player Die.
    public void GameOverActive()
    {
        gameOverMenu.SetActive(!gameOverMenu.activeSelf);
    }

    public bool IsGameOverMenuActive()
    {
        return gameOverMenu.activeSelf;
    }


    public void PauseGameMenu()
    {        
        pauseMenuCanvas.SetActive(!pauseMenuCanvas.activeSelf);
        PouseAndResumeApplication();
    }



    private void PouseAndResumeApplication()
    {
        if (pauseMenuCanvas.activeSelf)
        {
            Time.timeScale = 0;
            return;
        }
        else Time.timeScale = 1;
    }



}
