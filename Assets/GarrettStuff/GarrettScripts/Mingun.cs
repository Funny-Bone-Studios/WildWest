using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mingun : BaseGunManager
{
    private bool isRapidFiring;
    private Action shoot;

    public HingeJoint rotateJoint;

    public void Awake()
    {
        rotateJoint = GetComponent<HingeJoint>();
    }

    public override void Shoot()
    {
        isRapidFiring = true;
        shoot = base.Shoot;
    }

    void Update()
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

    private void StopShooting()
    {
        isRapidFiring = false;
    }
}
