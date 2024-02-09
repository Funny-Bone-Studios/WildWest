using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunManager : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private bool rapidFire;
    private bool isRapidFiring;
    private bool shotsSpread;
    private HandManager handManager;
    public GameObject bulletShootPos;
    public GameObject[] bulletShootPosArray;

    private void Start()
    {
        handManager = Player.Instance.GetComponent<HandManager>();
    }

    private void Update()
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

    public void ShotgunShoot()
    {
        for (var i = 0; i < 9; i++)
        {
            var spawnPos = bulletShootPosArray[i].transform.position;
            var spawnRot = bulletShootPosArray[i].gameObject.transform.rotation;
            var projectile = Instantiate(bullet, spawnPos, spawnRot);
            var projectileRb = projectile.GetComponent<Rigidbody>();
            projectileRb.velocity = (bulletShootPosArray[i].transform.rotation * Vector3.down * bulletSpeed);
            projectileRb.AddForce(bulletShootPosArray[i].transform.forward * 2, ForceMode.Impulse);
            projectile.GetComponent<Bullet>().GetGun(this);
        }
    }
    
    public void Shoot()
    {

        var spawnPos = bulletShootPos.transform.position;
        var spawnRot = bulletShootPos.gameObject.transform.rotation;
        var projectile = Instantiate(bullet, spawnPos, spawnRot);
        projectile.GetComponent<Rigidbody>().velocity = (bulletShootPos.transform.rotation * Vector3.down * bulletSpeed);
        projectile.GetComponent<Bullet>().GetGun(this);
    }

    public void StopShooting()
    {
        isRapidFiring = false;
    }    
}
