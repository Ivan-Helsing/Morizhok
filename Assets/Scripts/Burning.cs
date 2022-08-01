using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Burning : MonoBehaviour
{
    [SerializeField] GameObject burningParticles;
    [SerializeField] float stopBurningDelay = 0.5f;


    private bool burning = false;
    private GameObject burningObject;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.tag == "Hot Plate")
        {
            BurningNow();
        }
        if (hit.gameObject.tag != "Hot Plate") 
        {
            BurningStopped();
        }
    }

    private void BurningNow()
    {
        if (burning) { return; }
        burning = true;
        burningObject = Instantiate(burningParticles, gameObject.transform);
    }

    private void BurningStopped()
    {
        if (burning)
        {
            burningObject.GetComponentInChildren<ParticleSystem>().Stop();
            Destroy(burningObject, stopBurningDelay);
            burning = false;
        }
    }

    public bool GetBurningCondition()
    {
        return burning;
    }

}
