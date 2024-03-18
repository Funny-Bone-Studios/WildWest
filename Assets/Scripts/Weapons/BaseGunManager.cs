using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct CumulativeWeaponEffects
{
    public int Damage;
    public int MaxAmmo;
    public float BulletSpeed;
    public float FireRate;
    public List<BaseWeaponModifier> WeaponModifiers;
}

public abstract class BaseGunManager : MonoBehaviour
{
    [SerializeField] protected GameObject bullet;
    [SerializeField] protected Material gunMaterialReloading;

    [field: SerializeField] public int Damage { get; set; }
    [field: SerializeField] public int MaxAmmo { get; set; }
    [field: SerializeField] public int CurrentAmmo { get; protected set; }
    [field: SerializeField] public float BulletSpeed { get; set; }
    [field: SerializeField] public float FireRate { get; set; }
    [field: SerializeField] protected GameObject[] BulletShootPos { get; set; }
    [SerializeField] private bool isPlayerGun;
    
    private static CumulativeWeaponEffects _cumulativeWeaponEffects;
    private static Type _lastGunType;
    protected List<BaseWeaponModifier> WeaponModifiers = new List<BaseWeaponModifier>();

    protected bool Reloading;
    protected bool CanShoot;


    protected MeshRenderer MeshRenderer;

    public Vector3 initialPosition;
    public Quaternion initialRotation;
    public GameObject prefab;

    public Rigidbody rb;
    private void Start()
    {
        
        Player.Instance.GetComponent<HandManager>();
        MeshRenderer = gameObject.GetComponent<MeshRenderer>();
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        CurrentAmmo = _cumulativeWeaponEffects.MaxAmmo != 0 ? _cumulativeWeaponEffects.MaxAmmo : MaxAmmo;
        CanShoot = true;
    }

    public void UnfreezeWeapon()
    {
        rb.isKinematic = false;
    }

    public virtual void Shoot()
    {
        switch (CurrentAmmo)
        {
            case > 0 when !Reloading && CanShoot:
            {
                CurrentAmmo--;

                foreach (var position in BulletShootPos)
                {
                    var spawnPos = position.transform.position;
                    var spawnRot = position.gameObject.transform.rotation;
                    var projectile = Instantiate(bullet, spawnPos, spawnRot);
                    var bulletRef = projectile.GetComponent<BaseBullet>();

                    bulletRef.SetGun(this);
                    bulletRef.weaponModifiers = WeaponModifiers;
                }

                break;
            }
            case <= 0 when !Reloading:
                Reloading = true;
                var material = gunMaterialReloading;
                MeshRenderer.material = material;
                GameEvents.OnReload?.Invoke();
                StartCoroutine(DestroyGun());
                break;
        }

        if (CanShoot)
        {
            StartCoroutine(ControlFireRate());
        }
    }

    [Obsolete("Obsolete")]
    private IEnumerator DestroyGun()
    {
        yield return new WaitForSeconds(2);
        gameObject.GetComponent<XRGrabVelocityTracked>().enabled = false;
        //gameObject.GetComponent<XRGrabVelocityTracked>().onSelectExit?.Invoke(null);
        //gameObject.GetComponent<XRGrabVelocityTracked>().
        yield return new WaitForSeconds(5f);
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
        WeaponModifiers.Add(modifier);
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
        MaxAmmo = _cumulativeWeaponEffects.MaxAmmo;
        BulletSpeed = _cumulativeWeaponEffects.BulletSpeed;
        FireRate = _cumulativeWeaponEffects.FireRate;
        WeaponModifiers = _cumulativeWeaponEffects.WeaponModifiers;
    }

    private void UpdateWeaponEffects()
    {
        _cumulativeWeaponEffects.Damage = Damage;
        _cumulativeWeaponEffects.MaxAmmo = MaxAmmo;
        _cumulativeWeaponEffects.BulletSpeed = BulletSpeed;
        _cumulativeWeaponEffects.FireRate = FireRate;
        _cumulativeWeaponEffects.WeaponModifiers = WeaponModifiers;
    }
}