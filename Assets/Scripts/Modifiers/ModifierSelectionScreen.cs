using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.XR.Interaction.Toolkit;
using Random = UnityEngine.Random;
public class ModifierSelectionScreen : MonoBehaviour
{
    [SerializeField]private ModifierList[] gunModifiers;
    [SerializeField] private GameObject[] UIPanels;
    [SerializeField] private GameObject choicesContainer;
    public static ModifierSelectionScreen Instance { get; private set; }
    public bool ModifierSelected { get; private set; }
    private ModifierList currentGunModifiers;
    private BaseModifierSO[] randomModifiers;
    private float initialMoveSpeed;
    private float initialTurnSpeed;
    private Vector3 initialPlayerPosition;
    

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
        
        GameEvents.OnNextWave?.AddListener(OnNextWave);
        GameEvents.OnGameStart?.AddListener((_) => SelectList());
    }

    private void OnDestroy()
    {
        GameEvents.OnNextWave.RemoveListener(OnNextWave);
    }

    private void Start()
    {
        choicesContainer.SetActive(false);
        initialMoveSpeed = Player.Instance.GetComponent<ActionBasedContinuousMoveProvider>().moveSpeed;
        initialTurnSpeed = Player.Instance.GetComponent<ActionBasedContinuousTurnProvider>().turnSpeed;
        initialPlayerPosition = Player.Instance.transform.position;
    }

    private void SelectList()
    {
        foreach (var gunModifier in gunModifiers)
        {
            if (gunModifier.gunType.GetType() == Player.Instance.CurrentGun.GetType())
            {
                currentGunModifiers = gunModifier;
            }
        }

        if (currentGunModifiers == null)
        {
            Debug.LogError("No modifiers found for the current gun", this);
        }
    }
    
    private Vector3 initialChoicesContainerPosition;

    private void OnNextWave()
    {
        ModifierSelected = false;
        Player.Instance.transform.position = initialPlayerPosition;
        Player.Instance.Recenter();
        choicesContainer.SetActive(true);

        
        Player.Instance.GetComponent<ActionBasedContinuousMoveProvider>().moveSpeed = 0;
        Player.Instance.GetComponent<ActionBasedContinuousTurnProvider>().turnSpeed = 0;
        
        GenerateModifierOptions();
        
        // bind the random modifiers to the UI panels
        for (var i = 0; i < UIPanels.Length; i++)
        {
            var panel = UIPanels[i].GetComponent<UIChoicePanel>();
            randomModifiers[i].OnDisplay();
            //randomModifiers[i].ReplaceStringWithValue(randomModifiers[i].modifierValueString);
            
            
            panel.title.text = randomModifiers[i].ModifierName;
            //panel.description.text = randomModifiers[i].ModifierDescription;
            panel.description.text= panel.description.text.Replace("<value>", randomModifiers[i].modifierValueString);
            panel.icon.texture = randomModifiers[i].ModifierIcon;
            var tempI = i;
            panel.selectButton.onClick.AddListener(() => SelectModifier(tempI));
        }
        
    }

    private void SelectModifier(int index)
    {
        var gunManager = Player.Instance.CurrentGun;
        gunManager.AddModifier(randomModifiers[index]);
        
        Player.Instance.GetComponent<ActionBasedContinuousMoveProvider>().moveSpeed = initialMoveSpeed;
        Player.Instance.GetComponent<ActionBasedContinuousTurnProvider>().turnSpeed = initialTurnSpeed;

        ModifierSelected = true;
        
        // unbind the buttons
        foreach (var uiPanel in UIPanels)
        {
            var panel = uiPanel.GetComponent<UIChoicePanel>();
            panel.selectButton.onClick.RemoveAllListeners();
        }
    }
    
    private void GenerateModifierOptions()
    {
        // Create a HashSet to store unique modifiers
        var uniqueModifiers = new HashSet<BaseModifierSO>();

        const int requiredNumberOfModifiers = 3;
        while (uniqueModifiers.Count < requiredNumberOfModifiers)
        {
            var randModifier = currentGunModifiers.GetRandomModifier();
            var spawnChance = 1 - randModifier.spawnChance;

            // Check if the modifier is unique and meets the spawn chance condition
            if (Random.value > spawnChance)
            {
                uniqueModifiers.Add(randModifier);
            }
        }

        // Convert the HashSet to an array
        randomModifiers = new BaseModifierSO[uniqueModifiers.Count];
        uniqueModifiers.CopyTo(randomModifiers);
    }
    
}
