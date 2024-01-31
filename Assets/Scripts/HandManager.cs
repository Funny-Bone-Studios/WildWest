using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HandManager : MonoBehaviour
{
    private XRIDefaultInputActions controls;
    public Animator LHandAnimator;
    public Animator RHandAnimator;


    private void Awake()
    {
        controls = new XRIDefaultInputActions();
        controls.XRILeftHandInteraction.Select.performed += ctx => LeftGrab();
    }

    private Action<InputAction.CallbackContext> LeftGrab()
    {
        throw new NotImplementedException();
    }

    private void OnEnable()
    {
        controls.Enable();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
}
