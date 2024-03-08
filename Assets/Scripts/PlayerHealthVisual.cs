using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthVisual : MonoBehaviour
{
    [SerializeField] private Image healthImage;
    
    private void Awake()
    {
        GameEvents.OnPlayerHealthChanged.AddListener(UpdateHealthVisual);
    }
    
    private void UpdateHealthVisual(int health)
    {
        // proportionally reduce the circle fill amount in relation to the current health and the max health
        healthImage.fillAmount = (float)health / Player.Instance.MaxHealth;
        healthImage.color = healthImage.fillAmount switch
        {
            //change the color of the circle between three different colors based on the current health
            > 0.5f => Color.green,
            > 0.25f => Color.yellow,
            _ => Color.red,
        };
    }
}
