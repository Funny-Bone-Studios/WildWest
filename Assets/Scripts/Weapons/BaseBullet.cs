using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBullet : MonoBehaviour
{
    [SerializeField] protected float bulletDestroyTime;

    public BaseGunManager GunManager;
    public List<BaseModifierSO> weaponModifiers {  get; set; } = new List<BaseModifierSO>();
    
    private void Update()
    {
        transform.Translate(Vector3.forward * (GunManager.BulletSpeed * Time.deltaTime));
        CheckIfShouldDestroyBullet();
    }
    
    protected void Start()
    {
        //StartCoroutine(DestroyBullet());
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

    private void CheckIfShouldDestroyBullet()
    {
        if (!GunManager)
        {
            Destroy(gameObject);
            return;
        }
        if (Vector3.Distance(transform.position, GunManager.transform.position) >= GunManager.Range)
        {
            Destroy(gameObject);
        }
    }

    /*private IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(bulletDestroyTime);
        Destroy(gameObject);
    }*/
    
    public void SetGun(BaseGunManager gun)
    {
        GunManager = gun;
    }
    
    protected virtual void OnTriggerEnter(Collider collision)
    {
        HandleBulletCollision(collision);
        Destroy(gameObject);
    }
    

    protected virtual void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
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
        
        Destroy(gameObject);
    }
    
}
