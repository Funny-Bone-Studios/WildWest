using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PistolManager : MonoBehaviour
{

    public GameObject bulletShootPos;
    public GameObject bullet;
    
    public void Shoot()
    {
        Vector3 spawnPos = bulletShootPos.transform.position;
        Quaternion spawnRot = bulletShootPos.gameObject.transform.rotation;
        var projectile = Instantiate(bullet, spawnPos, spawnRot);
        projectile.GetComponent<Rigidbody>().velocity = (bulletShootPos.transform.rotation * Vector3.down * 10f);
        projectile.GetComponent<Bullet>().GetGun(this);
    }
}
