using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimationListener : MonoBehaviour
{
    
    [SerializeField] private AudioClip enemyFootStepSound;
    private AudioSource audioSource;
    
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;
        audioSource.clip = enemyFootStepSound;
    }
    
    public void SetCanShoot(int value)
    {
        var enemy = GetComponentInParent<Enemy>();
        enemy.CanShoot = Convert.ToBoolean(value);
    }

    public void FootSounds()
    {
        Debug.Log("footstep");
        audioSource.PlayOneShot(enemyFootStepSound, 4);
        
    }

    
}
