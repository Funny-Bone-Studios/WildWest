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
    }
    
    public void ChangeWeapon(GameObject prefab)
    {
        prefab.name = prefab.name.Replace("(Clone)", "");
        weapon = Resources.Load<GameObject>(prefab.name);
    }
    
    private void Reload()
    {
        canGrab = true;
    }
    
    private void OnTriggerStay(Collider collision)
    {
        if (collision.gameObject.CompareTag("Hand") && canGrab)
        {
            var weaponInstance = Instantiate(weapon, transform.position, transform.rotation);
            weaponInstance.transform.parent = transform;
            weaponInstance.GetComponent<BaseGunManager>().rb.isKinematic = true;
            canGrab = false;
            if (weaponInstance.GetComponent<BaseGunManager>().scaleCollider == true)
            {
                StartCoroutine(ScaleCollider(weaponInstance));
            
            }
        }
    }

    private IEnumerator ScaleCollider(GameObject weaponInstance)
    {
        yield return new WaitForSeconds(0.1f);
        weaponInstance.GetComponent<BoxCollider>().size *= 3;
    }
}