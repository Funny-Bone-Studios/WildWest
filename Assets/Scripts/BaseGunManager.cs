using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseGunManager : MonoBehaviour
{
    [SerializeField] protected GameObject bullet;
    [SerializeField] protected Material gunMaterial;
    [SerializeField] protected Material gunMaterialReloading;

    [field: SerializeField] public int damage { get; set; }

    //[field: SerializeField] public float reloadTime {get; set;}
    [field: SerializeField] public int bulletsAmount { get; set; }
    [field: SerializeField] public float bulletSpeed { get; set; }
    [field: SerializeField] public float fireRate { get; set; }
    [field: SerializeField] public BaseWeaponModifier currentWeaponModifier { get; set; }
    [field: SerializeField] public GameObject[] bulletShootPos { get; set; }

    protected bool reloading;
    protected bool canShoot;
    
    private int initialBulletAmount;
    private HandManager handManager;
    protected MeshRenderer meshRenderer;

    private Rigidbody rb;
    
    private void Start()
    {
        handManager = Player.Instance.GetComponent<HandManager>();
        meshRenderer = gameObject.GetComponent<MeshRenderer>();
        rb = GetComponent<Rigidbody>();
        initialBulletAmount = bulletsAmount;
        canShoot = true;
        StartCoroutine(UnfreezeWeapon());
    }
    
    private IEnumerator UnfreezeWeapon()
    {
        yield return new WaitForSeconds(2);
        
        if (rb is not null)
        {
            rb.isKinematic = false;
        }

    }

    public void ForceUnfreezeWeapon()
    {
        rb.isKinematic = false;
    }
    

    public virtual void Shoot()
    {
        switch (bulletsAmount)
        {
            case > 0 when !reloading && canShoot:
            {
                bulletsAmount--;

                foreach (var position in bulletShootPos)
                {
                    var spawnPos = position.transform.position;
                    var spawnRot = position.gameObject.transform.rotation;
                    var projectile = Instantiate(bullet, spawnPos, spawnRot);
                    var bulletRef = projectile.GetComponent<BaseBullet>();

                    bulletRef.SetGun(this);
                    bulletRef.SetBulletType(currentWeaponModifier);
                }

                break;
            }
            case <= 0 when !reloading:
                reloading = true;
                var material = gunMaterialReloading;
                meshRenderer.material = material;
                GameEvents.OnReload?.Invoke();
                break;
        }

        if (canShoot)
        {
            StartCoroutine(ControlFireRate());
        }
    }

    private IEnumerator ControlFireRate()
    {
        canShoot = false;
        yield return new WaitForSeconds(fireRate);
        canShoot = true;
    }

    public void CallDeferred(IEnumerator caller)
    {
        StartCoroutine(caller);
    }

    public void CallDeferred(Action caller)
    {
        caller.Invoke();
    }
}