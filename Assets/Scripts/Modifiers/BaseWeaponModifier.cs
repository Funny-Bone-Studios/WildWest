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
        
    }
    
    public virtual void OnSelect(BaseGunManager gunManager)
    {
        
    }

    public virtual void OnShoot(ModifierData data)
    {
        
    }
}
