using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Shotgun : ModifierGunManager
{
    protected override void Start()
    {
        base.Start();
        shootBehavior = GetComponent<MultiShootBehavior>();
    }
}
