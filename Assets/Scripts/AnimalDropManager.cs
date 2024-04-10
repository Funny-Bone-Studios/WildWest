using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class AnimalDropManager : MonoBehaviour
{

    public static AnimalDropManager Instance { get; private set; }
    
    [SerializeField] private GameObject[] animalDrops;
    [SerializeField] private GameObject[] items;
    [SerializeField] private float spawnRadius;
    [SerializeField] private float maxNavMeshDistance;
    [SerializeField] private float minTimeInterval;
    [SerializeField] private float maxTimeInterval;
    
    private readonly List<GameObject> instantiatedAnimalDrops = new();
    private readonly List<GameObject> instantiatedItems = new();
    
    private float spawnTimer;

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
        
        GameEvents.OnNextWave?.AddListener(ClearAnimalDrops);
        GameEvents.OnNextWave?.AddListener(ClearItems);
    }

    private void Update()
    {
        if (SpawnManager.Instance.RemainingEnemies <= 0 || SpawnManager.Instance.stopSpawning || !SpawnManager.Instance.gameStarted) return;
        
        spawnTimer += Time.deltaTime;
        
        var randomTimeInterval = Random.Range(minTimeInterval, maxTimeInterval);
            
        if (!(spawnTimer >= randomTimeInterval)) return;
            
        var randomPoint = GenerateRandomPoint();
            
        if (TryGetNavMeshPosition(randomPoint, out var navMeshPosition))
        {
            SpawnAnimal(navMeshPosition);
        }

        spawnTimer = 0f;
    }

    private Vector3 GenerateRandomPoint()
    {
        return transform.position + Random.insideUnitSphere * spawnRadius;
    }

    private bool TryGetNavMeshPosition(Vector3 randomPoint, out Vector3 navMeshPosition)
    {
        var foundPosition = NavMesh.SamplePosition(randomPoint, out var hit, maxNavMeshDistance, NavMesh.AllAreas);
        navMeshPosition = foundPosition ? hit.position : Vector3.zero;
        return foundPosition;
    }

    private void SpawnAnimal(Vector3 position)
    {

        const float yOffset = 10f;
        var spawnPosition = new Vector3(position.x, position.y + yOffset, position.z);
        
        float[] rotations = {-90f, 0f, 90f, 180f};
        var randomRotation = rotations[Random.Range(0, rotations.Length)];
        
        var spawnRotation = Quaternion.Euler(0, randomRotation, 0);
        var selectedAnimal = Instantiate(GetRandomAnimal(), spawnPosition, spawnRotation);
        var animalItem = GetAnimalItemContainer(selectedAnimal);

        instantiatedAnimalDrops.Add(selectedAnimal);
        
        if (animalItem != null)
        {
            InstantiateItem(animalItem);
        }
    }

    private GameObject GetRandomAnimal()
    {
        return animalDrops[Random.Range(0, animalDrops.Length)];
    }

    private static GameObject GetAnimalItemContainer(GameObject animal)
    {
        for (var i = 0; i < animal.transform.childCount; i++)
        {
            var child = animal.transform.GetChild(i).gameObject;
            if (child.name == "Item")
            {
                return child;
            }
        }
        return null;
    }

    private void InstantiateItem(GameObject animalItemContainer)
    {
        var selectedItem = Instantiate(GetRandomItem(), animalItemContainer.transform.position, animalItemContainer.transform.rotation);
        
        selectedItem.GetComponent<Rigidbody>().isKinematic = true;
        selectedItem.transform.SetParent(animalItemContainer.transform);
        
        instantiatedItems.Add(selectedItem);
    }

    private GameObject GetRandomItem()
    {
        return items[Random.Range(0, items.Length)];
    }
    
    private void ClearAnimalDrops()
    {
        foreach (var animalDrop in instantiatedAnimalDrops)
        {
            Destroy(animalDrop);
        }
        
        instantiatedAnimalDrops.Clear();
    }
    
    private void ClearItems()
    {
        foreach (var item in instantiatedItems)
        {
            Destroy(item);
        }
        
        instantiatedItems.Clear();
    }
}
