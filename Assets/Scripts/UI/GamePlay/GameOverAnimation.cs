using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverAnimation : MonoBehaviour
{

    Image currentImage;
    Color32 startColor;

    [SerializeField] float increasingRate;
    private float fillingValue;
    private byte newAlphaValue;


    void Update()
    {
        if (currentImage == null)
        {
            currentImage = gameObject.GetComponent<Image>();
        }

        ColorAlphaIncreasing();
    }

    private void ColorAlphaIncreasing()
    {
        if (newAlphaValue >= 255)
        {
            newAlphaValue = 255;
            return;
        }
        fillingValue += Time.deltaTime * increasingRate;
        if(fillingValue >= 5f)
        {
            newAlphaValue += 5;
            fillingValue = 0;
        }
        currentImage.color = new Color32(70, 0, 0, newAlphaValue);
    }
}
