using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{



    public void StartGameLevel()
    {
        SceneManager.LoadScene("Room {roomIndex}");
    }

    public void ToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ToIslandLawn()
    {
        SceneManager.LoadSceneAsync("IslandLawn");

    }

}
