using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shotgun : BaseGunManager
{
    [field: SerializeField] public float spreadRate {get; set;}
    
    public override void Shoot()
    {
        switch (bulletsAmount)
        {
            case > 0 when !base.reloading && base.canShoot:
            {
                bulletsAmount--;
                for (var i = 0; i < 9; i++)
                {
                    var randomRotation = Quaternion.Euler(Random.Range(spreadRate, -spreadRate),
                        Random.Range(spreadRate, -spreadRate), 0);
                    var spawnPos = bulletShootPos[i].transform.position;
                    var spawnRot = bulletShootPos[i].gameObject.transform.rotation * randomRotation;
                    var projectile = Instantiate(bullet, spawnPos, spawnRot);
                    var bulletRef = projectile.GetComponent<BaseBullet>();

                    bulletRef.SetGun(this);
                    bulletRef.SetBulletType(currentWeaponModifier);
                }

                break;
            }
            case <= 0 when !reloading:
                reloading = true;
                var material = gunMaterialReloading;
                base.meshRenderer.material = material;
                GameEvents.OnReload?.Invoke();
                break;
        }
        
        if (canShoot)
        {
            StartCoroutine(ControlFireRate());
        }
        
    }
    
    private IEnumerator ControlFireRate()
    {
        canShoot = false;
        yield return new WaitForSeconds(fireRate);
        canShoot = true;
    }
}
