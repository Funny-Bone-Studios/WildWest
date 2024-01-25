using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    [SerializeField] private int health = 3;



    public void Shoot(GameObject enemyInstance)
    {
        var normalDamage = 1;
        var critDamage = health;

        if (enemyInstance.CompareTag("Body"))
        {
            health -= normalDamage;
        }
        else if (enemyInstance.CompareTag("CritPoint"))
        {
            health -= critDamage;
        }
    }
}
