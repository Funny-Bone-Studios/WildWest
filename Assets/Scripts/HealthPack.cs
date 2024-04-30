using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPack : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GameObject smokePrefab;
    
    public void Heal()
    {
        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost || Settings.Instance.isPaused) return;
        
        Instantiate(smokePrefab, transform.position, Quaternion.identity);
        Player.Instance.Health = Player.Instance.MaxHealth;
        GameEvents.OnPlayerHealthChanged?.Invoke(Player.Instance.Health);
        Destroy(gameObject);
    }
    
    public void Dropped()
    {
        if (!rb.isKinematic) return;
        rb.isKinematic = false;
    }
    
}
