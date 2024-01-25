using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PistolManager : MonoBehaviour
{

    public GameObject bulletShootPos;
    public float bulletSpeed = 20f;
    public GameObject bullet;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Shoot()
    {
        Vector3 spawnPos = bulletShootPos.gameObject.transform.position;
        var projectile = Instantiate(bullet, spawnPos, bullet.transform.rotation);
        projectile.transform.rotation = bulletShootPos.transform.rotation;
        projectile.GetComponent<Rigidbody>().velocity = (gameObject.transform.up * bulletSpeed);
    }
}
