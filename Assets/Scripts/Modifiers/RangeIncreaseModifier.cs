using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

[CreateAssetMenu(fileName = "RangeIncreaseModifier", menuName = "ScriptableObjects/Modifiers/RangeIncreaseModifier")]
public class RangeIncreaseModifier : BaseModifierSO
{
    private float rangeIncreaseAmount;

    public override void OnDisplay()
    {
        rangeIncreaseAmount = GetRandomValue();
        modifierValueString = rangeIncreaseAmount.ToString(CultureInfo.InvariantCulture);
    }

    public override void OnSelect(BaseGunManager gunManager)
    {
        gunManager.Range += rangeIncreaseAmount;
    }
}
