using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour, IDamageable
{
    public int MaxHealth { get; }
    public int Health { get; set; }
    

    private GameObject player;
    public AudioClip[] deathSounds;
    [SerializeField] private int health = 3;
    [SerializeField] private int deathDelay;
    [SerializeField] private bool isDead;
    [SerializeField] private PistolManager gun;
    [SerializeField] private GameObject[] drops;
    [SerializeField, Range(0.0f, 1.0f)] private float dropsChance;
    
    //AI Vars
    [Header("AI Settings")]
    [SerializeField] private int wanderRadius;
    [SerializeField] private int wanderWaitTime;
    [SerializeField] private int chaseRange;
    [SerializeField] private float chaseStopDistance;
    [SerializeField] private int attackDistance;
    [SerializeField] private float attackRate;
    [SerializeField] private LayerMask playerLayer;
    private float nextAttackTime;
    private Rigidbody rb;
    
    private NavMeshAgent navAgent;
    private enum State
    {
        Wandering,
        Chasing,
        Attacking,
    }

    private bool isWandering;
    private State currentState;
    
    private void Start()
    {
        navAgent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        UpdateState();
    }


    public void TakeDamage(GameObject enemyInstance)
    {
        /*var normalDamage = 1;
        var critDamage = health;

        if (enemyInstance.CompareTag("Body") && !isDead)
        {
            health -= normalDamage;
        }
        else if (enemyInstance.CompareTag("CritPoint") && !isDead)
        {
            health -= critDamage;
        }
        
        if (health > 0) return;
        
        gameObject.GetComponent<AudioSource>().PlayOneShot(deathSounds[Random.Range(0, deathSounds.Length)]);
        SpawnManager.Instance.RemainingEnemies--;
        isDead = true;
        rb.isKinematic = false;
        StartCoroutine(Death());*/
    }
    
    public void ReceiveDamage(int amount, Collision col, GameObject bulletRef)
    {
        if (!bulletRef.gameObject.CompareTag("PlayerBullet")) return;
        
        var normalDamage = amount;
        var critDamage = health;
        
        if (col.gameObject.CompareTag("Body") && !isDead)
        {
            health -= normalDamage;
        }
        else if (col.gameObject.CompareTag("CritPoint") && !isDead)
        {
            health -= critDamage;
        }
        
        Destroy(bulletRef);
        
        if (health > 0) return;
        
        //gameObject.GetComponent<AudioSource>().PlayOneShot(deathSounds[Random.Range(0, deathSounds.Length)]);
        if (!isDead)
        {
            isDead = true;
            rb.isKinematic = false;
            StartCoroutine(Death());
        }
        
        
    }

    private IEnumerator Death()
    {
        yield return new WaitForSeconds(deathDelay);
        SpawnManager.Instance.RemainingEnemies--;
        var drop = drops[Random.Range(0, drops.Length)];
        var offset = new Vector3(0, 8, 0);
        dropsChance = 1 - dropsChance;
        if (Random.value > dropsChance)
        {
            Instantiate(drop, transform.position + offset, drop.transform.rotation);
        }
        
        Destroy(transform.root.gameObject);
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
        
        var randX = Random.Range(-wanderRadius, wanderRadius);
        var randZ = Random.Range(-wanderRadius, wanderRadius);
        var position = transform.position;
        var randPoint = new Vector3(position.x + randX, 0, position.z + randZ);

        navAgent.SetDestination(randPoint);
        isWandering = true;
        StartCoroutine(WanderDelay());
    }

    private IEnumerator WanderDelay()
    {
        const double distanceThreshold = 0.1;

        while (Vector3.Distance(transform.position, navAgent.destination) >= distanceThreshold)
        {
            yield return null;
        }
        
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

        if (Vector3.Distance(transform.position, Player.Instance.transform.position) <= attackDistance)
        {
            currentState = State.Attacking;
        }
    }

    private void Attack()
    {

        if (Vector3.Distance(transform.position, Player.Instance.transform.position) > attackDistance)
        {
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
            gun.Shoot();
        }
       
        nextAttackTime = Time.time + attackRate;
    }

    #endregion

    
}





