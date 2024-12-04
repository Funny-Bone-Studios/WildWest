using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    // filters out objects that the bullet should be able to pass through. e.g. the players hand and gun
    [SerializeField] private LayerMask targetFilter;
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
        StartCoroutine(CleanupBullet());
    }

    private IEnumerator CleanupBullet()
    {
        const float waitTime = 5f;
        yield return new WaitForSeconds(waitTime);
        Destroy(gameObject);
    }
    
    public void SetGun(EnemyGun gun)
    {
        enemyGun = gun;
    }
    
    private void CheckForBulletHit()
    {
        const float rayDistance = 0.5f;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward),out RaycastHit hit, rayDistance, targetFilter))
        {
            // if the bullet hits an object other than the player, destroy the bullet
            if (hit.transform.gameObject.layer != LayerMask.NameToLayer("Player"))
            {
                Destroy(gameObject);
                return;
            }
            
            // if the bullet hits the player, deal damage to the player and destroy the bullet
            var damageable = hit.transform.GetComponent<IDamageable>();
            damageable?.ReceiveDamage(enemyGun.Damage, hit.collider, gameObject);
            Destroy(gameObject);
        }
    }
}
