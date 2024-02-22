using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Backpack : MonoBehaviour
{
    //public XRSimpleInteractable simpleInteractable;
    public GameObject weapon;
    public bool canGrab;

    /*public void GrabWeapon()
    {
        Instantiate(weapon, transform.position, Quaternion.identity);
    }*/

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
            Instantiate(weapon, collision.transform.position, Quaternion.identity);
            canGrab = false;
        }
    }
    
}
