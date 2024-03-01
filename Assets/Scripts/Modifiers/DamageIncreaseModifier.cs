using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageIncreaseModifier : BaseWeaponModifier
{
    [SerializeField, Range(0, 1)] private float damageIncreasePercentage;
    
    public override void OnSelect(BaseGunManager gunManager)
    {
        gunManager.Damage = (int)Math.Round(gunManager.Damage * (1 + damageIncreasePercentage));
    }
}
