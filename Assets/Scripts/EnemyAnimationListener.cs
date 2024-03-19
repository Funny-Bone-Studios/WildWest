using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimationListener : MonoBehaviour
{
    public void SetCanShoot(int value)
    {
        var enemy = GetComponentInParent<Enemy>();
        enemy.CanShoot = Convert.ToBoolean(value);
    }
}
