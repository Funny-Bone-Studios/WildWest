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
    [SerializeField] private float zOffset;
    public static ModifierSelectionScreen Instance { get; private set; }
    private WeaponModifierScriptableObject[] randomModifiers;
    private TaskCompletionSource<bool> tcs;
    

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
        tcs = new TaskCompletionSource<bool>();
    }

    private void Start()
    {
        choicesContainer.SetActive(false);
    }

    private void OnNextWave()
    {
        choicesContainer.SetActive(true);
        Player.Instance.GetComponent<ContinuousMoveProviderBase>().enabled = false;
        Player.Instance.GetComponent<ContinuousTurnProviderBase>().enabled = false;
        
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
            var i1 = i;
            panel.selectButton.onClick.AddListener(() => SelectModifier(i1));
        }
        
    }

    private void SelectModifier(int index)
    {
        var gunManager = Player.Instance.CurrentGun;
        gunManager.currentWeaponModifier = randomModifiers[index].Modifier;
        gunManager.currentWeaponModifier.OnSelect(gunManager);
        
        Player.Instance.GetComponent<ContinuousMoveProviderBase>().enabled = true;
        Player.Instance.GetComponent<ContinuousTurnProviderBase>().enabled = true;
        
        tcs.SetResult(true);
    }
    
    public Task WaitForModifierSelection()
    {
        return tcs.Task;
    }
}
