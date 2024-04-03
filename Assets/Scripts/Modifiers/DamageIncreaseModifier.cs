using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class DamageIncreaseModifier : BaseModifierSO
{
    [SerializeField] private int increaseAmount;
    
    public override void OnSelect(BaseGunManager gunManager)
    {
        gunManager.Damage += increaseAmount;
    }
}
