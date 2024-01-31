using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PistolManager : MonoBehaviour
{

    public GameObject bulletShootPos;
    private float bulletSpeed = 40f;
    public GameObject bullet;
    public LayerMask enemy;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        /*RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.up), out hit, 10, enemy))
        {
            var enemyInstance = hit.collider.gameObject.GetComponent<Enemy>();
            if (enemyInstance != null)
            {
                Debug.Log("Did Hit");
                enemyInstance.TakeDamage(enemyInstance.gameObject);
            }
        }

        Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.up) * hit.distance, Color.red);*/

    }

    public void Shoot()
    {
        Vector3 spawnPos = bulletShootPos.gameObject.transform.position;
        var projectile = Instantiate(bullet, spawnPos, bullet.transform.rotation);
        projectile.transform.rotation = bulletShootPos.transform.rotation;
        projectile.GetComponent<Rigidbody>().velocity = (gameObject.transform.right * bulletSpeed);
    }
}
