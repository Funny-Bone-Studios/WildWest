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
            Reload();
            return;
        }
        
        CurrentAmmo--;
        FireBullets();
            
        StartCoroutine(ControlFireRate());
    }
    
    private void Reload()
    {
        Reloading = true;
        PlaySoundAndChangeMaterial(reloadingSound, gunMaterialReloading);
        StartCoroutine(DestroyGun());
    }
    
}
