using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class ModifierData
{
    public IDamageable Damageable;
    public Collider Col;
    public GameObject BulletRef;
    public BaseGunManager CurrentGun;
}

[System.Serializable]
public struct ModifierValue
{
    public float value;
    [Range(0.0f, 1.0f)]
    public float spawnChance;
}

public abstract class BaseModifierSO : ScriptableObject
{
    public string ModifierName;
    [TextArea(3, 10)]
    public string ModifierDescription;
    public Texture2D ModifierIcon;
    public ModifierValue[] modifierValues;
    public List<ModifierValue> modifierValuesCopy => modifierValues.ToList();
    public virtual object CurrentValue { get; set; }
    [HideInInspector] public String modifierValueString;
    [HideInInspector] public bool isRare;
    [Range(0, 1)]
    public float spawnChance;
    public bool isAbility;
    
    
    public virtual void OnImpact(ModifierData data)
    {
        
    }
    
    public virtual void OnSelect(BaseGunManager gunManager)
    {
        
    }

    public virtual void OnShoot(ModifierData data)
    {
        
    }
    
    public virtual void OnDisplay()
    {
        
    }

    protected float GetRandomValue()
    {
        float valueToReturn = 0;
        float largestSpawnChance = 0;
        while (valueToReturn == 0)
        {
            // Create a copy of the modifierValues array
            ModifierValue[] shuffledModifierValues = modifierValuesCopy.ToArray();

            // Shuffle the copied array
            var randomGenerator = new System.Random();
            int arrayLength = shuffledModifierValues.Length;
            while (arrayLength > 1)
            {
                arrayLength--;
                int randomIndex = randomGenerator.Next(arrayLength + 1);
                //tuple swap (a,b) = (b,a)
                (shuffledModifierValues[randomIndex], shuffledModifierValues[arrayLength]) = (shuffledModifierValues[arrayLength], shuffledModifierValues[randomIndex]);
            }

            // Iterate over the shuffled array
            foreach (ModifierValue value in shuffledModifierValues)
            {
                float valueSpawnChance = 1 - value.spawnChance;
                if (!(Random.value > valueSpawnChance)) continue;

                valueToReturn = value.value;
                break;
            }
        }

        isRare = IsMaxValue(valueToReturn);
        
        return valueToReturn;
    }


    private bool IsMaxValue(float value)
    {
        List<float> valuesList = modifierValues.Select(modifierValue => modifierValue.value).ToList();
        
        float maxValue = valuesList.Max();

        return value == maxValue;

    }

    
}
