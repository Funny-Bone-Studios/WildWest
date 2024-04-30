using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ThrowMelee : MonoBehaviour
{
    [SerializeField] private bool canThrow;
    [SerializeField] private bool canMelee;
    [SerializeField] private AudioClip swingSound;
    
    private Rigidbody rb;
    private XRBaseInteractor currentInteractor;
    private XRGrabInteractable grabInteractable;
    private bool isThrown;

    private float velocityThrowCap = 0.3f;
    private float velocityMeleeCap = 0.3f;
    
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
        
        if (rb.constraints == RigidbodyConstraints.FreezeAll)
        {
            rb.constraints = RigidbodyConstraints.None;
        }
        
        currentInteractor = args.interactorObject.transform.GetComponent<XRBaseInteractor>();
    }
    
    private void OnSelectExited(SelectExitEventArgs args)
    {
        isThrown = true;
        //StartCoroutine(ResetIsThrown());
        //StartCoroutine(ResetCurrentInteractor());
    }

    private IEnumerator ResetIsThrown()
    {
        yield return new WaitForSeconds(3f);
        isThrown = false;
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost || Settings.Instance.isPaused) return;
        
        if (!isThrown) return;

        if (rb.angularVelocity.magnitude >= velocityMeleeCap && canMelee && isThrown)
        {
            AudioManager.Instance.PlaySFX(swingSound, transform, 0.5f);
        }
        else if (rb.velocity.magnitude >= velocityThrowCap && canThrow && isThrown)
        {
            if (GameManager.Instance.currentState == GameManager.BoxState.InBox) return;
            AudioManager.Instance.PlaySFX(swingSound, transform, 0.5f);
        }
    }

    private void TriggerHaptic()
    {
        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost || Settings.Instance.isPaused) return;
        
        //if (currentInteractor == null) return;
        var controller = currentInteractor.GetComponent<XRBaseController>();
        if (controller != null)
        {
            controller.SendHapticImpulse(0.6f, 0.4f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost || Settings.Instance.isPaused) return;
        
        if (!isThrown) return;
        
        if (collision.gameObject.CompareTag("Body"))
        {
            if (rb.velocity.magnitude >= velocityThrowCap && canThrow)
            {
                TriggerHaptic();
                Damage();
                isThrown = false;
                currentInteractor = null;
            }
            else if (rb.angularVelocity.magnitude >= velocityMeleeCap && canMelee)
            {
                TriggerHaptic();
                Damage();
            }
        }
        else
        {
            isThrown = false;
            currentInteractor = null;
        }

        return;

        void Damage()
        {
            var enemyScript = collision.gameObject.GetComponent<Enemy>();
            if (enemyScript == null) return;
            
            var enemyInstance = collision.gameObject.GetComponent<Enemy>();
            enemyInstance.ReceiveDamage(4, collision.collider, gameObject);
        }
    }

    private IEnumerator ResetCurrentInteractor()
    {
        yield return new WaitForSeconds(2f);
        currentInteractor = null;
    }
}
