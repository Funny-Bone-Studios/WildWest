using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncreaseBulletSizeModifier : BaseWeaponModifier
{
    [SerializeField] private float bulletSizeIncrease;
    
    public override void OnShoot(ModifierData data)
    {
        data.BulletRef.transform.localScale *= bulletSizeIncrease;
    }
}
