using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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
    /// <summary>
    /// Percent chance is calculated as 1 - percent in decimal form. e.g to represent 80% you would set the spawn chance to 0.2 because 1 - 0.8 is 0.2
    /// </summary>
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

    [SerializeField] private List<Wave> waves;
    [SerializeField] private WaveModifierBase[] modifiers;
    [SerializeField] private Transform[] spawnLocations;
    [SerializeField] private float spawnRate = 1.5f;
    
    private int waveNumber;
    private bool stopSpawning;
   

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
    }

    private void Start()
    {
        StartCoroutine(SpawnWave());
    }

    private void Update()
    {
        if (RemainingEnemies <= 0 && !stopSpawning)
        {
            NextWave();
            if (!stopSpawning)
            {
                StartCoroutine(SpawnWave());
            }
            
        }
    }


    private IEnumerator SpawnWave()
    {
        var currentWave = waves[waveNumber];

        foreach (var enemyType in currentWave.enemyTypes)
        {
            // Percent chance is calculated as 1 - percent in decimal form. e.g to represent %80 you would set the spawn chance to 0.2 because 1 - 0.8 is 0.2
            if (!(Random.value > enemyType.spawnChance)) continue;
            
            var randSpawnpoint = spawnLocations[Random.Range(0, spawnLocations.Length)];
            Instantiate(enemyType.prefab, randSpawnpoint.position, enemyType.prefab.transform.rotation);
            RemainingEnemies++;

            yield return new WaitForSeconds(spawnRate);

        }
        
        if (RemainingEnemies != currentWave.enemiesToSpawn)
        {
            yield return new WaitForSeconds(spawnRate);
            StartCoroutine(SpawnWave());
        }
    }
    
    
    private void NextWave()
    {
        waveNumber++;
        if (waveNumber > waves.Count - 1)
        {
            stopSpawning = true;
        }
        else
        {
            TriggerModifiers();
        }
    }

    private void TriggerModifiers()
    {

        foreach (var modifier in modifiers)
        {
            if (Random.value > modifier.modifierChance)
            {
                modifier.Effect(waves[waveNumber]);
            }
        }
    }
}
