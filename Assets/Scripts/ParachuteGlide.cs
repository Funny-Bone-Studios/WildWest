using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using Random = UnityEngine.Random;

public class ParachuteGlide : MonoBehaviour
{
    public GameObject canopy;
    public GameObject itemContainer;

    [SerializeField] private GameObject animalRig;
    [SerializeField] private GameObject parachute;
    [SerializeField] private GameObject jetpack;
    [SerializeField] private float fallSpeed;
    [SerializeField] private GameObject flarePrefab;
    [SerializeField] private GameObject smokePrefab;
    
    [Header("AI Settings")]
    [SerializeField] private int wanderRadius;
    [SerializeField] private int wanderWaitTime;
    [SerializeField] private float edgeThreshold;
    [SerializeField] private float navMeshRadius;
    [SerializeField] private bool drawNavMeshRadius;
    [SerializeField] private bool drawEdgeThreshold;
    [SerializeField] private bool drawWanderRadius;

    private Outline animalOutline;
    private Vector3 spawnPoint;
    private NavMeshAgent navAgent;
    private Animator animalAnim;
    private bool isWandering;
    private bool isFalling = true;
    private bool isFlyingAway;
    private bool itemGrabbed;
    private GameObject instantiatedFlare;
    private static readonly int isFallingAnim = Animator.StringToHash("isFalling");
    private static readonly int isWalking = Animator.StringToHash("isWalking");

    private static bool HasNoChildren(GameObject gameObject)
    {
        return gameObject.transform.childCount == 0;
    }

    private void Start()
    {
        Vector3 flarePosition = new Vector3(transform.position.x, 0, transform.position.z);
        instantiatedFlare = Instantiate(flarePrefab, flarePosition, Quaternion.identity);
        
        animalOutline = animalRig.transform.GetComponent<Outline>();
        animalOutline.enabled = Settings.Instance.toggleAnimalOutlines;
        
        navAgent = GetComponent<NavMeshAgent>();
        
        if (animalRig == null) return;
        animalAnim = animalRig.GetComponent<Animator>();
    }

    private void Awake()
    {
        GameEvents.OnNextWave?.AddListener(FlyAway);
        GameEvents.OnAnimalOutlinesChanged?.AddListener(ToggleOutlines());
    }

    private UnityAction<bool> ToggleOutlines()
    {
        return (outlineToggle) => animalOutline.enabled = outlineToggle;
    }

    private void Update()
    {
        if (isFalling)
        {
            transform.Translate(0, -fallSpeed * Time.deltaTime, 0);
        }
        else if (isFlyingAway)
        {
            transform.Translate(0, fallSpeed * Time.deltaTime, 0);
        }

        
        if (itemContainer == null) return;
        if (!HasNoChildren(itemContainer) || itemGrabbed) return;

        Destroy(itemContainer);
        itemGrabbed = true;
    }

    private void OnCollisionEnter(Collision col)
    {
        if (!col.gameObject.CompareTag("Ground")) return;
        animalAnim.SetBool( isFallingAnim, false);
        isFalling = false;
        navAgent.enabled = true;
        spawnPoint = transform.position;
        StartCoroutine(IdleAfterLanding());
        Destroy(parachute);
        StartCoroutine(CleanUpFlare());

    }

    private void FlyAway()
    {
        navAgent.enabled = false;
        fallSpeed = 7f;
        isFlyingAway = true;
        jetpack.SetActive(true);
        animalAnim.SetBool( isFallingAnim, true);
        animalAnim.SetBool( isWalking, false);
        StartCoroutine(CleanUp());
    }
    
    private void StopAllParticleSystems(GameObject gameObject)
    {
        var particleSystems = gameObject.GetComponentsInChildren<ParticleSystem>();
        foreach (var particleSystem in particleSystems)
        {
            particleSystem.Stop();
        }
    }

    private IEnumerator CleanUpFlare()
    {
        yield return new WaitForSeconds(10f);
        if (instantiatedFlare != null)
        {
            StopAllParticleSystems(instantiatedFlare);
            yield return new WaitForSeconds(10f);
            Destroy(instantiatedFlare);
        }
    }

    private IEnumerator CleanUp()
    {
        yield return new WaitForSeconds(10f);
        Instantiate(smokePrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    #region AI

    private void Wander()
    {
        if (isWandering || !navAgent.enabled) return;
        
        Vector3 destinationPoint;
        
        if (Vector3.Distance(transform.position, spawnPoint) < navMeshRadius - edgeThreshold)
        {
            var randX = Random.Range(-wanderRadius, wanderRadius);
            var randZ = Random.Range(-wanderRadius, wanderRadius);
            var position = transform.position;
            destinationPoint = new Vector3(position.x + randX, 0, position.z + randZ);
        }
        else
        {
            // If the enemy is near the edge of the navMesh, move towards the center
            Vector3 toCenter = spawnPoint - transform.position;
            toCenter = toCenter.normalized * wanderRadius;
            destinationPoint = transform.position + toCenter;
        }
        
        navAgent.SetDestination(destinationPoint);
        isWandering = true;
        animalAnim.SetBool(isWalking, true);
        
        StartCoroutine(WanderDelay());
    }
    
    private IEnumerator IdleAfterLanding()
    {
        yield return new WaitForSeconds(2f);
        Wander();
    }
    
    private IEnumerator WanderDelay()
    {
        const double distanceThreshold = 0.1;

        while (Vector3.Distance(transform.position, navAgent.destination) >= distanceThreshold)
        {
            yield return null;
        }
        
        animalAnim.SetBool(isWalking, false);
        
        yield return new WaitForSeconds(wanderWaitTime);
        isWandering = false;
        Wander();
    }

    private void OnDrawGizmos()
    {
        // Draw the navMeshRadius
        if (drawNavMeshRadius)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(spawnPoint, navMeshRadius);
        }
        
        // Draw the edgeThreshold
        if (drawEdgeThreshold)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(spawnPoint, navMeshRadius - edgeThreshold);
        }
        
        // Draw the wanderRadius
        if (drawWanderRadius)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, wanderRadius);
        }
    }

    #endregion
}
