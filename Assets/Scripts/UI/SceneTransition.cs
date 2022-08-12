using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{

    public string currentScene;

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

    public void ToRoomLevel()
    {
        SceneManager.LoadSceneAsync("SimpleLevel 01");
        currentScene = "SimpleLevel 01";
    }

    public void RestartCurrentRoomLevel()
    {
        SceneManager.LoadScene(currentScene);
    }

}
