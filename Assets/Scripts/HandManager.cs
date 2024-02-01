using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HandManager : MonoBehaviour
{
    //public InputActionReference LSideTrigger;
    public Animator LHandAnimator;
    public Animator RHandAnimator;
    private bool handClosed;

    public InputActionReference actionReference;

    private void Awake()
    {
        actionReference.action.started += OnButtonPress;
    }

    private void OnButtonPress(InputAction.CallbackContext context)
    {
        // Handle button press
        if (!handClosed)
        {
            handClosed = true;
            LHandAnimator.SetBool("isGrabbed", true);
        }
        else
        {
            handClosed = false;
            LHandAnimator.SetBool("isGrabbed", false);
        }

    }

    private void OnEnable()
    {
        // Enable the input action
        actionReference.action.Enable();
    }

    private void OnDisable()
    {
        // Disable the input action
        actionReference.action.Disable();
    }



}
