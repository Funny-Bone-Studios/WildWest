
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunManager : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private Material gunMaterial;
    [SerializeField] private Material gunMaterialReloading;
    
    [field: SerializeField] public int damage {get; set;}
    [field: SerializeField] public float reloadTime {get; set;}
    [field: SerializeField] public int bulletsAmount {get; set;}
    [field: SerializeField] public float bulletSpeed {get; set;}
    [field: SerializeField] public float fireRate {get; set;}
    
    [field: SerializeField] public float spreadRate {get; set;}
    
    
    public Backpack backpack;
    
    private MeshRenderer meshRenderer;
    private int initialBulletAmount;
    private bool isRapidFiring;
    private bool shotsSpread;
    private bool reloading;
    private bool canShoot;
    private HandManager handManager;
    
    public BaseBulletType CurrentBulletType;
    public GameObject bulletShootPos;
    public GameObject[] bulletShootPosArray;

    private void Start()
    {
        handManager = Player.Instance.GetComponent<HandManager>();
        meshRenderer = gameObject.GetComponent<MeshRenderer>();
        initialBulletAmount = bulletsAmount;
        canShoot = true;
    }

    private void Update()
    {
        if (isRapidFiring)
        {
            RapidShoot();
        }    
    }

    public void RapidShoot()
    {
        if (reloading) return;
        isRapidFiring = true;
        Shoot();
    }

    public void ShotgunShoot()
    {
        
        switch (bulletsAmount)
        {
            case > 0 when !reloading && canShoot:
            {
                bulletsAmount--;
                for (var i = 0; i < 9; i++)
                {
                    var randomRotation = Quaternion.Euler(Random.Range(spreadRate, -spreadRate), Random.Range(spreadRate, -spreadRate), 0);
                    var spawnPos = bulletShootPosArray[i].transform.position;
                    var spawnRot = bulletShootPosArray[i].gameObject.transform.rotation * randomRotation;
                    var projectile = Instantiate(bullet, spawnPos, spawnRot);
                    var bulletRef = projectile.GetComponent<BaseBullet>();
                
                    bulletRef.SetGun(this);
                    bulletRef.SetBulletType(CurrentBulletType);
                }
                break;
            }
            case <= 0 when !reloading:
                reloading = true;
                var material = gunMaterialReloading;
                meshRenderer.material = material;
                if (backpack != null)
                {
                    backpack.canGrab = true;
                }
                else
                {
                    StartCoroutine(Reload());
                }
                break;
        }

        if (canShoot)
        {
            StartCoroutine(ControlFireRate());
        }
    }
    
    public void Shoot()
    {
        switch (bulletsAmount)
        {
            case > 0 when !reloading && canShoot:
            {
                bulletsAmount--;
                var spawnPos = bulletShootPos.transform.position;
                var spawnRot = bulletShootPos.gameObject.transform.rotation;
                var projectile = Instantiate(bullet, spawnPos, spawnRot);
                var bulletRef = projectile.GetComponent<BaseBullet>();
                
                bulletRef.SetGun(this);
                bulletRef.SetBulletType(CurrentBulletType);
                
                break;
            }
            case <= 0 when !reloading:
                reloading = true;
                var material = gunMaterialReloading;
                meshRenderer.material = material;
                if (backpack != null)
                {
                    backpack.canGrab = true;
                }
                else
                {
                    StartCoroutine(Reload());
                }
                break;
        }

        if (canShoot)
        {
            StartCoroutine(ControlFireRate());
        }
    }

    public void StopShooting()
    {
        isRapidFiring = false;
    }
    
    public void SetBulletType(BaseBulletType bulletType)
    {
        CurrentBulletType = bulletType;
    }

    private IEnumerator ControlFireRate()
    {
        canShoot = false;
        yield return new WaitForSeconds(fireRate);
        canShoot = true;
    }

    private IEnumerator Reload()
    {
        var material = gunMaterialReloading;
        meshRenderer.material = material;
        yield return new WaitForSeconds(reloadTime);
        material = gunMaterial;
        meshRenderer.material = material;
        bulletsAmount = initialBulletAmount;
        reloading = false;
    }
}
