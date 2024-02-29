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
    [field: SerializeField] protected GameObject[] BulletShootPos { get; set; }
    
    //[field: SerializeField] protected CumulativeWeaponEffects cumulativeWeaponEffects;
    private static CumulativeWeaponEffects _cumulativeWeaponEffects;
    
    [SerializeField] private bool isPlayerGun;
    
    protected List<BaseWeaponModifier> weaponModifiers = new List<BaseWeaponModifier>();

    protected bool Reloading;
    protected bool CanShoot;
    
    private int initialBulletAmount;
    private HandManager handManager;
    protected MeshRenderer meshRenderer;

    public Vector3 initialPosition;
    public Quaternion initialRotation;
    public GameObject prefab;

    [SerializeField] protected Rigidbody rb;


    private void Awake()
    {
        prefab = (GameObject)Resources.Load(prefab.name, typeof(GameObject));
    }

    private  void Start()
    {
        if (Player.Instance.CurrentGun == null && isPlayerGun)
        {
            UpdateWeaponEffects();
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
        weaponModifiers.Add(modifier);
        UpdateWeaponEffects();
    }

    public void ChangeWeapon()
    {
        /*if (Player.Instance.CurrentGun != null)
        {
            return;
        }*/
        
        Damage = _cumulativeWeaponEffects.Damage;
        BulletsAmount = _cumulativeWeaponEffects.BulletsAmount;
        BulletSpeed = _cumulativeWeaponEffects.BulletSpeed;
        FireRate = _cumulativeWeaponEffects.FireRate;
        BulletShootPos = _cumulativeWeaponEffects.BulletShootPos;
        weaponModifiers = _cumulativeWeaponEffects.WeaponModifiers;
        
        Player.Instance.CurrentGun = this;
        
        /*Damage = cumulativeWeaponEffects.Damage;
        BulletsAmount = cumulativeWeaponEffects.BulletsAmount;
        BulletSpeed = cumulativeWeaponEffects.BulletSpeed;
        FireRate = cumulativeWeaponEffects.FireRate;
        weaponModifiers = cumulativeWeaponEffects.WeaponModifiers;*/
        
        
    }

    private void UpdateWeaponEffects()
    {
        _cumulativeWeaponEffects.Damage = Damage;
        _cumulativeWeaponEffects.BulletsAmount = BulletsAmount;
        _cumulativeWeaponEffects.BulletSpeed = BulletSpeed;
        _cumulativeWeaponEffects.FireRate = FireRate;
        _cumulativeWeaponEffects.BulletShootPos = BulletShootPos;
        _cumulativeWeaponEffects.WeaponModifiers = weaponModifiers;
        
        /*cumulativeWeaponEffects.Damage = Damage;
        cumulativeWeaponEffects.BulletsAmount = BulletsAmount;
        cumulativeWeaponEffects.BulletSpeed = BulletSpeed;
        cumulativeWeaponEffects.FireRate = FireRate;
        cumulativeWeaponEffects.WeaponModifiers = weaponModifiers;*/
    }
}