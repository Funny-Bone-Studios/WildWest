using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ThrowMelee : MonoBehaviour
{
    [SerializeField] private bool canThrow;
    [SerializeField] private bool canMelee;
    [SerializeField] private float velocityThrowCap;
    [SerializeField] private float velocityMeleeCap;
    [SerializeField] private AudioClip swingSound;
    
    private Rigidbody rb;
    private XRBaseInteractor currentInteractor;
    private XRGrabInteractable grabInteractable;
    private bool isThrown = false;
    
    // VR Controller Haptics
    [Header("Haptics Settings")]
    [Range(0, 1)]
    public float intensity;
    public float duration;

    
    
    private void Start()
    {

        rb = GetComponent<Rigidbody>();

        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnSelectEntered);
        grabInteractable.selectExited.AddListener(OnSelectExited);
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        isThrown = false;
        currentInteractor = args.interactorObject.transform.GetComponent<XRBaseInteractor>();
    }
    
    private void OnSelectExited(SelectExitEventArgs args)
    {
        isThrown = true;
        StartCoroutine(ResetIsThrown());
        StartCoroutine(ResetCurrentInteractor());
    }

    private IEnumerator ResetIsThrown()
    {
        yield return new WaitForSeconds(3f);
        isThrown = false;
    }

    private void FixedUpdate()
    {
        if (!isThrown) return;

        if (rb.angularVelocity.magnitude >= velocityMeleeCap)
        {
            AudioManager.Instance.PlaySFX(swingSound, transform, 0.5f);
        }
    }

    private void TriggerHaptic()
    {
        if (currentInteractor != null)
        {
            var controller = currentInteractor.GetComponent<XRBaseController>();
            if (controller != null)
            {
                controller.SendHapticImpulse(intensity, duration);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isThrown) return;
        if (!collision.gameObject.CompareTag("Body")) return;
        
        if (rb.velocity.magnitude >= velocityThrowCap && canThrow)
        {
            TriggerHaptic();
            Damage();
        }
        else if (rb.angularVelocity.magnitude >= velocityMeleeCap && canMelee)
        {
            TriggerHaptic();
            Damage();
        }
        else
        {
            isThrown = false;
        }

        return;

        void Damage()
        {
            var enemyScript = collision.gameObject.GetComponent<Enemy>();
            if (enemyScript == null) return;
            
            var enemyInstance = collision.gameObject.GetComponent<Enemy>();
            var enemyRb = collision.gameObject.GetComponent<Rigidbody>();
            enemyInstance.ReceiveDamage(4, collision.collider, gameObject);
        }
    }
    
    public void Dropped()
    {
        if (!rb.isKinematic) return;
        rb.isKinematic = false;
    }

    private IEnumerator ResetCurrentInteractor()
    {
        yield return new WaitForSeconds(2f);
        //currentInteractor = null;
    }
}
