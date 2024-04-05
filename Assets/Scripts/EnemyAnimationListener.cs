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
        audioSource.PlayOneShot(enemyFootStepSound, 1);
    }

    public void Explode()
    {
        var enemy = GetComponentInParent<Enemy>();
        enemy.Death();
    }

    
}
