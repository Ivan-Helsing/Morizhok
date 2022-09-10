using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Menu : MonoBehaviour
{
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject settingsMenu;
    [SerializeField] GameObject supportInfo;
    [SerializeField] GameObject creatorsInfo;


    private void Start()
    {
        ActivateMainMenu();
    }

    // if main menu not activated on start - active it. If another activated - deactivate it.
    private void ActivateMainMenu()
    {
        if (!mainMenu.activeSelf) { mainMenu.SetActive(true); }
        if (settingsMenu.activeSelf) { settingsMenu.SetActive(false); }
        if (supportInfo.activeSelf) { supportInfo.SetActive(false); }
        if (creatorsInfo.activeSelf) { creatorsInfo.SetActive(false); }
    }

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

    public void Settings()
    {
        if (mainMenu.activeSelf)
        {
            settingsMenu.SetActive(!settingsMenu.activeSelf);
            mainMenu.SetActive(!mainMenu.activeSelf);
        }
        else
        {
            settingsMenu.SetActive(!settingsMenu.activeSelf);
            mainMenu.SetActive(!mainMenu.activeSelf);
        }
        
    }

}
