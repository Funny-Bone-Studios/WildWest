using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour
{
    public AudioClip[] deathSounds;
    [SerializeField] private int health = 3;
    [SerializeField] private bool isDead;
    
    //AI Vars
    private NavMeshAgent navAgent;
    private enum State
    {
        Wandering,
        Chasing,
        Attacking
    }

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

    IEnumerator Death()
    {

        yield return new WaitForSeconds(4);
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
        var randX = Random.Range(-10, 10);
        var randZ = Random.Range(-10, 10);
        var randPoint = new Vector3(randX, 0, randZ);

        navAgent.SetDestination(randPoint);
    }

    private void Chase()
    {
        
    }

    private void Attack()
    {
        
    }

    #endregion

}





