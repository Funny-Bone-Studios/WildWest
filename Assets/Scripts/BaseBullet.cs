using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBullet : MonoBehaviour
{
    
    [SerializeField] protected float bulletSpeed;
    [SerializeField] float bulletDestroyTime;

    protected Rigidbody rb;
    protected GunManager gunManager;
    protected BaseBulletType bulletType;
    
    protected void Start()
    {
        StartCoroutine(DestroyBullet());
        rb = GetComponent<Rigidbody>();
        rb.velocity = gunManager.bulletShootPos.transform.rotation * Vector3.forward * (bulletSpeed * Time.deltaTime);
    }

    private IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(bulletDestroyTime);
        Destroy(gameObject);
    }
    
    public void SetGun(GunManager gun)
    {
        gunManager = gun;
    }
    
    public void SetBulletType(BaseBulletType bulletType)
    {
        this.bulletType = bulletType;
    }
    
    protected virtual void OnTriggerEnter(Collider collision)
    {
        var damageable = collision.gameObject.GetComponent<IDamageable>();
        bulletType.OnImpact(damageable, collision, gameObject);
        Destroy(gameObject);
    }
    
}
