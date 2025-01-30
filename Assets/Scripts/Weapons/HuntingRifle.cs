using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HuntingRifle : ModifierGunManager
{
    protected override void Start()
    {
        base.Start();
        shootBehavior = gameObject.AddComponent<SingleFireBehavior>();
    }
}
