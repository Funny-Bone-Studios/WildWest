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
        if (!enemyRef.isDead) return;
        
        if (SpawnManager.Instance.RemainingEnemies < 1)
        {
            CreatePoofEffect();
            Destroy(gameObject);
            return;
        }
        StartCoroutine(WaitToDestroy());
    }

    private IEnumerator WaitToDestroy()
    {
        GameManager.Instance.WaveCleanupList.AddRange(doNotDestroy);
        yield return new WaitForSeconds(timeToDestroy);
        
        foreach (GameObject robotPart in doNotDestroy)
        {
            robotPart.transform.parent = null;
        }

        CreatePoofEffect();
        Destroy(gameObject);
        
    }

    private void CreatePoofEffect()
    {
        if (poofEffect is null) return;
        
        poofEffect.SetActive(true);
        poofEffect.transform.position = doNotDestroy[0].transform.position;
        poofEffect.transform.parent = null;
        poofEffect.transform.localScale = new Vector3(500, 500, 500);
    }
}
