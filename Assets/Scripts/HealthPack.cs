using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPack : MonoBehaviour
{
    public void Heal()
    {
        Player.Instance.Health = Player.Instance.MaxHealth;
        GameEvents.OnPlayerHealthChanged?.Invoke(Player.Instance.Health);
        Destroy(gameObject);
    }
}
