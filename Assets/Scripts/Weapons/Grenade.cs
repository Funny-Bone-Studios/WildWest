using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Grenade : MonoBehaviour
{
    [SerializeField] private GameObject explosion;
    [SerializeField] private Material originalMaterial;
    [SerializeField] private Material redMaterial;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private float tickTime;

    private float timer;
    private bool startTimer;
    private Rigidbody rb;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (!startTimer) return;

        timer += Time.deltaTime;
        UpdateMaterialColor();
        CheckExplosionCondition();
    }

    public void Dropped()
    {
        if (startTimer)
        {
            GetComponent<XRGrabVelocityTracked>().EnableOutlineOnDrop = false;
        }
        
        if (!rb.isKinematic) return;
        rb.isKinematic = false;
    }

    public void Tick()
    {
        startTimer = true;
    }

    private void UpdateMaterialColor()
    {
        var maxDuration = 0.7f;
        var minDuration = 0.1f;

        var remainingTime = tickTime - timer;
        var duration = Mathf.Lerp(minDuration, maxDuration, remainingTime / tickTime);
        var lerpTime = timer % duration;

        if (lerpTime < duration / 2)
        {
            meshRenderer.material.Lerp(originalMaterial, redMaterial, lerpTime / (duration / 2));
        }
        else
        {
            meshRenderer.material.Lerp(redMaterial, originalMaterial, (lerpTime - duration / 2) / (duration / 2));
        }
    }

    private void CheckExplosionCondition()
    {
        if (timer >= tickTime)
        {
            startTimer = false;
            timer = 0f;
            Explode();
        }
    }

    private void Explode()
    {
        Instantiate(explosion, transform.position, transform.rotation);
        Destroy(gameObject);
    }
    
}
