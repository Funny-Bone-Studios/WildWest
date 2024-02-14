using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Bullet : MonoBehaviour
{

    [FormerlySerializedAs("bulletSpeed")] [SerializeField] private float BulletSpeed;
    private Rigidbody rb;
    private PistolManager pistolManager;
    [FormerlySerializedAs("isEnemy")]
    public bool isEnemyBullet;
    private BaseBulletType bulletType;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetGun(PistolManager gun)
    {
        pistolManager = gun;
        rb.velocity = gun.bulletShootPos.transform.rotation * Vector3.down * (bulletSpeed * Time.deltaTime);
    }

    public void SetBulletType(BaseBulletType bulletType)
    {
        this.bulletType = bulletType;
    }

    private void Start()
    {
        StartCoroutine(DestroyBullet());
    }

    private void OnCollisionEnter(Collision collision)
    {
        var damageable = collision.gameObject.GetComponent<IDamageable>();
        bulletType.Effect(damageable, collision, gameObject);
    }

    private IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(10f);
        Destroy(gameObject);
    }

}
