using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Backpack : MonoBehaviour
{
    public GameObject weapon;
    public BoxCollider boxCollider;
    [SerializeField] private XRInteractionManager interactionManager;
    public static Backpack Instance { get; private set; }

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
        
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

    private void OnDestroy()
    {
        GameEvents.OnReload.RemoveListener(Reload);
    }

    public void ChangeWeapon(GameObject prefab)
    {
        prefab.name = prefab.name.Replace("(Clone)", "");
        weapon = Resources.Load<GameObject>(prefab.name);
    }
    
    private void Reload()
    {
        var weaponInstance = Instantiate(weapon, boxCollider.bounds.center, transform.rotation);
        weaponInstance.transform.parent = transform;
        weaponInstance.GetComponent<BaseGunManager>().rb.isKinematic = true;
        Player.Instance.CurrentGun = weaponInstance.GetComponent<BaseGunManager>();
        Player.Instance.CurrentGun.CurrentAmmo = BaseGunManager._cumulativeWeaponEffects.MaxAmmo;
            
        weaponInstance.transform.position += new Vector3(0, 0.1f, 0); // Change 0.1f to the desired amount

        if (weaponInstance.GetComponent<BaseGunManager>().scaleCollider)
        {
            StartCoroutine(ScaleColliderCoroutine(Player.Instance.CurrentGun.gameObject));
        }
    }

    private void ScaleCollider()
    {
        ScaleColliderCoroutine(Player.Instance.CurrentGun.gameObject);
    }

    private IEnumerator ScaleColliderCoroutine(GameObject weaponInstance)
    {
        yield return new WaitForSeconds(0.1f);
        
        var gunBoxCollider = weaponInstance.GetComponent<BoxCollider>();
        var gunManager = weaponInstance.GetComponent<BaseGunManager>();
        var backpackGunSize = gunBoxCollider.size;
        
        backpackGunSize.x *= gunManager.colliderScaleFactor.x;
        backpackGunSize.y = gunManager.colliderScaleFactor.y;
        
    }
}