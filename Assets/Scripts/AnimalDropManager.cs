using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AnimalDropManager : MonoBehaviour
{

    public static AnimalDropManager Instance { get; private set; }
    
    [SerializeField] private GameObject[] animalDrops;
    [SerializeField] private GameObject[] items;
    [SerializeField] private int spawnAmount;
    [SerializeField] private List<GameObject> spawnLocations = new();
    
    private readonly List<GameObject> availableSpawnLocations = new();
    private readonly List<GameObject> instantiatedAnimalDrops = new();
    private readonly List<GameObject> instantiatedItems = new();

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

    public void SpawnAnimal()
    {
        
        if (availableSpawnLocations.Count == 0)
        {
            availableSpawnLocations.AddRange(spawnLocations);
        }

        for (var i = 0; i < spawnAmount; i++)
        {
            const float yOffset = 10f;
            
            var randIndex = Random.Range(0, availableSpawnLocations.Count);
            var randSpawnPoint = availableSpawnLocations[randIndex];
            availableSpawnLocations.RemoveAt(randIndex);
            
            var position = randSpawnPoint.transform.position;
            var spawnPosition = new Vector3(position.x, position.y + yOffset, position.z);

            float[] rotations = { -90f, 0f, 90f, 180f };
            var randomRotation = rotations[Random.Range(0, rotations.Length)];
            var spawnRotation = Quaternion.Euler(0, randomRotation, 0);

            var selectedAnimal = Instantiate(animalDrops[Random.Range(0, animalDrops.Length)], spawnPosition, spawnRotation);
            var animalItem = GetAnimalItemContainer(selectedAnimal);

            instantiatedAnimalDrops.Add(selectedAnimal);

            if (animalItem != null)
            {
                InstantiateItem(animalItem);
            }
        }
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
        var selectedItem = Instantiate(items[Random.Range(0, items.Length)], animalItemContainer.transform.position, animalItemContainer.transform.rotation);
        
        selectedItem.GetComponent<Rigidbody>().isKinematic = true;
        selectedItem.transform.SetParent(animalItemContainer.transform);
        
        instantiatedItems.Add(selectedItem);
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
