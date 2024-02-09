using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Bullet : MonoBehaviour
{

    [FormerlySerializedAs("bulletSpeed")] [SerializeField] private float BulletSpeed;
    private Rigidbody rb;
    private GunManager gunManager;
    [FormerlySerializedAs("isEnemy")] public bool IsEnemy;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void GetGun(GunManager gun)
    {
        gunManager = gun;
        rb.velocity = gun.bulletShootPos.transform.rotation * Vector3.down * BulletSpeed;
    }

    private void Start()
    {
        StartCoroutine(DestroyBullet());
    }

    private void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("Body") && !IsEnemy)
        {
            var enemyScript = collision.gameObject.GetComponent<Enemy>();
            if (enemyScript != null)
            {

                var enemyInstance = collision.gameObject.GetComponent<Enemy>();
                var enemyRb = collision.gameObject.GetComponent<Rigidbody>();
                enemyInstance.TakeDamage(enemyInstance.gameObject);
                //enemyRb.AddExplosionForce(10, transform.position, 5, 0.3f, ForceMode.Impulse);
            }
        }
        else if (collision.gameObject.CompareTag("Player") && IsEnemy)
        {
            Debug.Log("Ouch!");
            Destroy(gameObject);
        }

        if (!collision.gameObject.CompareTag("Weapon") && !collision.gameObject.CompareTag("Player") && !IsEnemy && !collision.gameObject.CompareTag("PlayerBullet"))
        {
            Destroy(gameObject);
        }
        else if (!collision.gameObject.CompareTag("Weapon") && !collision.gameObject.CompareTag("Body") && IsEnemy && !collision.gameObject.CompareTag("EnemyBullet"))
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(10f);
        Destroy(gameObject);
    }

}
