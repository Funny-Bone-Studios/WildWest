using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour
{
    public AudioClip[] deathSounds;
    [SerializeField] private int health = 3;
    [SerializeField] private int deathDelay;
    [SerializeField] private bool isDead;
    [SerializeField] private GameObject bulletPrefab;
    
    //AI Vars
    [Header("AI Settings")]
    [SerializeField] private int wanderRadius;
    [SerializeField] private int wanderWaitTime;
    [SerializeField] private int chaseRange;
    [SerializeField] private float chaseStopDistance;
    [SerializeField] private int attackDistance;
    [SerializeField] private float attackRate;
    private float nextAttackTime;
    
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
    }

    private void FixedUpdate()
    {
        UpdateState();
    }


    public void TakeDamage(GameObject enemyInstance)
    {
        var normalDamage = 1;
        var critDamage = health;

        if (enemyInstance.CompareTag("Body") && !isDead)
        {
            health -= normalDamage;
            gameObject.GetComponent<AudioSource>().PlayOneShot(deathSounds[UnityEngine.Random.Range(0, deathSounds.Length)]);
            SpawnManager.Instance.remainingEnemies--;
            SpawnManager.Instance.spawnedIn--;
            isDead = true;
            StartCoroutine(Death());
        }
        else if (enemyInstance.CompareTag("CritPoint") && !isDead)
        {
            health -= critDamage;
        }
    }

    private IEnumerator Death()
    {

        yield return new WaitForSeconds(deathDelay);
        Destroy(transform.root.gameObject);
    }
    
    #region AI

    private void UpdateState()
    {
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
        const double distanceThreshold = 0.5;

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
        transform.LookAt(Player.Instance.transform);

        if (Time.time > nextAttackTime)
        {
            var currentPosition = transform.position;
            var currentRotation = transform.rotation;
            var offset = 2;
            var spawnPosition = currentPosition + currentRotation * Vector3.forward * offset;
            
            nextAttackTime = Time.time + attackRate;
            Instantiate(bulletPrefab, spawnPosition, bulletPrefab.transform.rotation);
        }
        
    }

    #endregion

}





