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

public class GunPositionData
{
    public Vector3 position;
    public Quaternion rotation;
    public Transform parent;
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

    [field: SerializeField] public float BulletDestroyTime { get; set; }
    [field: SerializeField] protected GameObject[] BulletShootPos { get; set; }
    [SerializeField] private bool isPlayerGun;
    [SerializeField] protected AudioClip reloadingSound;
    [SerializeField] protected AudioClip gunPickUpSound;
    [SerializeField] protected AudioClip gunShootSound;

    private static CumulativeWeaponEffects _cumulativeWeaponEffects;
    public static Type _lastGunType;
    protected List<BaseWeaponModifier> WeaponModifiers = new List<BaseWeaponModifier>();

    protected bool Reloading;
    protected bool CanShoot;
    public bool scaleCollider;


    protected MeshRenderer MeshRenderer;

    public Vector3 initialPosition;
    public Quaternion initialRotation;
    public GameObject prefab;

    private BoxCollider bc;
    private Vector3 boxColliderSize;

    public Rigidbody rb;

    private void Start()
    {
        bc = GetComponent<BoxCollider>();
        boxColliderSize = bc.size;
        Player.Instance.GetComponent<HandManager>();

        if (gameObject.GetComponent<MeshRenderer>())
        {
            MeshRenderer = gameObject.GetComponent<MeshRenderer>();
        }
        else
        {
            MeshRenderer = gameObject.GetComponentInChildren<MeshRenderer>();
        }

        initialPosition = transform.position;
        initialRotation = transform.rotation;
        CurrentAmmo = MaxAmmo;
        CanShoot = true;
    }

    public void UnfreezeWeapon()
    {
        rb.isKinematic = false;
        bc.size = boxColliderSize;
    }

    public virtual void Shoot()
    {
        switch (CurrentAmmo)
        {
            case > 0 when !Reloading && CanShoot:
            {
                AudioManager.Instance.PlaySFX(gunShootSound, transform, 0f, 0.3f);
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
                AudioManager.Instance.PlaySFX(reloadingSound, transform);
                var materialArray = new Material[MeshRenderer.materials.Length];

                for (var i = 0; i < MeshRenderer.materials.Length; i++)
                {
                    materialArray[i] = gunMaterialReloading;
                }

                MeshRenderer.materials = materialArray;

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
        WeaponModifiers.Add(modifier);
        UpdateWeaponEffects();
        SetWeaponStats();
    }

    public void ChangeWeapon()
    {
        AudioManager.Instance.PlaySFX(gunPickUpSound, Player.Instance.transform, 0f, 6.5f);

        Player.Instance.CurrentGun = this;

        if (_lastGunType != Player.Instance.CurrentGun.GetType())
        {
            UpdateWeaponEffects();
            _lastGunType = Player.Instance.CurrentGun.GetType();
            return;
        }

        SetWeaponStats();
        CurrentAmmo = MaxAmmo;

        _lastGunType = Player.Instance.CurrentGun.GetType();
    }

    public void SetGunPosition(GunPositionData data)
    {
        transform.SetParent(data.parent);
        transform.SetPositionAndRotation(data.position, data.rotation);
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezeAll;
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
    
    public static void ResetWeaponEffects()
    {
        _cumulativeWeaponEffects = new CumulativeWeaponEffects();
    }
}