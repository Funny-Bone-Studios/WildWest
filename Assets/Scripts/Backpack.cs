using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Backpack : MonoBehaviour
{
    public GameObject weapon;
    public bool canGrab;

    private void Awake()
    {
        GameEvents.OnReload?.AddListener(Reload);
    }
    
    private void Reload()
    {
        canGrab = true;
    }
    
    private void OnTriggerStay(Collider collision)
    {
        if (collision.gameObject.CompareTag("Hand") && canGrab)
        {
            var weaponInstance = Instantiate(weapon, transform.position, Quaternion.identity);
            weaponInstance.transform.parent = transform;
            canGrab = false;
        }
    }
}