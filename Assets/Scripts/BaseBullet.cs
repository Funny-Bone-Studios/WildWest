using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBullet : MonoBehaviour
{
    [SerializeField] protected float bulletDestroyTime;
    
    protected BaseGunManager GunManager;
    protected BaseWeaponModifier WeaponModifier;
    
    private void Update()
    {
        transform.Translate(Vector3.forward * (GunManager.bulletSpeed * Time.deltaTime));
    }
    
    protected void Start()
    {
        StartCoroutine(DestroyBullet());
        ModifierData data = new ModifierData
        {
            BulletRef = gameObject,
            CurrentGun = GunManager
        };
        WeaponModifier.OnShoot(data);
    }

    private IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(bulletDestroyTime);
        Destroy(gameObject);
    }
    
    public void SetGun(BaseGunManager gun)
    {
        GunManager = gun;
    }
    
    public void SetBulletType(BaseWeaponModifier weaponModifier)
    {
        WeaponModifier = weaponModifier;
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
        var modifierData = new ModifierData
        {
            Damageable = damageable,
            Col = collision,
            BulletRef = gameObject,
            CurrentGun = GunManager,
        };
        
        WeaponModifier.OnImpact(modifierData);
        StartCoroutine(DestroyBullet());
    }
    
}
