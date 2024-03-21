using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketLauncher : BaseGunManager
{
    
    public override void Shoot()
    {
        if (CurrentAmmo > 0)
        {
            AudioManager.Instance.PlaySFX(gunShootSound, transform);
        }

        if (CurrentAmmo <= 0)
        {
            AudioManager.Instance.PlaySFX(reloadingSound, transform);
            var materialArray = new Material[MeshRenderer.materials.Length];

            for (var i = 0; i < MeshRenderer.materials.Length; i++)
            {
                materialArray[i] = gunMaterialReloading;
            }
                
            MeshRenderer.materials = materialArray;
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
        }

        CurrentAmmo--;
    }
    
    private IEnumerator DestroyGun()
    {
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }
}
