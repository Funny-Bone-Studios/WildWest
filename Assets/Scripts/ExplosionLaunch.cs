using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionLaunch : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.root.GetComponent<Rigidbody>().AddExplosionForce(50, transform.position, 5, 0.3f, ForceMode.Impulse);
            StartCoroutine(Explode());
        }
        else if (collision.gameObject.CompareTag("Body"))
        {
            collision.transform.root.GetComponent<Rigidbody>().AddExplosionForce(50, transform.position, 5, 0.3f, ForceMode.Impulse);
            collision.transform.root.GetComponent<Enemy>().TakeDamage(collision.gameObject);
            StartCoroutine(Explode());
        }
    }

    IEnumerator Explode()
    {
        yield return new WaitForSeconds(0.6f);
        Destroy(gameObject);
    }
}
