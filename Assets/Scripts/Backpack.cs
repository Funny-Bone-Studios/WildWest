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
    public static Backpack Instance { get; private set; }

    private void Awake()
    {
        
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
        
        GameEvents.OnReload?.AddListener(Reload);
        GameEvents.OnDroppedWeapon?.AddListener(OnWeaponDropped);
    }
    
    public void ChangeWeapon(GameObject prefab)
    {
        weapon = (GameObject)Resources.Load(prefab.name, typeof(GameObject));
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
    
    private void OnWeaponDropped()
    { 
        weapon.GetComponent<BaseGunManager>().UnfreezeWeapon();
    }
}