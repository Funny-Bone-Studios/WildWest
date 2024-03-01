using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireRateModifier : BaseWeaponModifier
{
    [SerializeField, Range(0.0f, 1.0f)] private float percentageIncrease;
    public override void OnSelect(BaseGunManager gunManager)
    {
        if (gunManager.FireRate >= 0.1)
        {
            gunManager.FireRate /= 1 + percentageIncrease;
        }
    }
}
