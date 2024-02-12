using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class WeaponModifierPickup : MonoBehaviour
{
    [SerializeField] private BulletTypesList bulletTypesList;
    private BaseBulletType bulletType;
    
    private void Start()
    {
        bulletType = bulletTypesList.bulletTypes[Random.Range(0, bulletTypesList.bulletTypes.Length)];
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        
        var pistolManager = other.GetComponentInChildren<PistolManager>();
        pistolManager.SetBulletType(bulletType);
        Destroy(gameObject);
    }
}
