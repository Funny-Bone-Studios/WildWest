using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

[Serializable]
public struct Spawnable
{
    // These types are just place holder for now
    public enum EnemyType
    {
        Melee,
        MediumRange,
        LongRange,
    }
    
    
    public GameObject enemy;
    [Range(0f, 1f)] public float spawnChance;
    public EnemyType tag;
    

}

[Serializable]
public struct Wave
{
    public List<Spawnable> spawnables;
    public int enemiesToSpawn;
}


public class SpawnManager : MonoBehaviour
{


    [SerializeField] private List<Wave> waves;
    
    public static SpawnManager Instance { get; private set; }
    public Transform[] spawnLocations;
    public int spawnedIn = 0;
    public int RemainingEnemies { get; set; }
    public int waveNum = 1;
    public bool nextWave;
    private float startDelay = 1f;
    private bool stopSpawning;

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.

        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    // Start is called before the first frame update
    private void Start()
    {
        RemainingEnemies = waves[waveNum].enemiesToSpawn;
        InvokeRepeating("SpawnEnemy", startDelay, Random.Range(1f, 1.6f));
    }

    private void SpawnEnemy()
    {
        if (stopSpawning) return;
        
        if (spawnedIn < RemainingEnemies)
        {
            StartCoroutine(SpawnDelay());
        }
        else
        {
            if (!(RemainingEnemies <= 0 & nextWave == false)) return;
            
            nextWave = true;
            StartCoroutine(NextWave());
        }
    }

    private IEnumerator SpawnDelay()
    {
        var randomSpawn = Random.Range(0, spawnLocations.Length);
        var spawnPosEnemy = spawnLocations[randomSpawn].transform.position;
        yield return new WaitForSeconds(1f);

        for (var i = 0; i < waves[waveNum].spawnables.Count; i++)
        {
            var enemyToSpawn = waves[waveNum].spawnables[i];
            while (spawnedIn < waves[waveNum].enemiesToSpawn)
            {
                if (!(Random.value <= enemyToSpawn.spawnChance)) continue;
                var enemyPrefab = waves[waveNum].spawnables[i].enemy;
                Instantiate(enemyPrefab, spawnPosEnemy, enemyPrefab.transform.rotation);
                spawnedIn++;
            }
        }
    }

    private IEnumerator NextWave()
    {
        yield return new WaitForSeconds(10);
        waveNum++;
        if (waveNum > waves.Count - 1)
        {
            stopSpawning = true;
        }
        RemainingEnemies = waves[waveNum].enemiesToSpawn;
        nextWave = false;
        spawnedIn = 0;
    }
}
