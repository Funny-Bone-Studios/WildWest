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
        LSideTrigger.action.performed += OnButtonPressLeft;
        RSideTrigger.action.performed += OnButtonPressRight;
        
        LSideTrigger.action.canceled += OnButtonReleaseLeft;
        RSideTrigger.action.canceled += OnButtonReleaseRight;
        
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
        
    }

    private void OnButtonPressLeft(InputAction.CallbackContext context)
    {
        handClosedLeft = true;
        canPunchLHand = true;
        LHandAnimator.SetBool(IsGrabbed, true);
    }

    private void OnButtonReleaseLeft(InputAction.CallbackContext context)
    {
        handClosedLeft = false;
        canPunchLHand = false;
        LHandAnimator.SetBool(IsGrabbed, false);
    }

    private void OnButtonPressRight(InputAction.CallbackContext context)
    {
        handClosedRight = true;
        canPunchRHand = true;
        RHandAnimator.SetBool(IsGrabbed, true);
    }

    private void OnButtonReleaseRight(InputAction.CallbackContext context)
    {
        handClosedRight = false;
        canPunchRHand = false;
        RHandAnimator.SetBool(IsGrabbed, false);
    }

    public void CloseRight()
    {
        handClosedRight = true;
        canPunchRHand = false;
        RHandAnimator.SetBool(IsGrabbed, true);
    }

    public void CloseLeft()
    {
        handClosedLeft = true;
        canPunchLHand = false;
        LHandAnimator.SetBool(IsGrabbed, true);
    }
    
    public void OpenRight()
    {
        handClosedRight = false;
        RHandAnimator.SetBool(IsGrabbed, false);
    }

    public void OpenLeft()
    {
        handClosedLeft = false;
        LHandAnimator.SetBool(IsGrabbed, false);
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
