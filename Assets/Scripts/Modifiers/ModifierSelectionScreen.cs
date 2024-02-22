using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class ModifierSelectionScreen : MonoBehaviour
{
    [SerializeField] private ModifierList currentGunModifiers;
    [SerializeField] private GameObject[] UIPanels;
    [SerializeField] private GameObject choicesContainer;
    [SerializeField] private float zOffset;
    private WeaponModifierScriptableObject[] randomModifiers;
    

    private void Awake()
    {
        GameEvents.OnNextWave?.AddListener(OnNextWave);
    }

    private void Start()
    {
        choicesContainer.SetActive(false);
    }

    private void OnNextWave()
    {
        var playerTransform = Player.Instance.transform;
        var yOffSet = transform.position.y;
        var playerPosition = playerTransform.position;
        var newPos = new Vector3(playerPosition.x, yOffSet, playerPosition.z + playerTransform.forward.z);
        
        
        choicesContainer.SetActive(true);
        transform.position = newPos * zOffset;
        choicesContainer.transform.rotation = playerTransform.rotation;
        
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
            panel.selectButton.onClick.AddListener(() => SelectModifier(i));
        }
        
    }

    private void SelectModifier(int index)
    {
        var gunManager = Player.Instance.CurrentGun;
        gunManager.currentWeaponModifier = randomModifiers[index].Modifier;
        gunManager.currentWeaponModifier.OnSelect(gunManager);
    }
}
