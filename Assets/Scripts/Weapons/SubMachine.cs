using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubMachine : ModifierGunManager
{
    private RapidFireBehavior rapidFireBehavior;

    protected override void Start()
    {
        base.Start();
        rapidFireBehavior = gameObject.AddComponent<RapidFireBehavior>();
        shootBehavior = rapidFireBehavior;
    }
    
    public void StartShooting()
    {
        rapidFireBehavior.StartFiring(this);
    }
    
    public void StopShooting()
    {
        rapidFireBehavior.StopFiring();
    }
}
