using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.Audio;
using UnityEngine.XR.Interaction.Toolkit;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour, IDamageable
{
    [field: SerializeField] public int MaxHealth { get; set; } = 3;
    public int Health
    {
        get => health;

        set => health = math.clamp(value, 0, MaxHealth);
    }
    public bool CanShoot {get; set;}
    public bool isDead;
    public AudioClip[] deathSounds;
    
    private int health = 3;
    private GameObject player;
    private Animator anim;
    private BoxCollider rootRobotCollider;
    private Animator critLightAnim;
    private Outline enemyOutline;
    
    [SerializeField] private AudioClip enemyExplodeSound;
    [SerializeField] private AudioClip enemyHitSound;
    //[SerializeField] private AudioClip enemyFallApartSound;
    [SerializeField] private EnemyGun gun;
    [SerializeField] private AudioClip enemyShootSound;
    [SerializeField] private GameObject riggedRobot;
    [SerializeField] private GameObject parentedRobot;
    [SerializeField] private GameObject critLight;
    [SerializeField] private GameObject sparks;

    [SerializeField] private GameObject enemyGun;
    [SerializeField] private Material enemyGunDamagedMaterial;
    [Range(0f, 1f)] public float enemyGunSpawnChance;
    
    [SerializeField] private GameObject enemyHead;
    [SerializeField] private GameObject cowboyHat;
    [SerializeField] private Material enemyHeadDamagedMaterial;
    [Range(0f, 1f)] public float enemyHeadSpawnChance;
    
    
    //AI Vars
    [Header("AI Settings")]
    [SerializeField] private int wanderRadius;
    [SerializeField] private int wanderWaitTime;
    [SerializeField] private int chaseRange;
    [SerializeField] private float chaseStopDistance;
    [SerializeField] private int attackDistance;
    [SerializeField] private float attackRate;
    [SerializeField] private float edgeThreshold = 2;
    [SerializeField] private float navMeshRadius = 50;
    [SerializeField] private LayerMask playerLayer;
    
    
    [Header("Gizmo Settings")]
    [SerializeField] private bool drawNavMeshRadius;
    [SerializeField] private bool drawEdgeThreshold;
    [SerializeField] private bool drawWanderRadius;
    [SerializeField] private bool drawChaseRange;
    [SerializeField] private bool drawChaseStopDistance;
    [SerializeField] private bool drawAttackDistance;
    
    private float nextAttackTime;
    private Rigidbody rb;
    private bool firstSpawn = true;
    private NavMeshAgent navAgent;
    private enum State
    {
        Wandering,
        Chasing,
        Attacking,
    }

    private bool isWandering;
    private State currentState;
    private static readonly int Walk = Animator.StringToHash("Walk");
    private static readonly int Idle = Animator.StringToHash("Idle");
    private static readonly int Idle2 = Animator.StringToHash("Idle2");
    private static readonly int PrimeAttack = Animator.StringToHash("PrimeAttack");
    private static readonly int Fire = Animator.StringToHash("Fire");


    private void Awake()
    {
        GameEvents.OnEnemyOutlinesChanged?.AddListener(ToggleOutlines());
    }

    private void Start()
    {
        navAgent = GetComponent<NavMeshAgent>();
        enemyOutline = riggedRobot.transform.parent.GetComponent<Outline>();
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
        critLightAnim = critLight.GetComponent<Animator>();
        rootRobotCollider = GetComponent<BoxCollider>();
        Health = MaxHealth;

        enemyOutline.enabled = Settings.Instance.toggleEnemyOutlines;
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost || Settings.Instance.isPaused)
        {
            navAgent.enabled = false;
            anim.enabled = false;
            return;
        }
        
        navAgent.enabled = true;
        anim.enabled = true;
        
        UpdateState();
    }
    
    private UnityAction<bool> ToggleOutlines()
    {
        return (outlineToggle) => enemyOutline.enabled = outlineToggle;
    }
    
    public void ReceiveDamage(int amount, Collider col, GameObject weaponRef)
    {
        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost || Settings.Instance.isPaused) return;
        
        if (weaponRef is not null)
        {
            if (weaponRef.gameObject.CompareTag("EnemyBullet")) return;
        }

        Health -= amount;
        AudioManager.Instance.PlaySFX(enemyHitSound, transform, 0.2f, 0.5f);
        
        
        if (health <= MaxHealth / 2 && health > 3)
        {
            critLight.GetComponent<Light>().color = Color.yellow;
        }
        else if (health <= 3)
        {
            critLightAnim.enabled = true;
            critLight.GetComponent<Light>().color = Color.red;
            sparks.SetActive(true);
        }
        
        if (health > 0) return;
        
        if (!isDead)
        {
            AudioManager.Instance.PlaySFX(deathSounds[Random.Range(0, deathSounds.Length)], transform, 1f, 1f);
            isDead = true;
            anim.Play("Die");
            critLightAnim.speed = 2f;
            rb.isKinematic = false;
        }
        
    }

    public void Death()
    {
        
        var gunSpawnChance = 1 - enemyGunSpawnChance;
        var headSpawnChance = 1 - enemyHeadSpawnChance;
        
        if (Random.value < gunSpawnChance)
        {
            Destroy(enemyGun.GetComponent<XRGrabVelocityTracked>());
            Destroy(enemyGun.GetComponent<Outline>());
            enemyGun.GetComponent<EnemyRayGun>().enabled = false;
            enemyGun.GetComponent<MeshRenderer>().material = enemyGunDamagedMaterial;
        }
        
        if (Random.value < headSpawnChance)
        {
            Destroy(enemyHead.GetComponent<XRGrabVelocityTracked>());
            Destroy(enemyHead.GetComponent<Outline>());
            enemyHead.GetComponent<Grenade>().enabled = false;
            enemyHead.GetComponent<MeshRenderer>().material = enemyHeadDamagedMaterial;
        }
        
        foreach (Transform child in riggedRobot.transform)
        {
            Collider collider = child.GetComponent<Collider>();
            if (collider != null)
            {
                PhysicMaterial material = collider.material;
                if (material != null)
                {
                    material.bounciness = 0;
                }
            }
        }
        
        AudioManager.Instance.PlaySFX(enemyExplodeSound, transform, 1f, 5f);
        //AudioManager.Instance.PlaySFX(enemyFallApartSound, transform, 1f, 1f);
        rb.isKinematic = true;
        rootRobotCollider.enabled = false;
        cowboyHat.transform.SetParent(parentedRobot.transform);
        cowboyHat.GetComponent<Rigidbody>().useGravity = true;
        cowboyHat.GetComponent<Rigidbody>().isKinematic = false;
        GetComponentInChildren<Outline>().enabled = false;
        riggedRobot.SetActive(false);
        parentedRobot.SetActive(true);
        SpawnManager.Instance.RemainingEnemies--;
    }
    
    
    public void CallDeferred(IEnumerator caller)
    {
        StartCoroutine(caller);
    }

    public void CallDeferred(Action caller)
    {
        caller.Invoke();
    }
    
    #region AI

    private void UpdateState()
    {
        if (isDead) 
        {
            navAgent.enabled = false;
            return; 
        }
        switch (currentState)
        {
            case State.Wandering:
                Wander();
                break;
            case State.Chasing:
                Chase();
                break;
            case State.Attacking:
                Attack();
                break;
        }
    }

    private void Wander()
    {
        if (Vector3.Distance(transform.position, Player.Instance.transform.position) <= chaseRange)
        {
            currentState = State.Chasing;
            return;
        }

        if (isWandering) return;

        Vector3 destinationPoint;

        if (firstSpawn)
        {
            destinationPoint = transform.position + transform.forward * wanderRadius;
            firstSpawn = false;
        }
        else if (Vector3.Distance(transform.position, Vector3.zero) < navMeshRadius - edgeThreshold)
        {
            var randX = Random.Range(-wanderRadius, wanderRadius);
            var randZ = Random.Range(-wanderRadius, wanderRadius);
            var position = transform.position;
            destinationPoint = new Vector3(position.x + randX, 0, position.z + randZ);
        }
        else
        {
            // If the enemy is near the edge of the navMesh, move towards the center
            Vector3 toCenter = Vector3.zero - transform.position;
            toCenter = toCenter.normalized * wanderRadius;
            destinationPoint = transform.position + toCenter;
        }

        navAgent.SetDestination(destinationPoint);
        isWandering = true;
        anim.SetTrigger(Walk);
        anim.ResetTrigger(Idle);
        anim.ResetTrigger(Idle2);

        StartCoroutine(WanderDelay());
    }

    private IEnumerator WanderDelay()
    {
        const double distanceThreshold = 0.1;

        while (Vector3.Distance(transform.position, navAgent.destination) >= distanceThreshold)
        {
            yield return null;
        }
        
        anim.ResetTrigger(Walk);
        anim.SetTrigger(Idle);
        anim.SetTrigger(Idle2);
        
        yield return new WaitForSeconds(wanderWaitTime);
        isWandering = false;
    }

    private void Chase()
    {
        const double tolerance = 0.1;
        if (Math.Abs(navAgent.stoppingDistance - chaseStopDistance) > tolerance)
        {
            navAgent.stoppingDistance = chaseStopDistance;
        }
        navAgent.SetDestination(Player.Instance.transform.position);
        //anim.SetTrigger(Walk);

        if (Vector3.Distance(transform.position, Player.Instance.transform.position) <= attackDistance)
        {
            currentState = State.Attacking;
            anim.SetTrigger(PrimeAttack);
            //anim.ResetTrigger(Fire);
            
        }
    }

    private void Attack()
    {

        if (Vector3.Distance(transform.position, Player.Instance.transform.position) > attackDistance)
        {
            anim.SetTrigger(Walk);
            currentState = State.Chasing;
            return;
        }


        Vector3 lookDirectionPlayer = (Player.Instance.transform.position - transform.position).normalized;
        lookDirectionPlayer.y = 0;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.LookRotation(lookDirectionPlayer), Time.deltaTime * 3f);
        //transform.LookAt(Player.Instance.transform);

        if (!(Time.time > nextAttackTime)) return;

        RaycastHit hit;

        const float offset = 0.5f;
        var rayPosition = transform.position + new Vector3(0, offset, 0);
        
        Debug.DrawLine(rayPosition, transform.TransformDirection(Vector3.forward), Color.green, 10);
        if (Physics.Raycast(rayPosition, transform.TransformDirection(Vector3.forward), out hit, attackDistance, playerLayer))
        {
            anim.SetTrigger(Fire);
            StartCoroutine(WaitForAnimation());
        }
       
        nextAttackTime = Time.time + attackRate;
    }
    
    void OnDrawGizmos()
    {
        // Draw the navMeshRadius
        if (drawNavMeshRadius)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(Vector3.zero, navMeshRadius);
        }
        
        // Draw the edgeThreshold
        if (drawEdgeThreshold)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(Vector3.zero, navMeshRadius - edgeThreshold);
        }
        
        // Draw the wanderRadius
        if (drawWanderRadius)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, wanderRadius);
        }

        if (drawChaseRange)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, chaseRange);
        }

        if (drawChaseStopDistance)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, chaseStopDistance);
        }

        if (drawAttackDistance)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, attackDistance);
        }
    }

    private IEnumerator WaitForAnimation()
    {
        yield return new WaitUntil( () => CanShoot);
        gun.Shoot();
        AudioManager.Instance.PlaySFX(enemyShootSound, transform);
        CanShoot = false;
    }

    #endregion

    
}





