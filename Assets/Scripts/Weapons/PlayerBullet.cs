using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBullet : BaseBullet
{
    
    private void Start()
    {
        bulletDestroyTime = GunManager.BulletDestroyTime;
        StartCoroutine(DestroyBullet());
    }
    
    protected override void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.GetComponent<Rigidbody>() == null) return;
        
        base.OnTriggerEnter(collision);
    }
    
    private IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(bulletDestroyTime);
        Destroy(gameObject);
    }
    
}
