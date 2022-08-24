using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnvironmentInteractions : MonoBehaviour
{
    [SerializeField] ParticleSystem burningParticles;
    [SerializeField] float stopBurningDelay = 0.5f;
    [SerializeField] ParticleSystem highBurningParticles;

    ThirdPersonController controller;

    private bool burning = false;
    private ParticleSystem burningObject;

    private bool highBurning = false;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.tag == "HighBurning")
        {
            if (highBurning) return;
            highBurning = true;
            HighBurningStarted();
        }

        if (hit.gameObject.tag == "Hot Plate")
        {
            BurningStarted();
            
        }
        if (hit.gameObject.tag != "Hot Plate") 
        {
            BurningStopped();
        }

        if (hit.gameObject.tag == "Disapear Floor")
        {
            hit.gameObject.GetComponent<FallingPlatforms>().SetCounting();
        }
    }

    private void Start()
    {
        controller = FindObjectOfType<ThirdPersonController>();
    }

    private void Update()
    {
        if (!controller.Grounded && burning)
        {
            BurningStopped();
        }
    }

    private void HighBurningStarted()
    {
        burningObject = Instantiate(highBurningParticles, gameObject.transform);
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

    public bool GetHighBurningCondition()
    {
        return highBurning;
    }


}
