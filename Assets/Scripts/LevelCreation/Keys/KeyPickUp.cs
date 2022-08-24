using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class KeyPickUp : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            KeyCounter keyCounter = FindObjectOfType<KeyCounter>();
            KeyGovernor keyGovernor = FindObjectOfType<KeyGovernor>();

            Vector3 posForParticles = gameObject.transform.position;

            keyGovernor.KeyCollected(posForParticles);
            keyCounter.CollectKey();

            Destroy(gameObject);
        }
    }


}
