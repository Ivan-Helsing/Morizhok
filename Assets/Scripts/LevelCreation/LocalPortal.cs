using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class LocalPortal : MonoBehaviour
{
    [SerializeField] GameObject destination;
    [SerializeField] ParticleSystem effect;


    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            other.GetComponent<CharacterController>().enabled = false;
            other.GetComponentInChildren<Geometry>().ObjectStance(false);
            other.transform.position = destination.transform.position;
            Instantiate(effect, destination.transform);
            other.GetComponent<CharacterController>().enabled = true;
            other.GetComponentInChildren<Geometry>(true).ObjectStance(true);
        }
    }

}
