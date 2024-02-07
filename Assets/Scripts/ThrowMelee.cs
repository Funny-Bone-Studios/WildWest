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
    private Rigidbody rb;
    private Vector3 velocityThrowCapVector;
    private Vector3 velocityMeleeCapVector;
    private GameObject[] Hands;
    private GameObject LHand;
    private GameObject RHand;
    private XRBaseController xrbcL;
    private XRBaseController xrbcR;

    // VR Controller Haptics
    [Range(0, 1)]
    public float intensity;
    public float duration;

    void Start()
    {
        velocityThrowCapVector = new Vector3(velocityThrowCap, velocityThrowCap, velocityThrowCap);
        velocityMeleeCapVector = new Vector3(velocityMeleeCap, velocityMeleeCap, velocityMeleeCap);
        rb = GetComponent<Rigidbody>();
        Hands = Player.Instance.GetHands();
        LHand = Hands[0];
        RHand = Hands[1];
        xrbcL = LHand.GetComponent<XRBaseController>();
        xrbcR = RHand.GetComponent<XRBaseController>();
    }

    private void ControlHaptics()
    {
        foreach (Transform child in transform)
        {
            if (child.name == "[Right Controller] Dynamic Attach")
            {
                TriggerHaptic(xrbcR);
            }
            else if (child.name == "[Left Controller] Dynamic Attach")
            {
                TriggerHaptic(xrbcL);
            }
        }
    }

    public void TriggerHaptic(XRBaseController controller)
    {
        controller.SendHapticImpulse(intensity, duration);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Body"))
        {
            Debug.Log("Hi");

            void Kill()
            {
                ControlHaptics();
                Debug.Log(rb.velocity.magnitude);
                var enemyScript = collision.gameObject.GetComponent<Enemy>();
                if (enemyScript != null)
                {
                    var enemyInstance = collision.gameObject.GetComponent<Enemy>();
                    var enemyRb = collision.gameObject.GetComponent<Rigidbody>();
                    enemyInstance.TakeDamage(enemyInstance.gameObject);
                    enemyRb.AddExplosionForce(10, transform.position, 5, 0.3f, ForceMode.Impulse);
                }
            }

            if (rb.angularVelocity.magnitude >= velocityMeleeCap && canMelee)
            {
                Kill();
            }
            else if (rb.velocity.magnitude >= velocityThrowCap && canThrow)
            {
                Kill();
            }
        }
    }
}
