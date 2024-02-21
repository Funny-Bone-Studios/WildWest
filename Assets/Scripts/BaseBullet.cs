using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBullet : MonoBehaviour
{
    [SerializeField] protected float bulletDestroyTime;
    
    protected GunManager GunManager;
    protected BaseBulletType BulletType;
    
    private void Update()
    {
        transform.Translate(Vector3.forward * (GunManager.bulletSpeed * Time.deltaTime));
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
        GunManager = gun;
    }
    
    public void SetBulletType(BaseBulletType bulletType)
    {
        BulletType = bulletType;
    }
    
    protected virtual void OnTriggerEnter(Collider collision)
    {
        var damageable = collision.gameObject.GetComponent<IDamageable>();
        var modifierData = new ModifierData
        {
            Damageable = damageable,
            Col = collision,
            BulletRef = gameObject,
            CurrentGun = GunManager,
        };
        BulletType.OnImpact(modifierData);
        Debug.Log(collision.name);
        Destroy(gameObject);
    }
    
    protected virtual void OnCollisionEnter(Collision collision)
    {
        var damageable = collision.gameObject.GetComponent<IDamageable>();
        var modifierData = new ModifierData
        {
            Damageable = damageable,
            Col = collision.collider,
            BulletRef = gameObject,
            CurrentGun = GunManager,
        };
        BulletType.OnImpact(modifierData);
        Debug.Log(collision.collider.name);
        Destroy(gameObject);
    }
    
}
