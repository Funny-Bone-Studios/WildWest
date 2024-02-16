using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Bullet : MonoBehaviour
{

    [SerializeField] private float bulletSpeed;
    private Rigidbody rb;
    private GunManager gunManager;
    [FormerlySerializedAs("isEnemy")]
    public bool isEnemyBullet;
    private BaseBulletType bulletType;



    public void SetGun(GunManager gun)
    {
        gunManager = gun;
    }

    public void SetBulletType(BaseBulletType bulletType)
    {
        this.bulletType = bulletType;
    }

    private void OnTriggerEnter(Collider collision)
    {
        var damageable = collision.gameObject.GetComponent<IDamageable>();
        bulletType.OnImpact(damageable, collision, gameObject);
        collision.gameObject.GetComponent<Rigidbody>().AddExplosionForce(3, collision.transform.position, 5, 0.3f, ForceMode.Impulse);
        Destroy(gameObject);
    }

    

}
