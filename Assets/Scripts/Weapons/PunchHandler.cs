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
    
    private void OnTriggerStay(Collider col)
    {
        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost || Settings.Instance.isPaused) return;
        
        if (!canPunch) return;
        
        var damageable = col.gameObject.GetComponent<IDamageable>();
        
        if (damageable is not Enemy) return;
        if (isLeftHand && !HandManager.Instance.canPunchLHand) return;
        if (!isLeftHand && !HandManager.Instance.canPunchRHand) return;
        
        canPunch = false;
        
        damageable.ReceiveDamage(damageAmount, col);

        TriggerHaptic();

        StartCoroutine(PunchCooldown());
    }

    private IEnumerator PunchCooldown()
    {
        yield return new WaitForSeconds(punchCooldown);
        canPunch = true;
    }

    private void TriggerHaptic()
    {
        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost || Settings.Instance.isPaused) return;
        
        controller.SendHapticImpulse(intensity, duration);
    }
}
