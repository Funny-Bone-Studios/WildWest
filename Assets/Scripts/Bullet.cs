using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Body"))
        {
            var enemyScript = collision.gameObject.GetComponent<Enemy>();
            if (enemyScript != null)
            {

                var enemyInstance = collision.gameObject.GetComponent<Enemy>();
                enemyInstance.TakeDamage(enemyInstance.gameObject);
                enemyInstance.GetComponent<Rigidbody>().AddExplosionForce(10, transform.position, 5, 0.3f, ForceMode.Impulse);
            }
        }
        if (!collision.gameObject.CompareTag("Weapon"))
        {
            Destroy(gameObject);
        }
    }
}
