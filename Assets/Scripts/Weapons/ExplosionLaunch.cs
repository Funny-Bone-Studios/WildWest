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
        RaycastHit[] hits = Physics.SphereCastAll(transform.position, 5, Vector3.up, 0);
        foreach (var hit in hits)
        {
            if (!hit.collider.gameObject.CompareTag("Body")) continue;
            
            var damageable = hit.collider.gameObject.GetComponent<IDamageable>();
            var damageableRb = hit.collider.gameObject.GetComponent<Rigidbody>();
                
            damageable.ReceiveDamage(damageable.MaxHealth, hit.collider);
            damageableRb.AddExplosionForce(10, transform.position, 5, 0.3f, ForceMode.Impulse);
        }
    }

    private IEnumerator Explode()
    {
        yield return new WaitForSeconds(0.6f);
        Destroy(gameObject);
    }
}
