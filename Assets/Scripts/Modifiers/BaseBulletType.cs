using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBulletType : MonoBehaviour
{
    public int damage;
    public string Name;
    public virtual void OnImpact(IDamageable damageable, Collider col, GameObject weaponRef)
    {
        damageable?.ReceiveDamage(damage, col, weaponRef);
    }
    
    public virtual void OnPickup(GunManager gunManager)
    {
        
    }
}
