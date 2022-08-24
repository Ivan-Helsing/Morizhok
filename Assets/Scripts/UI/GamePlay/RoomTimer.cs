using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class RoomTimer : MonoBehaviour
{

    [SerializeField] TMP_Text timeText;

    //Counting seconds from 0 to 9 included
    private float secondsCounter;
    // counting seconds from 10 to 60 (not included) only the first digit (1,2,3,4,5)
    private int tenSeconds;
    //Counting minutes from 0 to 9 included
    private int minutesCounter;
    //Count minutes from 10 to 60 (not included) only the first digit (1,2,3,4,5)
    private int tenMinutes;
    //Count hours from 0 to 24 
    private int hourCounter;

    // Reset float to Zero count
    private float floatResetToZero = 0f;
    //Reset Integer to Zero count
    private int intResetToZero = 0;

    // >= will drop timer to zero (each digit by itself depends on maximum value of digit)
    //Seconds or minutes check variables.
    private int tenMultiplier = 10;
    //Seconds *10 or Minutes *10 check variables.
    private int sixMultiplier = 6;

    //Increase value of variable after overfloating variable lower graduation.
    private int increaserValue = 1;

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "Morizhok") { gameObject.SetActive(false); }
    }

    void Update()
    {
        TimeCounter();
        TimeVisualisation();
    }

    //Clear Timer counter
    private void TimeVisualisation()
    {
        timeText.text = tenMinutes.ToString() + minutesCounter.ToString() + ":" + tenSeconds.ToString() + Mathf.FloorToInt(secondsCounter).ToString();
    }

    private void TimeCounter()
    {
        secondsCounter += Time.deltaTime;

        ToTenSeconds();

        ToSixtySeconds();

        ToTenMinutes();

        ToSixtyMinutes();
    }



    private void ToTenSeconds()
    {
        if (secondsCounter >= tenMultiplier)
        {
            tenSeconds += increaserValue;
            secondsCounter = floatResetToZero;
        }
    }

    private void ToSixtySeconds()
    {
        if (tenSeconds >= sixMultiplier)
        {
            minutesCounter += increaserValue;
            tenSeconds = intResetToZero;
        }
    }

    private void ToTenMinutes()
    {
        if (minutesCounter >= tenMultiplier)
        {
            tenMinutes += increaserValue;
            minutesCounter = intResetToZero;
        }
    }

    private void ToSixtyMinutes()
    {
        if (tenMinutes >= sixMultiplier)
        {
            hourCounter += increaserValue;
            tenMinutes = intResetToZero;
        }
    }

}
