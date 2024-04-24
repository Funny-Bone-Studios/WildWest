using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRayGun : BaseGunManager
{
    public override void Shoot()
    {
        if (!CanShoot || Reloading) return;

        if (CurrentAmmo <= 1)
        {
            Debug.Log("EnemyRayGun Shoot method called. Range: " + Range);
            FireBullets();
            Reload();
            return;
        }
        
        if (GameManager.Instance.currentState == GameManager.BoxState.OutOfBox)
        {
            CurrentAmmo--;
        }
        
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
