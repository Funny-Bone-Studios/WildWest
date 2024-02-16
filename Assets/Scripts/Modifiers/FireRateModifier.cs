using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireRateModifier : BaseBulletType
{
    [SerializeField, Range(0.0f, 1.0f)] private float percentageIncrease;
    public override void OnPickup(GunManager gunManager)
    {
        Debug.Log("Fire rate increased!");
        gunManager.fireRate *= 1 + percentageIncrease;
    }
}
