using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Serialization;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; } 
    [SerializeField] private int health;
    [SerializeField] private GameObject[] Hands;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    public int Health
    {
        get => health;

        set => health = math.clamp(value, 0, maxHealth);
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

    public GameObject[] GetHands()
    {
        return Hands;
    }

    
}
