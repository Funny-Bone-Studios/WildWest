using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public class AnimalDrops
{
    public GameObject itemPrefab;
    [Range(0f, 1f)] public float spawnChance;
}


public class AnimalDropManager : MonoBehaviour
{

    public static AnimalDropManager Instance { get; private set; }
    
    [SerializeField] private GameObject[] animalDrops;
    [SerializeField] private AnimalDrops[] items;
    [SerializeField] private Material[] parachuteMaterials;
    [SerializeField] private int spawnAmount;
    [SerializeField] private List<GameObject> spawnLocations = new();
    
    [SerializeField] private List<GameObject> availableSpawnLocations = new();
    
    private readonly List<GameObject> instantiatedAnimalDrops = new();
    private readonly List<GameObject> instantiatedItems = new();
    
    private int totalSpawnedAnimals = 0;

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
        
        GameEvents.OnNextWave?.AddListener(ClearItems);
    }

    public void SpawnAnimal()
    {
        if (availableSpawnLocations.Count == 0)
        {
            availableSpawnLocations.AddRange(spawnLocations);
        }

        for (var i = 0; i < spawnAmount; i++)
        {
            if (totalSpawnedAnimals >= spawnAmount)
            {
                break;
            }

            const float yOffset = 50f;

            var randIndex = Random.Range(0, availableSpawnLocations.Count);
            var randSpawnPoint = availableSpawnLocations[randIndex];

            var position = randSpawnPoint.transform.position;
            var spawnPosition = new Vector3(position.x, position.y + yOffset, position.z);

            float[] rotations = { -90f, 0f, 90f, 180f };
            var randomRotation = rotations[Random.Range(0, rotations.Length)];
            var spawnRotation = Quaternion.Euler(0, randomRotation, 0);

            var selectedAnimal = Instantiate(animalDrops[Random.Range(0, animalDrops.Length)], spawnPosition, spawnRotation);

            var parachuteScript = selectedAnimal.GetComponent<ParachuteGlide>();
            parachuteScript.canopy.GetComponent<MeshRenderer>().material = parachuteMaterials[Random.Range(0, parachuteMaterials.Length)];

            var animalItemContainer = parachuteScript.itemContainer;

            instantiatedAnimalDrops.Add(selectedAnimal);

            if (animalItemContainer != null)
            {
                InstantiateItem(animalItemContainer);
            }

            availableSpawnLocations.RemoveAt(randIndex);

            totalSpawnedAnimals++;
        }
    }

    private void InstantiateItem(GameObject animalItemContainer)
    {
        AnimalDrops[] itemsCopy = items;

        // Fisher-Yates shuffle algorithm
        for (var i = itemsCopy.Length - 1; i > 0; i--)
        {
            var j = Random.Range(0, i + 1);
            (itemsCopy[i], itemsCopy[j]) = (itemsCopy[j], itemsCopy[i]);
        }

        GameObject selectedItem = null;

        while (selectedItem == null)
        {
            foreach (var item in itemsCopy)
            {
                var spawnChance = 1 - item.spawnChance;
                if (Random.value > spawnChance)
                {
                    selectedItem = Instantiate(item.itemPrefab, animalItemContainer.transform.position, animalItemContainer.transform.rotation);
                    break;
                }
            }
        }

        if (selectedItem != null)
        {
            selectedItem.GetComponent<Rigidbody>().isKinematic = true;
            selectedItem.transform.SetParent(animalItemContainer.transform);

            instantiatedItems.Add(selectedItem);
        }
    }
    
    private void ClearItems()
    {
        foreach (var item in instantiatedItems)
        {
            Destroy(item);
        }
        
        instantiatedItems.Clear();
        availableSpawnLocations.Clear();
        totalSpawnedAnimals = 0;
    }
}
