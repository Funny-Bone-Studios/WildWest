using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }
    //public int playerHealth;
    public Transform[] spawnLocations;
    public GameObject enemyPrefab;
    public GameObject player;
    public int spawnedIn = 0;
    public int remainingEnemies = 7;
    public int remainingInterval = 7;
    public int waveNum = 1;
    public bool nextWave;
   // private float spawnRangeX = 30f;
    //private float spawnRangeZ = 30f;
    private float startDelay = 1f;
    //private float offset = 0f;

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
    void Start()
    {
        InvokeRepeating("SpawnEnemy", startDelay, Random.Range(1f, 1.6f));
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnEnemy()
    {
        if (spawnedIn < remainingEnemies)
        {
            StartCoroutine(SpawnDelay());
        }
        else
        {
            if (remainingEnemies <= 0 & nextWave == false)
            {
                nextWave = true;
                StartCoroutine(NextWave());
            }
        }
    }

    IEnumerator SpawnDelay()
    {
        spawnedIn++;
        /*var randomZ = Random.Range(-spawnRangeZ, spawnRangeZ);
        if (randomZ < 5)
        {
            randomZ += spawnRangeZ;
        }*/
        //Vector3 spawnPosEnemy = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), offset, randomZ);
        var randomSpawn = Random.Range(0, spawnLocations.Length);
        Vector3 spawnPosEnemy = spawnLocations[randomSpawn].transform.position;
        yield return new WaitForSeconds(1f);
        Instantiate(enemyPrefab, spawnPosEnemy, enemyPrefab.transform.rotation);

    }

    IEnumerator NextWave()
    {
        remainingInterval += 7;
        yield return new WaitForSeconds(10);
        waveNum++;
        remainingEnemies = remainingInterval;
        nextWave = false;
        spawnedIn = 0;
    }
}
