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
    private Vector3 velocityThrowCapVector;
    private Vector3 velocityMeleeCapVector;
    private GameObject[] hands;
    private GameObject lHand;
    private GameObject rHand;
    private XRBaseController xrbcL;
    private XRBaseController xrbcR;

    // VR Controller Haptics
    [Range(0, 1)]
    public float intensity;
    public float duration;

    private void Start()
    {
        velocityThrowCapVector = new Vector3(velocityThrowCap, velocityThrowCap, velocityThrowCap);
        velocityMeleeCapVector = new Vector3(velocityMeleeCap, velocityMeleeCap, velocityMeleeCap);
        rb = GetComponent<Rigidbody>();
        hands = Player.Instance.GetHands();
        lHand = hands[0];
        rHand = hands[1];
        xrbcL = lHand.GetComponent<XRBaseController>();
        xrbcR = rHand.GetComponent<XRBaseController>();
    }

    private void FixedUpdate()
    {
        if (rb.angularVelocity.magnitude >= velocityMeleeCap)
        {
            AudioManager.Instance.PlaySFX(swingSound, transform, 0.5f);
        }
    }

    private void ControlHaptics()
    {
        foreach (Transform child in transform)
        {
            switch (child.name)
            {
                case "[Right Controller] Dynamic Attach":
                    TriggerHaptic(xrbcR);
                    break;
                case "[Left Controller] Dynamic Attach":
                    TriggerHaptic(xrbcL);
                    break;
            }
        }
    }

    private void TriggerHaptic(XRBaseController controller)
    {
        controller.SendHapticImpulse(intensity, duration);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Body")) return;

        if (rb.angularVelocity.magnitude >= velocityMeleeCap && canMelee)
        {
            Kill();
        }
        else if (rb.velocity.magnitude >= velocityThrowCap && canThrow)
        {
            Kill();
        }

        return;

        void Kill()
        {
            ControlHaptics();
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
}
