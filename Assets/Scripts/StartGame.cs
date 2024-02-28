using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartGame : MonoBehaviour
{
    private void Update()
    {
        if (Player.Instance.CurrentGun is not null)
        {
            
        }
    }

    [SerializeField] private Animator boxAnimator;
    [SerializeField] private Animator podiumAnimator;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Hand"))
        {
            podiumAnimator.SetBool("ButtonPress", true);
            boxAnimator.enabled = true;
            GameEvents.OnGameStart?.Invoke();
        }
    }
}
