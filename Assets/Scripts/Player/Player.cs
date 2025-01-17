using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;

public class Player : MonoBehaviour, IDamageable
{
    public static Player Instance { get; set; }
    [field: SerializeField] public int MaxHealth { get; set; } = 3;
    public ModifierGunManager CurrentGun { get; set; }

    private int health;
    [FormerlySerializedAs("Hands")]
    [SerializeField] private GameObject[] hands;
    [SerializeField] private AudioClip playerHurtSound;
    [SerializeField] private AudioClip playerFootsteps;
    [SerializeField] private XRBaseController Lcontroller;
    [SerializeField] private XRBaseController Rcontroller;
    
    private Rigidbody rb;
    private ContinuousMoveProviderBase continuousMoveProvider;

    [Header("Player Bounds")]
    
    [SerializeField] private float yLimit;


    public Transform head;
    public Transform origin;
    public Transform target;

    private bool Recentered;
    
    [Header("Dash Settings")]
    [SerializeField] private float dashDistance = 5f;
    [SerializeField] private float dashCooldown = 5f;
    [SerializeField] private float lerpSpeed = 0.2f;
    [SerializeField] private Transform cameraOffset;
    [SerializeField] private LayerMask dashIgnoreLayers;
    private bool canDash = true;
    private XRIDefaultInputActions inputActions;
    private Vector3 lastNonZeroVelocity;
    private Vector3 lastPosition;

    public void Recenter()
    {
        Recentered = true;
        XROrigin xrOrigin = GetComponent<XROrigin>();
        xrOrigin.MoveCameraToWorldLocation(target.position);
        xrOrigin.MatchOriginUpCameraForward(target.up, target.forward);
    }
    
    public int Health
    {
        get => health;

        set => health = math.clamp(value, 0, MaxHealth);
    }
    public void ReceiveDamage(int amount, Collider col, GameObject weaponRef)
    {
        if (!weaponRef.gameObject.CompareTag("EnemyBullet")) { return; }
        
        Health -= amount;
        GameEvents.OnPlayerHealthChanged?.Invoke(Health);
        AudioManager.Instance.PlaySFX(playerHurtSound, transform, 0.1f);
        TriggerHaptic();
        
        if (Health <= 0)
        {
            GameEvents.OnPlayerDied?.Invoke();
        }
    }
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Health = MaxHealth;
        continuousMoveProvider = GetComponent<ContinuousMoveProviderBase>();
        inputActions = new XRIDefaultInputActions();
        inputActions.XRIRightHand.Dash.performed += _ => Dash();
        lastNonZeroVelocity = transform.forward;
        lastPosition = transform.position;
        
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
        
        // Update lastNonZeroVelocity if the player's position has changed
        if (transform.position != lastPosition)
        {
            lastNonZeroVelocity = (transform.position - lastPosition).normalized;
            lastPosition = transform.position;
        }

        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost)
        {
            GetComponent<ActionBasedContinuousMoveProvider>().moveSpeed = 0;
            GetComponent<ActionBasedContinuousTurnProvider>().turnSpeed = 0;
        }
    }

    private void LateUpdate()
    {
        if (Recentered) return;
        StartCoroutine(RecenterCoroutine());
    }
    
    private IEnumerator RecenterCoroutine()
    {
        yield return new WaitForSeconds(0.1f);
        Recenter();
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
        
        // Adjusts the calculated position to be within the allowed y-axis range.
        positionAtEndOfFrame.y = Mathf.Clamp(positionAtEndOfFrame.y, -math.INFINITY, yLimit);
        // Calculates a new velocity that will take the player to the adjusted position which is inside the x range.
        var clampedVelocity = (positionAtEndOfFrame - rb.position) / Time.deltaTime;
        // Sets the velocity to the new velocity
        rb.velocity = clampedVelocity;
        
    }
    
    private void TriggerHaptic()
    {
        Lcontroller.SendHapticImpulse(0.6f, 0.3f);
        Rcontroller.SendHapticImpulse(0.6f, 0.3f);
    }

    public GameObject[] GetHands()
    {
        return hands;
    }

    private void Dash()
    {
        if (!canDash) return;

        // Use the last non-zero velocity for the dash direction
        var dashDirection = lastNonZeroVelocity;
        var targetPosition = transform.position + dashDirection * dashDistance;

        // Check if the path to the target position intersects with any colliders
        if (!Physics.Linecast(transform.position, targetPosition, dashIgnoreLayers))
        {
            // If it doesn't, start the dash coroutine
            StartCoroutine(SmoothDash(transform.position, targetPosition, lerpSpeed));
        }
    }

    
    
    private IEnumerator SmoothDash(Vector3 start, Vector3 end, float duration)
    {
        var elapsed = 0f;
        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(start, end, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = end;
        StartCoroutine(DashCooldown());
    }
    
    IEnumerator DashCooldown()
    {
        canDash = false;
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
    
    private void OnEnable()
    {
        inputActions.XRIRightHand.Enable();
    }

    private void OnDisable()
    {
        inputActions.XRIRightHand.Disable();
    }
}
