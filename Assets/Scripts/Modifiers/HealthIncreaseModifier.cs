using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthIncreaseModifier : BaseWeaponModifier
{
    [SerializeField] private int healthIncreaseAmount;

    public override void OnSelect(BaseGunManager gunManager)
    {
        Player.Instance.MaxHealth += healthIncreaseAmount;
        Player.Instance.Health = Player.Instance.MaxHealth;
        GameEvents.OnPlayerHealthChanged?.Invoke(Player.Instance.Health);
    }
}
