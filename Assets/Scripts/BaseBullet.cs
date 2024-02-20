using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBullet : MonoBehaviour
{
    
    [SerializeField] protected float bulletSpeed;
    [SerializeField] protected float bulletDestroyTime;
    
    protected GunManager gunManager;
    protected BaseBulletType bulletType;
    
    private void Update()
    {
        transform.Translate(Vector3.forward * (bulletSpeed * Time.deltaTime));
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
        bulletType.Effect(damageable, collision, gameObject);
        Destroy(gameObject);
    }
    
    protected virtual void OnCollisionEnter(Collision collision)
    {
        var damageable = collision.gameObject.GetComponent<IDamageable>();
        bulletType.Effect(damageable, collision.collider, gameObject);
        Destroy(gameObject);
    }
    
}
