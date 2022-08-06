using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using StarterAssets;

public class SprintHolded : MonoBehaviour
{
    StarterAssetsInputs starterAssetsInputs;


    [SerializeField] Color32 sprintEnabled;
    [SerializeField] Color32 sprintDisabled;


    void Start()
    {
        starterAssetsInputs = FindObjectOfType<StarterAssetsInputs>();
    }


    void Update()
    {
        if (!starterAssetsInputs.sprint)
        {
            gameObject.GetComponent<Image>().color = sprintEnabled; // new Color32(155, 155, 155, 255);
        }
        else
        {
            gameObject.GetComponent<Image>().color = sprintDisabled; // new Color32(255, 255, 255, 255);
        }
    }
}
