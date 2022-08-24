using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyCollector : MonoBehaviour
{
    ExitActivator exitActivator;

    private void Start()
    {
        
        exitActivator = FindObjectOfType<ExitActivator>(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            
            exitActivator.numberOfKeys += 1;
            exitActivator.ExitActive();
            Debug.Log("Key Collected");
            Destroy(gameObject);
        }
    }

}
