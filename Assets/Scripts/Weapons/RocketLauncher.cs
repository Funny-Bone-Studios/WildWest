using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketLauncher : BaseGunManager
{
    public override void Shoot()
    {
        switch (BulletsAmount)
        {
            case > 0 when !Reloading && CanShoot:
            {
                BulletsAmount--;

                foreach (var position in BulletShootPos)
                {
                    var spawnPos = position.transform.position;
                    var spawnRot = position.gameObject.transform.rotation;
                    var projectile = Instantiate(bullet, spawnPos, spawnRot);
                    var bulletRef = projectile.GetComponent<BaseBullet>();

                    bulletRef.SetGun(this);
                    bulletRef.weaponModifiers = weaponModifiers;
                }

                break;
            }
            case <= 0 when !Reloading:
                var material = gunMaterialReloading;
                meshRenderer.material = material;
                StartCoroutine(DestroyGun());
                break;
        }
    }
    
    private IEnumerator DestroyGun()
    {
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }
}
