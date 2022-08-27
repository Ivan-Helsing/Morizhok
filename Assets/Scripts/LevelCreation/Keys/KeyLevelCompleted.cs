using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyLevelCompleted : MonoBehaviour
{

    void Start()
    {
        if(gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            PauseMenuActions pauseMenuActions = FindObjectOfType<PauseMenuActions>();
            KeyGovernor keyGovernor = FindObjectOfType<KeyGovernor>();

            Vector3 posForParticles = gameObject.transform.position;

            keyGovernor.PickUpLevelComplete(posForParticles);
            pauseMenuActions.PopupLevelCompletedMenu();

            Destroy(gameObject);
        }
    }

    public bool GetStatement()
    {
        if (gameObject.activeSelf) return true;
        return false;
    }
    public void ActivateKeyLevelComplete()
    {
        gameObject.SetActive(true);
    }

    private void OnDestroy()
    {
        PlayerPrefs.SetInt("LevelsCompleted", 1);
    }
}
