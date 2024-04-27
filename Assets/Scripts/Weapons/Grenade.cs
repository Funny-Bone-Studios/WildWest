using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.Serialization;
using UnityEngine.XR.Interaction.Toolkit;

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
    
    // VR Controller Haptics
    [Range(0, 1)]
    private float intensity;
    private float duration;
    
    [Header("Scale Settings")]
    [SerializeField] private float scaleMultiplier = 2;
    //[SerializeField] private Transform transformParent;
    private Vector3 originalScale;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        //originalScale = transformParent.lossyScale;
        //transformParent.localScale *= scaleMultiplier;
    }

    private void Awake()
    {
        GameEvents.OnPickupWeapon.AddListener(ResetScale);
    }

    private void ResetScale(GameObject weapon)
    {
        if (weapon != gameObject) return;
        Debug.Log("Resetting scale");
        //transformParent.localScale = originalScale;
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
        var maxIntensity = 1f;
        var minIntensity = 0f;

        var remainingTime = tickTime - timer;
        duration = Mathf.Lerp(minDuration, maxDuration, remainingTime / tickTime);
        intensity = Mathf.Lerp(maxIntensity, minIntensity, remainingTime / tickTime);
        var lerpTime = timer % duration;

        if (lerpTime < duration / 2)
        {
            meshRenderer.material.Lerp(originalMaterial, redMaterial, lerpTime / (duration / 2));
        }
        else
        {
            meshRenderer.material.Lerp(redMaterial, originalMaterial, (lerpTime - duration / 2) / (duration / 2));
        }
        
        TriggerHaptic();
    }

    protected void TriggerHaptic()
    {
        var grabInteractable = GetComponent<XRGrabInteractable>();
        foreach (var interactor in grabInteractable.interactorsSelecting)
        {
            var controller = interactor.transform.GetComponent<XRBaseController>();
            if (controller != null)
            {
                controller.SendHapticImpulse(intensity, duration);
            }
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
