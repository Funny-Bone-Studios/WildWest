using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Grenade : MonoBehaviour
{
    [SerializeField] private GameObject Explosion;
    [SerializeField] private Material originalMaterial;
    [SerializeField] private Material redMaterial;
    [SerializeField] private MeshRenderer meshRend;
    [SerializeField] private float tickTime;
    
    private float timer;
    private bool startTimer;

    private void Update()
    {
        if (!startTimer) return;
        
        timer += Time.deltaTime;
            
        const float maxDuration = 0.7f;
        const float minDuration = 0.1f;
        
        var remainingTime = tickTime - timer;
        var duration = Mathf.Lerp(minDuration, maxDuration, remainingTime / tickTime);
        var lerpTime = timer % duration;
        
        if (lerpTime < duration / 2)
        {
            meshRend.material.Lerp(originalMaterial, redMaterial, lerpTime / (duration / 2));
        }
        else
        {
            meshRend.material.Lerp(redMaterial, originalMaterial, (lerpTime - duration / 2) / (duration / 2));
        }

        if (!(timer >= tickTime)) return;
        
        startTimer = false;
        timer = 0f;
        BlowUp();
    }

    public void Tick()
    {
        startTimer = true;
    }

    private void BlowUp()
    {
        var grenadeTransform = transform;
        Instantiate(Explosion, grenadeTransform.position, grenadeTransform.rotation);
        Destroy(gameObject);
    }
    
}
