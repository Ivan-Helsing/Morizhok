using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThanksMessage : MonoBehaviour
{
    [SerializeField] GameObject thanks;

    // Start is called before the first frame update
    void Start()
    {
        if(thanks.activeSelf) thanks.SetActive(false);

        if (PlayerPrefs.GetInt("LevelsCompleted") == 1)
        {
            thanks.SetActive(true);
        }
    }


    public void CloseWindow()
    {
        thanks.SetActive(false);
        PlayerPrefs.SetInt("LevelsCompleted", 0);
    }


}
