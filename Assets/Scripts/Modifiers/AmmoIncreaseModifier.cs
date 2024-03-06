using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoIncreaseModifier : BaseWeaponModifier
{
    [SerializeField, Range(0, 1)] private float ammoIncreasePercentage;
    public override void OnSelect(BaseGunManager gunManager)
    {
        // Since ammo is an int we need to make sure that we don't increase the ammo by less than 1
        if (gunManager.MaxAmmo == 1 && ammoIncreasePercentage < 1)
        {
            ammoIncreasePercentage += 1;
        }
        
        gunManager.MaxAmmo = (int)(gunManager.MaxAmmo * (ammoIncreasePercentage + 1));
    }

}
