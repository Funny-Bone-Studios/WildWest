using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModifierData
{
    public IDamageable Damageable;
    public Collider Col;
    public GameObject BulletRef;
    public GunManager CurrentGun;
}

public abstract class BaseWeaponModifier : MonoBehaviour
{
    public bool isDone = false;
    public virtual void OnImpact(ModifierData data)
    {
        data.Damageable?.ReceiveDamage(data.CurrentGun.damage, data.Col, data.BulletRef);
    }
    
    public virtual void OnSelect(GunManager gunManager)
    {
        
    }
}
