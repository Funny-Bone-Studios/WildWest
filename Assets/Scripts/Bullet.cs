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

    private void Start()
    {
        StartCoroutine(DestroyBullet());
        rb.velocity = gunManager.bulletShootPos.transform.rotation * Vector3.down * (bulletSpeed * Time.deltaTime);
    }
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetGun(GunManager gun)
    {
        gunManager = gun;
    }

    public void SetBulletType(BaseBulletType bulletType)
    {
        this.bulletType = bulletType;
    }

    private void OnCollisionEnter(Collision collision)
    {
        var damageable = collision.gameObject.GetComponent<IDamageable>();
        bulletType.Effect(damageable, collision, gameObject);
    }

    private IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }

}
