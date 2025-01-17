using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubMachine : ModifierGunManager
{
    private bool isRapidFiring;
    private Action shoot;
    
    public override void Shoot()
    {
        isRapidFiring = true;
        shoot = base.Shoot;
    }

    private void Update()
    {
        if (isRapidFiring)
        {
            RapidFire();
        }
    }

    private void RapidFire()
    {
        shoot?.Invoke();
    }
    
    public void StopShooting()
    {
        isRapidFiring = false;
    }
}
