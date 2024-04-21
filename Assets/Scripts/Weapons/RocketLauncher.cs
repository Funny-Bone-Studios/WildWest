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

        Debug.Log(CurrentAmmo);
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

    protected override void FireBullets()
    {
        AudioManager.Instance.PlaySFX(gunShootSound, 1f, transform, 0f, 0.7f);

        foreach (var position in BulletShootPos)
        {
            var spawnPos = position.transform.position;
            var spawnRot = position.gameObject.transform.rotation;
            var projectile = Instantiate(bullet, spawnPos, spawnRot);
            var bulletRef = projectile.GetComponent<BaseBullet>();

            bulletRef.SetGun(this);
        }
    }
    
    public override void ChangeWeapon()
    {
        AudioManager.Instance.PlaySFX(gunPickUpSound, Player.Instance.transform, 0.6f, 6.5f);
    }

    private void Reload()
    {
        Reloading = true;
        PlaySoundAndChangeMaterial(reloadingSound, gunMaterialReloading);
        StartCoroutine(DestroyGun());
    }
    
}
