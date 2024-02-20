using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class WeaponModifierPickup : MonoBehaviour
{
    [SerializeField] private BulletTypesList bulletTypesList;
    [SerializeField] private float modelYOffset = 1;
    private BaseBulletType bulletType;
    
    private void Start()
    {
        bulletType = bulletTypesList.bulletTypes[Random.Range(0, bulletTypesList.bulletTypes.Length)];

        if (Physics.Raycast(transform.position, Vector3.down, out var hit, 100f, LayerMask.GetMask("Ground")))
        {
            var newPos = new Vector3(transform.position.x, hit.point.y + modelYOffset, transform.position.z);
            transform.position = newPos;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        

        var gunManager = Player.Instance.CurrentGun;
        if (gunManager != null)
        {
            gunManager.CurrentBulletType = bulletType;
            bulletType.OnPickup(gunManager);
            GameEvents.OnBulletPickup?.Invoke(bulletType);
        }
        
        
        Destroy(gameObject);
        
    }
}
