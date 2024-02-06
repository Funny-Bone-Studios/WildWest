using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class WaveModifierBase : MonoBehaviour
{
     [Range(0.0f, 1.0f)] public float modifierChance;

    public virtual void Effect(Wave wave)
    {
        
    }
    
}
