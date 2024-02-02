using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PistolManager : MonoBehaviour
{

    public GameObject bulletShootPos;
    public GameObject bullet;
    
    public void Shoot()
    {
        Vector3 spawnPos = bulletShootPos.gameObject.transform.position;
        var projectile = Instantiate(bullet, spawnPos, bullet.transform.rotation);
        projectile.transform.localRotation = bulletShootPos.transform.localRotation;
    }
}
