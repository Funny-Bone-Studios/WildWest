using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectBackpackWeapon : MonoBehaviour
{
    public GameObject weapon;
    public Backpack backpack;


    private void Start()
    {
        backpack = Player.Instance.GetComponent<Backpack>();
    }

    public void SelectWeapon()
    {
        backpack.weapon = gameObject;
    }

}
