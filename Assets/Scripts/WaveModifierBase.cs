using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class WaveModifierBase : MonoBehaviour
{
     public float modifierChance;

    public virtual void Effect(Wave wave)
    {
        
    }
    
}
