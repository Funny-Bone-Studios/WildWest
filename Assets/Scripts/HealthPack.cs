using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPack : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    
    public void Heal()
    {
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
