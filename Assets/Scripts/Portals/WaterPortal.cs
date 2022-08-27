using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterPortal : MonoBehaviour
{
    [SerializeField] GameObject homePortal;
    [SerializeField] ParticleSystem teleportEffect;


    private void OnTriggerEnter(Collider other)
    {
        var portalEffect = Instantiate(teleportEffect, homePortal.transform.position, Quaternion.Euler(-90, 0, 0));

        other.GetComponent<CharacterController>().enabled = false;
        other.transform.position = homePortal.transform.position;
        other.GetComponent<CharacterController>().enabled = true;

    }

}
