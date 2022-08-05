using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Burning : MonoBehaviour
{
    [SerializeField] GameObject burningParticles;
    [SerializeField] float stopBurningDelay = 0.5f;

    ThirdPersonController controller;


    private bool burning = false;
    private GameObject burningObject;



    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.tag == "Hot Plate")
        {
            BurningStarted();
        }
        if (hit.gameObject.tag != "Hot Plate") 
        {
            BurningStopped();
        }

    }

    private void Start()
    {
        controller = FindObjectOfType<ThirdPersonController>();
    }

    private void Update()
    {
        if (!controller.Grounded)
        {
            if (!burning) return;
            BurningStopped();
        }
    }


    private void BurningStarted()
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
