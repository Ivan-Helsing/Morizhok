using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using StarterAssets;
using UnityEngine.SceneManagement;

public class PlayerResources : MonoBehaviour
{


    [Header("Player Characteristics")]
    [SerializeField] float playerMaxHealth;
    [SerializeField] float playerMaxEndurance;

    public float playerCurrentHealth;
    public float playerCurrentEndurance;

    public bool playerAlive;

    [Header("Player Characteristics Bars")]
    [SerializeField] TMP_Text playerHealthText;
    [SerializeField] TMP_Text playerEnduranceText;

    [SerializeField] Image healthBar;
    [SerializeField] Image enduranceBar;

    StarterAssetsInputs starterAssetsInputs;
    EnvironmentInteractions environmentInteractions;
    PauseMenuActions pauseMenuActions;

    // For calculation damage from burning
    private float damage;
    private int clearDamage;

    //For calculation Endurance consumption from sprint 
    private float outflow;
    private int clearOutflow;

    public float restoreRate = 0.3f;
    private float restoreEnduranceValue;


    void Start()
    {
        InitializeScriptObjects();

        playerCurrentHealth = playerMaxHealth;
        playerCurrentEndurance = playerMaxEndurance;
    }

    void Update()
    {
        if (pauseMenuActions.IsGameOverMenuActive()) return;
        //Health
        HealthDamaging();
        HealthFillAmount();
        ShowHealth();
        PlayerAlive();

        // Endurance
        EnduranceConsumable();
        SwitchOffSprint();
        EnduranceFillAmount();
        ShowEndurance();        
        RestoreEndurance();
    }

    private void PlayerAlive()
    {
        if (playerCurrentHealth <= 0)
        {
            playerAlive = false;
        }
        else playerAlive = true;
    }

    private void InitializeScriptObjects()
    {
        starterAssetsInputs = FindObjectOfType<StarterAssetsInputs>();
        environmentInteractions = FindObjectOfType<EnvironmentInteractions>();
        pauseMenuActions = FindObjectOfType<PauseMenuActions>();
    }

    private void HealthFillAmount()
    {
        healthBar.fillAmount = playerCurrentHealth / playerMaxHealth;
    }

    private void EnduranceFillAmount()
    {
        
        enduranceBar.fillAmount = playerCurrentEndurance / playerMaxEndurance;
    }

    private void ShowEndurance()
    {
        playerEnduranceText.text = Mathf.FloorToInt(playerCurrentEndurance).ToString() + " / " + playerMaxEndurance.ToString();
    }

    private void ShowHealth()
    {
        playerHealthText.text = Mathf.FloorToInt(playerCurrentHealth).ToString() + " / " + playerMaxHealth.ToString();
    }

    private void HealthDamaging()
    {
        if (playerCurrentHealth <= 0f)
        {
            pauseMenuActions.GameOverActive();
            return;
        }

        if (environmentInteractions.GetHighBurningCondition())
        {
            damage += Time.deltaTime * 10;
            if (damage >= 5)
            {
                clearDamage = Mathf.FloorToInt(damage);
                damage = 0f;
            }
        }

        if (environmentInteractions.GetBurningCondition() && !environmentInteractions.GetHighBurningCondition())
        {
            damage += Time.deltaTime;
            if (damage >= 1)
            {
                clearDamage = Mathf.FloorToInt(damage);
                damage = 0f;
            }
        }
        if (clearDamage >= 1)
        {
            playerCurrentHealth -= clearDamage;
            clearDamage = 0;
        }
    }

    private void EnduranceConsumable()
    {
        if (SceneManager.GetActiveScene().name == "Morizhok") { return; }

        if (playerCurrentEndurance <= 0f)
        {
            playerCurrentEndurance = 0f;
            return;
        }

        if (starterAssetsInputs.sprint)
        {
            outflow += Time.deltaTime;
            if (outflow >= 1)
            {
                clearOutflow = Mathf.FloorToInt(outflow);
                outflow = 0f;
            }
        }
        if (clearOutflow >= 1)
        {
            playerCurrentEndurance -= clearOutflow;
            clearOutflow = 0;
        }
    }

    //if not enough endurance automatically switch off Sprint Stance
    private void SwitchOffSprint() 
    {
        if (playerCurrentEndurance <= 0)
        {
            starterAssetsInputs.sprint = false;
        }
    }

    private void RestoreEndurance()
    {
        if (playerCurrentEndurance == playerMaxEndurance) return;
        restoreEnduranceValue += Time.deltaTime * restoreRate;

        if (restoreEnduranceValue >= 1)
        {
            playerCurrentEndurance += Mathf.FloorToInt(restoreEnduranceValue);
            restoreEnduranceValue = 0;
        }
    }


}
