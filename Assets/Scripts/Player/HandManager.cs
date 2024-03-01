using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class HandManager : MonoBehaviour
{
    public Animator LHandAnimator;
    public Animator RHandAnimator;
    [FormerlySerializedAs("handClosedLeft")] public bool HandClosedLeft;
    [FormerlySerializedAs("handClosedRight")] public bool HandClosedRight;

    public GameObject Lhand; 
    public GameObject Rhand;
    
    public InputActionReference LSideTrigger;
    public InputActionReference RSideTrigger;
    private static readonly int IsGrabbed = Animator.StringToHash("isGrabbed");

    private bool canPunchLHand;
    private bool canPunchRHand;

    private void Awake()
    {
        LSideTrigger.action.started += OnButtonPressLeft;
        RSideTrigger.action.started += OnButtonPressRight;
    }

    private void OnButtonPressLeft(InputAction.CallbackContext context)
    {
        if (!HandClosedLeft)
        {
            HandClosedLeft = true;
            canPunchLHand = true;
            LHandAnimator.SetBool(IsGrabbed, true);
        }
        else
        {
            HandClosedLeft = false;
            canPunchLHand = false;
            LHandAnimator.SetBool(IsGrabbed, false);
        }

    }

    private void OnButtonPressRight(InputAction.CallbackContext context)
    {
        if (!HandClosedRight)
        {
            HandClosedRight = true;
            canPunchRHand = true;
            RHandAnimator.SetBool(IsGrabbed, true);
        }
        else
        {
            HandClosedRight = false;
            canPunchRHand = false;
            RHandAnimator.SetBool(IsGrabbed, false);
        }

    }

    public void CloseRight()
    {
        HandClosedRight = true;
        RHandAnimator.SetBool(IsGrabbed, true);
    }

    public void OpenRight()
    {
        HandClosedRight = false;
        RHandAnimator.SetBool(IsGrabbed, false);
    }

    public void CloseLeft()
    {
        HandClosedLeft = true;
        LHandAnimator.SetBool(IsGrabbed, true);
    }

    public void OpenLeft()
    {
        HandClosedLeft = false;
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
