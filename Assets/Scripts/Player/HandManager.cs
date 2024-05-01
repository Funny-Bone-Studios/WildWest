using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.Serialization;

public class HandManager : MonoBehaviour
{
    public static HandManager Instance { get; private set; }
    
    public Animator LHandAnimator;
    public Animator RHandAnimator;
    public bool handClosedLeft;
    public bool handClosedRight;
    
    public InputActionReference LSideTrigger;
    public InputActionReference RSideTrigger;
    private static readonly int IsGrabbed = Animator.StringToHash("isGrabbed");

    public bool canPunchLHand;
    public bool canPunchRHand;

    private void Awake()
    {
        
        LSideTrigger.action.performed += OnButtonPressLeft;
        RSideTrigger.action.performed += OnButtonPressRight;

        LSideTrigger.action.canceled += OnButtonReleaseLeft;
        RSideTrigger.action.canceled += OnButtonReleaseRight;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void OnDestroy()
    {
        LSideTrigger.action.performed -= OnButtonPressLeft;
        RSideTrigger.action.performed -= OnButtonPressRight;

        LSideTrigger.action.canceled -= OnButtonReleaseLeft;
        RSideTrigger.action.canceled -= OnButtonReleaseRight;
    }

    private void OnButtonPressLeft(InputAction.CallbackContext context)
    {
        if (handClosedLeft && Settings.Instance.grabModeToggle)
        {
            UpdateHandState(LHandAnimator, false, ref handClosedLeft, ref canPunchLHand);
            return;
        }
        
        UpdateHandState(LHandAnimator, true, ref handClosedLeft, ref canPunchLHand);
    }

    private void OnButtonReleaseLeft(InputAction.CallbackContext context)
    {
        if (Settings.Instance.grabModeToggle) return;
        UpdateHandState(LHandAnimator, false, ref handClosedLeft, ref canPunchLHand);
    }

    private void OnButtonPressRight(InputAction.CallbackContext context)
    {
        if (handClosedRight && Settings.Instance.grabModeToggle)
        {
            UpdateHandState(RHandAnimator, false, ref handClosedRight, ref canPunchRHand);
            return;
        }
        
        UpdateHandState(RHandAnimator, true, ref handClosedRight, ref canPunchRHand);
    }

    private void OnButtonReleaseRight(InputAction.CallbackContext context)
    {
        if (Settings.Instance.grabModeToggle) return;
        UpdateHandState(RHandAnimator, false, ref handClosedRight, ref canPunchRHand);
    }

    private static void UpdateHandState(Animator handAnimator, bool state, ref bool handClosed, ref bool canPunch)
    {
        handClosed = state;
        canPunch = state;
        handAnimator.SetBool(IsGrabbed, state);
    }
    
}
