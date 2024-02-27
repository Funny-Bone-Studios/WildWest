using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct CumulativeWeaponEffects
{
    public int Damage;
    public int BulletsAmount;
    public float BulletSpeed;
    public float FireRate;
    public GameObject[] BulletShootPos;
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
    [field: SerializeField] public GameObject[] BulletShootPos { get; set; }
    
    [SerializeField] private bool isPlayerGun;
    
    protected List<BaseWeaponModifier> weaponModifiers = new List<BaseWeaponModifier>();

    private static CumulativeWeaponEffects _cumulativeWeaponEffects;
    private static BaseGunManager _currentGun;

    protected bool Reloading;
    protected bool CanShoot;
    
    private int initialBulletAmount;
    private HandManager handManager;
    protected MeshRenderer MeshRenderer;
    

    
    private  void Start()
    {
        if (_currentGun == null && isPlayerGun)
        {
            _currentGun = Player.Instance.CurrentGun;
            UpdateWeaponEffects();
            Debug.Log("Start " + _cumulativeWeaponEffects.Damage);
        }
        
        handManager = Player.Instance.GetComponent<HandManager>();
        MeshRenderer = gameObject.GetComponent<MeshRenderer>();
        initialBulletAmount = BulletsAmount;
        CanShoot = true;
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
                    //bulletRef.SetWeaponModifier(CurrentWeaponModifier);
                }

                break;
            }
            case <= 0 when !Reloading:
                Reloading = true;
                var material = gunMaterialReloading;
                MeshRenderer.material = material;
                GameEvents.OnReload?.Invoke();
                break;
        }

        if (CanShoot)
        {
            StartCoroutine(ControlFireRate());
        }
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
        UpdateWeaponEffects();
        weaponModifiers.Add(modifier);
    }

    public void ChangeWeapon()
    {
        if (Player.Instance.CurrentGun != null)
        {
            return;
        }
        
        Debug.Log(_cumulativeWeaponEffects.Damage);
        
        Damage = _cumulativeWeaponEffects.Damage;
        BulletsAmount = _cumulativeWeaponEffects.BulletsAmount;
        BulletSpeed = _cumulativeWeaponEffects.BulletSpeed;
        FireRate = _cumulativeWeaponEffects.FireRate;
        BulletShootPos = _cumulativeWeaponEffects.BulletShootPos;
        weaponModifiers = _cumulativeWeaponEffects.WeaponModifiers;
        
        Player.Instance.CurrentGun = this;
    }

    private void UpdateWeaponEffects()
    {
        _cumulativeWeaponEffects.Damage = Damage;
        _cumulativeWeaponEffects.BulletsAmount = BulletsAmount;
        _cumulativeWeaponEffects.BulletSpeed = BulletSpeed;
        _cumulativeWeaponEffects.FireRate = FireRate;
        _cumulativeWeaponEffects.BulletShootPos = BulletShootPos;
        _cumulativeWeaponEffects.WeaponModifiers = weaponModifiers;
    }
}