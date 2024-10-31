using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Serialization;

public class RobotCleanup : MonoBehaviour
{
    private Enemy enemyRef;
    [SerializeField] private GameObject[] doNotDestroy;
    [SerializeField] private float timeToDestroy = 5f;
    [SerializeField] private GameObject poofEffect;
    private void Awake()
    {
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
        yield return new WaitForSeconds(timeToDestroy);
        
        foreach (GameObject robotPart in doNotDestroy)
        {
            if (!robotPart)
            {
                continue;
            }

            GameManager.Instance.WaveCleanupList.Add(robotPart);
            robotPart.transform.parent = null;
        }

        if (poofEffect)
        {
            poofEffect.SetActive(true);
            poofEffect.transform.position = doNotDestroy[0].transform.position;
            poofEffect.transform.parent = null;
            poofEffect.transform.localScale = new Vector3(500, 500, 500);
        }
        Destroy(gameObject);
    }
}
