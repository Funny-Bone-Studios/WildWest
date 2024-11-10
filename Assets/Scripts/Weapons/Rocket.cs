using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rocket : MonoBehaviour
{

    [SerializeField] private GameObject explosion;
    private BaseGunManager GunManager;
    
    public void SetGun(BaseGunManager gun)
    {
        GunManager = gun;
    }

    private void Start()
    {
        StartCoroutine(RocketCleanup());
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * (GunManager.BulletSpeed * Time.deltaTime));
    }
    private void OnTriggerEnter(Collider collision)
    {
        Instantiate(explosion, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision other)
    {
        Instantiate(explosion, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private IEnumerator RocketCleanup()
    {
        const float waitTime = 5f;
        yield return new WaitForSeconds(waitTime);
        Destroy(gameObject);
    }
}
