using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    private AutoScaler playerHeightScaler;
    [SerializeField] private Slider heightSlider;
    [SerializeField] private TextMeshProUGUI heightText;
    [SerializeField] private GameObject settingsContainer;
    private XRIDefaultInputActions inputActions;

    private void Awake()
    {
        inputActions = new XRIDefaultInputActions();
        inputActions.Utility.SettingsMenu.performed += _ => settingsContainer.SetActive(!settingsContainer.activeSelf);
    }


    private void Start()
    {
        playerHeightScaler = GetComponentInParent<AutoScaler>();
        heightSlider.value = playerHeightScaler.referenceHeight * 10;
        heightSlider.minValue = playerHeightScaler.minPlayerHeight * 10;
        heightSlider.maxValue = playerHeightScaler.maxPlayerHeight * 10;
        
        SetPlayerHeight();
        settingsContainer.SetActive(false);
    }


    public void SetPlayerHeight()
    {
        float playerHeightValue = heightSlider.value / 10f;
        
        heightText.text = "Player Height: " + playerHeightValue;
        playerHeightScaler.PlayerHeight = playerHeightValue;
        playerHeightScaler.Resize();
    }
    
    private void OnEnable()
    {
        inputActions.Utility.Enable();
    }

    private void OnDisable()
    {
        inputActions.Utility.Disable();
    }
}
