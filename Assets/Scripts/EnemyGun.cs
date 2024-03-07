using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGun : MonoBehaviour
{
    [field: SerializeField] public float bulletSpeed { get; set; }
    [field: SerializeField] public int Damage { get; set; }
    
    [SerializeField] private GameObject bullet;
    [SerializeField] private GameObject bulletShootPos;
    
    public virtual void Shoot()
    {
            var spawnPos = bulletShootPos.transform.position;
            var spawnRot = bulletShootPos.transform.rotation;
            var projectile = Instantiate(bullet, spawnPos, spawnRot);
            var bulletRef = projectile.GetComponent<EnemyBullet>();
            bulletRef.SetGun(this);
    }
}
