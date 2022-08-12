using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyCollector : MonoBehaviour
{
    KeyCounter keyCounter;
    ExitActivator exitActivator;

    private void Start()
    {
        keyCounter = FindObjectOfType<KeyCounter>();
        exitActivator = FindObjectOfType<ExitActivator>(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            keyCounter.CollectKey();
            exitActivator.numberOfKeys += 1;
            exitActivator.ExitActive();
            Debug.Log("Key Collected");
            Destroy(gameObject);
        }
    }

}
