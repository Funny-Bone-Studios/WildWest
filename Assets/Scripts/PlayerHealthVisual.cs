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

    private void Start()
    {
        UpdateHealthVisual(Player.Instance.Health);
    }
    private void UpdateHealthVisual(int health)
    {
        // proportionally reduce the circle fill amount in relation to the current health and the max health
        healthImage.fillAmount = (float)health / Player.Instance.MaxHealth;
        healthImage.color = healthImage.fillAmount switch
        {
            //change the color of the circle between three different colors based on the current health
            > 0.5f => stage1Color,
            > 0.25f => stage2Color,
            _ => stage3Color,
        };
    }
}
