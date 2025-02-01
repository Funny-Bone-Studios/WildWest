using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pistol : ModifierGunManager
{
    protected override void Start()
    {
        base.Start();
        shootBehavior = GetComponent<SingleFireBehavior>();
    }
}
