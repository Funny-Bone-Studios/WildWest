using System.Collections;
using UnityEngine;

public class RapidFireBehavior : MonoBehaviour, IShootBehavior
{
    private Coroutine firingCoroutine;

    public void FireBullets(BaseGunManager gun)
    {
        GameObject shootPos = gun.BulletShootPos[0];

        Vector3 spawnPos = shootPos.transform.position;
        Quaternion spawnRot = shootPos.transform.rotation;
        GameObject projectile = Instantiate(gun.Bullet, spawnPos, spawnRot);
        gun.bulletRef = projectile.GetComponent<BaseBullet>();
        gun.bulletRef.SetGun(gun);
    }

    public void StartFiring(BaseGunManager gun)
    {
        if (firingCoroutine == null)
        {
            firingCoroutine = StartCoroutine(FireContinuously(gun));
        }
    }

    public void StopFiring()
    {
        if (firingCoroutine != null)
        {
            StopCoroutine(firingCoroutine);
            firingCoroutine = null;
        }
    }

    private IEnumerator FireContinuously(BaseGunManager gun)
    {
        while (true)
        {
            if (gun.CanShoot && !gun.Reloading)
            {
                gun.Shoot();
            }
            yield return new WaitForSeconds(gun.FireRate);
        }
    }
}
