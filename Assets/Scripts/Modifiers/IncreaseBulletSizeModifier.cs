using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncreaseBulletSizeModifier : BaseWeaponModifier
{
    [SerializeField] private float bulletSizeIncrease;
    
    public override void OnImpact(ModifierData data)
    {
        base.OnImpact(data);
        data.BulletRef.transform.localScale *= bulletSizeIncrease;
    }
}
