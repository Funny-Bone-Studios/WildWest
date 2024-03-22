using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

[Serializable]
public class EnemyType
{
    // These types are just place holder for now
    public enum Tag
    {
        Melee,
        MediumRange,
        LongRange,
    }
    
    public GameObject prefab;
    [Range(0f, 1f)] public float spawnChance;
    public Tag tag;
}

[Serializable]
public class Wave
{
    public List<EnemyType> enemyTypes;
    public int enemiesToSpawn;
}


public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }
    public int RemainingEnemies;
    private int enemiesSpawned;

    [SerializeField] private List<Wave> waves;
    [SerializeField] private WaveModifierBase[] modifiers;
    [SerializeField] private Transform[] spawnLocations;
    [SerializeField] private float spawnRate = 1.5f;

    private int waveNumber;
    private bool stopSpawning;
    public bool canAdvanceWave;
    private bool gameStarted;
    private List<Transform> availableSpawnLocations = new List<Transform>();
   

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
        
        GameEvents.OnGameStart.AddListener(StartGame);
    }

    /*private void Start() //Remove this method
    {
        StartCoroutine(SpawnWave());
        gameStarted = true;
    }*/

    private void StartGame()
    {
        StartCoroutine(SpawnWave());
        gameStarted = true;
    }

    private void Update()
    {
        if (RemainingEnemies > 0 || stopSpawning || !gameStarted) return;

        if (canAdvanceWave)
        {
            NextWave();
        }
        
        if (!stopSpawning)
        {
            StartCoroutine(SpawnWave());
        }
    }


    private IEnumerator SpawnWave()
    {
        if (waveNumber >= 1)
        {
            yield return new WaitUntil(() => ModifierSelectionScreen.Instance.ModifierSelected);
            yield return new WaitForSeconds(spawnRate);
        }
        
        var currentWave = waves[waveNumber];
        
        while (enemiesSpawned < currentWave.enemiesToSpawn)
        {
            
            foreach (var enemyType in currentWave.enemyTypes)
            {
                yield return StartCoroutine(SpawnDelay(enemyType));
            }
        }
        canAdvanceWave = true;
    }

    IEnumerator SpawnDelay(EnemyType enemyType)
    {
        EnemyType enemyTypeCopy = new EnemyType
        {
            prefab = enemyType.prefab,
            spawnChance = enemyType.spawnChance,
            tag = enemyType.tag
        };
        enemyTypeCopy.spawnChance = 1 - enemyTypeCopy.spawnChance;
        var shouldSpawnEnemy = Random.value > enemyTypeCopy.spawnChance;
        
        if (shouldSpawnEnemy && RemainingEnemies < waves[waveNumber].enemiesToSpawn)
        {
            SpawnEnemy(enemyType);
        }

        yield return WaitForSpawnDelay();
    }

    private void SpawnEnemy(EnemyType enemyType)
    {

        if (availableSpawnLocations.Count == 0)
        {
            availableSpawnLocations.AddRange(spawnLocations);
        }
        
        /*var randSpawnpoint = spawnLocations[Random.Range(0, spawnLocations.Length)];
        Instantiate(enemyType.prefab, randSpawnpoint.position, enemyType.prefab.transform.rotation);
        RemainingEnemies++;*/
        
        var randIndex = Random.Range(0, availableSpawnLocations.Count);
        var randSpawnPoint = availableSpawnLocations[randIndex];
        availableSpawnLocations.RemoveAt(randIndex);
        
        Instantiate(enemyType.prefab, randSpawnPoint.position, enemyType.prefab.transform.rotation);
        RemainingEnemies++;
        enemiesSpawned++;
    }


    private void NextWave()
    {
        GameEvents.OnNextWave?.Invoke();
        
        waveNumber++;
        RemainingEnemies = 0;
        enemiesSpawned = 0;
        canAdvanceWave = false;

        if (waveNumber > waves.Count - 1)
        {
            stopSpawning = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            TriggerModifiers();
        }
    }

    private void TriggerModifiers()
    {
        if (modifiers == Array.Empty<WaveModifierBase>()) { return; }

        foreach (var modifier in modifiers)
        {
            if (!(Random.value > modifier.modifierChance)) continue;
            
            modifier.Effect(waves[waveNumber]);
            break;
        }
    }

    private IEnumerator WaitForSpawnDelay()
    {
        float elapsedTime = 0f;
        while (elapsedTime < spawnRate)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }
}
