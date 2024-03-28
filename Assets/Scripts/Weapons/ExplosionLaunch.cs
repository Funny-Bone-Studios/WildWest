using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionLaunch : MonoBehaviour
{
    
    [SerializeField] AudioClip explosionSound;
    
    void Start()
    {
        StartCoroutine(Explode());
        AudioManager.Instance.PlaySFX(explosionSound, Player.Instance.transform, 0f, 10f);
    }


    private void OnTriggerEnter(Collider collision)
    {

        /*if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.root.GetComponent<Rigidbody>().AddExplosionForce(50, transform.position, 5, 0.3f, ForceMode.Impulse);
        }*/
        
        if (collision.gameObject.CompareTag("Body"))
        {
            var root = collision.transform.root;
            root.GetComponent<IDamageable>().ReceiveDamage(3, collision.GetComponent<Collider>(), gameObject);
            root.GetComponent<Rigidbody>().AddExplosionForce(10, transform.position, 5, 0.3f, ForceMode.Impulse);
        }
        else if (!collision.gameObject.CompareTag("Player"))
        {
            collision.transform.root.GetComponent<Rigidbody>().AddExplosionForce(10, transform.position, 5, 0.3f, ForceMode.Impulse);
        }
        else
        {
            collision.transform.root.GetComponent<Rigidbody>().AddExplosionForce(10, transform.position, 5, 0.3f, ForceMode.Impulse);
        }
        
        //collision.transform.root.GetComponent<Rigidbody>().AddExplosionForce(10, transform.position, 5, 0.3f, ForceMode.Impulse);
        
    }

    IEnumerator Explode()
    {
        yield return new WaitForSeconds(0.6f);
        Destroy(gameObject);
    }
}
