using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketLauncher : BaseGunManager
{
    public override void Shoot()
    {
        if (CurrentAmmo <= 0)
        {
            var material = gunMaterialReloading;
            MeshRenderer.material = material;
            StartCoroutine(DestroyGun());
            return;
        }
        
        foreach (var position in BulletShootPos)
        {
            var spawnPos = position.transform.position;
            var spawnRot = position.gameObject.transform.rotation;
            var projectile = Instantiate(bullet, spawnPos, spawnRot);
            var bulletRef = projectile.GetComponent<BaseBullet>();

            bulletRef.SetGun(this);
            bulletRef.weaponModifiers = WeaponModifiers;
        }

        CurrentAmmo--;
    }
    
    private IEnumerator DestroyGun()
    {
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }
}
