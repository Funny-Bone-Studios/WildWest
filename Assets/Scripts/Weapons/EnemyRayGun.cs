using System.Collections;
using System.Collections.Generic;
using UnityEditor.Search;
using UnityEngine;

public class EnemyRayGun : BaseGunManager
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
