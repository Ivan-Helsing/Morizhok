using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitActivator : MonoBehaviour
{

    [SerializeField] GameObject levelCompletedMenu;


    public int activationNumberOfKeys;

    public int numberOfKeys;




    public void ExitActive()
    {
        if (numberOfKeys >= activationNumberOfKeys)
        {
            gameObject.SetActive(true);
        }

    }

    private void PopupLevelCompletedMenu()
    {
        levelCompletedMenu.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            PopupLevelCompletedMenu();
            // todo ParticleSystem Enable for complet the level
            Debug.Log("Level Completed");
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        if (gameObject.activeSelf) gameObject.SetActive(false);
    }
}
