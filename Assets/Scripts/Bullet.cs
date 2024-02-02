using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    [SerializeField] private float bulletSpeed;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        rb.velocity = gameObject.transform.forward * bulletSpeed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Body"))
        {
            var enemyScript = collision.gameObject.GetComponent<Enemy>();
            if (enemyScript != null)
            {

                var enemyInstance = collision.gameObject.GetComponent<Enemy>();
                enemyInstance.TakeDamage(enemyInstance.gameObject);
                enemyInstance.GetComponent<Rigidbody>().AddExplosionForce(10, transform.position, 5, 0.3f, ForceMode.Impulse);
            }
        }
        if (!collision.gameObject.CompareTag("Weapon"))
        {
            Destroy(gameObject);
        }
    }
}
