using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PunchHandler : MonoBehaviour
{
    private void OnTriggerEnter(Collider col)
    {
      
        IDamageable damageable = col.gameObject.GetComponent<IDamageable>();
        if (damageable is Enemy)
        {
            
            if (!HandManager.Instance.canPunchLHand || !HandManager.Instance.canPunchRHand) return;
            
            Debug.Log("Punching!");
            damageable.ReceiveDamage(1, col);
        }
    }
}
