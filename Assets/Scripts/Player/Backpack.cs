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
    public static Backpack Instance { get; private set; }
    
    [SerializeField] private XRInteractionManager interactionManager;
    [SerializeField] private Vector3 weaponColliderScaleFactor;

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
        var weaponInstanceRb = weaponInstance.GetComponent<Rigidbody>();

        weaponInstance.transform.parent = transform;
        weaponInstanceRb.constraints = RigidbodyConstraints.FreezeAll;
        
        Player.Instance.CurrentGun = weaponInstance.GetComponent<ModifierGunManager>();
        Player.Instance.CurrentGun.CurrentAmmo = ModifierGunManager._cumulativeWeaponEffects.MaxAmmo;

        weaponInstance.transform.position += new Vector3(0, 0.1f, 0); // Change 0.1f to the desired amount
        
        ScaleColliderForBackpack();
    }

    public void ScaleColliderForBackpack()
    {
        StartCoroutine(ScaleColliderCoroutine());
    }

    private IEnumerator ScaleColliderCoroutine()
    {
        yield return new WaitForSeconds(0.1f);
        
        var gunBoxCollider = Player.Instance.CurrentGun.GetComponent<BoxCollider>();
        var size = gunBoxCollider.size;
        var center = gunBoxCollider.center;
        
        size.x = weaponColliderScaleFactor.x;
        size.y = weaponColliderScaleFactor.y;
        size.z = weaponColliderScaleFactor.z;

        center.z = -0.15f;
        
        gunBoxCollider.size = size;
        gunBoxCollider.center = center;
    }
}