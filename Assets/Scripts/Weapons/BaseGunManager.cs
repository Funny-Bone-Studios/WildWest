using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public struct CumulativeWeaponEffects
{
    public int Damage;
    public int MaxAmmo;
    public float BulletSpeed;
    public float FireRate;
    public float Range;
    public List<BaseModifierSO> WeaponModifiers;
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
    [field: SerializeField] public int CurrentAmmo { get; set; }
    [field: SerializeField] public float BulletSpeed { get; set; }
    [field: SerializeField] public float FireRate { get; set; }

    [field: SerializeField] public float BulletDestroyTime { get; set; }
    
    [field: SerializeField] public float Range { get; set; }
    
    [field: SerializeField] protected GameObject[] BulletShootPos { get; set; }
    [SerializeField] private bool isPlayerGun;
    [SerializeField] protected AudioClip reloadingSound;
    [SerializeField] protected AudioClip gunPickUpSound;
    [SerializeField] protected AudioClip gunShootSound;
    [SerializeField] protected float recoilForce = 1f;

    public static CumulativeWeaponEffects _cumulativeWeaponEffects;
    public static Type _lastGunType;
    protected List<BaseModifierSO> WeaponModifiers = new List<BaseModifierSO>();

    protected bool Reloading;
    protected bool CanShoot;
    
    public Vector3 initialPosition;
    public Quaternion initialRotation;
    public GameObject prefab;
    public bool isOnBackpack;

    public BoxCollider bc;
    public Vector3 boxColliderSize;
    public Vector3 boxColliderCenter;

    public Rigidbody rb;
    private MeshRenderer meshRenderer;
    private bool firstGrab = true;
    private Quaternion originalRotation;
    private XRBaseInteractor currentInteractor;
    private XRGrabInteractable grabInteractable;
    private Coroutine hapticCoroutine;
    
    // VR Controller Haptics
    [Header("Haptics Settings")]
    [Range(0, 1)]
    public float intensity;
    public float duration;

    private void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnSelectEntered);
        grabInteractable.hoverEntered.AddListener(OnHoverEnter);
        grabInteractable.hoverExited.AddListener(OnHoverExit);
        
        bc = GetComponent<BoxCollider>();
        boxColliderSize = bc.size;
        boxColliderCenter = bc.center;
        Player.Instance.GetComponent<HandManager>();

        if (gameObject.GetComponent<MeshRenderer>())
        {
            meshRenderer = gameObject.GetComponent<MeshRenderer>();
        }
        else
        {
            meshRenderer = gameObject.GetComponentInChildren<MeshRenderer>();
        }

        initialPosition = transform.position;
        initialRotation = transform.rotation;
        CurrentAmmo = MaxAmmo;
        CanShoot = true;
    }
    
    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        currentInteractor = args.interactorObject.transform.GetComponent<XRBaseInteractor>();
        
        if (isOnBackpack)
        {
            isOnBackpack = false;
        }
    }
    
    public virtual void Shoot()
    {
        if (!CanShoot || Reloading) return;

        if (CurrentAmmo <= 1)
        {
            FireBullets();
            StartReloading();
            return;
        }
        
        if (GameManager.Instance.currentState == GameManager.BoxState.OutOfBox)
        {
            CurrentAmmo--;
        }
        
        TriggerHaptic();
        ApplyRecoil();
        FireBullets();
            
        StartCoroutine(ControlFireRate());
    }

    protected virtual void FireBullets()
    {
        AudioManager.Instance.PlaySFX(gunShootSound, 1f, transform, 0f, 0.7f);

        foreach (var position in BulletShootPos)
        {
            var spawnPos = position.transform.position;
            var spawnRot = position.gameObject.transform.rotation;
            var projectile = Instantiate(bullet, spawnPos, spawnRot);
            var bulletRef = projectile.GetComponent<BaseBullet>();

            bulletRef.SetGun(this);
            bulletRef.weaponModifiers = WeaponModifiers;
        }
    }
    
    private void ApplyRecoil()
    {
        var gunModel = transform.GetChild(0);
        
        originalRotation = gunModel.localRotation;
        
        gunModel.Rotate(0, -recoilForce, 0);
        
        StartCoroutine(ResetRecoil(gunModel));
    }

    private IEnumerator ResetRecoil(Transform gunModel)
    {
        float timeElapsed = 0;
        float duration = 0.5f;

        while (timeElapsed < duration)
        {
            gunModel.localRotation = Quaternion.Lerp(gunModel.localRotation, originalRotation, timeElapsed / duration);

            timeElapsed += Time.deltaTime;

            yield return null;
        }
        
        gunModel.localRotation = originalRotation;
    }

    private void StartReloading()
    {
        rb.constraints = RigidbodyConstraints.None;
        Reloading = true;
        GameEvents.OnReload?.Invoke();
        PlaySoundAndChangeMaterial(reloadingSound, gunMaterialReloading);
        StartCoroutine(DestroyGun());
    }

    protected void PlaySoundAndChangeMaterial(AudioClip sound, Material material)
    {
        AudioManager.Instance.PlaySFX(sound, transform);
        var materialArray = new Material[meshRenderer.materials.Length];
        for (var i = 0; i < meshRenderer.materials.Length; i++)
        {
            materialArray[i] = material;
        }
        meshRenderer.materials = materialArray;
    }
    
    private void TriggerHaptic()
    {
        if (currentInteractor == null) return;
        var controller = currentInteractor.GetComponent<XRBaseController>();
        if (controller != null)
        {
            controller.SendHapticImpulse(intensity, duration);
        }
    }
    
    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        if (!isOnBackpack) return;
        currentInteractor = args.interactorObject.transform.GetComponent<XRBaseInteractor>();
        hapticCoroutine = StartCoroutine(HapticLoop(args));
    }
    
    private void OnHoverExit(HoverExitEventArgs args)
    {
        currentInteractor = null;
        if (hapticCoroutine == null) return;
        StopCoroutine(hapticCoroutine);
        hapticCoroutine = null;
    }
    
    private IEnumerator HapticLoop(HoverEnterEventArgs args)
    {
        while (true)
        {
            currentInteractor = args.interactorObject.transform.GetComponent<XRBaseInteractor>();
            var controller = currentInteractor.GetComponent<XRBaseController>();
            controller.SendHapticImpulse(0.6f, 0.4f);
            yield return new WaitForSeconds(0.7f);
        }
    }

    protected IEnumerator DestroyGun()
    {
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }

    protected IEnumerator ControlFireRate()
    {
        CanShoot = false;
        yield return new WaitForSeconds(FireRate);
        CanShoot = true;
    }

    

    public void AddModifier(BaseModifierSO newModifier)
    {
        if (newModifier.isAbility)
        {
            // Check if a modifier of the same type already exists
            var existingModifier = WeaponModifiers.FirstOrDefault(m => m.GetType() == newModifier.GetType());

            if (existingModifier != null)
            {
                // Compare the values and only replace the existing modifier if the new one has a higher value
                float existingValue = Convert.ToSingle(existingModifier.CurrentValue);
                float newValue = Convert.ToSingle(newModifier.CurrentValue);

                if (newValue > existingValue)
                {
                    // Remove the existing modifier
                    WeaponModifiers.Remove(existingModifier);
                }
                else
                {
                    // If the new modifier is not greater, return without adding it
                    return;
                }
            }
        }

        // If the modifier does not exist or is not an ability, add it
        newModifier.OnSelect(this);
        WeaponModifiers.Add(newModifier);

        UpdateWeaponEffects();
        SetWeaponStats();
    }

    public virtual void ChangeWeapon()
    {
        AudioManager.Instance.PlaySFX(gunPickUpSound, Player.Instance.transform, 0.6f, 6.5f);

        if (GameManager.Instance.currentState == GameManager.BoxState.InBox)
        {
            Player.Instance.CurrentGun = this;
        }

        if (_lastGunType != Player.Instance.CurrentGun.GetType())
        {
            UpdateWeaponEffects();
            _lastGunType = Player.Instance.CurrentGun.GetType();
            return;
        }

        SetWeaponStats();

        if (firstGrab)
        {
            CurrentAmmo = MaxAmmo;
            firstGrab = false;
        }
        

        _lastGunType = Player.Instance.CurrentGun.GetType();
    }

    public void SetGunPosition(GunPositionData data)
    {
        transform.SetParent(data.parent);
        transform.SetPositionAndRotation(data.position, data.rotation);
    }

private void SetWeaponStats()
    {

        Damage = _cumulativeWeaponEffects.Damage;
        MaxAmmo = _cumulativeWeaponEffects.MaxAmmo;
        BulletSpeed = _cumulativeWeaponEffects.BulletSpeed;
        FireRate = _cumulativeWeaponEffects.FireRate;
        Range = _cumulativeWeaponEffects.Range;
        WeaponModifiers = _cumulativeWeaponEffects.WeaponModifiers;
    }

    private void UpdateWeaponEffects()
    {
        _cumulativeWeaponEffects.Damage = Damage;
        _cumulativeWeaponEffects.MaxAmmo = MaxAmmo;
        _cumulativeWeaponEffects.BulletSpeed = BulletSpeed;
        _cumulativeWeaponEffects.FireRate = FireRate;
        _cumulativeWeaponEffects.Range = Range;
        _cumulativeWeaponEffects.WeaponModifiers = WeaponModifiers;
    }
    
    public static void ResetWeaponEffects()
    {
        _cumulativeWeaponEffects = new CumulativeWeaponEffects();
    }
}