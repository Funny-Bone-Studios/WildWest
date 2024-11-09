using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBullet : MonoBehaviour
{
    public BaseGunManager GunManager;
    public List<BaseModifierSO> weaponModifiers {  get; set; } = new List<BaseModifierSO>();
    
    private void Update()
    {
        transform.Translate(Vector3.forward * (GunManager.BulletSpeed * Time.deltaTime));
        CheckIfShouldDestroyBullet();
    }

    private void FixedUpdate()
    {
        CheckForBulletHit();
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

        StartCoroutine(BulletCleanup());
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
    
    public void SetGun(BaseGunManager gun)
    {
        GunManager = gun;
    }

    private void CheckForBulletHit()
    {
        const float rayDistance = 2f;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit hit, rayDistance))
        {
            // if the bullet hits anything other than an enemy destroy the bullet and exit the function
            if (hit.transform.gameObject.layer != LayerMask.NameToLayer("Enemy"))
            {
                Destroy(gameObject);
                return;
            }
            
            // if the bullet hits an enemy do damage and apply any modifiers that activate on impact 
            var damageable = hit.transform.GetComponent<IDamageable>();
            var modifierData = new ModifierData
            {
                Damageable = damageable,
                Col = hit.collider,
                BulletRef = gameObject,
                CurrentGun = GunManager,
            };

            foreach (BaseModifierSO modifier in weaponModifiers)
            {
                modifier.OnImpact(modifierData);
            }
            
            damageable?.ReceiveDamage(GunManager.Damage, hit.collider, gameObject);
            Destroy(gameObject);
        }
    }

    // if the bullet has not been destroyed by shooting an object, the bullet gets removed after five seconds
    private IEnumerator BulletCleanup()
    {
        const float waitTime = 5f;
        yield return new WaitForSeconds(waitTime);
        Destroy(gameObject);
    }
}
