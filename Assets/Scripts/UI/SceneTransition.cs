using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{

    public int nextLevel = 1;
    
    public void ToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ToMorizhok()
    {
        SceneManager.LoadScene("Morizhok");
    }

    public void ToRoomLevel()
    {
        SceneManager.LoadSceneAsync($"SimpleLevel {nextLevel}");
        if (SceneManager.GetActiveScene().name == $"SimpleLevel {nextLevel}")
        {
            ToMorizhok();
        }
    }

    public void RestartLevel()
    {
        var currentLevel = SceneManager.GetActiveScene().name;
        SceneManager.LoadSceneAsync(currentLevel);
    }

}
