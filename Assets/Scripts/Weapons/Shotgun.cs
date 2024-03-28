using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shotgun : BaseGunManager
{
    [field: SerializeField] public float spreadRate {get; set;}
    
    public override void Shoot()
    {
        switch (CurrentAmmo)
        {
            case > 0 when !base.Reloading && base.CanShoot:
            {
                AudioManager.Instance.PlaySFX(gunShootSound, transform);
                
                if (GameManager.Instance.currentState == GameManager.BoxState.OutOfBox)
                {
                    CurrentAmmo--;
                }
                
                for (var i = 0; i < 9; i++)
                {
                    var randomRotation = Quaternion.Euler(Random.Range(spreadRate, -spreadRate),
                        Random.Range(spreadRate, -spreadRate), 0);
                    var spawnPos = BulletShootPos[i].transform.position;
                    var spawnRot = BulletShootPos[i].gameObject.transform.rotation * randomRotation;
                    var projectile = Instantiate(bullet, spawnPos, spawnRot);
                    var bulletRef = projectile.GetComponent<BaseBullet>();

                    bulletRef.SetGun(this);
                    bulletRef.weaponModifiers = WeaponModifiers;
                }

                break;
            }
            case <= 1 when !Reloading:
                Reloading = true;
                AudioManager.Instance.PlaySFX(reloadingSound, transform);
                var materialArray = new Material[MeshRenderer.materials.Length];

                for (var i = 0; i < MeshRenderer.materials.Length; i++)
                {
                    materialArray[i] = gunMaterialReloading;
                }
                
                MeshRenderer.materials = materialArray;
                GameEvents.OnReload?.Invoke();
                StartCoroutine(DestroyGun());
                break;
        }
        
        if (CanShoot)
        {
            StartCoroutine(ControlFireRate());
        }
        
    }
    
    private IEnumerator DestroyGun()
    {
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }
    
    private IEnumerator ControlFireRate()
    {
        CanShoot = false;
        yield return new WaitForSeconds(FireRate);
        CanShoot = true;
    }
}
