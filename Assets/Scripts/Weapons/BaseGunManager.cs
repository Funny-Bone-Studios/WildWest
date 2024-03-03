using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;

public struct CumulativeWeaponEffects
{
    public int Damage;
    public int BulletsAmount;
    public float BulletSpeed;
    public float FireRate;
    public List<BaseWeaponModifier> WeaponModifiers;
}

public abstract class BaseGunManager : MonoBehaviour
{
    [SerializeField] protected GameObject bullet;
    [SerializeField] protected Material gunMaterial;
    [SerializeField] protected Material gunMaterialReloading;

    [field: SerializeField] public int Damage { get; set; }

    //[field: SerializeField] public float reloadTime {get; set;}
    [field: SerializeField] public int BulletsAmount { get; set; }
    [field: SerializeField] public float BulletSpeed { get; set; }
    [field: SerializeField] public float FireRate { get; set; }
    [field: SerializeField] protected GameObject[] BulletShootPos { get; set; }
    [SerializeField] private bool isPlayerGun;
    
    //[field: SerializeField] protected CumulativeWeaponEffects cumulativeWeaponEffects;
    private static CumulativeWeaponEffects _cumulativeWeaponEffects;
    private static Type _lastGunType;
    protected List<BaseWeaponModifier> weaponModifiers = new List<BaseWeaponModifier>();

    protected bool Reloading;
    protected bool CanShoot;
    
    private int initialBulletAmount;
    private HandManager handManager;
    protected MeshRenderer meshRenderer;

    public Vector3 initialPosition;
    public Quaternion initialRotation;
    public GameObject prefab;

    public Rigidbody rb;
    private  void Start()
    {
        if (Player.Instance.CurrentGun == null && isPlayerGun)
        {
            //UpdateWeaponEffects();
        }
        
        handManager = Player.Instance.GetComponent<HandManager>();
        meshRenderer = gameObject.GetComponent<MeshRenderer>();
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        initialBulletAmount = BulletsAmount;
        CanShoot = true;
    }

    public void UnfreezeWeapon()
    {
        rb.isKinematic = false;
    }

    public virtual void Shoot()
    {
        switch (BulletsAmount)
        {
            case > 0 when !Reloading && CanShoot:
            {
                BulletsAmount--;

                foreach (var position in BulletShootPos)
                {
                    var spawnPos = position.transform.position;
                    var spawnRot = position.gameObject.transform.rotation;
                    var projectile = Instantiate(bullet, spawnPos, spawnRot);
                    var bulletRef = projectile.GetComponent<BaseBullet>();

                    bulletRef.SetGun(this);
                    bulletRef.weaponModifiers = weaponModifiers;
                }

                break;
            }
            case <= 0 when !Reloading:
                Reloading = true;
                var material = gunMaterialReloading;
                meshRenderer.material = material;
                GameEvents.OnReload?.Invoke();
                StartCoroutine(DestroyGun());
                break;
        }

        if (CanShoot)
        {
            StartCoroutine(ControlFireRate());
        }
    }

    private IEnumerator DestroyGun()
    {
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }

    private IEnumerator ControlFireRate()
    {
        CanShoot = false;
        yield return new WaitForSeconds(FireRate);
        CanShoot = true;
    }

    public void CallDeferred(IEnumerator caller)
    {
        StartCoroutine(caller);
    }

    public void CallDeferred(Action caller)
    {
        caller.Invoke();
    }
    
    public void AddModifier(BaseWeaponModifier modifier)
    {
        modifier.OnSelect(this);
        weaponModifiers.Add(modifier);
        UpdateWeaponEffects();
        SetWeaponStats();
    }

    public void ChangeWeapon()
    {
        Player.Instance.CurrentGun = this;

        if (_lastGunType != Player.Instance.CurrentGun.GetType())
        {
           UpdateWeaponEffects();
           _lastGunType = Player.Instance.CurrentGun.GetType();
           return;
        }
        
        SetWeaponStats();

        _lastGunType = Player.Instance.CurrentGun.GetType();
    }

    private void SetWeaponStats()
    {

        Damage = _cumulativeWeaponEffects.Damage;
        BulletsAmount = _cumulativeWeaponEffects.BulletsAmount;
        BulletSpeed = _cumulativeWeaponEffects.BulletSpeed;
        FireRate = _cumulativeWeaponEffects.FireRate;
        weaponModifiers = _cumulativeWeaponEffects.WeaponModifiers;
    }

    private void UpdateWeaponEffects()
    {
        _cumulativeWeaponEffects.Damage = Damage;
        _cumulativeWeaponEffects.BulletsAmount = BulletsAmount;
        _cumulativeWeaponEffects.BulletSpeed = BulletSpeed;
        _cumulativeWeaponEffects.FireRate = FireRate;
        _cumulativeWeaponEffects.WeaponModifiers = weaponModifiers;
    }
}