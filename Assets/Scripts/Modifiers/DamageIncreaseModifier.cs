using System;
using UnityEngine;

[CreateAssetMenu(fileName = "DamageIncreaseModifier", menuName = "ScriptableObjects/Modifiers/DamageIncreaseModifier")]
public class DamageIncreaseModifier : BaseModifierSO
{
    private int increaseAmount;

    public override void OnDisplay()
    {
        increaseAmount = Convert.ToInt32(GetRandomValue());
        modifierValueString = increaseAmount.ToString();
    }

    public override void OnSelect(BaseGunManager gunManager)
    {
        gunManager.Damage += increaseAmount;
    }
}
