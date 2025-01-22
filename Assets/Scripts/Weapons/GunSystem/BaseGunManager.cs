using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
public abstract class BaseGunManager : MonoBehaviour
{
    [SerializeField] protected GameObject bullet;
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
    
    protected bool Reloading;
    protected bool CanShoot;
    
    public Vector3 initialPosition;
    public Quaternion initialRotation;
    public GameObject prefab;

    public BoxCollider bc;
    public Vector3 boxColliderSize;
    public Vector3 boxColliderCenter;

    public Rigidbody rb;
    protected BaseBullet bulletRef;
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
        
        FireBullets();
            
        StartCoroutine(ControlFireRate());
    }

    protected virtual void FireBullets()
    {
        AudioManager.Instance.PlaySFX(gunShootSound, transform, 0f, 0.7f);

        foreach (var position in BulletShootPos)
        {
            var spawnPos = position.transform.position;
            var spawnRot = position.gameObject.transform.rotation;
            var projectile = Instantiate(bullet, spawnPos, spawnRot);
            bulletRef = projectile.GetComponent<BaseBullet>();

            bulletRef.SetGun(this);
        }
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