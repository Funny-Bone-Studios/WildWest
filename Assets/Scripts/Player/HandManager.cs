using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class HandManager : MonoBehaviour
{
    
    public static HandManager Instance { get; private set; }
    
    public Animator LHandAnimator;
    public Animator RHandAnimator;
    public bool handClosedLeft;
    public bool handClosedRight;

    public GameObject Lhand; 
    public GameObject Rhand;
    
    public InputActionReference LSideTrigger;
    public InputActionReference RSideTrigger;
    private static readonly int IsGrabbed = Animator.StringToHash("isGrabbed");

    public bool canPunchLHand;
    public bool canPunchRHand;

    private void Awake()
    {
        LSideTrigger.action.performed += context => OnButtonPress(context, true);
        RSideTrigger.action.performed += context => OnButtonPress(context, false);

        LSideTrigger.action.canceled += context => OnButtonRelease(context, true);
        RSideTrigger.action.canceled += context => OnButtonRelease(context, false);

        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
        
    }
    
    private void OnButtonPress(InputAction.CallbackContext context, bool isLeft)
    {
        if (LHandAnimator == null || RHandAnimator == null) return;
        
        if (isLeft)
        {
            handClosedLeft = true;
            canPunchLHand = true;
            LHandAnimator.SetBool(IsGrabbed, true);
        }
        else
        {
            handClosedRight = true;
            canPunchRHand = true;
            RHandAnimator.SetBool(IsGrabbed, true);
        }
    }

    private void OnButtonRelease(InputAction.CallbackContext context, bool isLeft)
    {
        if (LHandAnimator == null || RHandAnimator == null) return;
        
        if (isLeft)
        {
            handClosedLeft = false;
            canPunchLHand = false;
            LHandAnimator.SetBool(IsGrabbed, false);
        }
        else
        {
            handClosedRight = false;
            canPunchRHand = false;
            RHandAnimator.SetBool(IsGrabbed, false);
        }
    }
    
    public void SetHandState(bool isOpen, bool isLeft)
    {
        if (LHandAnimator == null || RHandAnimator == null) return;
        
        if (isLeft)
        {
            handClosedLeft = !isOpen;
            canPunchLHand = !isOpen;
            LHandAnimator.SetBool(IsGrabbed, !isOpen);
        }
        else
        {
            handClosedRight = !isOpen;
            canPunchRHand = !isOpen;
            RHandAnimator.SetBool(IsGrabbed, !isOpen);
        }
    }

    private void OnEnable()
    {
        LSideTrigger.action.Enable();
        RSideTrigger.action.Enable();
    }

    private void OnDisable()
    {
        LSideTrigger.action.Disable();
        RSideTrigger.action.Disable();
    }
}
