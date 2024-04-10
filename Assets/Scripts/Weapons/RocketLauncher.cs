using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketLauncher : BaseGunManager
{
    
    public void Dropped()
    {
        rb.isKinematic = false;
    }
    
    public override void Shoot()
    {
        if (!CanShoot || Reloading) return;

        if (CurrentAmmo <= 1)
        {
            FireBullets();
            StartReloading();
            return;
        }
        
        CurrentAmmo--;
        FireBullets();
            
        StartCoroutine(ControlFireRate());
    }
}
