using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Serialization;

public class Player : MonoBehaviour, IDamageable
{
    public static Player Instance { get; private set; }
    [field: SerializeField] public int MaxHealth { get; private set; } = 3;
    
    [SerializeField] private int health;
    [SerializeField] private GameObject[] Hands;
    
    
    public int Health
    {
        get => health;

        set => health = math.clamp(value, 0, MaxHealth);
    }
    public void ReceiveDamage(int amount, Collision col, GameObject bulletRef)
    {
        Debug.Log("player hit");
        if (!bulletRef.gameObject.CompareTag("EnemyBullet")) { return; }
        
        Health -= amount;
        if (Health <= 0)
        {
            GameEvents.OnPlayerDied?.Invoke();
        }
    }
    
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

    public GameObject[] GetHands()
    {
        return Hands;
    }
}
