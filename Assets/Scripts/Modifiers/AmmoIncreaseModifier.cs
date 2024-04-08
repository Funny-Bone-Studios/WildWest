using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AmmoIncreaseModifier", menuName = "ScriptableObjects/Modifiers/AmmoIncreaseModifier")]
public class AmmoIncreaseModifier : BaseModifierSO
{
    private int ammoIncreaseAmount;

    public override void OnDisplay()
    {
        ammoIncreaseAmount = Convert.ToInt32(GetRandomValue());
        modifierValueString = ammoIncreaseAmount.ToString();
    }


    public override void OnSelect(BaseGunManager gunManager)
    {
       gunManager.MaxAmmo += ammoIncreaseAmount;
    }

}
