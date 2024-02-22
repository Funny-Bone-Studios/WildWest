using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rocket : MonoBehaviour
{

    [SerializeField] private GameObject explosion;
    
    private void OnTriggerEnter(Collider collision)
    {
        
        Instantiate(explosion, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
