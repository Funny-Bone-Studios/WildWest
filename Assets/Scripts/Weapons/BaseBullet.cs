using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBullet : MonoBehaviour
{
    [SerializeField] protected float bulletDestroyTime;
    [SerializeField] protected LayerMask targetLayerMask;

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
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit hit, rayDistance, targetLayerMask))
        {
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
    protected virtual void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
