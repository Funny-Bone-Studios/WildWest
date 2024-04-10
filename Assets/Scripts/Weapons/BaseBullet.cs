using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBullet : MonoBehaviour
{
    [SerializeField] protected float bulletDestroyTime;

    public BaseGunManager GunManager;
    public List<BaseWeaponModifier> weaponModifiers {  get; set; } = new List<BaseWeaponModifier>();
    
    private void Update()
    {
        transform.Translate(Vector3.forward * (GunManager.BulletSpeed * Time.deltaTime));
    }
    
    protected void Start()
    {
        StartCoroutine(DestroyBullet());
        ModifierData data = new ModifierData
        {
            BulletRef = gameObject,
            CurrentGun = GunManager,
        };

        foreach (var modifier in weaponModifiers)
        {
            modifier.OnShoot(data);
        }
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

        var damageable = collision.gameObject.transform.root.GetComponent<IDamageable>();
        var modifierData = new ModifierData
        {
            Damageable = damageable,
            Col = collision,
            BulletRef = gameObject,
            CurrentGun = GunManager,
        };

        foreach (var modifier in weaponModifiers)
        {
            modifier.OnImpact(modifierData);
        }
        
        damageable?.ReceiveDamage(GunManager.Damage, collision, gameObject);
        
        //Destroy(gameObject);
    }
    
}
