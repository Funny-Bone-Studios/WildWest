using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    [SerializeField] private float bulletSpeed;
    private Rigidbody rb;
    private PistolManager pistolManager;
    public bool isEnemy;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void GetGun(PistolManager gun)
    {
        pistolManager = gun;
        rb.velocity = gun.bulletShootPos.transform.rotation * Vector3.down * bulletSpeed;
    }

    private void Start()
    {
        StartCoroutine(DestroyBullet());
    }

    private void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("Body") && !isEnemy)
        {
            var enemyScript = collision.gameObject.GetComponent<Enemy>();
            if (enemyScript != null)
            {

                var enemyInstance = collision.gameObject.GetComponent<Enemy>();
                var enemyRb = collision.gameObject.GetComponent<Rigidbody>();
                enemyInstance.TakeDamage(enemyInstance.gameObject);
                enemyRb.AddExplosionForce(10, transform.position, 5, 0.3f, ForceMode.Impulse);
            }
        }
        else if (collision.gameObject.CompareTag("Player") && isEnemy)
        {
            Debug.Log("Ouch!");
            Destroy(gameObject);
        }

        if (!collision.gameObject.CompareTag("Weapon") && !collision.gameObject.CompareTag("Player") && !isEnemy)
        {
            Destroy(gameObject);
        }
        else if (!collision.gameObject.CompareTag("Weapon") && !collision.gameObject.CompareTag("Body") && isEnemy)
        {
            Destroy(gameObject);
        }
    }

    IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(10f);
        Destroy(gameObject);
    }

}
