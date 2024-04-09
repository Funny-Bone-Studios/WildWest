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
    [SerializeField] private float timeInterval;
    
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
    }

    private void Update()
    {
        if (!SpawnManager.Instance.stopSpawning && SpawnManager.Instance.gameStarted)
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= timeInterval)
            {
                Vector3 randomPoint = GenerateRandomPoint();
                if (TryGetNavMeshPosition(randomPoint, out Vector3 navMeshPosition))
                {
                    SpawnAnimal(navMeshPosition);
                }

                spawnTimer = 0f;
            }
        }
    }

    private Vector3 GenerateRandomPoint()
    {
        return transform.position + Random.insideUnitSphere * spawnRadius;
    }

    private bool TryGetNavMeshPosition(Vector3 randomPoint, out Vector3 navMeshPosition)
    {
        bool foundPosition = NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, maxNavMeshDistance, NavMesh.AllAreas);
        navMeshPosition = foundPosition ? hit.position : Vector3.zero;
        return foundPosition;
    }

    private void SpawnAnimal(Vector3 position)
    {

        var yOffset = 10f;
        var spawnPosition = new Vector3(position.x, position.y + yOffset, position.z);
        
        float[] rotations = new float[] {-90f, 0f, 90f, 180f};
        float randomRotation = rotations[Random.Range(0, rotations.Length)];
        
        Quaternion spawnRotation = Quaternion.Euler(0, randomRotation, 0);
        GameObject selectedAnimal = Instantiate(GetRandomAnimal(), spawnPosition, spawnRotation);
        GameObject animalItem = GetAnimalItemHolder(selectedAnimal);

        if (animalItem != null)
        {
            InstantiateItem(animalItem);
        }
    }

    private GameObject GetRandomAnimal()
    {
        return animalDrops[Random.Range(0, animalDrops.Length)];
    }

    private GameObject GetAnimalItemHolder(GameObject animal)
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

    private void InstantiateItem(GameObject animalItemHolder)
    {
        GameObject selectedItem = Instantiate(GetRandomItem(), animalItemHolder.transform.position, animalItemHolder.transform.rotation);
        selectedItem.GetComponent<Rigidbody>().isKinematic = true;
        selectedItem.transform.SetParent(animalItemHolder.transform);
    }

    private GameObject GetRandomItem()
    {
        return items[Random.Range(0, items.Length)];
    }
}
