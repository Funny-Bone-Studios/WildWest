using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireRateModifier : BaseWeaponModifier
{
    [SerializeField, Range(0.0f, 1.0f)] private float percentageIncrease;
    public override void OnSelect(BaseGunManager gunManager)
    {
        if (gunManager.fireRate >= 0.1)
        {
            gunManager.fireRate /= 1 + percentageIncrease;
        }
    }
}
