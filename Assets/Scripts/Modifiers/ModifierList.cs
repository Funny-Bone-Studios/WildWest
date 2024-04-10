using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "ModifierList", menuName = "ScriptableObjects/ModifierList", order = 1)]
public class ModifierList : ScriptableObject
{
    public BaseModifierSO[] modifiers;
    public BaseGunManager gunType;
    
    public BaseModifierSO GetRandomModifier()
    {
        return modifiers[Random.Range(0, modifiers.Length)];
    }
}
