/*
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

<<<<<<<< HEAD:Assets/Scripts/GunManager.cs
public class GunManager : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private bool rapidFire;
    private bool isRapidFiring;
    private HandManager handManager;
    public GameObject bulletShootPos;
========
public class PistolManager : MonoBehaviour
{
    private HandManager handManager;
    public GameObject bulletShootPos;
    public GameObject bullet;
    public BaseBulletType CurrentBulletType;
>>>>>>>> WeaponModifiers:Assets/Scripts/Player/PistolManager.cs

    void Start()
    {
        handManager = Player.Instance.GetComponent<HandManager>();
    }

<<<<<<<< HEAD:Assets/Scripts/GunManager.cs
    void Update()
    {
        if (rapidFire && isRapidFiring)
        {
            RapidShoot();
        }    
    }

    public void RapidShoot()
    {
        isRapidFiring = true;
        Shoot();
========
    private void ControlHands()
    {
        foreach (Transform child in transform)
        {
            if (child.name == "[Right Controller] Dynamic Attach")
            {
                handManager.CloseRight();
            }
            else if (child.name == "[Left Controller] Dynamic Attach")
            {
                handManager.CloseLeft();
            }
        }
    }

    public void Grabbed()
    {
        ControlHands();
    }

    public void Dropped()
    {

        ControlHands();
>>>>>>>> WeaponModifiers:Assets/Scripts/Player/PistolManager.cs
    }

    public void Shoot()
    {
<<<<<<<< HEAD:Assets/Scripts/GunManager.cs
        Vector3 spawnPos = bulletShootPos.transform.position;
        Quaternion spawnRot = bulletShootPos.gameObject.transform.rotation;
        var projectile = Instantiate(bullet, spawnPos, spawnRot);
        projectile.GetComponent<Rigidbody>().velocity = (bulletShootPos.transform.rotation * Vector3.down * bulletSpeed);
        projectile.GetComponent<Bullet>().GetGun(this);
    }

    public void StopShooting()
    {
        isRapidFiring = false;
    }    
========
        var spawnPos = bulletShootPos.transform.position;
        var spawnRot = bulletShootPos.gameObject.transform.rotation;
        var projectile = Instantiate(bullet, spawnPos, spawnRot);
        var bulletRef = projectile.GetComponent<Bullet>();
        
        projectile.GetComponent<Rigidbody>().velocity = (bulletShootPos.transform.rotation * Vector3.down * 10f);
        bulletRef.SetGun(this);
        bulletRef.SetBulletType(CurrentBulletType);
    }
    
    public void SetBulletType(BaseBulletType bulletType)
    {
        CurrentBulletType = bulletType;
    }

>>>>>>>> WeaponModifiers:Assets/Scripts/Player/PistolManager.cs
}
*/
