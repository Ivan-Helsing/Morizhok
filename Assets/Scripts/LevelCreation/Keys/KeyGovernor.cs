using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyGovernor : MonoBehaviour
{

    [SerializeField] ParticleSystem keyCollectEffect;
    [SerializeField] ParticleSystem levelCompleteEffect;

    //[SerializeField] GameObject levelComplete;

    [Tooltip("Not less then 1")]
    public byte keyActivationSum = 1;

    public byte keySum = 0;


    public void PickUpLevelComplete(Vector3 vector3)
    {
        ParticleSystem completeKey = Instantiate(levelCompleteEffect, vector3, Quaternion.Euler(-90f, 0f, 0f));
        //todo 
    }

    public void KeyCollected(Vector3 particlesPosition)
    {
        keySum++;
        Instantiate(keyCollectEffect, particlesPosition, Quaternion.identity);

        if (keySum >= keyActivationSum)
        {
            KeyLevelCompleted levelCompleteObject = FindObjectOfType<KeyLevelCompleted>(true);

            if (levelCompleteObject.GetStatement()) return;

            levelCompleteObject.ActivateKeyLevelComplete();
        }
    }


}
