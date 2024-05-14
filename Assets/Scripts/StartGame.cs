using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StartGame : MonoBehaviour
{
    
    [SerializeField] private Animator podiumAnimator;
    private static readonly int HasGun = Animator.StringToHash("HasGun");
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Hand") && podiumAnimator.GetBool(HasGun))
        {
            gameObject.GetComponent<BoxCollider>().enabled = false;
            GameEvents.OnGameStart?.Invoke(other);
        }
    }
}
