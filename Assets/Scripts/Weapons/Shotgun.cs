using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Shotgun : ModifierGunManager
{
    [field: SerializeField] public float spreadRate {get; set;}

    protected override void FireBullets()
    {
        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost || Settings.Instance.isPaused) return;
        
        AudioManager.Instance.PlaySFX(gunShootSound, transform);

        foreach (var position in BulletShootPos)
        {
            var randomRotation = Quaternion.Euler(Random.Range(spreadRate, -spreadRate),
                Random.Range(spreadRate, -spreadRate), 0);
            var spawnPos = position.transform.position;
            var spawnRot = position.gameObject.transform.rotation * randomRotation;
            var projectile = Instantiate(bullet, spawnPos, spawnRot);
            var bulletRef = projectile.GetComponent<BaseBullet>();

            bulletRef.SetGun(this);
            bulletRef.weaponModifiers = WeaponModifiers;
        }
    }
}
