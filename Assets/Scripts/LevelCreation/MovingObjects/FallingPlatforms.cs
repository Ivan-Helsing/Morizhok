using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingPlatforms : MonoBehaviour
{
    [SerializeField] float secondsToDesapear = 5f;

    bool counting = false;
    private float countDown;

    
    void Update()
    {
        if(counting)
        {
            countDown += Time.deltaTime;
            if (countDown >= secondsToDesapear)
            {
                gameObject.SetActive(false);
            }
        }
    }

    public bool SetCounting()
    {
        return counting = true;
    }

}
