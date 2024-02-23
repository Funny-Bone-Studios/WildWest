using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBullet : MonoBehaviour
{
    [SerializeField] protected float bulletDestroyTime;
    
    protected GunManager GunManager;
    protected BaseWeaponModifier WeaponModifier;
    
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
        var wait = new WaitUntil(() => WeaponModifier.isDone);
        yield return new WaitForSeconds(bulletDestroyTime);
        Destroy(gameObject);
    }
    
    public void SetGun(GunManager gun)
    {
        GunManager = gun;
    }
    
    public void SetBulletType(BaseWeaponModifier weaponModifier)
    {
        WeaponModifier = weaponModifier;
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
        WeaponModifier.OnImpact(modifierData);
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
        WeaponModifier.OnImpact(modifierData);
        Debug.Log(collision.collider.name);
        Destroy(gameObject);
    }
    
}
