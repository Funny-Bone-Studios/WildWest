using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBulletType : MonoBehaviour
{
    public int damage;
    public virtual void Effect(IDamageable damageable, Collider col, GameObject bulletRef)
    {
        damageable?.ReceiveDamage(damage, col, bulletRef);
    }
}
