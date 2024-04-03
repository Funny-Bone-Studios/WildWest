using System;
using System.Collections;
using System.Collections.Generic;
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
    [HideInInspector] public String modifierValueString;
    [Range(0, 1)]
    public float spawnChance;
    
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
    
    public void ReplaceStringWithValue<T>(T value)
    {
        ModifierDescription = ModifierDescription.Replace("<value>", value.ToString());
    }

    protected float GetRandomValue()
    {
        float valueToReturn = 0;
        while (valueToReturn == 0)
        {
            foreach (var value in modifierValues)
            {
                var valueSpawnChance = 1 - value.spawnChance;
                if (Random.value > valueSpawnChance)
                {
                    valueToReturn = value.value;
                    break;
                }
            }
        }

        return valueToReturn;
    }

    
}
