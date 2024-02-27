using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModifierData
{
    public IDamageable Damageable;
    public Collider Col;
    public GameObject BulletRef;
    public BaseGunManager CurrentGun;
}

public abstract class BaseWeaponModifier : MonoBehaviour
{
    public virtual void OnImpact(ModifierData data)
    {
        data.Damageable?.ReceiveDamage(data.CurrentGun.damage, data.Col, data.BulletRef);
    }
    
    public virtual void OnSelect(BaseGunManager gunManager)
    {
        
    }

    public virtual void OnShoot(ModifierData data)
    {
        
    }
}
