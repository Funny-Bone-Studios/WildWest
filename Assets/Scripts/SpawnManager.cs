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
    public int RemainingEnemies;
    public int waveNum = 0;
    public bool nextWave;
    private float startDelay = 1f;
    private bool stopSpawning;
    [SerializeField] private float spawnRate;
    private float nextSpawnTime;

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
        spawnRate = Random.Range(1f, 1.6f);
        RemainingEnemies = waves[waveNum].enemiesToSpawn;
        //InvokeRepeating("SpawnEnemy", startDelay, Random.Range(1f, 1.6f));
    }

    private void Update()
    {
        if(Time.time > nextSpawnTime)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnRate;
        }    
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
        Debug.Log("Why");
        var randomSpawn = Random.Range(0, spawnLocations.Length);
        var spawnPosEnemy = spawnLocations[randomSpawn].transform.position;

        while (spawnedIn < waves[waveNum].enemiesToSpawn)
        {
            yield return new WaitForSeconds(1f);

            // Determine the enemy type based on spawn chance
            var selectedEnemy = GetRandomEnemyType();

            // Check if spawn chance is successful
            if (Random.value <= selectedEnemy.spawnChance)
            {
                var enemyPrefab = selectedEnemy.enemy;
                Instantiate(enemyPrefab, spawnPosEnemy, enemyPrefab.transform.rotation);
                spawnedIn++;
            }
        }
    }

    private Spawnable GetRandomEnemyType()
    {
        // Calculate total spawn chance for the wave
        float totalSpawnChance = 0f;
        foreach (var spawnable in waves[waveNum].spawnables)
        {
            totalSpawnChance += spawnable.spawnChance;
        }

        // Choose a random value within the total spawn chance
        float randomValue = Random.Range(0f, totalSpawnChance);

        // Determine the enemy type based on the random value
        float cumulativeChance = 0f;
        foreach (var spawnable in waves[waveNum].spawnables)
        {
            cumulativeChance += spawnable.spawnChance;
            if (randomValue <= cumulativeChance)
            {
                return spawnable;
            }
        }

        // Default to the last enemy type if none is selected
        return waves[waveNum].spawnables[waves[waveNum].spawnables.Count - 1];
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
