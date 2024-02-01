using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HandManager : MonoBehaviour
{
    public Animator LHandAnimator;
    public Animator RHandAnimator;
    public bool handClosedLeft;
    public bool handClosedRight;
    public bool isUsingLeft;
    public bool isUsingRight;

    public InputActionReference LSideTrigger;
    public InputActionReference RSideTrigger;

    private void Awake()
    {
        LSideTrigger.action.started += OnButtonPressLeft;
        RSideTrigger.action.started += OnButtonPressRight;
    }

    private void OnButtonPressLeft(InputAction.CallbackContext context)
    {
        if (!handClosedLeft)
        {
            handClosedLeft = true;
            LHandAnimator.SetBool("isGrabbed", true);
        }
        else
        {
            handClosedLeft = false;
            LHandAnimator.SetBool("isGrabbed", false);
        }

    }

    private void OnButtonPressRight(InputAction.CallbackContext context)
    {
        if (!handClosedRight)
        {
            handClosedRight = true;
            RHandAnimator.SetBool("isGrabbed", true);
        }
        else
        {
            handClosedRight = false;
            RHandAnimator.SetBool("isGrabbed", false);
        }

    }

    public void CloseRight()
    {
        handClosedRight = true;
        RHandAnimator.SetBool("isGrabbed", true);
    }

    public void OpenRight()
    {
        handClosedRight = false;
        RHandAnimator.SetBool("isGrabbed", false);
    }

    public void CloseLeft()
    {
        handClosedLeft = true;
        LHandAnimator.SetBool("isGrabbed", true);
    }

    public void OpenLeft()
    {
        handClosedLeft = false;
        LHandAnimator.SetBool("isGrabbed", false);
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
