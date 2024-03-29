using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using UnityEngine.XR.Interaction.Toolkit;

public class Player : MonoBehaviour, IDamageable
{
    public static Player Instance { get; set; }
    [field: SerializeField] public int MaxHealth { get; set; } = 3;
    public BaseGunManager CurrentGun { get; set; }

    private int health;
    [FormerlySerializedAs("Hands")]
    [SerializeField] private GameObject[] hands;

    [SerializeField] private AudioClip playerHurtSound;
    [SerializeField] private AudioClip playerFootsteps;
    private Rigidbody rb;
    private ContinuousMoveProviderBase continuousMoveProvider;
    
    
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
        AudioManager.Instance.PlaySFX(playerHurtSound, transform, 0.1f);
        
        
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
        rb = GetComponent<Rigidbody>();
        Health = MaxHealth;
        continuousMoveProvider = GetComponent<ContinuousMoveProviderBase>();
        
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    private void Update()
    {
        if (continuousMoveProvider.locomotionPhase == LocomotionPhase.Moving)
        {
            AudioManager.Instance.PlaySFX(playerFootsteps, transform, 0.5f);
        }
    }

    public GameObject[] GetHands()
    {
        return hands;
    }
}
