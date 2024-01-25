using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private int amount;

    private void OnCollisionEnter(Collision other)
    {
        Debug.Log("coll detected");
        if (!other.gameObject.CompareTag("Player")) return;
        
        var player = other.gameObject.GetComponent<Player>();
        player.Health += amount;
        Debug.Log(player.Health);
    }
}
