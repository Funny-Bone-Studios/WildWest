using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    
    [SerializeField] private float bulletDestroyTime;

    private EnemyGun enemyGun;
    
    private void Update()
    {
        transform.Translate(Vector3.forward * (enemyGun.bulletSpeed * Time.deltaTime));
    }
    
    protected void Start()
    {
        StartCoroutine(DestroyBullet());
    }

    private IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(bulletDestroyTime);
        Destroy(gameObject);
    }
    
    public void SetGun(EnemyGun gun)
    {
        enemyGun = gun;
    }
    
    protected virtual void OnTriggerEnter(Collider collision)
    {
        HandleBulletCollision(collision);
    }
    

    protected virtual void OnCollisionEnter(Collision collision)
    {
        HandleBulletCollision(collision.collider);
    }
    
    private void HandleBulletCollision(Collider collision)
    {

        var damageable = collision.gameObject.GetComponent<IDamageable>();
        
        damageable?.ReceiveDamage(enemyGun.Damage, collision, gameObject);
        
        //StartCoroutine(DestroyBullet());
        Destroy(gameObject);
    }
   
}
