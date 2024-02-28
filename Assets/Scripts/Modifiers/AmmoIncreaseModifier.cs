using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoIncreaseModifier : BaseWeaponModifier
{
    [SerializeField, Range(0, 1)] private float ammoIncreasePercentage;
    public override void OnSelect(BaseGunManager gunManager)
    {
        gunManager.BulletsAmount = (int)(gunManager.BulletsAmount * (1 + ammoIncreasePercentage));
    }

}
