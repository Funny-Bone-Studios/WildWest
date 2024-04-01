using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthVisual : MonoBehaviour
{
    [SerializeField] private Image healthImage;
    [SerializeField] private Color stage1Color = Color.green;
    [SerializeField] private Color stage2Color = Color.yellow;
    [SerializeField] private Color stage3Color = Color.red;
    
    private void Awake()
    {
        GameEvents.OnPlayerHealthChanged.AddListener(UpdateHealthVisual);
    }

    private void OnDestroy()
    {
        GameEvents.OnPlayerHealthChanged.RemoveListener(UpdateHealthVisual);
    }

    private void Start()
    {
        UpdateHealthVisual(Player.Instance.Health);
    }
    private void UpdateHealthVisual(int health)
    {
        // proportionally reduce the circle fill amount in relation to the current health and the max health
        float healthPercentage = (float)health / Player.Instance.MaxHealth;
        healthImage.fillAmount = healthPercentage;

        healthImage.color = healthPercentage switch
        {
            // change the color based on the health percentage
            > 0.7f => stage1Color,
            > 0.3f => stage2Color,
            _ => stage3Color
        };
    }
}
