using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MisteryTimer : MonoBehaviour
{
    private float counter;

    void Update()
    {
        PlatformsTimer();
    }

    public void PlatformsTimer()
    {
        counter += Time.deltaTime;
        if(counter >= 15f)
        {
            MisteryPlatform[] misteryPlatform = FindObjectsOfType<MisteryPlatform>(true);
            foreach(MisteryPlatform platform in misteryPlatform)
            {
                platform.HidePlatform();
            }
            counter = 0f;
        }
    }

}
