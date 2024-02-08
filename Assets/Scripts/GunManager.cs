using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunManager : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private bool rapidFire;
    private bool isRapidFiring;
    private HandManager handManager;
    public GameObject bulletShootPos;

    void Start()
    {
        handManager = Player.Instance.GetComponent<HandManager>();
    }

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
    }

    public void Shoot()
    {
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
}
