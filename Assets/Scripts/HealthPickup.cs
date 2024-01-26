using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private int amount;

   

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        
        var player = other.gameObject.GetComponent<Player>();
        player.Health += amount;
        Destroy(gameObject);
        Debug.Log(player.Health);
    }
}
