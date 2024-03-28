using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Shotgun : BaseGunManager
{
    [field: SerializeField] public float spreadRate {get; set;}

    public override void Shoot()
    {
        if (!CanShoot) return;

        if (CurrentAmmo == 1 && !Reloading)
        {
            CurrentAmmo = 0;
            FireBullets();
            StartReloading();
            return;
        }
        
        if (!Reloading && GameManager.Instance.currentState == GameManager.BoxState.OutOfBox)
        {
            CurrentAmmo--;
            FireBullets();
        }
            
        StartCoroutine(ControlFireRate());
    }

    private void StartReloading()
    {
        Reloading = true;
        PlaySoundAndChangeMaterial(reloadingSound, gunMaterialReloading);
        GameEvents.OnReload?.Invoke();
        StartCoroutine(DestroyGun());
    }

    private void PlaySoundAndChangeMaterial(AudioClip sound, Material material)
    {
        AudioManager.Instance.PlaySFX(sound, transform);
        var materialArray = new Material[MeshRenderer.materials.Length];
        for (var i = 0; i < MeshRenderer.materials.Length; i++)
        {
            materialArray[i] = material;
        }
        MeshRenderer.materials = materialArray;
    }

    private void FireBullets()
    {
        AudioManager.Instance.PlaySFX(gunShootSound, transform);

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
