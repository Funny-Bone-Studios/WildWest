using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour
{
    public AudioClip[] deathSounds;
    [SerializeField] private int health = 3;
    [SerializeField] private bool isDead;
    [SerializeField] private int deathDelay;
    
    //AI Vars
    [Header("AI Settings")]
    [SerializeField] private int wanderRadius;
    [SerializeField] private int wanderWaitTime;
    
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
            //Debug.Log(health);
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
        while (navAgent.pathStatus != NavMeshPathStatus.PathComplete)
        {
            yield return null; // Yielding null makes the coroutine wait for the next frame.
        }

        yield return new WaitForSeconds(wanderWaitTime);
        isWandering = false;
    }

    private void Chase()
    {
        
    }

    private void Attack()
    {
        
    }

    #endregion

}





