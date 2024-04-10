using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "HealthIncreaseModifier", menuName = "ScriptableObjects/Modifiers/HealthIncreaseModifier")]
public class HealthIncreaseModifier : BaseModifierSO
{
    private int healthIncreaseAmount;
    
    public override void OnDisplay()
    {
        healthIncreaseAmount = Convert.ToInt32(GetRandomValue());
        modifierValueString = healthIncreaseAmount.ToString();
    }

    public override void OnSelect(BaseGunManager gunManager)
    {
        Player.Instance.MaxHealth += healthIncreaseAmount;
        Player.Instance.Health = Player.Instance.MaxHealth;
        GameEvents.OnPlayerHealthChanged?.Invoke(Player.Instance.Health);
    }
}
