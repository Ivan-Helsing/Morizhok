using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitActivator : MonoBehaviour
{

    [SerializeField] ParticleSystem completeEffect;

    public int activationNumberOfKeys;

    public int numberOfKeys;

    private PauseMenuActions pauseMenuActions;
    private Vector3 effectPosition;

    void Start()
    {
        pauseMenuActions = FindObjectOfType<PauseMenuActions>();
        if (gameObject.activeSelf) gameObject.SetActive(false);
    }

    public void ExitActive()
    {
        if (numberOfKeys >= activationNumberOfKeys)
        {
            gameObject.SetActive(true);
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            effectPosition = gameObject.transform.position;
            pauseMenuActions.PopupLevelCompletedMenu();
            CompleteEffect();
            Debug.Log("Level Completed");            
            Destroy(gameObject);            
        }
    }

    private void CompleteEffect()
    {
        Instantiate(completeEffect, effectPosition, Quaternion.identity);
    }

}
