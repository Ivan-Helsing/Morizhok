using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitActivator : MonoBehaviour
{

    [SerializeField] GameObject levelCompletedMenu;

    [SerializeField] ParticleSystem completeEffect;

    public int activationNumberOfKeys;

    public int numberOfKeys;

    private Vector3 effectPosition;

    void Start()
    {
        effectPosition = gameObject.transform.position;
        if (gameObject.activeSelf) gameObject.SetActive(false);
    }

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
