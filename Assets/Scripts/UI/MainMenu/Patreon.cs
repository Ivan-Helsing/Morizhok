using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Patreon : MonoBehaviour
{
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject supportInfo;
    [SerializeField] GameObject creatorsInfo;


    public void SupportOnPatreon()
    {
        Application.OpenURL("https://www.patreon.com/ivanhelsing");
    }

    public void SupportInfoWithMainMenu()
    {
        SupportInfo();
        MainMenu();
    }

    public void CreatorsInfoWithMainMenu()
    {
        CreatorsInfo();
        MainMenu();
    }


    public void SupportInfo()
    {
        supportInfo.SetActive(!supportInfo.activeSelf);
    }

    public void MainMenu()
    {
        mainMenu.SetActive(!mainMenu.activeSelf);
    }

    public void CreatorsInfo()
    {
        creatorsInfo.SetActive(!creatorsInfo.activeSelf);
    }

}
