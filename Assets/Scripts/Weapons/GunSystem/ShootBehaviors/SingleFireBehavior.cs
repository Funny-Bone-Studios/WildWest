using UnityEngine;

public class SingleFireBehavior: MonoBehaviour, IShootBehavior
{
    public void FireBullets(BaseGunManager gun)
    {
        
        GameObject shootPos = gun.BulletShootPos[0];

        Vector3 spawnPos = shootPos.transform.position;
        Quaternion spawnRot = shootPos.transform.rotation;
        GameObject projectile = Instantiate(gun.Bullet, spawnPos, spawnRot);
        gun.bulletRef = projectile.GetComponent<BaseBullet>();

        gun.bulletRef.SetGun(gun);
    }
    
}
