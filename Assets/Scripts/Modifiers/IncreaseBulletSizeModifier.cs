using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncreaseBulletSizeModifier : BaseModifierSO
{
    [SerializeField] private float bulletSizeIncrease;
    
    public override void OnShoot(ModifierData data)
    {
        data.BulletRef.transform.localScale *= bulletSizeIncrease;
    }
}
