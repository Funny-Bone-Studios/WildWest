using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PunchHandler : MonoBehaviour
{
    public float punchCooldown;
    public int damageAmount;
    public bool isLeftHand;

    private XRBaseController controller;
    private bool canPunch = true;

    // VR Controller Haptics
    [Header("Haptics Settings")]
    [Range(0, 1)]
    public float intensity;
    public float duration;

    private void Start()
    {
        controller = transform.parent.GetComponent<XRBaseController>();
    }

    private void OnTriggerEnter(Collider col)
    {
        var damageable = col.gameObject.GetComponent<IDamageable>();
        if (damageable is not Enemy) return;
        if (isLeftHand && !HandManager.Instance.canPunchLHand) return; // Modify this line
        if (!isLeftHand && !HandManager.Instance.canPunchRHand) return; // Modify this line
        if (!canPunch) return;

        damageable.ReceiveDamage(damageAmount, col);

        TriggerHaptic();

        StartCoroutine(PunchCooldown());
    }

    private IEnumerator PunchCooldown()
    {
        canPunch = false;
        yield return new WaitForSeconds(punchCooldown);
        canPunch = true;
    }

    private void TriggerHaptic()
    {
        controller.SendHapticImpulse(intensity, duration);
    }
}
