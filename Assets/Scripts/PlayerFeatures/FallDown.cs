using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StarterAssets;

public class FallDown : MonoBehaviour
{

    ThirdPersonController thirdPersonController;
    float counterGrounding;

    // Start is called before the first frame update
    void Start()
    {
        thirdPersonController = FindObjectOfType<ThirdPersonController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!thirdPersonController.Grounded)
        {
            counterGrounding += Time.deltaTime;
            Debug.Log(counterGrounding);
        }
        if (thirdPersonController.Grounded)
        {
            counterGrounding = 0;
        }
    }
}
