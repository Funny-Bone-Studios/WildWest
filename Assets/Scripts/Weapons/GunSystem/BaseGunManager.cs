using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
public abstract class BaseGunManager : MonoBehaviour
{
    
    [field: Header("Gun Stats")]
    [field: SerializeField] public int Damage { get; set; }
    [field: SerializeField] public int MaxAmmo { get; set; }
    public int CurrentAmmo { get; set; }
    [field: SerializeField] public float BulletSpeed { get; set; }
    [field: SerializeField] public float FireRate { get; set; }

    [field: SerializeField] public float BulletDestroyTime { get; set; }
    
    [field: SerializeField] public float Range { get; set; }
    
    [field: Header("References")]
    [field: SerializeField] public GameObject Bullet { get; protected set; }
    // No longer used. The only reason why I didn't remove BulletShootPos is that the enemy ray gun and rocket launcher still use it.
    // Once those weapons are refactored, BulletShootPos can be removed.
    [field: SerializeField] public GameObject[] BulletShootPos { get; protected set; }
    [SerializeField] private bool isPlayerGun;
    [SerializeField] protected AudioClip reloadingSound;
    [SerializeField] protected AudioClip gunPickUpSound;
    [field: SerializeField] public AudioClip GunShootSound { get; protected set; }
    
    public bool Reloading { get; protected set; }
    
    public bool CanShoot { get; private set; }
    protected IShootBehavior shootBehavior;
    
    [HideInInspector] public Vector3 initialPosition;
    [HideInInspector] public Quaternion initialRotation;
    public GameObject prefab;

    [HideInInspector] public BoxCollider bc;
    [HideInInspector] public Vector3 boxColliderSize;
    [HideInInspector] public Vector3 boxColliderCenter;

    public Rigidbody rb;
    [HideInInspector] public BaseBullet bulletRef;
    private Quaternion originalRotation;
    
    protected virtual void Start()
    {
        bc = GetComponent<BoxCollider>();
        boxColliderSize = bc.size;
        boxColliderCenter = bc.center;
        Player.Instance.GetComponent<HandManager>();
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        CurrentAmmo = MaxAmmo;
        CanShoot = true;
    }
    
    public virtual void Shoot()
    {
        if (!CanShoot || Reloading) return;
        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost || Settings.Instance.isPaused) return;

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
        
        StartCoroutine(ControlFireRate());
        
        FireBullets();
    }

    protected virtual void FireBullets()
    {
        AudioManager.Instance.PlaySFX(GunShootSound, transform, 0f, 0.7f);
        shootBehavior.FireBullets(this);
    }

    protected virtual void StartReloading()
    {
        rb.constraints = RigidbodyConstraints.None;
        Reloading = true;
        GameEvents.OnReload?.Invoke();
    }

    protected IEnumerator ControlFireRate()
    {
        CanShoot = false;
        yield return new WaitForSeconds(FireRate);
        CanShoot = true;
    }
}