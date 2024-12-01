using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionLaunch : MonoBehaviour
{
    
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private LayerMask targetFilter;
    
    void Start()
    {
        StartCoroutine(CleanUpExplosion());
        AudioManager.Instance.PlaySFX(explosionSound, Player.Instance.transform, 0f, 10f);
    }

    private readonly RaycastHit[] hits = new RaycastHit[10]; // Pre-allocate array for hits

    private void OnTriggerEnter(Collider collision)
    {
        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost || Settings.Instance.isPaused) return;

        int hitCount = Physics.SphereCastNonAlloc(transform.position, 5, Vector3.up, hits, 0, targetFilter);
        for (int i = 0; i < hitCount; i++)
        {
            var hit = hits[i];
            if (!hit.collider.gameObject.CompareTag("Body")) continue;

            var enemy = hit.collider.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.navAgent.enabled = false;
            }

            var damageable = hit.collider.gameObject.GetComponent<IDamageable>();
            damageable?.ReceiveDamage(damageable.MaxHealth, hit.collider);
        }

        var rb = collision.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddExplosionForce(10f, transform.position, 5, 0.3f, ForceMode.Impulse);
        }
    }

    private IEnumerator CleanUpExplosion()
    {
        yield return new WaitForSeconds(0.6f);
        Destroy(gameObject);
    }
}
