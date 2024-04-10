using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FireRateModifier", menuName = "ScriptableObjects/Modifiers/FireRateModifier")]
public class FireRateModifier : BaseModifierSO
{
    private float percentageIncrease;


    public override void OnDisplay()
    {
        percentageIncrease = GetRandomValue();
        modifierValueString = (percentageIncrease * 100) + "%";
    }

    public override void OnSelect(BaseGunManager gunManager)
    {
        percentageIncrease = GetRandomValue();
        
        if (gunManager.FireRate >= 0.1)
        {
            gunManager.FireRate /= 1 + percentageIncrease;
        }
    }
}
