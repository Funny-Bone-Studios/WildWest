using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

public class Player : MonoBehaviour, IDamageable
{
    public static Player Instance { get; private set; }
    [field: SerializeField] public int MaxHealth { get; set; } = 3;
    public BaseGunManager CurrentGun { get; set; }

    [SerializeField] private int health;
    [FormerlySerializedAs("Hands")]
    [SerializeField] private GameObject[] hands;
    
    
    public int Health
    {
        get => health;

        set => health = math.clamp(value, 0, MaxHealth);
    }
    public void ReceiveDamage(int amount, Collider col, GameObject weaponRef)
    {
        String[] disallowedTags = {"Player", "Weapon"};
        
        if (!weaponRef.gameObject.CompareTag("EnemyBullet")) { return; }
        Debug.Log("player hit");
        
        Health -= amount;
        GameEvents.OnPlayerHealthChanged?.Invoke(Health);
        
        if (Health <= 0)
        {
            GameEvents.OnPlayerDied?.Invoke();
        }
        
        Debug.Log(col.name);

        /*if (!disallowedTags.Contains(col.tag))
        {
            Destroy(weaponRef);
        }*/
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
        return hands;
    }
}
