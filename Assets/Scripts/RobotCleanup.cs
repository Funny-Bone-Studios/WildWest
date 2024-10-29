using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class RobotCleanup : MonoBehaviour
{
    private Enemy enemyRef;
    [SerializeField] private GameObject[] doNotDestroy;
    private void Awake()
    {
        /*GameEvents.OnNextWave.AddListener(() => { Destroy(gameObject);});*/
        enemyRef = GetComponentInParent<Enemy>();
    }

    private void Update()
    {
        if (enemyRef.isDead)
        {
            StartCoroutine(WaitToDestroy());
        }
    }

    private IEnumerator WaitToDestroy()
    {
        yield return new WaitForSeconds(5);
        
        foreach (GameObject robotPart in doNotDestroy)
        {
            if (robotPart)
            {
                robotPart.transform.parent = null;
            }
        }
        
        Destroy(gameObject);
    }

    /*private void OnDisable()
    {
        GameEvents.OnNextWave.RemoveListener(() => { Destroy(gameObject);});
    }*/
}
