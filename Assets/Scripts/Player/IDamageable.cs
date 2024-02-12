using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public interface IDamageable
{

    public int MaxHealth { get; }
    public int Health { get; set; }

    public void ReceiveDamage(int amount, Collision col, GameObject bulletRef = null);
}
