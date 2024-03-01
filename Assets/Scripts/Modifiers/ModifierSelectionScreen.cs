using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.XR.Interaction.Toolkit;

public class ModifierSelectionScreen : MonoBehaviour
{
    [SerializeField] private ModifierList currentGunModifiers;
    [SerializeField] private GameObject[] UIPanels;
    [SerializeField] private GameObject choicesContainer;
    public static ModifierSelectionScreen Instance { get; private set; }
    public bool ModifierSelected { get; private set; }
    private WeaponModifierScriptableObject[] randomModifiers;
    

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
    }

    private void Start()
    {
        choicesContainer.SetActive(false);
    }

    private void OnNextWave()
    {
        ModifierSelected = false;
        
        choicesContainer.SetActive(true);
        Player.Instance.GetComponent<ActionBasedContinuousMoveProvider>().moveSpeed = 0;
        Player.Instance.GetComponent<ActionBasedContinuousTurnProvider>().turnSpeed = 0;
        
        randomModifiers = new WeaponModifierScriptableObject[3];
        for (var i = 0; i < randomModifiers.Length; i++)
        {
            randomModifiers[i] = currentGunModifiers.GetRandomModifier();
        }
        
        for (var i = 0; i < UIPanels.Length; i++)
        {
            var panel = UIPanels[i].GetComponent<UIChoicePanel>();
            
            panel.title.text = randomModifiers[i].ModifierName;
            panel.description.text = randomModifiers[i].ModifierDescription;
            panel.icon.texture = randomModifiers[i].ModifierIcon;
            var tempI = i;
            panel.selectButton.onClick.AddListener(() => SelectModifier(tempI));
        }
        
    }

    private void SelectModifier(int index)
    {
        Debug.Log("Modifier Selected");
        var gunManager = Player.Instance.CurrentGun;
        //gunManager.currentWeaponModifier = randomModifiers[index].Modifier;
        //gunManager.currentWeaponModifier.OnSelect(gunManager);
        gunManager.AddModifier(randomModifiers[index].Modifier);
        
        Player.Instance.GetComponent<ActionBasedContinuousMoveProvider>().moveSpeed = 3;
        Player.Instance.GetComponent<ActionBasedContinuousTurnProvider>().turnSpeed = 400;

        ModifierSelected = true;
        
        foreach (var uiPanel in UIPanels)
        {
            var panel = uiPanel.GetComponent<UIChoicePanel>();
            panel.selectButton.onClick.RemoveAllListeners();
        }
    }
    
}
