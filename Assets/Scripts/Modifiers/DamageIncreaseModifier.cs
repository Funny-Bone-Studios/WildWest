using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "DamageIncrease", menuName = "ScriptableObjects/Modifiers/FireRateModifier")]
public class DamageIncreaseModifier : BaseModifierSO
{
    [SerializeField] private int increaseAmount;

    public override void OnDisplay()
    {
        modifierValueString = increaseAmount.ToString();
    }

    public override void OnSelect(BaseGunManager gunManager)
    {
        gunManager.Damage += increaseAmount;
    }
}
