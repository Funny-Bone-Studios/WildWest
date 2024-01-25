using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private int health;
    
     public int Health
    {
        get => health;

        set => health = math.clamp(Health, 0, maxHealth);
    }

    [field: SerializeField] public int maxHealth { get; private set; } = 3;

    public void ReceiveDamage(int damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            GameEvents.OnPlayerDied?.Invoke();
        }
    }

    
}
