using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    
    [SerializeField] private float bulletDestroyTime;
    [SerializeField] private LayerMask targetLayerMask;

    private EnemyGun enemyGun;
    
    private void Update()
    {
        transform.Translate(Vector3.forward * (enemyGun.bulletSpeed * Time.deltaTime));
    }

    private void FixedUpdate()
    {
        CheckForBulletHit();
    }

    protected void Start()
    {
        /*StartCoroutine(DestroyBullet());*/
    }

    /*private IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(bulletDestroyTime);
        Destroy(gameObject);
    }*/
    
    public void SetGun(EnemyGun gun)
    {
        enemyGun = gun;
    }

    private void OnCollisionEnter(Collision other)
    {
        Destroy(gameObject);
    }

    private void CheckForBulletHit()
    {
        const float rayDistance = 0.5f;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward),out RaycastHit hit, rayDistance, targetLayerMask))
        {
            var damageable = hit.transform.GetComponent<IDamageable>();
            damageable?.ReceiveDamage(enemyGun.Damage, hit.collider, gameObject);
            Destroy(gameObject);
        }
    }

    /*protected virtual void OnTriggerEnter(Collider collision)
    {
        HandleBulletCollision(collision);
    }*/


    /*protected virtual void OnCollisionEnter(Collision collision)
    {
        HandleBulletCollision(collision.collider);
    }*/

    /*private void HandleBulletCollision(Collider collision)
    {

        var damageable = collision.gameObject.GetComponent<IDamageable>();

        damageable?.ReceiveDamage(enemyGun.Damage, collision, gameObject);

        Destroy(gameObject);
    }*/
}
