using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketLauncher : BaseGunManager
{
    
    public override void Shoot()
    {
        if (!CanShoot || Reloading) return;

        if (CurrentAmmo <= 1)
        {
            FireBullets();
            StartReloading();
            return;
        }
        
        if (GameManager.Instance.currentState == GameManager.BoxState.OutOfBox)
        {
            CurrentAmmo--;
        }
        
        FireBullets();
            
        StartCoroutine(ControlFireRate());
    }
}
