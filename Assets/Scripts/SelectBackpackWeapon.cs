using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectBackpackWeapon : MonoBehaviour
{
    public Backpack backpack;
    public GameObject weaponPrefab;
    
    public void SelectWeapon()
    {
        backpack.weapon = weaponPrefab;
    }

}
