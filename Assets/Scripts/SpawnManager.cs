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
    public int groupSize = 1;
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
    [SerializeField] private int waveNumber;
    [SerializeField] private bool debugMode;
    [SerializeField] private AudioClip winMusic;
    
    public bool stopSpawning;
    public bool canAdvanceWave;
    public bool gameStarted;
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
        
        GameEvents.OnGameStart.AddListener((_) => {StartGame();});
    }

    private void OnDestroy()
    {
        GameEvents.OnGameStart.RemoveListener((_) => {StartGame();});
    }

    private void Start()
    {
        if (debugMode)
        {
            StartGame();
        }
    }

    private void StartGame()
    {
        StartCoroutine(SpawnWave());
        AnimalDropManager.Instance.SpawnAnimal();
        gameStarted = true;
    }

    private void Update()
    {
        if (RemainingEnemies > 0 || stopSpawning || !gameStarted) return;

        if (canAdvanceWave)
        {
            NextWave();
        }
        
        if (!stopSpawning && ModifierSelectionScreen.Instance.ModifierSelected)
        {
            StartCoroutine(SpawnWave());
            AnimalDropManager.Instance.SpawnAnimal();
        }
    }


    private IEnumerator SpawnWave()
    {
        var currentWave = waves[waveNumber];
        
        var enemyTypeIndex = 0;

        while (enemiesSpawned < currentWave.enemiesToSpawn)
        {
            var enemyType = currentWave.enemyTypes[enemyTypeIndex];
            for (var i = 0; i < currentWave.groupSize; i++)
            {
                if (enemiesSpawned >= currentWave.enemiesToSpawn)
                {
                    yield break;
                }
                SpawnEnemy(enemyType);
            }
            yield return StartCoroutine(SpawnDelay(enemyType));
            enemyTypeIndex = (enemyTypeIndex + 1) % currentWave.enemyTypes.Count;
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
            //SpawnEnemy(enemyType);
            yield return WaitForSpawnDelay();
        }
        
        yield return null;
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

    private void SpawnEnemy(EnemyType enemyType)
    {

        if (availableSpawnLocations.Count == 0)
        {
            availableSpawnLocations.AddRange(spawnLocations);
        }
        
        var randIndex = Random.Range(0, availableSpawnLocations.Count);
        var randSpawnPoint = availableSpawnLocations[randIndex];
        availableSpawnLocations.RemoveAt(randIndex);
        
        Instantiate(enemyType.prefab, randSpawnPoint.position, enemyType.prefab.transform.rotation);
        RemainingEnemies++;
        enemiesSpawned++;
    }


    private void NextWave()
    {
        waveNumber++;
        RemainingEnemies = 0;
        enemiesSpawned = 0;
        canAdvanceWave = false;

        if (waveNumber > waves.Count - 1)
        {
            stopSpawning = true;
            BaseGunManager.ResetWeaponEffects();
            BaseGunManager._lastGunType = null;
            StartCoroutine(WonGame());
        }
        else
        {
            TriggerModifiers();
        }
        
        GameEvents.OnNextWave?.Invoke();
        GameEvents.RobotCleanup?.Invoke();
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

    private IEnumerator WonGame()
    {
        GameManager.Instance.gameWon = true;
        AudioManager.Instance.PlaySFX(winMusic, Player.Instance.transform, 0f, 1f);
        AudioManager.Instance.GetComponent<AudioSource>().enabled = false;
        yield return new WaitForSeconds(winMusic.length);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
