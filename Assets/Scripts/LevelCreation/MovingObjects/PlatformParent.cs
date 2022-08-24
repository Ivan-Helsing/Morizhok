using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformParent : MonoBehaviour
{
    [SerializeField] Vector3 startPosition;
    [SerializeField] float enableTime;
    [SerializeField] float hintEnableTime;

    [SerializeField] GameObject levelComplete;
    [SerializeField] GameObject finalPosition;
    [SerializeField] GameObject[] platform;

    

    float counter;


    void Update()
    {
        if (platform[PlatformsLength() - 1].activeSelf) return;

        if (FindObjectOfType<KeyGovernor>().keySum >= FindObjectOfType<KeyGovernor>().keyActivationSum)
        {
            platform[PlatformsLength() - 1].SetActive(true);
            LastPlatformSetPosition();
        }

        counter += Time.deltaTime;
        
        if(counter >= hintEnableTime)
        {
            platform[0].SetActive(true);
            platform[1].SetActive(true);
        }

        if (counter > enableTime)
        {
            platform[PlatformsLength() - 1].SetActive(true);
            LastPlatformSetPosition();
        }
       
    }

    private int PlatformsLength()
    {
        return platform.Length;
    }

    private void LastPlatformSetPosition()
    {
        finalPosition.transform.position = startPosition;
    }

}
