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

    [SerializeField] private int health;
    [SerializeField] private GameObject[] hands;
    [SerializeField] private AudioClip playerHurtSound;
    [SerializeField] private AudioClip playerFootsteps;
    
    private Rigidbody rb;
    private ContinuousMoveProviderBase continuousMoveProvider;

    [Header("Player Bounds")]
    
    [SerializeField] private float yLimit;
    
    public GameObject Level;
    
    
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
        continuousMoveProvider = GetComponent<ContinuousMoveProviderBase>();
        
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
        
        /*var renderers = Level.GetComponentsInChildren<Renderer>();
        var minPoint = renderers[0].bounds.min;
        var maxPoint = renderers[0].bounds.max;

        foreach (var renderer in renderers)
        {
            minPoint = Vector3.Min(minPoint, renderer.bounds.min);
            maxPoint = Vector3.Max(maxPoint, renderer.bounds.max);
        }

        negativeLimits = minPoint;
        positiveLimits = maxPoint;
        Debug.Log(positiveLimits);
        Debug.Log(negativeLimits);*/
        
    }

    private void Update()
    {
        if (continuousMoveProvider.locomotionPhase == LocomotionPhase.Moving)
        {
            AudioManager.Instance.PlaySFX(playerFootsteps, transform, 0.5f);
        }
    }

    private void FixedUpdate()
    {
        KeepInBounds();
    }

    private void KeepInBounds()
    {
        // Calculates what the position will be at the end of the current FixedUpdate frame based on the current
        // position and velocity of the rigid body. 
        var positionAtEndOfFrame = rb.position + rb.velocity * Time.deltaTime;
        
        // Adjusts the calculated position to be within the allowed y axis range.
        positionAtEndOfFrame.y = Mathf.Clamp(positionAtEndOfFrame.y, -math.INFINITY, yLimit);
        // Calculates a new velocity that will take the player to the adjusted position which is inside the x range.
        var clampedVelocity = (positionAtEndOfFrame - rb.position) / Time.deltaTime;
        // Sets the velocity to the new velocity
        rb.velocity = clampedVelocity;
        
    }

    public GameObject[] GetHands()
    {
        return hands;
    }
}
